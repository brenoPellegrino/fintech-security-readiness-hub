namespace SecurityHub.Core.Controls;

/// <summary>One control mapped to one requirement in one framework (e.g. PCI DSS 4.0.1 req. 12.1.1).</summary>
public sealed record ControlFrameworkMapping(
    ComplianceFramework Framework,
    string Reference,
    FrameworkMappingRelationship Relationship);
