# 🪵 Wood Calculator

A desktop application for carpenters to calculate cubic feet and cost of cut wood, built with **.NET 8 + Avalonia UI**.

---

## Features

- **Multiple wood categories** — add as many categories as needed (door frame, roofing, etc.)
- **Per-category:** wood type, price per cubic foot, and multiple piece rows
- **Mixed units:** Width & Thickness in **inches**, Length in **feet** → auto-converts to cubic feet
- **Live summary panel** — updates instantly as you type; grouped by wood type
- **Save / Load** — persist projects as `.woodcalc` (JSON) files
- **Currency:** displays in ₹ (change the symbol in XAML to suit your locale)

---

## Quick Start

### Prerequisites
- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0) installed

### Run
```bash
cd WoodCalculator
dotnet run --project WoodCalculator/WoodCalculator.csproj
```

### Publish (Windows self-contained)
```bash
dotnet publish WoodCalculator/WoodCalculator.csproj \
  -r win-x64 -c Release --self-contained true \
  -p:PublishSingleFile=true \
  -o publish/win
```

### Publish (macOS)
```bash
dotnet publish WoodCalculator/WoodCalculator.csproj \
  -r osx-x64 -c Release --self-contained true \
  -p:PublishSingleFile=true \
  -o publish/mac
```

### Publish (Linux)
```bash
dotnet publish WoodCalculator/WoodCalculator.csproj \
  -r linux-x64 -c Release --self-contained true \
  -p:PublishSingleFile=true \
  -o publish/linux
```

---

## Cubic Feet Formula

```
Cubic Feet = (Width_in / 12) × (Thickness_in / 12) × Length_ft × Quantity
Amount     = Cubic Feet × Price per Cubic Foot
```

---

## Project Structure

```
WoodCalculator/
├── Models/
│   ├── WoodPiece.cs          # A single piece of wood (W, T, L, Qty)
│   ├── WoodCategory.cs       # A named category with wood type + pieces
│   └── WoodProject.cs        # Top-level save/load container
├── ViewModels/
│   ├── WoodPieceViewModel.cs     # Observable wrapper for a piece
│   ├── WoodCategoryViewModel.cs  # Observable wrapper for a category
│   ├── SummaryLineViewModel.cs   # Row in the summary panel
│   └── MainViewModel.cs          # Root VM: commands, summary, file I/O
├── Views/
│   ├── MainWindow.axaml          # Full UI layout
│   └── MainWindow.axaml.cs       # Code-behind (dialog wiring)
├── Styles/
│   └── AppStyles.axaml           # Wood-themed color palette & styles
├── Converters/
│   └── Converters.cs             # Value converters for XAML bindings
├── App.axaml / App.axaml.cs
└── Program.cs
```

---

## Roadmap (Next Steps)

- [ ] Web (Avalonia WebAssembly / Avalonia.Browser)
- [ ] Mobile (Avalonia Android / iOS)
- [ ] PDF export of summary
- [ ] Multiple currency support
- [ ] Piece-level detail in summary (expand/collapse)
