namespace SecurityHub.Core.Compliance;

/// <summary>
/// Coverage state of one control-to-framework-requirement mapping, derived from the company's
/// assessment answer for that control. Mirrors the <c>AssessmentAnswer</c> -&gt; reduction-factor
/// convention in docs/risk-register-design.md section 2.3, applied to compliance instead of risk:
/// <c>Yes</c> -&gt; Covered, <c>Partial</c> -&gt; Partial, <c>No</c>/<c>Unanswered</c> -&gt; Gap,
/// <c>NotApplicable</c> -&gt; excluded from the addressable pool entirely (see
/// <see cref="FrameworkCoverageSummary"/>), same reasoning as the risk model: a control that
/// genuinely does not apply to this company is not a gap, nor is it something to take credit for.
/// </summary>
public enum FrameworkCoverageStatus
{
    Covered,
    Partial,
    Gap,
    NotApplicable,
}
