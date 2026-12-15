namespace SecurityHub.Core.Risks;

/// <summary>The computed residual score of a <see cref="Risk"/> against a company's current assessment answers.</summary>
public sealed record RiskScore
{
    public required Risk Risk { get; init; }

    public required int ResidualLikelihood { get; init; }

    public required int ResidualImpact { get; init; }

    public required int ResidualExposure { get; init; }

    public required RiskExposureBand Band { get; init; }

    /// <summary>Mitigating controls not answered Yes/NotApplicable, highest weight first — what a POA&amp;M would recommend fixing.</summary>
    public required IReadOnlyList<string> UnmitigatedControlIds { get; init; }
}
