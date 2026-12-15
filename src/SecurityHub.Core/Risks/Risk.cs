using SecurityHub.Core.Controls;

namespace SecurityHub.Core.Risks;

/// <summary>One risk from the data/risks/*.yaml library. Mirrors the YAML schema 1:1.</summary>
public sealed record Risk
{
    public required string Id { get; init; }

    public required ControlCategory Category { get; init; }

    public required string Title { get; init; }

    public required string Description { get; init; }

    /// <summary>1 (Low) - 5 (Very High): the rating with no controls from data/controls/ implemented.</summary>
    public required int InherentLikelihood { get; init; }

    /// <summary>1 (Low) - 5 (Very High).</summary>
    public required int InherentImpact { get; init; }

    public required IReadOnlyList<MitigatingControl> MitigatingControls { get; init; }

    public CsfFunction? CsfFunction { get; init; }

    public required string CourseLink { get; init; }

    public required string Source { get; init; }

    public int InherentExposure => InherentLikelihood * InherentImpact;
}
