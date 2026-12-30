using SecurityHub.Core.Assessments;
using SecurityHub.Core.Compliance;
using SecurityHub.Core.Controls;
using SecurityHub.Core.Profiles;

namespace SecurityHub.Core.Tests.Compliance;

public class ComplianceCoverageServiceTests
{
    private static readonly CompanyProfile CardDataProfile = new()
    {
        CompanyName = "Test Fintech",
        HandlesCardData = true,
    };

    private static readonly CompanyProfile NoCardDataProfile = new()
    {
        CompanyName = "Test Fintech",
        HandlesCardData = false,
    };

    [Fact]
    public void Compute_YesAnswer_CountsAsCovered()
    {
        var controls = new[] { ControlWith("AC-01", "8.4.2") };
        var answers = new Dictionary<string, AssessmentAnswer> { ["AC-01"] = AssessmentAnswer.Yes };

        var summary = Compute(controls, CardDataProfile, answers);

        Assert.Equal(1, summary.CoveredCount);
        Assert.Equal(0, summary.GapCount);
        Assert.Equal(0, summary.PartialCount);
        Assert.Equal(100.0, summary.CoveragePercent);
    }

    [Fact]
    public void Compute_PartialAnswer_CountsAsHalfCreditInPercentButListedAsGap()
    {
        var controls = new[] { ControlWith("AC-01", "8.4.2") };
        var answers = new Dictionary<string, AssessmentAnswer> { ["AC-01"] = AssessmentAnswer.Partial };

        var summary = Compute(controls, CardDataProfile, answers);

        Assert.Equal(1, summary.PartialCount);
        Assert.Equal(50.0, summary.CoveragePercent);
        Assert.Single(summary.Gaps);
    }

    [Theory]
    [InlineData(AssessmentAnswer.No)]
    [InlineData(AssessmentAnswer.Unanswered)]
    public void Compute_NoOrUnanswered_CountsAsGap(AssessmentAnswer answer)
    {
        var controls = new[] { ControlWith("AC-01", "8.4.2") };
        var answers = new Dictionary<string, AssessmentAnswer> { ["AC-01"] = answer };

        var summary = Compute(controls, CardDataProfile, answers);

        Assert.Equal(1, summary.GapCount);
        Assert.Equal(0.0, summary.CoveragePercent);
        Assert.Single(summary.Gaps);
    }

    [Fact]
    public void Compute_NotApplicableAnswer_ExcludedFromPercentAndNotListedAsGap()
    {
        var controls = new[] { ControlWith("AC-01", "8.4.2") };
        var answers = new Dictionary<string, AssessmentAnswer> { ["AC-01"] = AssessmentAnswer.NotApplicable };

        var summary = Compute(controls, CardDataProfile, answers);

        Assert.Equal(1, summary.NotApplicableCount);
        Assert.Equal(0, summary.AddressableCount);
        Assert.Equal(100.0, summary.CoveragePercent);
        Assert.Empty(summary.Gaps);
    }

    [Fact]
    public void Compute_ControlNotApplicableToProfile_IsExcludedEntirely()
    {
        // DAT-04 (tokenization) in applies_if: handles_card_data = true; a company that doesn't
        // handle card data should never see it counted toward PCI DSS coverage at all.
        var control = new Control
        {
            Id = "DAT-04",
            Category = ControlCategory.Data,
            Title = "Tokenization",
            Question = "q",
            WhyItMatters = "w",
            Types = [ControlType.Technical],
            Functions = [ControlFunction.Preventive],
            Applicability = new ControlApplicability(new Dictionary<string, object?> { ["handles_card_data"] = true }),
            Effort = EffortLevel.Medium,
            Cost = CostTier.Dollar,
            Mappings = [new ControlFrameworkMapping(ComplianceFramework.PciDss401, "3.5.1", FrameworkMappingRelationship.Equal)],
            EvidenceExamples = [],
            CourseLink = "Week 6",
            Source = "test",
        };
        var answers = new Dictionary<string, AssessmentAnswer>();

        var summaries = ComplianceCoverageService.Compute([control], NoCardDataProfile, answers);

        Assert.Empty(summaries);
    }

    [Fact]
    public void Compute_MultipleControlsSameFramework_AggregatesCorrectly()
    {
        var controls = new[]
        {
            ControlWith("AC-01", "8.4.2"),
            ControlWith("AC-02", "7.2.1"),
            ControlWith("AC-03", "8.2.8"),
        };
        var answers = new Dictionary<string, AssessmentAnswer>
        {
            ["AC-01"] = AssessmentAnswer.Yes,
            ["AC-02"] = AssessmentAnswer.Partial,
            ["AC-03"] = AssessmentAnswer.No,
        };

        var summary = Compute(controls, CardDataProfile, answers);

        Assert.Equal(1, summary.CoveredCount);
        Assert.Equal(1, summary.PartialCount);
        Assert.Equal(1, summary.GapCount);
        Assert.Equal(3, summary.AddressableCount);
        Assert.Equal(100.0 * 1.5 / 3, summary.CoveragePercent, precision: 5);
        Assert.Equal(2, summary.Gaps.Count);
    }

    private static FrameworkCoverageSummary Compute(
        IEnumerable<Control> controls, CompanyProfile profile, IReadOnlyDictionary<string, AssessmentAnswer> answers) =>
        Assert.Single(ComplianceCoverageService.Compute(controls, profile, answers));

    private static Control ControlWith(string id, string pciReference) => new()
    {
        Id = id,
        Category = ControlCategory.Access,
        Title = $"Control {id}",
        Question = "q",
        WhyItMatters = "w",
        Types = [ControlType.Technical],
        Functions = [ControlFunction.Preventive],
        Applicability = ControlApplicability.Unconditional,
        Effort = EffortLevel.Low,
        Cost = CostTier.Free,
        Mappings = [new ControlFrameworkMapping(ComplianceFramework.PciDss401, pciReference, FrameworkMappingRelationship.Equal)],
        EvidenceExamples = [],
        CourseLink = "Week 5",
        Source = "test",
    };
}
