using SecurityHub.Core.Controls;
using SecurityHub.Core.Risks;

namespace SecurityHub.Core.Tests.Risks;

public class RiskLibraryTests
{
    [Fact]
    public void LoadFromDirectory_ParsesEveryRiskInTheRealLibrary()
    {
        var library = LoadRealRiskLibrary();

        Assert.NotEmpty(library.Risks);
        Assert.All(library.Risks, r => Assert.False(string.IsNullOrWhiteSpace(r.Id)));
        Assert.All(library.Risks, r => Assert.InRange(r.InherentLikelihood, 1, 5));
        Assert.All(library.Risks, r => Assert.InRange(r.InherentImpact, 1, 5));
        Assert.All(library.Risks, r => Assert.NotEmpty(r.MitigatingControls));
    }

    [Fact]
    public void LoadFromDirectory_EveryRiskIdIsUnique()
    {
        var library = LoadRealRiskLibrary();

        var distinctIds = library.Risks.Select(r => r.Id).Distinct().Count();

        Assert.Equal(library.Risks.Count, distinctIds);
    }

    [Fact]
    public void LoadFromDirectory_EveryMitigatingControlIdExistsInTheControlLibrary()
    {
        var riskLibrary = LoadRealRiskLibrary();
        var controlLibrary = LoadRealControlLibrary();
        var controlIds = controlLibrary.Controls.Select(c => c.Id).ToHashSet();

        foreach (var risk in riskLibrary.Risks)
        {
            foreach (var mitigatingControl in risk.MitigatingControls)
            {
                Assert.True(
                    controlIds.Contains(mitigatingControl.ControlId),
                    $"{risk.Id} references unknown control '{mitigatingControl.ControlId}'.");
            }
        }
    }

    [Fact]
    public void LoadFromDirectory_MitigatingControlWeightsNeverExceedOnePerRisk()
    {
        var library = LoadRealRiskLibrary();

        foreach (var risk in library.Risks)
        {
            var totalWeight = risk.MitigatingControls.Sum(c => c.Weight);
            Assert.True(totalWeight <= 1.0 + 1e-9, $"{risk.Id} mitigating control weights sum to {totalWeight}, expected <= 1.0.");
        }
    }

    [Fact]
    public void LoadFromDirectory_EveryRiskHasAtLeastOneStrideCategory()
    {
        var library = LoadRealRiskLibrary();

        Assert.All(library.Risks, r => Assert.NotEmpty(r.Stride));
    }

    [Fact]
    public void LoadFromDirectory_EveryMappedAttackTechniqueHasIdsAndNames()
    {
        // Not every risk maps to an ATT&CK technique: a few (e.g., RISK-GOV-01/02, RISK-RES-03) are
        // governance/process gaps rather than adversary techniques, and intentionally ship with an
        // empty attack_techniques list (see each entry's source note). Risks that DO map to one or more
        // techniques must have well-formed ids/names on every technique.
        var library = LoadRealRiskLibrary();

        foreach (var risk in library.Risks)
        {
            Assert.All(risk.AttackTechniques, t =>
            {
                Assert.False(string.IsNullOrWhiteSpace(t.TacticId));
                Assert.False(string.IsNullOrWhiteSpace(t.TechniqueId));
                Assert.False(string.IsNullOrWhiteSpace(t.TechniqueName));
            });
        }
    }

    [Fact]
    public void LoadFromDirectory_EveryRiskHasAtLeastOneThreatActor()
    {
        var library = LoadRealRiskLibrary();

        Assert.All(library.Risks, r => Assert.NotEmpty(r.ThreatActors));
    }

    private static RiskLibrary LoadRealRiskLibrary() =>
        RiskLibrary.LoadFromDirectory(Path.Combine(FindRepoRoot(), "data", "risks"));

    private static ControlLibrary LoadRealControlLibrary() =>
        ControlLibrary.LoadFromDirectory(Path.Combine(FindRepoRoot(), "data", "controls"));

    private static string FindRepoRoot()
    {
        var directory = AppContext.BaseDirectory;

        for (var i = 0; i < 10; i++)
        {
            if (Directory.Exists(Path.Combine(directory, "data", "risks")))
            {
                return directory;
            }

            var parent = Directory.GetParent(directory)?.FullName
                ?? throw new DirectoryNotFoundException("Could not locate data/risks above the test output directory.");
            directory = parent;
        }

        throw new DirectoryNotFoundException("Could not locate data/risks within 10 parent directories of the test output.");
    }
}
