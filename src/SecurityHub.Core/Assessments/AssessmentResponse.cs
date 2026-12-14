namespace SecurityHub.Core.Assessments;

/// <summary>
/// One company's answer to one control. <see cref="ControlId"/> references
/// <c>Control.Id</c> from the YAML control library (data/controls/), not a database row —
/// the control library itself is not persisted.
/// </summary>
public sealed class AssessmentResponse
{
    public Guid Id { get; init; } = Guid.NewGuid();

    public required Guid CompanyProfileId { get; init; }

    public required string ControlId { get; init; }

    public AssessmentAnswer Answer { get; set; }

    public string? Notes { get; set; }

    public DateTimeOffset AnsweredUtc { get; set; }
}
