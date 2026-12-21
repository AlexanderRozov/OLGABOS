using OLGABOS.App.Domain;

namespace OLGABOS.App.Services.Cad;

/// <summary>
/// Extension point for a future AutoCAD integration.
/// Keep AutoCAD-specific assemblies outside the calculation domain.
/// </summary>
public interface ICadExportService
{
    Task ExportAsync(CalculationResult calculation, string destinationPath, CancellationToken cancellationToken = default);
}