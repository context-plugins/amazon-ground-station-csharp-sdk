using System.Text.Json.Serialization;
using AmazonGroundStation.Core.Models;

namespace AmazonGroundStation.Models;

/// <summary>
/// Exactly one member is set.
/// </summary>
public record CreateEndpointDetails
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("uplinkAwsGroundStationAgentEndpoint")]
    public UplinkAwsGroundStationAgentEndpoint? UplinkAwsGroundStationAgentEndpoint { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("downlinkAwsGroundStationAgentEndpoint")]
    public DownlinkAwsGroundStationAgentEndpoint? DownlinkAwsGroundStationAgentEndpoint { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
