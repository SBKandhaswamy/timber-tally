namespace WoodCalculator.ViewModels;

/// <summary>
/// Represents one row in the Summary Detail DataGrid.
/// RowKind controls visual styling: Data | CategorySubTotal | GrandTotal
/// </summary>
public class SummaryDetailRow
{
    public RowKind Kind { get; set; } = RowKind.Data;

    // Shown on all rows
    public string CategoryName  { get; set; } = string.Empty;
    public string WoodType      { get; set; } = string.Empty;

    // Shown only on data rows
    public string Width         { get; set; } = string.Empty;   // inches
    public string Thickness     { get; set; } = string.Empty;   // inches
    public string Length        { get; set; } = string.Empty;   // feet
    public string Quantity      { get; set; } = string.Empty;

    // Shown on all except grand-total header
    public double CubicFeet     { get; set; }
    public double PricePerCft   { get; set; }
    public double Amount        { get; set; }

    // Convenience display strings
    public string CubicFeetDisplay   => Kind == RowKind.Data
        ? CubicFeet.ToString("F4")
        : CubicFeet.ToString("F3");

    public string PriceDisplay  => Kind == RowKind.Data
        ? $"₹{PricePerCft:N2}"
        : string.Empty;

    public string AmountDisplay => Amount == 0 && Kind != RowKind.Data
        ? string.Empty
        : $"₹{Amount:N2}";

    // Visual helpers used in XAML converters / styles
    public bool IsDataRow        => Kind == RowKind.Data;
    public bool IsSubTotalRow    => Kind == RowKind.CategorySubTotal;
    public bool IsGrandTotalRow  => Kind == RowKind.GrandTotal;
}

public enum RowKind
{
    Data,
    CategorySubTotal,
    GrandTotal
}
