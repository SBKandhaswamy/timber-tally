using System.Collections.Generic;
using System.Linq;
using System.Text.Json.Serialization;

namespace WoodCalculator.Models;

public class WoodProject
{
    [JsonPropertyName("projectName")]
    public string ProjectName { get; set; } = "New Project";

    [JsonPropertyName("categories")]
    public List<WoodCategory> Categories { get; set; } = new();

    [JsonIgnore]
    public double GrandTotalCubicFeet => Categories.Sum(c => c.TotalCubicFeet);

    [JsonIgnore]
    public double GrandTotalAmount => Categories.Sum(c => c.TotalAmount);
}
