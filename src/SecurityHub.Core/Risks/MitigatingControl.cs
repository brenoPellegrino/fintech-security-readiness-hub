namespace SecurityHub.Core.Risks;

/// <summary>
/// One control that mitigates a risk, with its <see cref="Weight"/> — the share (0-1) of the risk's
/// inherent likelihood this control is responsible for holding down. Weights for a risk sum to at
/// most 1.0; see docs/risk-register-design.md section 2.4.
/// </summary>
public sealed record MitigatingControl(string ControlId, double Weight);
