using SecurityHub.Core.Risks;

namespace SecurityHub.Core.Poam;

/// <summary>An active POA&amp;M entry paired with the risk score that produced it, for display.</summary>
public sealed record PoamRow(PoamEntry Entry, RiskScore Score, PoamSuggestion? Suggestion);
