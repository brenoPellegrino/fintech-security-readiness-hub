namespace SecurityHub.Core.Assessments;

public enum AssessmentAnswer
{
    /// <summary>Default value: the control has not been answered yet (but may already have notes).</summary>
    Unanswered,
    Yes,
    No,
    Partial,
    NotApplicable,
}
