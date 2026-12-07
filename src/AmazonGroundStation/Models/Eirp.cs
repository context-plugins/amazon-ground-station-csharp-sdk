using System.Text.Json.Serialization;
using AmazonGroundStation.Core.Models;

namespace AmazonGroundStation.Models;

public record Eirp
{
    /// <summary>
    /// Value of an EIRP. Valid values are between 20.0 to 50.0 dBW.
    /// </summary>
    [JsonPropertyName("value")]
    public required double Value { get; init; }

    /// <summary>
    /// Units of an EIRP.
    /// </summary>
    [JsonPropertyName("units")]
    public string Units { get; } = "dBW";

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
