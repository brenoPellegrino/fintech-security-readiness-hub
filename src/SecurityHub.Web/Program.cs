using System.Security.Claims;
using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using MudBlazor.Services;
using QuestPDF.Infrastructure;
using SecurityHub.Web.Components;
using SecurityHub.Web.Components.Account;
using SecurityHub.Web.Reporting;
using SecurityHub.Core.Assessments;
using SecurityHub.Core.Compliance;
using SecurityHub.Core.Controls;
using SecurityHub.Core.Risks;
using SecurityHub.Core.Poam;
using SecurityHub.Data;

// QuestPDF Community license: free for this project (personal study/portfolio, not a commercial
// product). See https://www.questpdf.com/license/ before reusing this report generator elsewhere.
QuestPDF.Settings.License = LicenseType.Community;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

builder.Services.AddMudServices();

builder.Services.AddCascadingAuthenticationState();
builder.Services.AddScoped<IdentityRedirectManager>();
builder.Services.AddScoped<AuthenticationStateProvider, IdentityRevalidatingAuthenticationStateProvider>();

builder.Services.AddAuthentication(options =>
    {
        options.DefaultScheme = IdentityConstants.ApplicationScheme;
        options.DefaultSignInScheme = IdentityConstants.ExternalScheme;
    })
    .AddIdentityCookies();

var connectionString = builder.Configuration.GetConnectionString("DefaultConnection") ?? throw new InvalidOperationException("Connection string 'DefaultConnection' not found.");
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseNpgsql(connectionString, npgsql => npgsql.MigrationsAssembly("SecurityHub.Data")));
builder.Services.AddDatabaseDeveloperPageExceptionFilter();

builder.Services.AddIdentityCore<ApplicationUser>(options =>
    {
        options.SignIn.RequireConfirmedAccount = true;
        options.Stores.SchemaVersion = IdentitySchemaVersions.Version3;
    })
    .AddEntityFrameworkStores<ApplicationDbContext>()
    .AddSignInManager()
    .AddDefaultTokenProviders();

builder.Services.AddSingleton<IEmailSender<ApplicationUser>, IdentityNoOpEmailSender>();

builder.Services.AddSingleton(_ =>
    ControlLibrary.LoadFromDirectory(Path.Combine(AppContext.BaseDirectory, "data", "controls")));

builder.Services.AddSingleton(_ =>
    RiskLibrary.LoadFromDirectory(Path.Combine(AppContext.BaseDirectory, "data", "risks")));

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseMigrationsEndPoint();
}
else
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}
app.UseStatusCodePagesWithReExecute("/not-found", createScopeForStatusCodePages: true);
app.UseHttpsRedirection();

app.UseAntiforgery();

app.MapStaticAssets();
app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

// Add additional endpoints required by the Identity /Account Razor components.
app.MapAdditionalIdentityEndpoints();

app.MapGet("/report/pdf", async (
    ClaimsPrincipal user,
    ApplicationDbContext db,
    ControlLibrary controlLibrary,
    RiskLibrary riskLibrary) =>
{
    var userId = user.FindFirstValue(ClaimTypes.NameIdentifier);
    var profile = await db.CompanyProfiles.FirstOrDefaultAsync(p => p.OwnerUserId == userId);

    if (profile is null)
    {
        return Results.NotFound();
    }

    var answers = (await db.AssessmentResponses
            .Where(r => r.CompanyProfileId == profile.Id)
            .ToListAsync())
        .ToDictionary(r => r.ControlId, r => r.Answer);

    var applicableControls = controlLibrary.Controls.Where(c => c.Applicability.AppliesTo(profile)).ToList();
    var answeredCount = applicableControls.Count(c =>
        answers.TryGetValue(c.Id, out var answer) && answer != AssessmentAnswer.Unanswered);

    var riskScores = riskLibrary.Risks
        .Select(risk => RiskScoringService.Score(risk, answers))
        .OrderByDescending(s => s.ResidualExposure)
        .ToList();

    var coverage = ComplianceCoverageService.Compute(applicableControls, profile, answers);

    // Reconcile POA&M entries here too (not just when the Risk Register page happens to have been
    // opened) so the report always reflects the current assessment state, per docs/risk-register-design.md
    // section 4.
    var controlsById = controlLibrary.Controls.ToDictionary(c => c.Id);
    var today = DateOnly.FromDateTime(DateTime.UtcNow);
    var existingPoamEntries = await db.PoamEntries
        .Where(e => e.CompanyProfileId == profile.Id)
        .ToListAsync();

    var reconciliation = PoamReconciler.Reconcile(
        riskScores, controlsById, answers, existingPoamEntries, profile.Id, today, DateTimeOffset.UtcNow);

    db.PoamEntries.AddRange(reconciliation.EntriesToAdd);
    await db.SaveChangesAsync();

    var activePoamEntries = reconciliation.ActiveRows.Select(r => r.Entry).ToList();

    var reportData = new SecurityReportData(
        profile, applicableControls.Count, answeredCount, riskScores, coverage, activePoamEntries);

    var pdfBytes = SecurityReportPdfGenerator.Generate(reportData);

    return Results.File(pdfBytes, "application/pdf", "security-readiness-report.pdf");
}).RequireAuthorization();

app.Run();
