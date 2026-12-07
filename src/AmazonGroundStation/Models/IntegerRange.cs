using System.Text.Json.Serialization;
using AmazonGroundStation.Core.Models;

namespace AmazonGroundStation.Models;

public record IntegerRange
{
    /// <summary>
    /// A minimum value.
    /// </summary>
    [JsonPropertyName("minimum")]
    public required int Minimum { get; init; }

    /// <summary>
    /// A maximum value.
    /// </summary>
    [JsonPropertyName("maximum")]
    public required int Maximum { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
