using YamlDotNet.Serialization;
using YamlDotNet.Serialization.NamingConventions;

namespace SecurityHub.Core.Controls;

/// <summary>The full set of controls loaded from data/controls/*.yaml, one file per <see cref="ControlCategory"/>.</summary>
public sealed class ControlLibrary
{
    private static readonly IReadOnlyDictionary<string, ComplianceFramework> FrameworkKeys = new Dictionary<string, ComplianceFramework>
    {
        ["pci_dss_4_0_1"] = ComplianceFramework.PciDss401,
        ["soc2"] = ComplianceFramework.Soc2,
        ["nist_csf_2_0"] = ComplianceFramework.NistCsf20,
        ["iso27001_2022"] = ComplianceFramework.Iso27001_2022,
        ["glba_safeguards"] = ComplianceFramework.GlbaSafeguards,
        ["nydfs_500"] = ComplianceFramework.Nydfs500,
    };

    private static readonly IReadOnlyDictionary<string, CostTier> CostTierKeys = new Dictionary<string, CostTier>
    {
        ["free"] = CostTier.Free,
        ["$"] = CostTier.Dollar,
        ["$$"] = CostTier.DoubleDollar,
    };

    public IReadOnlyList<Control> Controls { get; }

    private ControlLibrary(IReadOnlyList<Control> controls)
    {
        Controls = controls;
    }

    /// <summary>Loads every *.yaml file in <paramref name="directoryPath"/>, one file per category.</summary>
    public static ControlLibrary LoadFromDirectory(string directoryPath)
    {
        var deserializer = new DeserializerBuilder()
            .WithNamingConvention(UnderscoredNamingConvention.Instance)
            .IgnoreUnmatchedProperties()
            .Build();

        var controls = new List<Control>();

        foreach (var filePath in Directory.EnumerateFiles(directoryPath, "*.yaml").OrderBy(f => f))
        {
            var category = ParseCategory(Path.GetFileNameWithoutExtension(filePath));
            var yaml = File.ReadAllText(filePath);
            var dtos = deserializer.Deserialize<List<ControlYamlDto>>(yaml) ?? [];
            controls.AddRange(dtos.Select(dto => MapToControl(dto, category)));
        }

        return new ControlLibrary(controls);
    }

    private static ControlCategory ParseCategory(string fileNameWithoutExtension) =>
        Enum.Parse<ControlCategory>(fileNameWithoutExtension, ignoreCase: true);

    /// <summary>
    /// YamlDotNet deserializes untyped scalars (the value side of <c>applies_if</c>) as
    /// strings, not bool, so "true"/"false" need converting back before they reach
    /// <see cref="ControlApplicability"/>.
    /// </summary>
    private static Dictionary<string, object?> NormalizeConditions(Dictionary<string, object?> raw) =>
        raw.ToDictionary(
            kvp => kvp.Key,
            kvp => kvp.Value is string s && bool.TryParse(s, out var b) ? (object?)b : kvp.Value);

    private static Control MapToControl(ControlYamlDto dto, ControlCategory category) => new()
    {
        Id = dto.Id,
        Category = category,
        Title = dto.Title,
        Question = dto.Question,
        WhyItMatters = dto.WhyItMatters,
        Types = dto.Type.Select(t => Enum.Parse<ControlType>(t, ignoreCase: true)).ToList(),
        Functions = dto.Function.Select(f => Enum.Parse<ControlFunction>(f, ignoreCase: true)).ToList(),
        Applicability = dto.AppliesIf is { Count: > 0 }
            ? new ControlApplicability(NormalizeConditions(dto.AppliesIf))
            : ControlApplicability.Unconditional,
        Effort = Enum.Parse<EffortLevel>(dto.Effort, ignoreCase: true),
        Cost = CostTierKeys[dto.Cost],
        Mappings = (dto.Mappings ?? [])
            .SelectMany(frameworkEntry => frameworkEntry.Value.Select(m => new ControlFrameworkMapping(
                FrameworkKeys[frameworkEntry.Key],
                m.Ref,
                Enum.Parse<FrameworkMappingRelationship>(m.Relationship, ignoreCase: true))))
            .ToList(),
        EvidenceExamples = dto.EvidenceExamples,
        CourseLink = dto.CourseLink,
        Source = dto.Source,
    };

    private sealed class ControlYamlDto
    {
        public string Id { get; set; } = "";
        public string Title { get; set; } = "";
        public string Question { get; set; } = "";
        public string WhyItMatters { get; set; } = "";
        public List<string> Type { get; set; } = [];
        public List<string> Function { get; set; } = [];
        public Dictionary<string, object?>? AppliesIf { get; set; }
        public string Effort { get; set; } = "";
        public string Cost { get; set; } = "";
        public Dictionary<string, List<MappingEntryDto>>? Mappings { get; set; }
        public List<string> EvidenceExamples { get; set; } = [];
        public string CourseLink { get; set; } = "";
        public string Source { get; set; } = "";
    }

    private sealed class MappingEntryDto
    {
        public string Ref { get; set; } = "";
        public string Relationship { get; set; } = "";
    }
}
