namespace OLGABOS.App.ViewModels;

public sealed class ZoneRowViewModel : ObservableObject
{
    private string _name = "ЗКСПС";
    private string _leadLength = "0";
    private string _zoneLength = "0";
    private bool _isEnabled = true;

    public string Name { get => _name; set { if (SetProperty(ref _name, value)) Changed?.Invoke(); } }
    public string LeadLength { get => _leadLength; set { if (SetProperty(ref _leadLength, value)) Changed?.Invoke(); } }
    public string ZoneLength { get => _zoneLength; set { if (SetProperty(ref _zoneLength, value)) Changed?.Invoke(); } }
    public bool IsEnabled { get => _isEnabled; set { if (SetProperty(ref _isEnabled, value)) Changed?.Invoke(); } }

    public event Action? Changed;
}