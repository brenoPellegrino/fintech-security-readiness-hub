using SecurityHub.Core.Controls;
using SecurityHub.Core.Profiles;

namespace SecurityHub.Core.Tests.Controls;

public class ControlLibraryTests
{
    [Fact]
    public void LoadFromDirectory_ParsesEveryControlInTheRealLibrary()
    {
        var library = LoadRealLibrary();

        Assert.NotEmpty(library.Controls);
        Assert.All(library.Controls, c => Assert.False(string.IsNullOrWhiteSpace(c.Id)));
        Assert.All(library.Controls, c => Assert.NotEmpty(c.Types));
        Assert.All(library.Controls, c => Assert.NotEmpty(c.Functions));
        Assert.All(library.Controls, c => Assert.NotEmpty(c.Mappings));
    }

    [Fact]
    public void LoadFromDirectory_EveryControlIdIsUnique()
    {
        var library = LoadRealLibrary();

        var distinctIds = library.Controls.Select(c => c.Id).Distinct().Count();

        Assert.Equal(library.Controls.Count, distinctIds);
    }

    [Fact]
    public void LoadFromDirectory_AssignsCategoryFromFileName()
    {
        var library = LoadRealLibrary();

        var gov01 = library.Controls.Single(c => c.Id == "GOV-01");

        Assert.Equal(ControlCategory.Governance, gov01.Category);
    }

    [Fact]
    public void Applicability_HandlesCardDataCondition_OnlyAppliesToCardDataCompanies()
    {
        var library = LoadRealLibrary();
        var cardControl = library.Controls.Single(c => !c.Applicability.IsUnconditional);

        var cardDataCompany = new CompanyProfile { CompanyName = "Acme Pay" };
        cardDataCompany.HandlesCardData = true;
        var nonCardDataCompany = new CompanyProfile { CompanyName = "Acme Lend" };
        nonCardDataCompany.HandlesCardData = false;

        Assert.True(cardControl.Applicability.AppliesTo(cardDataCompany));
        Assert.False(cardControl.Applicability.AppliesTo(nonCardDataCompany));
    }

    [Fact]
    public void Applicability_Unconditional_AppliesRegardlessOfProfile()
    {
        var library = LoadRealLibrary();
        var unconditionalControl = library.Controls.First(c => c.Applicability.IsUnconditional);

        var anyCompany = new CompanyProfile { CompanyName = "Acme" };

        Assert.True(unconditionalControl.Applicability.AppliesTo(anyCompany));
    }

    private static ControlLibrary LoadRealLibrary() =>
        ControlLibrary.LoadFromDirectory(Path.Combine(FindRepoRoot(), "data", "controls"));

    private static string FindRepoRoot()
    {
        var directory = AppContext.BaseDirectory;

        for (var i = 0; i < 10; i++)
        {
            if (Directory.Exists(Path.Combine(directory, "data", "controls")))
            {
                return directory;
            }

            var parent = Directory.GetParent(directory)?.FullName
                ?? throw new DirectoryNotFoundException("Could not locate data/controls above the test output directory.");
            directory = parent;
        }

        throw new DirectoryNotFoundException("Could not locate data/controls within 10 parent directories of the test output.");
    }
}
