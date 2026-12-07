using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonGroundStation.Core.Extensions;
using AmazonGroundStation.Core.Models;
using AmazonGroundStation.Models.Enums;

namespace AmazonGroundStation.Models;

public record EphemeridesRequest
{
    /// <summary>
    /// The AWS Ground Station satellite ID to list ephemeris for.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("satelliteId")]
    public string? SatelliteId { get; init; }

    /// <summary>
    /// Filter ephemerides by type. If not specified, all ephemeris types will be returned.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ephemerisType")]
    public EphemerisTypeEphemeridesRequest? EphemerisType { get; init; }

    /// <summary>
    /// The start time for the list operation in UTC. Returns ephemerides with expiration times within your specified time range.
    /// </summary>
    [JsonPropertyName("startTime")]
    public required string StartTime
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The end time for the list operation in UTC. Returns ephemerides with expiration times within your specified time range.
    /// </summary>
    [JsonPropertyName("endTime")]
    public required string EndTime
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The list of ephemeris status to return.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("statusList")]
    public IReadOnlyList<StatusListAwsGroundStationEphemeridesApi>? StatusList { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(EphemeridesRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return SatelliteId.ValueEquals(other.SatelliteId)
            && EphemerisType.ValueEquals(other.EphemerisType)
            && StartTime.ValueEquals(other.StartTime)
            && EndTime.ValueEquals(other.EndTime)
            && StatusList.ValueEquals(other.StatusList)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(SatelliteId);
        hash.AddValue(EphemerisType);
        hash.AddValue(StartTime);
        hash.AddValue(EndTime);
        hash.AddValue(StatusList);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
