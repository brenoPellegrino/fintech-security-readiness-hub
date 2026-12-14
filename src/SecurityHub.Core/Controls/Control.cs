namespace SecurityHub.Core.Controls;

/// <summary>One control from the data/controls/*.yaml library. Mirrors the YAML schema 1:1.</summary>
public sealed record Control
{
    public required string Id { get; init; }

    public required ControlCategory Category { get; init; }

    public required string Title { get; init; }

    public required string Question { get; init; }

    public required string WhyItMatters { get; init; }

    public required IReadOnlyList<ControlType> Types { get; init; }

    public required IReadOnlyList<ControlFunction> Functions { get; init; }

    public required ControlApplicability Applicability { get; init; }

    public required EffortLevel Effort { get; init; }

    public required CostTier Cost { get; init; }

    public required IReadOnlyList<ControlFrameworkMapping> Mappings { get; init; }

    public required IReadOnlyList<string> EvidenceExamples { get; init; }

    public required string CourseLink { get; init; }

    public required string Source { get; init; }
}
