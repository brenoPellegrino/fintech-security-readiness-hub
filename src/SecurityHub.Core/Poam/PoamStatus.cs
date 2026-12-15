namespace SecurityHub.Core.Poam;

public enum PoamStatus
{
    Open,
    InProgress,
    Overdue,
    Closed,

    /// <summary>A human decided to accept the risk above tolerance anyway; requires ExceptionApprovedBy/ExceptionRationale.</summary>
    AcceptedException,
}
