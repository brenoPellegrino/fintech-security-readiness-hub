namespace SecurityHub.Core.Poam;

/// <summary>Derived (not persisted) content for a POA&amp;M entry, recomputed from the risk's current score.</summary>
public sealed record PoamSuggestion
{
    public required string WeaknessDescription { get; init; }

    /// <summary>Unmitigated controls, highest-leverage (weight) first.</summary>
    public required IReadOnlyList<string> RecommendedControlIds { get; init; }

    public required string ResourcesRequired { get; init; }

    public required DateOnly ScheduledCompletionDate { get; init; }
}
