using System;
using System.Text.Json.Serialization;
using AmazonGroundStation.Core.Models;
using AmazonGroundStation.Models.Enums;

namespace AmazonGroundStation.Models;

public record EphemerisMetaData
{
    /// <summary>
    /// The EphemerisSource that generated a given ephemeris.
    /// </summary>
    [JsonPropertyName("source")]
    public required SourceAwsGroundStationSatelliteApi Source
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// UUID of a customer-provided ephemeris. This field is not populated for default ephemerides from Space Track.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ephemerisId")]
    public string? EphemerisId { get; init; }

    /// <summary>
    /// The epoch of a default, ephemeris from Space Track in UTC. This field is not populated for customer-provided ephemerides.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("epoch")]
    public string? Epoch { get; init; }

    /// <summary>
    /// A name string associated with the ephemeris. Used as a human-readable identifier for the ephemeris. A name is only returned for customer-provider ephemerides that have a name associated.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("name")]
    public string? Name { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
