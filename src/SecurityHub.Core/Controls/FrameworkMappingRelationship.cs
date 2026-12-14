namespace SecurityHub.Core.Controls;

/// <summary>How a control's coverage relates to a specific framework requirement.</summary>
public enum FrameworkMappingRelationship
{
    Equal,
    Subset,
    Superset,
    Intersect,
}
