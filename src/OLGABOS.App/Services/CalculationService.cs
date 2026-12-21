using OLGABOS.App.Domain;

namespace OLGABOS.App.Services;

public sealed class CalculationService
{
    private static readonly BosType[] BosCatalog =
    [
        new("БОС 2х1", 2_000m),
        new("БОС 2х4", 8_000m),
        new("БОС 5х1", 5_000m),
        new("БОС 5х4", 20_000m),
        new("БОС 10х4", 40_000m),
        new("БОС 20х8", 160_000m),
        new("БОС 30х8", 240_000m),
        new("БОС 40х8", 320_000m)
    ];

    public CalculationResult Calculate(CalculationInput input)
    {
        ArgumentNullException.ThrowIfNull(input);

        var warnings = new List<string>();
        var enabledZones = input.Zones.Where(z => z.IsEnabled).ToArray();

        if (input.Zones.Count > 90)
            warnings.Add("Поддерживается не более 90 контролируемых зон.");

        if (input.FixedSystemRelays is < 0 or > 25)
            warnings.Add("Количество фиксированных системных реле должно быть от 0 до 25.");

        if (enabledZones.Any(z => z.LeadLengthMeters < 0 || z.ZoneLengthMeters < 0))
            warnings.Add("Длины не могут быть отрицательными.");

        var baseLength = enabledZones.Sum(z => z.LeadLengthMeters + z.ZoneLengthMeters);
        var isAlgorithmC = input.HasExtinguishing || input.HasSmokeExhaustControl;
        var algorithm = isAlgorithmC ? "С" : input.BaseAlgorithm.ToString();
        var bosCount = isAlgorithmC ? 2 : 1;
        var calculatedLength = baseLength * bosCount;

        // БОС is selected by the single-line/base length. Algorithm C requires two identical units.
        var selectedBos = BosCatalog
            .Where(x => x.CapacityMeters >= baseLength)
            .OrderBy(x => x.CapacityMeters)
            .FirstOrDefault();

        if (baseLength <= 0)
            warnings.Add("Расчётная длина ЧЭ должна быть больше нуля.");
        else if (selectedBos is null)
            warnings.Add($"Длина {baseLength:N0} м превышает максимальную ёмкость БОС ({BosCatalog.Max(x => x.CapacityMeters):N0} м).");

        var zoneCount = Math.Min(enabledZones.Length, 90);
        var panelCounts = new[]
        {
            Math.Min(25, input.FixedSystemRelays + Math.Min(zoneCount, 15)),
            Math.Min(25, Math.Max(0, zoneCount - 15)),
            Math.Min(25, Math.Max(0, zoneCount - 40)),
            Math.Min(25, Math.Max(0, zoneCount - 65))
        };

        var totalRelays = panelCounts.Sum();
        var modules = SelectModules(totalRelays);
        var assignments = BuildAssignments(enabledZones.Take(90).ToArray(), input.FixedSystemRelays);

        return new CalculationResult(
            algorithm,
            baseLength,
            calculatedLength,
            selectedBos,
            bosCount,
            (selectedBos?.CapacityMeters ?? 0m) * bosCount,
            panelCounts,
            totalRelays,
            modules,
            assignments,
            warnings);
    }

    private static RelayModuleSelection SelectModules(int relayCount)
    {
        if (relayCount <= 0)
            return new RelayModuleSelection(0, 0, 0);

        // Minimize module count first, then unused relay capacity.
        // Ties prefer Болид АР-8, then Рубеж АР-4, then Рубеж АР-1.
        RelayModuleSelection? best = null;
        var bestSpare = int.MaxValue;
        var maxAr8 = (relayCount + 7) / 8;

        for (var ar8 = 0; ar8 <= maxAr8; ar8++)
        for (var ar4 = 0; ar4 <= (relayCount + 3) / 4; ar4++)
        {
            var remaining = Math.Max(0, relayCount - ar8 * 8 - ar4 * 4);
            var ar1 = remaining;
            var candidate = new RelayModuleSelection(ar8, ar4, ar1);
            var spare = candidate.TotalCapacity - relayCount;

            if (best is null ||
                candidate.TotalModules < best.TotalModules ||
                (candidate.TotalModules == best.TotalModules && spare < bestSpare) ||
                (candidate.TotalModules == best.TotalModules && spare == bestSpare && ar8 > best.Ar8) ||
                (candidate.TotalModules == best.TotalModules && spare == bestSpare && ar8 == best.Ar8 && ar4 > best.Ar4))
            {
                best = candidate;
                bestSpare = spare;
            }
        }

        return best!;
    }

    private static IReadOnlyList<RelayAssignment> BuildAssignments(
        IReadOnlyList<ZoneInput> zones,
        int fixedSystemRelays)
    {
        var result = new List<RelayAssignment>();
        for (var i = 0; i < fixedSystemRelays; i++)
            result.Add(new RelayAssignment(1, i + 1, GetSystemSignalName(i)));

        for (var i = 0; i < zones.Count; i++)
        {
            var globalSlot = fixedSystemRelays + i;
            var panel = globalSlot / 25 + 1;
            var relay = globalSlot % 25 + 1;
            if (panel > 4)
                break;

            result.Add(new RelayAssignment(panel, relay, $"Пожар: {zones[i].Name}"));
        }

        return result;
    }

    private static string GetSystemSignalName(int index) => index switch
    {
        0 => "Нет питания",
        1 => "Системная ошибка",
        2 => "Обрыв ЧЭ 1.1–1.2",
        3 => "Обрыв ЧЭ 1.3–1.4",
        4 => "Обрыв ЧЭ 1.5–1.6",
        5 => "Обрыв ЧЭ 1.7–1.8",
        _ => "Резервный сигнал"
    };
}