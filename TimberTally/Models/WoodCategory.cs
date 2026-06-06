using System.Collections.Generic;
using System.Linq;
using System.Text.Json.Serialization;

namespace WoodCalculator.Models;

/// <summary>
/// A named grouping of wood pieces sharing the same wood type and price.
/// </summary>
public class WoodCategory
{
    [JsonPropertyName("categoryName")]
    public string CategoryName { get; set; } = string.Empty;

    [JsonPropertyName("woodType")]
    public string WoodType { get; set; } = string.Empty;

    [JsonPropertyName("pricePerCubicFeet")]
    public double PricePerCubicFeet { get; set; }

    [JsonPropertyName("pieces")]
    public List<WoodPiece> Pieces { get; set; } = new();

    [JsonIgnore]
    public double TotalCubicFeet => Pieces.Sum(p => p.CubicFeet);

    [JsonIgnore]
    public double TotalAmount => TotalCubicFeet * PricePerCubicFeet;
}
