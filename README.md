# OLGABOS

Desktop calculator for ЧЭ (чувствительный элемент), БОС selection and address relay module sizing.

## Stack

- C# / .NET 8
- Avalonia UI
- Calculation logic isolated from the UI

## Run

```bash
dotnet restore
dotnet run --project src/OLGABOS.App
```

Open `OLGABOS.sln` in Visual Studio or Rider.

## Current scope

- Up to 90 controlled zones.
- Per-zone enable/disable switch instead of zero placeholders.
- Automatic algorithm selection: C when extinguishing or smoke-exhaust control is enabled; otherwise selected base algorithm B or V.
- Automatic БОС selection and relay-module sizing.
- Calculation rules: [docs/calculation-rules.md](docs/calculation-rules.md).

## AutoCAD

A separate `ICadExportService` extension point is reserved for a future AutoCAD integration. No AutoCAD API dependency is required by the calculator.

## Important assumptions

The initial implementation preserves the calculation rules captured from the source workbook and meeting. The address-module optimizer treats Болид АР-8 and Рубеж АР-4/АР-1 as combinable. Confirm this engineering constraint before using generated calculations in project documentation.
