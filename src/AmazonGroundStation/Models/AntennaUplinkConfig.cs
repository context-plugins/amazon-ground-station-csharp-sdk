using System;
using System.Text.Json.Serialization;
using AmazonGroundStation.Core.Models;

namespace AmazonGroundStation.Models;

public record AntennaUplinkConfig
{
    /// <summary>
    /// Whether or not uplink transmit is disabled.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("transmitDisabled")]
    public bool? TransmitDisabled { get; init; }

    [JsonPropertyName("spectrumConfig")]
    public required UplinkSpectrumConfig SpectrumConfig
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("targetEirp")]
    public required Eirp TargetEirp
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
