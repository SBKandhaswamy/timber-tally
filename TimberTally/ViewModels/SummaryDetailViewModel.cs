using ReactiveUI;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows.Input;

namespace WoodCalculator.ViewModels;

public class SummaryDetailViewModel : ReactiveObject
{
    private readonly System.Action? _closeRequested;

    public string ProjectName { get; }
    public double GrandTotalCubicFeet { get; }
    public double GrandTotalAmount    { get; }

    public ObservableCollection<SummaryDetailRow> Rows { get; } = new();
    public ICommand CloseCommand { get; }

    public SummaryDetailViewModel(MainViewModel main, System.Action? closeRequested = null)
    {
        _closeRequested = closeRequested;
        CloseCommand = ReactiveCommand.Create(() => _closeRequested?.Invoke());
        ProjectName = main.ProjectName;

        foreach (var cat in main.Categories)
        {
            var catName  = string.IsNullOrWhiteSpace(cat.CategoryName) ? "(Unnamed)" : cat.CategoryName;
            var woodType = string.IsNullOrWhiteSpace(cat.WoodType)     ? "(Unspecified)" : cat.WoodType;

            // ── Data rows (one per piece) ──────────────────────────
            foreach (var piece in cat.Pieces)
            {
                Rows.Add(new SummaryDetailRow
                {
                    Kind          = RowKind.Data,
                    CategoryName  = catName,
                    WoodType      = woodType,
                    Width         = piece.Width.ToString("G"),
                    Thickness     = piece.Thickness.ToString("G"),
                    Length        = piece.Length.ToString("G"),
                    Quantity      = piece.Quantity.ToString(),
                    CubicFeet     = piece.CubicFeet,
                    PricePerCft   = cat.PricePerCubicFeet,
                    Amount        = piece.CubicFeet * cat.PricePerCubicFeet
                });
            }

            // ── Category sub-total row ─────────────────────────────
            Rows.Add(new SummaryDetailRow
            {
                Kind          = RowKind.CategorySubTotal,
                CategoryName  = $"↳ {catName}  Subtotal",
                WoodType      = woodType,
                CubicFeet     = cat.TotalCubicFeet,
                PricePerCft   = cat.PricePerCubicFeet,
                Amount        = cat.TotalAmount
            });
        }

        // ── Wood-type group totals ─────────────────────────────────
        var byType = main.Categories
            .GroupBy(c => string.IsNullOrWhiteSpace(c.WoodType) ? "(Unspecified)" : c.WoodType);

        foreach (var grp in byType)
        {
            Rows.Add(new SummaryDetailRow
            {
                Kind         = RowKind.CategorySubTotal,
                CategoryName = $"🪵  {grp.Key}  —  Type Total",
                WoodType     = grp.Key,
                CubicFeet    = grp.Sum(c => c.TotalCubicFeet),
                Amount       = grp.Sum(c => c.TotalAmount)
            });
        }

        // ── Grand total row ────────────────────────────────────────
        GrandTotalCubicFeet = main.GrandTotalCubicFeet;
        GrandTotalAmount    = main.GrandTotalAmount;

        Rows.Add(new SummaryDetailRow
        {
            Kind         = RowKind.GrandTotal,
            CategoryName = "GRAND TOTAL",
            CubicFeet    = GrandTotalCubicFeet,
            Amount       = GrandTotalAmount
        });
    }
}
