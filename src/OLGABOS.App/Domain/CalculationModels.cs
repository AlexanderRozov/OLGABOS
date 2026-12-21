namespace OLGABOS.App.Domain;

public enum BaseAlgorithm
{
    B,
    V
}

public sealed record ZoneInput(
    string Name,
    decimal LeadLengthMeters,
    decimal ZoneLengthMeters,
    bool IsEnabled);

public sealed record CalculationInput(
    BaseAlgorithm BaseAlgorithm,
    bool HasExtinguishing,
    bool HasSmokeExhaustControl,
    IReadOnlyList<ZoneInput> Zones,
    int FixedSystemRelays = 10);

public sealed record BosType(string Name, decimal CapacityMeters);

public sealed record RelayModuleSelection(int Ar8, int Ar4, int Ar1)
{
    public int TotalModules => Ar8 + Ar4 + Ar1;
    public int TotalCapacity => Ar8 * 8 + Ar4 * 4 + Ar1;
}

public sealed record RelayAssignment(int PanelNumber, int RelayNumber, string Signal);

public sealed record CalculationResult(
    string Algorithm,
    decimal BaseLengthMeters,
    decimal CalculatedLengthMeters,
    BosType? SelectedBos,
    int BosCount,
    decimal TotalBosCapacityMeters,
    IReadOnlyList<int> RelaysPerPanel,
    int TotalRelays,
    RelayModuleSelection Modules,
    IReadOnlyList<RelayAssignment> Assignments,
    IReadOnlyList<string> Warnings)
{
    public bool IsValid => Warnings.Count == 0;
}