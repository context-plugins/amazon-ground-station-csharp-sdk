using System;
using System.Text.Json.Serialization;
using AmazonGroundStation.Core.Models;

namespace AmazonGroundStation.Models;

public record AzElEphemeris
{
    /// <summary>
    /// The ground station name for which you're providing azimuth elevation data. This ephemeris is specific to this ground station and can't be used at other locations.
    /// </summary>
    [JsonPropertyName("groundStation")]
    public required string GroundStation
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Exactly one member is set.
    /// </summary>
    [JsonPropertyName("data")]
    public required AzElSegmentsData Data
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
