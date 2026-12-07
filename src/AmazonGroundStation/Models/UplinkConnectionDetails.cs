using System;
using System.Text.Json.Serialization;
using AmazonGroundStation.Core.Models;

namespace AmazonGroundStation.Models;

public record UplinkConnectionDetails
{
    [JsonPropertyName("ingressAddressAndPort")]
    public required ConnectionDetails IngressAddressAndPort
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("agentIpAndPortAddress")]
    public required RangedConnectionDetails AgentIpAndPortAddress
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
