using SecurityHub.Core.Assessments;
using SecurityHub.Core.Controls;
using SecurityHub.Core.Poam;
using SecurityHub.Core.Risks;

namespace SecurityHub.Core.Tests.Poam;

public class PoamReconcilerTests
{
    private static readonly DateOnly Today = new(2026, 12, 15);
    private static readonly DateTimeOffset Now = new(2026, 12, 15, 12, 0, 0, TimeSpan.Zero);
    private static readonly Guid ProfileId = Guid.NewGuid();

    // Reference case from docs/risk-register-design.md section 7: RISK-AC-01, single control AC-01
    // weight 1.0, inherent 5/5. Step 1: answered No -> exposure 25 (Urgent) -> a POA&M entry opens.
    [Fact]
    public void Reconcile_NewUrgentRisk_OpensPoamEntry()
    {
        var risk = SingleControlRisk();
        var answers = new Dictionary<string, AssessmentAnswer> { ["AC-01"] = AssessmentAnswer.No };
        var score = RiskScoringService.Score(risk, answers);

        var result = PoamReconciler.Reconcile(
            [score], ControlsById(), answers, existingEntries: [], ProfileId, Today, Now);

        var added = Assert.Single(result.EntriesToAdd);
        Assert.Equal(risk.Id, added.RiskId);
        Assert.Equal(1, added.Sequence);
        Assert.Equal(PoamStatus.Open, added.Status);
        Assert.Equal(Today.AddDays(30), added.ScheduledCompletionDate); // Urgent band default
        Assert.Single(result.ActiveRows);
        Assert.Equal(25, result.ActiveRows[0].Score.ResidualExposure);
    }

    // Step 2: same control re-answered Yes -> exposure drops to 5 (Watch) -> the open entry auto-closes.
    [Fact]
    public void Reconcile_RiskDropsBelowThreshold_AutoClosesOpenEntry()
    {
        var risk = SingleControlRisk();
        var answers = new Dictionary<string, AssessmentAnswer> { ["AC-01"] = AssessmentAnswer.Yes };
        var score = RiskScoringService.Score(risk, answers);
        var existingOpenEntry = new PoamEntry
        {
            CompanyProfileId = ProfileId,
            RiskId = risk.Id,
            Sequence = 1,
            Status = PoamStatus.Open,
            ScheduledCompletionDate = Today.AddDays(30),
            CreatedUtc = Now.AddDays(-5),
            LastUpdatedUtc = Now.AddDays(-5),
        };

        var result = PoamReconciler.Reconcile(
            [score], ControlsById(), answers, [existingOpenEntry], ProfileId, Today, Now);

        Assert.Empty(result.EntriesToAdd);
        Assert.Empty(result.ActiveRows);
        Assert.Equal(PoamStatus.Closed, existingOpenEntry.Status);
        Assert.Equal(Now, existingOpenEntry.ClosedUtc);
    }

    [Fact]
    public void Reconcile_AcceptedException_IsNeverAutoClosedOrAutoOverdue()
    {
        var risk = SingleControlRisk();
        var answers = new Dictionary<string, AssessmentAnswer> { ["AC-01"] = AssessmentAnswer.No };
        var score = RiskScoringService.Score(risk, answers); // still Urgent
        var acceptedEntry = new PoamEntry
        {
            CompanyProfileId = ProfileId,
            RiskId = risk.Id,
            Sequence = 1,
            Status = PoamStatus.AcceptedException,
            ExceptionApprovedBy = "CEO",
            ExceptionRationale = "Accepted for Q1",
            ScheduledCompletionDate = Today.AddDays(-10), // in the past - would be Overdue if not for the exception
            CreatedUtc = Now.AddDays(-20),
            LastUpdatedUtc = Now.AddDays(-20),
        };

        var result = PoamReconciler.Reconcile(
            [score], ControlsById(), answers, [acceptedEntry], ProfileId, Today, Now);

        Assert.Empty(result.EntriesToAdd);
        Assert.Equal(PoamStatus.AcceptedException, acceptedEntry.Status);
        var row = Assert.Single(result.ActiveRows);
        Assert.Same(acceptedEntry, row.Entry);
    }

    [Fact]
    public void Reconcile_OpenEntryPastScheduledDate_BecomesOverdue()
    {
        var risk = SingleControlRisk();
        var answers = new Dictionary<string, AssessmentAnswer> { ["AC-01"] = AssessmentAnswer.No };
        var score = RiskScoringService.Score(risk, answers);
        var overdueEntry = new PoamEntry
        {
            CompanyProfileId = ProfileId,
            RiskId = risk.Id,
            Sequence = 1,
            Status = PoamStatus.Open,
            ScheduledCompletionDate = Today.AddDays(-1),
            CreatedUtc = Now.AddDays(-40),
            LastUpdatedUtc = Now.AddDays(-40),
        };

        var result = PoamReconciler.Reconcile(
            [score], ControlsById(), answers, [overdueEntry], ProfileId, Today, Now);

        Assert.Equal(PoamStatus.Overdue, overdueEntry.Status);
        Assert.Single(result.ActiveRows);
    }

    [Fact]
    public void Reconcile_RiskReopenedAfterPriorEntryClosed_IncrementsSequence()
    {
        var risk = SingleControlRisk();
        var answers = new Dictionary<string, AssessmentAnswer> { ["AC-01"] = AssessmentAnswer.No };
        var score = RiskScoringService.Score(risk, answers); // Urgent again
        var closedEntry = new PoamEntry
        {
            CompanyProfileId = ProfileId,
            RiskId = risk.Id,
            Sequence = 1,
            Status = PoamStatus.Closed,
            ScheduledCompletionDate = Today.AddDays(-60),
            CreatedUtc = Now.AddDays(-90),
            LastUpdatedUtc = Now.AddDays(-30),
            ClosedUtc = Now.AddDays(-30),
        };

        var result = PoamReconciler.Reconcile(
            [score], ControlsById(), answers, [closedEntry], ProfileId, Today, Now);

        var added = Assert.Single(result.EntriesToAdd);
        Assert.Equal(2, added.Sequence);
        Assert.Equal($"POAM-{risk.Id}-02", added.Code);
    }

    private static Risk SingleControlRisk() => new()
    {
        Id = "RISK-AC-01",
        Category = ControlCategory.Access,
        Title = "Stolen or guessed password takes over an account",
        Description = "desc",
        InherentLikelihood = 5,
        InherentImpact = 5,
        MitigatingControls = [new MitigatingControl("AC-01", 1.0)],
        CourseLink = "Week 4",
        Source = "test",
        Stride = [],
        AttackTechniques = [],
        AttackMitigations = [],
        ThreatActors = [],
    };

    private static Dictionary<string, Control> ControlsById() => new()
    {
        ["AC-01"] = new Control
        {
            Id = "AC-01",
            Category = ControlCategory.Access,
            Title = "MFA enforced for all privileged/admin accounts",
            Question = "q",
            WhyItMatters = "w",
            Types = [ControlType.Technical],
            Functions = [ControlFunction.Preventive],
            Applicability = ControlApplicability.Unconditional,
            Effort = EffortLevel.Low,
            Cost = CostTier.Free,
            Mappings = [],
            EvidenceExamples = [],
            CourseLink = "Week 5",
            Source = "test",
        },
    };
}
