using System;
using System.Text.Json.Serialization;
using AmazonGroundStation.Core.Models;

namespace AmazonGroundStation.Models;

public record UplinkEchoConfig
{
    /// <summary>
    /// Whether or not an uplink Config is enabled.
    /// </summary>
    [JsonPropertyName("enabled")]
    public required bool Enabled { get; init; }

    /// <summary>
    /// ARN of an uplink Config.
    /// </summary>
    [JsonPropertyName("antennaUplinkConfigArn")]
    public required string AntennaUplinkConfigArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
