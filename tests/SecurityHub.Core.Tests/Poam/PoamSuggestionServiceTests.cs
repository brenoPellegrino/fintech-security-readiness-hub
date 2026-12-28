using SecurityHub.Core.Assessments;
using SecurityHub.Core.Controls;
using SecurityHub.Core.Poam;
using SecurityHub.Core.Risks;

namespace SecurityHub.Core.Tests.Poam;

public class PoamSuggestionServiceTests
{
    private static readonly DateOnly Today = new(2026, 12, 15);

    [Theory]
    [InlineData(RiskExposureBand.WithinAppetite)]
    [InlineData(RiskExposureBand.Watch)]
    public void Suggest_BelowTriggerThreshold_ReturnsNull(RiskExposureBand band)
    {
        var score = ScoreWith(band, unmitigated: ["AC-01"]);

        var suggestion = PoamSuggestionService.Suggest(score, EmptyControls(), EmptyAnswers(), Today);

        Assert.Null(suggestion);
    }

    [Fact]
    public void Suggest_ActionRequiredBand_DefaultsScheduledCompletionTo90Days()
    {
        var score = ScoreWith(RiskExposureBand.ActionRequired, unmitigated: ["AC-01"]);

        var suggestion = PoamSuggestionService.Suggest(score, EmptyControls(), EmptyAnswers(), Today);

        Assert.NotNull(suggestion);
        Assert.Equal(Today.AddDays(90), suggestion.ScheduledCompletionDate);
    }

    [Fact]
    public void Suggest_UrgentBand_DefaultsScheduledCompletionTo30Days()
    {
        var score = ScoreWith(RiskExposureBand.Urgent, unmitigated: ["AC-01"]);

        var suggestion = PoamSuggestionService.Suggest(score, EmptyControls(), EmptyAnswers(), Today);

        Assert.NotNull(suggestion);
        Assert.Equal(Today.AddDays(30), suggestion.ScheduledCompletionDate);
    }

    [Fact]
    public void Suggest_NoUnmitigatedControls_ReturnsNullEvenIfBandIsUrgent()
    {
        var score = ScoreWith(RiskExposureBand.Urgent, unmitigated: []);

        var suggestion = PoamSuggestionService.Suggest(score, EmptyControls(), EmptyAnswers(), Today);

        Assert.Null(suggestion);
    }

    [Fact]
    public void Suggest_RecommendedControls_SortedByWeightDescending()
    {
        var risk = new Risk
        {
            Id = "RISK-TEST-01",
            Category = ControlCategory.Access,
            Title = "Test risk",
            Description = "desc",
            InherentLikelihood = 5,
            InherentImpact = 5,
            MitigatingControls = [new MitigatingControl("LOW-01", 0.3), new MitigatingControl("HIGH-01", 0.7)],
            CourseLink = "Week 4",
            Source = "test",
            Stride = [],
            AttackTechniques = [],
            AttackMitigations = [],
            ThreatActors = [],
        };
        var score = new RiskScore
        {
            Risk = risk,
            ResidualLikelihood = 5,
            ResidualImpact = 5,
            ResidualExposure = 25,
            Band = RiskExposureBand.Urgent,
            UnmitigatedControlIds = ["LOW-01", "HIGH-01"],
        };

        var suggestion = PoamSuggestionService.Suggest(score, EmptyControls(), EmptyAnswers(), Today);

        Assert.NotNull(suggestion);
        Assert.Equal(["HIGH-01", "LOW-01"], suggestion.RecommendedControlIds);
    }

    private static RiskScore ScoreWith(RiskExposureBand band, IReadOnlyList<string> unmitigated)
    {
        var risk = new Risk
        {
            Id = "RISK-TEST-01",
            Category = ControlCategory.Access,
            Title = "Test risk",
            Description = "desc",
            InherentLikelihood = 5,
            InherentImpact = 5,
            MitigatingControls = unmitigated.Select(id => new MitigatingControl(id, 1.0 / Math.Max(1, unmitigated.Count))).ToList(),
            CourseLink = "Week 4",
            Source = "test",
            Stride = [],
            AttackTechniques = [],
            AttackMitigations = [],
            ThreatActors = [],
        };

        return new RiskScore
        {
            Risk = risk,
            ResidualLikelihood = 5,
            ResidualImpact = 5,
            ResidualExposure = 25,
            Band = band,
            UnmitigatedControlIds = unmitigated,
        };
    }

    private static Dictionary<string, Control> EmptyControls() => [];

    private static Dictionary<string, AssessmentAnswer> EmptyAnswers() => [];
}
