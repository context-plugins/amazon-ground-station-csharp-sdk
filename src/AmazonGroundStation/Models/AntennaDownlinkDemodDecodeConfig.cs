using System;
using System.Text.Json.Serialization;
using AmazonGroundStation.Core.Models;

namespace AmazonGroundStation.Models;

public record AntennaDownlinkDemodDecodeConfig
{
    [JsonPropertyName("spectrumConfig")]
    public required SpectrumConfig SpectrumConfig
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("demodulationConfig")]
    public required DemodulationConfig DemodulationConfig
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("decodeConfig")]
    public required DecodeConfig DecodeConfig
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
