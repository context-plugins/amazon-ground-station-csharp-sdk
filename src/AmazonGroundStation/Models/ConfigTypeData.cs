using System.Text.Json.Serialization;
using AmazonGroundStation.Core.Models;

namespace AmazonGroundStation.Models;

/// <summary>
/// Exactly one member is set.
/// </summary>
public record ConfigTypeData
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("antennaDownlinkConfig")]
    public AntennaDownlinkConfig? AntennaDownlinkConfig { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("trackingConfig")]
    public TrackingConfig? TrackingConfig { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("dataflowEndpointConfig")]
    public DataflowEndpointConfig? DataflowEndpointConfig { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("antennaDownlinkDemodDecodeConfig")]
    public AntennaDownlinkDemodDecodeConfig? AntennaDownlinkDemodDecodeConfig { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("antennaUplinkConfig")]
    public AntennaUplinkConfig? AntennaUplinkConfig { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("uplinkEchoConfig")]
    public UplinkEchoConfig? UplinkEchoConfig { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("s3RecordingConfig")]
    public S3RecordingConfig? S3RecordingConfig { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("telemetrySinkConfig")]
    public TelemetrySinkConfig? TelemetrySinkConfig { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
