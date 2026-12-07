using System.Text.Json.Serialization;
using AmazonGroundStation.Core.Models;

namespace AmazonGroundStation.Models;

/// <summary>
/// Exactly one member is set.
/// </summary>
public record TelemetrySinkData
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("kinesisDataStreamData")]
    public KinesisDataStreamData? KinesisDataStreamData { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
