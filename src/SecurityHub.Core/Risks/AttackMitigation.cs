namespace SecurityHub.Core.Risks;

/// <summary>One MITRE ATT&amp;CK Enterprise mitigation a risk's attack techniques map to.</summary>
public sealed record AttackMitigation(string MitigationId, string MitigationName);
