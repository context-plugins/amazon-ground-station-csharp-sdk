using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonGroundStation.Core.Extensions;
using AmazonGroundStation.Core.Models;
using AmazonGroundStation.Models.Enums;

namespace AmazonGroundStation.Models;

public record ContactsRequest
{
    /// <summary>
    /// Maximum number of contacts returned.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("maxResults")]
    public int? MaxResults { get; init; }

    /// <summary>
    /// Next token returned in the request of a previous ListContacts call. Used to get the next page of results.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("nextToken")]
    public string? NextToken { get; init; }

    /// <summary>
    /// Status of a contact reservation.
    /// </summary>
    [JsonPropertyName("statusList")]
    public required IReadOnlyList<StatusList> StatusList
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Start time of a contact in UTC.
    /// </summary>
    [JsonPropertyName("startTime")]
    public required string StartTime
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// End time of a contact in UTC.
    /// </summary>
    [JsonPropertyName("endTime")]
    public required string EndTime
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Name of a ground station.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("groundStation")]
    public string? GroundStation { get; init; }

    /// <summary>
    /// ARN of a satellite.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("satelliteArn")]
    public string? SatelliteArn { get; init; }

    /// <summary>
    /// ARN of a mission profile.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("missionProfileArn")]
    public string? MissionProfileArn { get; init; }

    /// <summary>
    /// Exactly one member is set.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ephemeris")]
    public EphemerisFilter? Ephemeris { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ContactsRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return MaxResults.ValueEquals(other.MaxResults)
            && NextToken.ValueEquals(other.NextToken)
            && StatusList.ValueEquals(other.StatusList)
            && StartTime.ValueEquals(other.StartTime)
            && EndTime.ValueEquals(other.EndTime)
            && GroundStation.ValueEquals(other.GroundStation)
            && SatelliteArn.ValueEquals(other.SatelliteArn)
            && MissionProfileArn.ValueEquals(other.MissionProfileArn)
            && Ephemeris.ValueEquals(other.Ephemeris)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(MaxResults);
        hash.AddValue(NextToken);
        hash.AddValue(StatusList);
        hash.AddValue(StartTime);
        hash.AddValue(EndTime);
        hash.AddValue(GroundStation);
        hash.AddValue(SatelliteArn);
        hash.AddValue(MissionProfileArn);
        hash.AddValue(Ephemeris);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
