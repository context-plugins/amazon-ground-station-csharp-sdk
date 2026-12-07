using System;
using System.Text.Json.Serialization;
using AmazonGroundStation.Core.Models;

namespace AmazonGroundStation.Models;

public record AntennaListItem
{
    /// <summary>
    /// Name of the ground station the antenna is associated with.
    /// </summary>
    [JsonPropertyName("groundStationName")]
    public required string GroundStationName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Name of the antenna.
    /// </summary>
    [JsonPropertyName("antennaName")]
    public required string AntennaName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Region of the antenna.
    /// </summary>
    [JsonPropertyName("region")]
    public required string Region
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
