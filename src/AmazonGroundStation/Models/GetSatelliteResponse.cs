using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonGroundStation.Core.Extensions;
using AmazonGroundStation.Core.Models;

namespace AmazonGroundStation.Models;

public record GetSatelliteResponse
{
    /// <summary>
    /// UUID of a satellite.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("satelliteId")]
    public string? SatelliteId { get; init; }

    /// <summary>
    /// ARN of a satellite.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("satelliteArn")]
    public string? SatelliteArn { get; init; }

    /// <summary>
    /// NORAD satellite ID number.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("noradSatelliteID")]
    public int? NoradSatelliteId { get; init; }

    /// <summary>
    /// A list of ground stations to which the satellite is on-boarded.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("groundStations")]
    public IReadOnlyList<string>? GroundStations { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("currentEphemeris")]
    public EphemerisMetaData? CurrentEphemeris { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(GetSatelliteResponse? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return SatelliteId.ValueEquals(other.SatelliteId)
            && SatelliteArn.ValueEquals(other.SatelliteArn)
            && NoradSatelliteId.ValueEquals(other.NoradSatelliteId)
            && GroundStations.ValueEquals(other.GroundStations)
            && CurrentEphemeris.ValueEquals(other.CurrentEphemeris)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(SatelliteId);
        hash.AddValue(SatelliteArn);
        hash.AddValue(NoradSatelliteId);
        hash.AddValue(GroundStations);
        hash.AddValue(CurrentEphemeris);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
