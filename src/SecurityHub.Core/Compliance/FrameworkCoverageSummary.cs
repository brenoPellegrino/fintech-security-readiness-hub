using SecurityHub.Core.Controls;

namespace SecurityHub.Core.Compliance;

/// <summary>
/// Roll-up of every <see cref="RequirementCoverage"/> for one <see cref="ComplianceFramework"/>.
/// <see cref="CoveragePercent"/> excludes <see cref="FrameworkCoverageStatus.NotApplicable"/> mappings
/// from the denominator (they are neither covered nor a gap for this company) and gives a
/// <see cref="FrameworkCoverageStatus.Partial"/> mapping half credit, consistent with the residual-risk
/// reduction-factor convention in docs/risk-register-design.md section 2.3.
/// </summary>
public sealed record FrameworkCoverageSummary(
    ComplianceFramework Framework,
    int CoveredCount,
    int PartialCount,
    int GapCount,
    int NotApplicableCount,
    IReadOnlyList<RequirementCoverage> Gaps)
{
    public int AddressableCount => CoveredCount + PartialCount + GapCount;

    public double CoveragePercent => AddressableCount == 0
        ? 100.0
        : 100.0 * (CoveredCount + 0.5 * PartialCount) / AddressableCount;
}
