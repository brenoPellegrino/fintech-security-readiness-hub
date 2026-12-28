using SecurityHub.Core.Assessments;
using SecurityHub.Core.Controls;
using SecurityHub.Core.Risks;

namespace SecurityHub.Core.Tests.Risks;

public class RiskScoringServiceTests
{
    // Reference case from docs/risk-register-design.md section 7: RISK-AC-01, single control weight 1.0,
    // inherent likelihood/impact 5/5. Answer No -> exposure 25 (Urgent); re-answered Yes -> exposure 5 (Watch).
    [Fact]
    public void Score_SingleControl_AnsweredNo_ProducesInherentExposureAtUrgentBand()
    {
        var risk = SingleControlRisk(inherentLikelihood: 5, inherentImpact: 5, controlId: "AC-01", weight: 1.0);
        var answers = new Dictionary<string, AssessmentAnswer> { ["AC-01"] = AssessmentAnswer.No };

        var score = RiskScoringService.Score(risk, answers);

        Assert.Equal(5, score.ResidualLikelihood);
        Assert.Equal(5, score.ResidualImpact);
        Assert.Equal(25, score.ResidualExposure);
        Assert.Equal(RiskExposureBand.Urgent, score.Band);
        Assert.Equal(["AC-01"], score.UnmitigatedControlIds);
    }

    [Fact]
    public void Score_SingleControl_AnsweredYes_DropsToFloorLikelihoodAtWatchBand()
    {
        var risk = SingleControlRisk(inherentLikelihood: 5, inherentImpact: 5, controlId: "AC-01", weight: 1.0);
        var answers = new Dictionary<string, AssessmentAnswer> { ["AC-01"] = AssessmentAnswer.Yes };

        var score = RiskScoringService.Score(risk, answers);

        Assert.Equal(1, score.ResidualLikelihood); // floored at 1, never scored as impossible
        Assert.Equal(5, score.ResidualImpact); // impact never moves
        Assert.Equal(5, score.ResidualExposure);
        Assert.Equal(RiskExposureBand.Watch, score.Band);
        Assert.Empty(score.UnmitigatedControlIds);
    }

    // Reference cases from docs/risk-register-design.md section 2.4: RISK-GOV-03, two controls
    // (GOV-04 weight 0.6, GOV-05 weight 0.4), inherent likelihood 3 / impact 5.
    [Theory]
    [InlineData(AssessmentAnswer.No, AssessmentAnswer.No, 3, 15)]
    [InlineData(AssessmentAnswer.Yes, AssessmentAnswer.No, 1, 5)]
    [InlineData(AssessmentAnswer.Yes, AssessmentAnswer.Partial, 1, 5)]
    public void Score_TwoControls_MatchesDesignDocWorkedExamples(
        AssessmentAnswer gov04Answer, AssessmentAnswer gov05Answer, int expectedLikelihood, int expectedExposure)
    {
        var risk = TwoControlRisk(
            inherentLikelihood: 3, inherentImpact: 5,
            controlId1: "GOV-04", weight1: 0.6,
            controlId2: "GOV-05", weight2: 0.4);
        var answers = new Dictionary<string, AssessmentAnswer>
        {
            ["GOV-04"] = gov04Answer,
            ["GOV-05"] = gov05Answer,
        };

        var score = RiskScoringService.Score(risk, answers);

        Assert.Equal(expectedLikelihood, score.ResidualLikelihood);
        Assert.Equal(expectedExposure, score.ResidualExposure);
    }

    [Fact]
    public void Score_UnansweredControl_TreatedAsNoReduction()
    {
        var risk = SingleControlRisk(inherentLikelihood: 4, inherentImpact: 4, controlId: "X-01", weight: 1.0);
        var answers = new Dictionary<string, AssessmentAnswer>(); // control never answered

        var score = RiskScoringService.Score(risk, answers);

        Assert.Equal(4, score.ResidualLikelihood);
        Assert.Equal(16, score.ResidualExposure);
        Assert.Contains("X-01", score.UnmitigatedControlIds);
    }

    [Fact]
    public void Score_NotApplicableControl_TreatedAsFullyMitigatedAndExcludedFromUnmitigated()
    {
        var risk = SingleControlRisk(inherentLikelihood: 5, inherentImpact: 4, controlId: "DAT-04", weight: 1.0);
        var answers = new Dictionary<string, AssessmentAnswer> { ["DAT-04"] = AssessmentAnswer.NotApplicable };

        var score = RiskScoringService.Score(risk, answers);

        Assert.Equal(1, score.ResidualLikelihood);
        Assert.Empty(score.UnmitigatedControlIds);
    }

    [Theory]
    [InlineData(1, RiskExposureBand.WithinAppetite)]
    [InlineData(4, RiskExposureBand.WithinAppetite)]
    [InlineData(5, RiskExposureBand.Watch)]
    [InlineData(11, RiskExposureBand.Watch)]
    [InlineData(12, RiskExposureBand.ActionRequired)]
    [InlineData(16, RiskExposureBand.ActionRequired)]
    [InlineData(17, RiskExposureBand.Urgent)]
    [InlineData(25, RiskExposureBand.Urgent)]
    public void BandFor_MatchesDesignDocThresholds(int exposure, RiskExposureBand expectedBand)
    {
        Assert.Equal(expectedBand, RiskScoringService.BandFor(exposure));
    }

    private static Risk SingleControlRisk(int inherentLikelihood, int inherentImpact, string controlId, double weight) => new()
    {
        Id = "RISK-TEST-01",
        Category = ControlCategory.Access,
        Title = "Test risk",
        Description = "Test risk description",
        InherentLikelihood = inherentLikelihood,
        InherentImpact = inherentImpact,
        MitigatingControls = [new MitigatingControl(controlId, weight)],
        CourseLink = "Week 4",
        Source = "test",
        Stride = [],
        AttackTechniques = [],
        AttackMitigations = [],
        ThreatActors = [],
    };

    private static Risk TwoControlRisk(
        int inherentLikelihood, int inherentImpact,
        string controlId1, double weight1,
        string controlId2, double weight2) => new()
    {
        Id = "RISK-TEST-02",
        Category = ControlCategory.Governance,
        Title = "Test risk",
        Description = "Test risk description",
        InherentLikelihood = inherentLikelihood,
        InherentImpact = inherentImpact,
        MitigatingControls = [new MitigatingControl(controlId1, weight1), new MitigatingControl(controlId2, weight2)],
        CourseLink = "Week 4",
        Source = "test",
        Stride = [],
        AttackTechniques = [],
        AttackMitigations = [],
        ThreatActors = [],
    };
}
