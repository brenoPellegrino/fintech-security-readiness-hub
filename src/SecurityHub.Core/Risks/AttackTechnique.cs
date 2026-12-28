namespace SecurityHub.Core.Risks;

/// <summary>
/// One MITRE ATT&amp;CK Enterprise technique (optionally a subtechnique) a risk maps to. IDs are verified
/// against attack.mitre.org per risk; see docs/threat-library-design.md for the verified version/date.
/// </summary>
public sealed record AttackTechnique(
    string TacticId,
    string TacticName,
    string TechniqueId,
    string TechniqueName,
    string? SubtechniqueId = null,
    string? SubtechniqueName = null);
