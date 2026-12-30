using SecurityHub.Core.Assessments;
using SecurityHub.Core.Controls;
using SecurityHub.Core.Profiles;

namespace SecurityHub.Core.Compliance;

/// <summary>
/// Turns the control library's framework mappings plus a company's profile and assessment answers
/// into a per-framework coverage view: what's covered, partially covered, or still a gap. This is the
/// "Results: compliance view" from docs/PROJECT_BRIEF.md section 4 and feeds the Phase 6 report export.
/// </summary>
public static class ComplianceCoverageService
{
    public static IReadOnlyList<FrameworkCoverageSummary> Compute(
        IEnumerable<Control> controls,
        CompanyProfile profile,
        IReadOnlyDictionary<string, AssessmentAnswer> answers)
    {
        var coverageByFramework = controls
            .Where(c => c.Applicability.AppliesTo(profile))
            .SelectMany(c => c.Mappings.Select(m => ToCoverage(c, m, answers)))
            .GroupBy(c => c.Framework);

        return coverageByFramework
            .Select(group =>
            {
                var items = group.ToList();
                var gaps = items
                    .Where(c => c.Status is FrameworkCoverageStatus.Gap or FrameworkCoverageStatus.Partial)
                    .OrderBy(c => c.Reference)
                    .ToList();

                return new FrameworkCoverageSummary(
                    Framework: group.Key,
                    CoveredCount: items.Count(c => c.Status == FrameworkCoverageStatus.Covered),
                    PartialCount: items.Count(c => c.Status == FrameworkCoverageStatus.Partial),
                    GapCount: items.Count(c => c.Status == FrameworkCoverageStatus.Gap),
                    NotApplicableCount: items.Count(c => c.Status == FrameworkCoverageStatus.NotApplicable),
                    Gaps: gaps);
            })
            .OrderBy(s => s.Framework)
            .ToList();
    }

    private static RequirementCoverage ToCoverage(
        Control control, ControlFrameworkMapping mapping, IReadOnlyDictionary<string, AssessmentAnswer> answers)
    {
        var answer = answers.GetValueOrDefault(control.Id, AssessmentAnswer.Unanswered);

        return new RequirementCoverage(
            Framework: mapping.Framework,
            Reference: mapping.Reference,
            Relationship: mapping.Relationship,
            ControlId: control.Id,
            ControlTitle: control.Title,
            Status: StatusFor(answer));
    }

    private static FrameworkCoverageStatus StatusFor(AssessmentAnswer answer) => answer switch
    {
        AssessmentAnswer.Yes => FrameworkCoverageStatus.Covered,
        AssessmentAnswer.NotApplicable => FrameworkCoverageStatus.NotApplicable,
        AssessmentAnswer.Partial => FrameworkCoverageStatus.Partial,
        AssessmentAnswer.No => FrameworkCoverageStatus.Gap,
        AssessmentAnswer.Unanswered => FrameworkCoverageStatus.Gap,
        _ => FrameworkCoverageStatus.Gap,
    };
}
