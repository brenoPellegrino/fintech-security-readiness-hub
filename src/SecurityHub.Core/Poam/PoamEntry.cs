namespace SecurityHub.Core.Poam;

/// <summary>
/// A Plan of Action &amp; Milestones entry tracking the response to one risk that's above tolerance.
/// Only the editable/stateful fields a human sets are persisted here — the weakness description,
/// recommended controls, and suggested resourcing/due date are derived live from the current
/// <see cref="Risks.RiskScore"/> by <see cref="PoamSuggestionService"/> instead of being frozen at
/// creation time, so the entry always reflects the risk's current state. See
/// docs/risk-register-design.md section 4.
/// </summary>
public sealed class PoamEntry
{
    public Guid Id { get; init; } = Guid.NewGuid();

    public required Guid CompanyProfileId { get; init; }

    public required string RiskId { get; init; }

    /// <summary>Increments if this risk is reopened after a prior entry for it was closed.</summary>
    public required int Sequence { get; init; }

    public PoamStatus Status { get; set; } = PoamStatus.Open;

    public string? Owner { get; set; }

    public string? ResourcesRequired { get; set; }

    public DateOnly ScheduledCompletionDate { get; set; }

    public string? ExceptionApprovedBy { get; set; }

    public string? ExceptionRationale { get; set; }

    public DateTimeOffset CreatedUtc { get; set; }

    public DateTimeOffset LastUpdatedUtc { get; set; }

    public DateTimeOffset? ClosedUtc { get; set; }

    public string Code => $"POAM-{RiskId}-{Sequence:D2}";
}
