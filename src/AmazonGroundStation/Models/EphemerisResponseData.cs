using System;
using System.Text.Json.Serialization;
using AmazonGroundStation.Core.Models;
using AmazonGroundStation.Models.Enums;

namespace AmazonGroundStation.Models;

public record EphemerisResponseData
{
    /// <summary>
    /// Unique identifier of the ephemeris. Appears only for custom ephemerides.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ephemerisId")]
    public string? EphemerisId { get; init; }

    /// <summary>
    /// Type of ephemeris.
    /// </summary>
    [JsonPropertyName("ephemerisType")]
    public required EphemerisType EphemerisType
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
