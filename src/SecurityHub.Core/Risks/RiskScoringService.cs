using SecurityHub.Core.Assessments;

namespace SecurityHub.Core.Risks;

/// <summary>
/// Turns a risk's inherent likelihood/impact plus the company's assessment answers into a residual
/// exposure score. Implements docs/risk-register-design.md sections 2-3 exactly; see that doc's
/// worked examples (sections 2.4 and 7) for the reference numbers this logic must reproduce.
/// </summary>
public static class RiskScoringService
{
    public static RiskScore Score(Risk risk, IReadOnlyDictionary<string, AssessmentAnswer> answers)
    {
        var totalReduction = 0.0;
        var unmitigated = new List<string>();

        foreach (var control in risk.MitigatingControls.OrderByDescending(c => c.Weight))
        {
            var answer = answers.GetValueOrDefault(control.ControlId, AssessmentAnswer.Unanswered);
            totalReduction += control.Weight * ReductionFactor(answer);

            if (answer is not (AssessmentAnswer.Yes or AssessmentAnswer.NotApplicable))
            {
                unmitigated.Add(control.ControlId);
            }
        }

        var residualLikelihoodFactor = Math.Clamp(1.0 - totalReduction, 0.0, 1.0);
        var residualLikelihood = Math.Max(
            1,
            (int)Math.Round(risk.InherentLikelihood * residualLikelihoodFactor, MidpointRounding.AwayFromZero));
        var residualImpact = risk.InherentImpact;
        var residualExposure = residualLikelihood * residualImpact;

        return new RiskScore
        {
            Risk = risk,
            ResidualLikelihood = residualLikelihood,
            ResidualImpact = residualImpact,
            ResidualExposure = residualExposure,
            Band = BandFor(residualExposure),
            UnmitigatedControlIds = unmitigated,
        };
    }

    public static RiskExposureBand BandFor(int residualExposure) => residualExposure switch
    {
        <= 4 => RiskExposureBand.WithinAppetite,
        <= 11 => RiskExposureBand.Watch,
        <= 16 => RiskExposureBand.ActionRequired,
        _ => RiskExposureBand.Urgent,
    };

    private static double ReductionFactor(AssessmentAnswer answer) => answer switch
    {
        AssessmentAnswer.Yes => 1.0,
        AssessmentAnswer.NotApplicable => 1.0,
        AssessmentAnswer.Partial => 0.5,
        AssessmentAnswer.No => 0.0,
        AssessmentAnswer.Unanswered => 0.0,
        _ => 0.0,
    };
}
