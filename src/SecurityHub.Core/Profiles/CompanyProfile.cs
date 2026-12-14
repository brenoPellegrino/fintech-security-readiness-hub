using SecurityHub.Core.Assessments;

namespace SecurityHub.Core.Profiles;

/// <summary>The startup profile described in MVP scope step 1 (PROJECT_BRIEF.md section 4).</summary>
public sealed class CompanyProfile
{
    public Guid Id { get; init; } = Guid.NewGuid();

    /// <summary>Identity user id of the person who created this profile.</summary>
    public string? OwnerUserId { get; set; }

    public required string CompanyName { get; set; }

    public List<BusinessModel> BusinessModels { get; set; } = [];

    public bool HandlesCardData { get; set; }

    public CloudProvider CloudProvider { get; set; }

    public TeamSizeRange TeamSize { get; set; }

    /// <summary>U.S. state abbreviations (e.g. "FL", "NY") where the company serves customers.</summary>
    public List<string> StatesServed { get; set; } = [];

    public DateTimeOffset CreatedUtc { get; set; }

    public List<AssessmentResponse> Responses { get; init; } = [];
}
