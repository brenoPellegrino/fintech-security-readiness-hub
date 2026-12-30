using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;
using SecurityHub.Core.Compliance;
using SecurityHub.Core.Controls;
using SecurityHub.Core.Risks;

namespace SecurityHub.Web.Reporting;

/// <summary>
/// Renders a <see cref="SecurityReportData"/> snapshot as a downloadable PDF: profile, assessment
/// completion, compliance coverage per framework, risk register, and active POA&amp;M. This is the
/// "Export: PDF report + POA&amp;M" deliverable from docs/PROJECT_BRIEF.md section 4 / Phase 6.
/// </summary>
public static class SecurityReportPdfGenerator
{
    public static byte[] Generate(SecurityReportData data)
    {
        var document = Document.Create(container =>
        {
            container.Page(page =>
            {
                page.Size(PageSizes.A4);
                page.Margin(1.5f, Unit.Centimetre);
                page.DefaultTextStyle(x => x.FontSize(9));

                page.Header().Column(column =>
                {
                    column.Item().Text("Fintech Security Readiness Report").FontSize(18).Bold();
                    column.Item().Text($"{data.Profile.CompanyName} — generated {DateTimeOffset.UtcNow:yyyy-MM-dd}");
                });

                page.Content().PaddingTop(10).Column(column =>
                {
                    column.Spacing(14);
                    column.Item().Element(c => ComposeProfileSection(c, data));
                    column.Item().Element(c => ComposeComplianceSection(c, data));
                    column.Item().Element(c => ComposeRiskRegisterSection(c, data));
                    column.Item().Element(c => ComposePoamSection(c, data));
                });

                page.Footer().AlignCenter().Text(x =>
                {
                    x.CurrentPageNumber();
                    x.Span(" / ");
                    x.TotalPages();
                });
            });
        });

        return document.GeneratePdf();
    }

    private static void ComposeProfileSection(IContainer container, SecurityReportData data)
    {
        container.Column(column =>
        {
            column.Item().Text("Company Profile").FontSize(13).Bold();
            column.Item().Text($"Business model(s): {string.Join(", ", data.Profile.BusinessModels)}");
            column.Item().Text($"Handles card data: {(data.Profile.HandlesCardData ? "Yes" : "No")}");
            column.Item().Text($"Cloud provider: {data.Profile.CloudProvider}");
            column.Item().Text($"Team size: {data.Profile.TeamSize}");
            column.Item().Text($"Assessment completion: {data.AnsweredControlCount} of {data.ApplicableControlCount} applicable controls answered");
        });
    }

    private static void ComposeComplianceSection(IContainer container, SecurityReportData data)
    {
        container.Column(column =>
        {
            column.Item().Text("Compliance Coverage").FontSize(13).Bold();

            column.Item().Table(table =>
            {
                table.ColumnsDefinition(columns =>
                {
                    columns.RelativeColumn(2);
                    columns.RelativeColumn(1);
                    columns.RelativeColumn(1);
                    columns.RelativeColumn(1);
                    columns.RelativeColumn(1);
                });

                table.Header(header =>
                {
                    header.Cell().Text("Framework").Bold();
                    header.Cell().Text("Coverage").Bold();
                    header.Cell().Text("Covered").Bold();
                    header.Cell().Text("Partial").Bold();
                    header.Cell().Text("Gaps").Bold();
                });

                foreach (var summary in data.ComplianceCoverage)
                {
                    table.Cell().Text(FormatFramework(summary.Framework));
                    table.Cell().Text($"{summary.CoveragePercent:0}%");
                    table.Cell().Text(summary.CoveredCount.ToString());
                    table.Cell().Text(summary.PartialCount.ToString());
                    table.Cell().Text(summary.GapCount.ToString());
                }
            });

            var topGaps = data.ComplianceCoverage
                .SelectMany(s => s.Gaps.Select(g => (Framework: s.Framework, Gap: g)))
                .Take(10)
                .ToList();

            if (topGaps.Count > 0)
            {
                column.Item().PaddingTop(4).Text("Top gaps:").Bold();
                foreach (var (framework, gap) in topGaps)
                {
                    column.Item().Text($"• {FormatFramework(framework)} {gap.Reference} — {gap.ControlTitle} ({gap.Status})");
                }
            }
        });
    }

    private static void ComposeRiskRegisterSection(IContainer container, SecurityReportData data)
    {
        container.Column(column =>
        {
            column.Item().Text("Risk Register (highest residual exposure first)").FontSize(13).Bold();

            column.Item().Table(table =>
            {
                table.ColumnsDefinition(columns =>
                {
                    columns.RelativeColumn(3);
                    columns.RelativeColumn(1);
                    columns.RelativeColumn(1);
                    columns.RelativeColumn(1);
                    columns.RelativeColumn(1);
                });

                table.Header(header =>
                {
                    header.Cell().Text("Risk").Bold();
                    header.Cell().Text("Category").Bold();
                    header.Cell().Text("Inherent").Bold();
                    header.Cell().Text("Residual").Bold();
                    header.Cell().Text("Band").Bold();
                });

                foreach (var score in data.RiskScores.Take(15))
                {
                    table.Cell().Text(score.Risk.Title);
                    table.Cell().Text(score.Risk.Category.ToString());
                    table.Cell().Text(score.Risk.InherentExposure.ToString());
                    table.Cell().Text(score.ResidualExposure.ToString());
                    table.Cell().Text(FormatBand(score.Band));
                }
            });
        });
    }

    private static void ComposePoamSection(IContainer container, SecurityReportData data)
    {
        container.Column(column =>
        {
            column.Item().Text("Plan of Action & Milestones (open items)").FontSize(13).Bold();

            if (data.ActivePoamEntries.Count == 0)
            {
                column.Item().Text("No open POA&M items — every risk is within tolerance.");
                return;
            }

            column.Item().Table(table =>
            {
                table.ColumnsDefinition(columns =>
                {
                    columns.RelativeColumn(2);
                    columns.RelativeColumn(1);
                    columns.RelativeColumn(2);
                    columns.RelativeColumn(1);
                });

                table.Header(header =>
                {
                    header.Cell().Text("Code").Bold();
                    header.Cell().Text("Status").Bold();
                    header.Cell().Text("Owner").Bold();
                    header.Cell().Text("Due").Bold();
                });

                foreach (var entry in data.ActivePoamEntries)
                {
                    table.Cell().Text(entry.Code);
                    table.Cell().Text(entry.Status.ToString());
                    table.Cell().Text(entry.Owner ?? "(unassigned)");
                    table.Cell().Text(entry.ScheduledCompletionDate.ToString("yyyy-MM-dd"));
                }
            });
        });
    }

    private static string FormatFramework(ComplianceFramework framework) => framework switch
    {
        ComplianceFramework.PciDss401 => "PCI DSS 4.0.1",
        ComplianceFramework.Soc2 => "SOC 2",
        ComplianceFramework.NistCsf20 => "NIST CSF 2.0",
        ComplianceFramework.Iso27001_2022 => "ISO/IEC 27001:2022",
        ComplianceFramework.GlbaSafeguards => "GLBA Safeguards Rule",
        ComplianceFramework.Nydfs500 => "NYDFS 23 NYCRR 500",
        _ => framework.ToString(),
    };

    private static string FormatBand(RiskExposureBand band) => band switch
    {
        RiskExposureBand.WithinAppetite => "Within appetite",
        RiskExposureBand.Watch => "Watch",
        RiskExposureBand.ActionRequired => "Action required",
        RiskExposureBand.Urgent => "Urgent",
        _ => band.ToString(),
    };
}
