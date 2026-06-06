namespace WoodCalculator.ViewModels;

public class SummaryLineViewModel
{
    public string Label { get; set; } = string.Empty;
    public string WoodType { get; set; } = string.Empty;
    public double CubicFeet { get; set; }
    public double PricePerCft { get; set; }
    public double Amount { get; set; }
    public bool IsSubTotal { get; set; }
    public bool IsPieceRow { get; set; }
}
