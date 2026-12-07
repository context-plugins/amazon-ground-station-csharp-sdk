using System;
using System.Text.Json.Serialization;
using AmazonGroundStation.Core.Models;

namespace AmazonGroundStation.Models;

public record TleProgramTrackSettings
{
    /// <summary>
    /// Unique identifier of the TLE ephemeris.
    /// </summary>
    [JsonPropertyName("ephemerisId")]
    public required string EphemerisId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
