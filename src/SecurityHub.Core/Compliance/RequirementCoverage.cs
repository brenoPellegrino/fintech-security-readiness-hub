using SecurityHub.Core.Controls;

namespace SecurityHub.Core.Compliance;

/// <summary>One control's mapping to one framework requirement, with its current coverage status.</summary>
public sealed record RequirementCoverage(
    ComplianceFramework Framework,
    string Reference,
    FrameworkMappingRelationship Relationship,
    string ControlId,
    string ControlTitle,
    FrameworkCoverageStatus Status);
