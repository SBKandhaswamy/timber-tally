using System.Text.Json.Serialization;

namespace WoodCalculator.Models;

/// <summary>
/// Represents one set of measurements for a cut of wood.
/// Width and Thickness are in INCHES; Length is in FEET.
/// </summary>
public class WoodPiece
{
    [JsonPropertyName("width")]
    public double Width { get; set; }        // inches

    [JsonPropertyName("thickness")]
    public double Thickness { get; set; }    // inches

    [JsonPropertyName("length")]
    public double Length { get; set; }       // feet

    [JsonPropertyName("quantity")]
    public int Quantity { get; set; } = 1;

    /// <summary>
    /// Volume in cubic feet: (W/12) × (T/12) × L × Qty
    /// </summary>
    [JsonIgnore]
    public double CubicFeet =>
        (Width / 12.0) * (Thickness / 12.0) * Length * Quantity;
}
