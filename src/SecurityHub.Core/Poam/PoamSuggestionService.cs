using SecurityHub.Core.Assessments;
using SecurityHub.Core.Controls;
using SecurityHub.Core.Risks;

namespace SecurityHub.Core.Poam;

/// <summary>
/// Decides whether a risk's current score should produce a POA&amp;M entry and, if so, what its
/// derived content should be. Implements docs/risk-register-design.md section 4.
/// </summary>
public static class PoamSuggestionService
{
    public static PoamSuggestion? Suggest(
        RiskScore score,
        IReadOnlyDictionary<string, Control> controlsById,
        IReadOnlyDictionary<string, AssessmentAnswer> answers,
        DateOnly today)
    {
        if (score.Band is not (RiskExposureBand.ActionRequired or RiskExposureBand.Urgent))
        {
            return null;
        }

        if (score.UnmitigatedControlIds.Count == 0)
        {
            return null;
        }

        var recommended = score.Risk.MitigatingControls
            .Where(c => score.UnmitigatedControlIds.Contains(c.ControlId))
            .OrderByDescending(c => c.Weight)
            .Select(c => c.ControlId)
            .ToList();

        var controlNotes = recommended.Select(id =>
        {
            var answer = answers.GetValueOrDefault(id, AssessmentAnswer.Unanswered);
            var title = controlsById.TryGetValue(id, out var control) ? control.Title : id;
            return $"{id} ({title}) is currently: {answer}.";
        });

        var weaknessDescription = $"{score.Risk.Title} — {string.Join(" ", controlNotes)}";

        var topControl = controlsById.GetValueOrDefault(recommended[0]);
        var resourcesRequired = topControl is null
            ? ""
            : $"Effort: {topControl.Effort.ToString().ToLowerInvariant()}, Cost: {FormatCost(topControl.Cost)}";

        var daysOut = score.Band == RiskExposureBand.Urgent ? 30 : 90;

        return new PoamSuggestion
        {
            WeaknessDescription = weaknessDescription,
            RecommendedControlIds = recommended,
            ResourcesRequired = resourcesRequired,
            ScheduledCompletionDate = today.AddDays(daysOut),
        };
    }

    private static string FormatCost(CostTier cost) => cost switch
    {
        CostTier.Free => "free",
        CostTier.Dollar => "$",
        CostTier.DoubleDollar => "$$",
        _ => cost.ToString(),
    };
}
