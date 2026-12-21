using System.Globalization;
using System.Windows.Input;
using OLGABOS.App.Domain;
using OLGABOS.App.Services;

namespace OLGABOS.App.ViewModels;

public sealed class MainWindowViewModel : ObservableObject
{
    private readonly CalculationService _calculationService = new();
    private bool _hasExtinguishing;
    private bool _hasSmokeExhaustControl;
    private string _baseAlgorithm = "Б";
    private string _status = "Введите зоны и длины. Расчёт обновляется автоматически.";
    private CalculationResult? _result;

    public MainWindowViewModel()
    {
        Zones = new System.Collections.ObjectModel.ObservableCollection<ZoneRowViewModel>();
        AddZoneCommand = new RelayCommand(AddZone);
        RemoveLastZoneCommand = new RelayCommand(RemoveLastZone);

        for (var i = 1; i <= 30; i++)
            AddZone($"ЗКСПС {i}", "0", "500", true);

        Recalculate();
    }

    public System.Collections.ObjectModel.ObservableCollection<ZoneRowViewModel> Zones { get; }
    public IReadOnlyList<string> BaseAlgorithms { get; } = ["Б", "В"];
    public ICommand AddZoneCommand { get; }
    public ICommand RemoveLastZoneCommand { get; }

    public bool HasExtinguishing
    {
        get => _hasExtinguishing;
        set { if (SetProperty(ref _hasExtinguishing, value)) Recalculate(); }
    }

    public bool HasSmokeExhaustControl
    {
        get => _hasSmokeExhaustControl;
        set { if (SetProperty(ref _hasSmokeExhaustControl, value)) Recalculate(); }
    }

    public string BaseAlgorithm
    {
        get => _baseAlgorithm;
        set { if (SetProperty(ref _baseAlgorithm, value)) Recalculate(); }
    }

    public string Status { get => _status; private set => SetProperty(ref _status, value); }
    public CalculationResult? Result { get => _result; private set => SetProperty(ref _result, value); }

    public string BaseLengthText => Format(Result?.BaseLengthMeters ?? 0);
    public string CalculatedLengthText => Format(Result?.CalculatedLengthMeters ?? 0);
    public string BosText => Result?.SelectedBos is null ? "Не подобран" : $"{Result.SelectedBos.Name} × {Result.BosCount}";
    public string BosCapacityText => Format(Result?.TotalBosCapacityMeters ?? 0);
    public string RelaysText => Result is null ? "—" : string.Join(" / ", Result.RelaysPerPanel);
    public string ModulesText => Result is null ? "—" :
        $"Болид АР-8: {Result.Modules.Ar8}; Рубеж АР-4: {Result.Modules.Ar4}; Рубеж АР-1: {Result.Modules.Ar1}";

    private void AddZone() => AddZone($"ЗКСПС {Zones.Count + 1}", "0", "0", true);

    private void AddZone(string name, string leadLength, string zoneLength, bool enabled)
    {
        if (Zones.Count >= 90)
        {
            Status = "Достигнут лимит — 90 зон.";
            return;
        }

        var zone = new ZoneRowViewModel
        {
            Name = name,
            LeadLength = leadLength,
            ZoneLength = zoneLength,
            IsEnabled = enabled
        };
        zone.Changed += Recalculate;
        Zones.Add(zone);
        Recalculate();
    }

    private void RemoveLastZone()
    {
        if (Zones.Count == 0)
            return;

        Zones[^1].Changed -= Recalculate;
        Zones.RemoveAt(Zones.Count - 1);
        Recalculate();
    }

    private void Recalculate()
    {
        var inputZones = Zones.Select(z => new ZoneInput(
            z.Name,
            ParseLength(z.LeadLength),
            ParseLength(z.ZoneLength),
            z.IsEnabled)).ToArray();

        var algorithm = Enum.TryParse<BaseAlgorithm>(BaseAlgorithm, out var parsed)
            ? parsed
            : Domain.BaseAlgorithm.B;

        Result = _calculationService.Calculate(new CalculationInput(
            algorithm,
            HasExtinguishing,
            HasSmokeExhaustControl,
            inputZones));

        Status = Result.Warnings.Count == 0
            ? "Расчёт выполнен."
            : string.Join(" ", Result.Warnings);

        OnPropertyChanged(nameof(BaseLengthText));
        OnPropertyChanged(nameof(CalculatedLengthText));
        OnPropertyChanged(nameof(BosText));
        OnPropertyChanged(nameof(BosCapacityText));
        OnPropertyChanged(nameof(RelaysText));
        OnPropertyChanged(nameof(ModulesText));
    }

    private static decimal ParseLength(string value) =>
        decimal.TryParse(value, NumberStyles.Number, CultureInfo.CurrentCulture, out var result) ||
        decimal.TryParse(value, NumberStyles.Number, CultureInfo.InvariantCulture, out result)
            ? Math.Max(0, result)
            : 0m;

    private static string Format(decimal value) => value.ToString("N0", CultureInfo.CurrentCulture);
}