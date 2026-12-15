namespace SecurityHub.Core.Poam;

/// <summary>
/// Result of <see cref="PoamReconciler.Reconcile"/>: new entries the caller must add to persistence,
/// and the full set of active (non-closed) rows to display. Entries mutated in place (status/date
/// changes on existing entries) are already reflected in <see cref="ActiveRows"/> and don't need a
/// separate "updated" list — the caller's change tracker (e.g. EF Core) picks up the mutation.
/// </summary>
public sealed record PoamReconciliationResult(
    IReadOnlyList<PoamEntry> EntriesToAdd,
    IReadOnlyList<PoamRow> ActiveRows);
