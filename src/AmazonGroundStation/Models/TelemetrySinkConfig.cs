using System;
using System.Text.Json.Serialization;
using AmazonGroundStation.Core.Models;

namespace AmazonGroundStation.Models;

public record TelemetrySinkConfig
{
    /// <summary>
    /// The type of telemetry sink.
    /// </summary>
    [JsonPropertyName("telemetrySinkType")]
    public string TelemetrySinkType { get; } = "KINESIS_DATA_STREAM";

    /// <summary>
    /// Exactly one member is set.
    /// </summary>
    [JsonPropertyName("telemetrySinkData")]
    public required TelemetrySinkData TelemetrySinkData
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
