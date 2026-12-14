namespace SecurityHub.Core.Profiles;

/// <summary>A fintech can combine more than one of these (e.g. wallet + payments).</summary>
public enum BusinessModel
{
    Payments,
    Lending,
    Wallet,
    Investing,
}
