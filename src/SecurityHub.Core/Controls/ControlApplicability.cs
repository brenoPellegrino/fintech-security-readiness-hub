using SecurityHub.Core.Profiles;

namespace SecurityHub.Core.Controls;

/// <summary>
/// Wraps a control's <c>applies_if</c> conditions from the YAML library and evaluates them
/// against a <see cref="CompanyProfile"/>. Today the only condition in use is
/// <c>handles_card_data</c>; new conditions can be added to <see cref="AppliesTo"/> as the
/// control library grows.
/// </summary>
public sealed class ControlApplicability
{
    public static readonly ControlApplicability Unconditional = new(new Dictionary<string, object?>());

    private readonly IReadOnlyDictionary<string, object?> _conditions;

    public ControlApplicability(IReadOnlyDictionary<string, object?> conditions)
    {
        _conditions = conditions;
    }

    public bool IsUnconditional => _conditions.Count == 0;

    public bool AppliesTo(CompanyProfile profile)
    {
        if (_conditions.TryGetValue("handles_card_data", out var required) && required is bool requiredBool)
        {
            if (profile.HandlesCardData != requiredBool)
            {
                return false;
            }
        }

        return true;
    }
}
