namespace SecurityHub.Core.Risks;

/// <summary>
/// Risk tolerance band for a residual exposure score (1-25). See
/// docs/risk-register-design.md section 3 for the default thresholds and their rationale.
/// </summary>
public enum RiskExposureBand
{
    /// <summary>1-4: accept, no POA&amp;M required.</summary>
    WithinAppetite,

    /// <summary>5-11: accept or mitigate opportunistically, no mandatory POA&amp;M.</summary>
    Watch,

    /// <summary>12-16: must have a documented response. Generates a POA&amp;M entry.</summary>
    ActionRequired,

    /// <summary>17-25: same as ActionRequired, plus flagged urgent with a shorter default due date.</summary>
    Urgent,
}
