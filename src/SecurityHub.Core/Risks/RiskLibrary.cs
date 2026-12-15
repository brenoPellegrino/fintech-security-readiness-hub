using SecurityHub.Core.Controls;
using YamlDotNet.Serialization;
using YamlDotNet.Serialization.NamingConventions;

namespace SecurityHub.Core.Risks;

/// <summary>The full set of risks loaded from data/risks/*.yaml.</summary>
public sealed class RiskLibrary
{
    public IReadOnlyList<Risk> Risks { get; }

    private RiskLibrary(IReadOnlyList<Risk> risks)
    {
        Risks = risks;
    }

    public static RiskLibrary LoadFromDirectory(string directoryPath)
    {
        var deserializer = new DeserializerBuilder()
            .WithNamingConvention(UnderscoredNamingConvention.Instance)
            .IgnoreUnmatchedProperties()
            .Build();

        var risks = new List<Risk>();

        foreach (var filePath in Directory.EnumerateFiles(directoryPath, "*.yaml").OrderBy(f => f))
        {
            var yaml = File.ReadAllText(filePath);
            var dtos = deserializer.Deserialize<List<RiskYamlDto>>(yaml) ?? [];
            risks.AddRange(dtos.Select(MapToRisk));
        }

        return new RiskLibrary(risks);
    }

    private static Risk MapToRisk(RiskYamlDto dto) => new()
    {
        Id = dto.Id,
        Category = Enum.Parse<ControlCategory>(dto.Category, ignoreCase: true),
        Title = dto.Title,
        Description = dto.Description,
        InherentLikelihood = dto.InherentLikelihood,
        InherentImpact = dto.InherentImpact,
        MitigatingControls = dto.MitigatingControls
            .Select(m => new MitigatingControl(m.ControlId, m.Weight))
            .ToList(),
        CsfFunction = string.IsNullOrWhiteSpace(dto.CsfFunction)
            ? null
            : Enum.Parse<CsfFunction>(dto.CsfFunction, ignoreCase: true),
        CourseLink = dto.CourseLink,
        Source = dto.Source,
    };

    private sealed class RiskYamlDto
    {
        public string Id { get; set; } = "";
        public string Title { get; set; } = "";
        public string Description { get; set; } = "";
        public string Category { get; set; } = "";
        public int InherentLikelihood { get; set; }
        public int InherentImpact { get; set; }
        public List<MitigatingControlDto> MitigatingControls { get; set; } = [];
        public string? CsfFunction { get; set; }
        public string CourseLink { get; set; } = "";
        public string Source { get; set; } = "";
    }

    private sealed class MitigatingControlDto
    {
        public string ControlId { get; set; } = "";
        public double Weight { get; set; }
    }
}
