using SecurityHub.Core.Compliance;
using SecurityHub.Core.Poam;
using SecurityHub.Core.Profiles;
using SecurityHub.Core.Risks;

namespace SecurityHub.Web.Reporting;

/// <summary>Everything the PDF report (Phase 6, docs/PROJECT_BRIEF.md section 4 "Export") needs to render.</summary>
public sealed record SecurityReportData(
    CompanyProfile Profile,
    int ApplicableControlCount,
    int AnsweredControlCount,
    IReadOnlyList<RiskScore> RiskScores,
    IReadOnlyList<FrameworkCoverageSummary> ComplianceCoverage,
    IReadOnlyList<PoamEntry> ActivePoamEntries);
