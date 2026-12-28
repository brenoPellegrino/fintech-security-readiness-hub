namespace SecurityHub.Core.Risks;

/// <summary>STRIDE threat category (Microsoft threat-modeling taxonomy).</summary>
public enum StrideCategory
{
    Spoofing,
    Tampering,
    Repudiation,
    InformationDisclosure,
    DenialOfService,
    ElevationOfPrivilege,
}
