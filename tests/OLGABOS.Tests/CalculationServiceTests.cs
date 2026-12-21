using OLGABOS.App.Domain;
using OLGABOS.App.Services;
using Xunit;

namespace OLGABOS.Tests;

public sealed class CalculationServiceTests
{
    private readonly CalculationService _service = new();

    [Fact]
    public void SelectsBosFor49700Meters()
    {
        var zones = Enumerable.Range(1, 30)
            .Select(i => new ZoneInput($"ЗКСПС {i}", i == 1 ? 34_700m : 0m, 500m, true))
            .ToArray();

        var result = _service.Calculate(new CalculationInput(BaseAlgorithm.B, false, false, zones));

        Assert.Equal(49_700m, result.BaseLengthMeters);
        Assert.Equal("БОС 20х8", result.SelectedBos?.Name);
        Assert.Equal(1, result.BosCount);
        Assert.Equal(160_000m, result.TotalBosCapacityMeters);
        Assert.Equal(new[] { 25, 15, 0, 0 }, result.RelaysPerPanel);
        Assert.Equal(5, result.Modules.Ar8);
    }

    [Fact]
    public void AlgorithmCUsesTwoBosAndDoublesLengthWhenExtinguishingIsEnabled()
    {
        var zones = new[] { new ZoneInput("ЗКСПС 1", 0m, 49_700m, true) };

        var result = _service.Calculate(new CalculationInput(BaseAlgorithm.B, true, false, zones));

        Assert.Equal("С", result.Algorithm);
        Assert.Equal(99_400m, result.CalculatedLengthMeters);
        Assert.Equal(2, result.BosCount);
        Assert.Equal(320_000m, result.TotalBosCapacityMeters);
    }

    [Fact]
    public void DisabledZoneDoesNotAddLengthOrRelay()
    {
        var zones = new[]
        {
            new ZoneInput("ЗКСПС 1", 100m, 500m, true),
            new ZoneInput("ЗКСПС 2", 900m, 900m, false)
        };

        var result = _service.Calculate(new CalculationInput(BaseAlgorithm.V, false, false, zones));

        Assert.Equal(600m, result.BaseLengthMeters);
        Assert.Equal(11, result.TotalRelays);
    }
}