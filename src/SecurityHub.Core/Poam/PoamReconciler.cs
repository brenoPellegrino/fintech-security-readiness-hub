using SecurityHub.Core.Assessments;
using SecurityHub.Core.Controls;
using SecurityHub.Core.Risks;

namespace SecurityHub.Core.Poam;

/// <summary>
/// Pure POA&amp;M lifecycle logic: decides, per risk, whether to open a new entry, mark an existing
/// one overdue, auto-close it, or leave an AcceptedException entry alone. No persistence dependency —
/// the caller (e.g. a Blazor page backed by EF Core) is responsible for adding
/// <see cref="PoamReconciliationResult.EntriesToAdd"/> and saving. Implements
/// docs/risk-register-design.md section 4.
/// </summary>
public static class PoamReconciler
{
    public static PoamReconciliationResult Reconcile(
        IReadOnlyList<RiskScore> scores,
        IReadOnlyDictionary<string, Control> controlsById,
        IReadOnlyDictionary<string, AssessmentAnswer> answers,
        IReadOnlyList<PoamEntry> existingEntries,
        Guid companyProfileId,
        DateOnly today,
        DateTimeOffset now)
    {
        var entriesToAdd = new List<PoamEntry>();
        var activeRows = new List<PoamRow>();

        foreach (var score in scores)
        {
            var latest = existingEntries
                .Where(e => e.RiskId == score.Risk.Id)
                .OrderByDescending(e => e.Sequence)
                .FirstOrDefault();

            var triggered = score.Band is RiskExposureBand.ActionRequired or RiskExposureBand.Urgent;

            if (triggered)
            {
                if (latest is null || latest.Status == PoamStatus.Closed)
                {
                    var suggestion = PoamSuggestionService.Suggest(score, controlsById, answers, today);
                    if (suggestion is not null)
                    {
                        var entry = new PoamEntry
                        {
                            CompanyProfileId = companyProfileId,
                            RiskId = score.Risk.Id,
                            Sequence = (latest?.Sequence ?? 0) + 1,
                            Status = PoamStatus.Open,
                            ResourcesRequired = suggestion.ResourcesRequired,
                            ScheduledCompletionDate = suggestion.ScheduledCompletionDate,
                            CreatedUtc = now,
                            LastUpdatedUtc = now,
                        };
                        entriesToAdd.Add(entry);
                        latest = entry;
                    }
                }
                else if (latest.Status != PoamStatus.AcceptedException
                    && latest.ScheduledCompletionDate < today
                    && latest.Status != PoamStatus.Overdue)
                {
                    latest.Status = PoamStatus.Overdue;
                    latest.LastUpdatedUtc = now;
                }

                if (latest is not null)
                {
                    var suggestion = PoamSuggestionService.Suggest(score, controlsById, answers, today);
                    activeRows.Add(new PoamRow(latest, score, suggestion));
                }
            }
            else if (latest is not null && latest.Status is not (PoamStatus.Closed or PoamStatus.AcceptedException))
            {
                latest.Status = PoamStatus.Closed;
                latest.ClosedUtc = now;
                latest.LastUpdatedUtc = now;
            }
        }

        return new PoamReconciliationResult(
            entriesToAdd,
            activeRows.OrderByDescending(r => r.Score.ResidualExposure).ToList());
    }
}
