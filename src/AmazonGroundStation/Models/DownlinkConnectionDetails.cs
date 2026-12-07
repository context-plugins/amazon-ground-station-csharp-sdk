using System;
using System.Text.Json.Serialization;
using AmazonGroundStation.Core.Models;

namespace AmazonGroundStation.Models;

public record DownlinkConnectionDetails
{
    [JsonPropertyName("agentIpAndPortAddress")]
    public required RangedConnectionDetails AgentIpAndPortAddress
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("egressAddressAndPort")]
    public required ConnectionDetails EgressAddressAndPort
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
