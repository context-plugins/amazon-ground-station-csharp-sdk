using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonGroundStation.Core.Extensions;
using AmazonGroundStation.Core.Models;

namespace AmazonGroundStation.Models;

public record ContactRequest
{
    /// <summary>
    /// ARN of a mission profile.
    /// </summary>
    [JsonPropertyName("missionProfileArn")]
    public required string MissionProfileArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// ARN of a satellite
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("satelliteArn")]
    public string? SatelliteArn { get; init; }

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
    [JsonPropertyName("groundStation")]
    public required string GroundStation
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Tags assigned to a contact.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("tags")]
    public IReadOnlyDictionary<string, string>? Tags
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("trackingOverrides")]
    public TrackingOverrides? TrackingOverrides { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ContactRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return MissionProfileArn.ValueEquals(other.MissionProfileArn)
            && SatelliteArn.ValueEquals(other.SatelliteArn)
            && StartTime.ValueEquals(other.StartTime)
            && EndTime.ValueEquals(other.EndTime)
            && GroundStation.ValueEquals(other.GroundStation)
            && Tags.ValueEquals(other.Tags)
            && TrackingOverrides.ValueEquals(other.TrackingOverrides)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(MissionProfileArn);
        hash.AddValue(SatelliteArn);
        hash.AddValue(StartTime);
        hash.AddValue(EndTime);
        hash.AddValue(GroundStation);
        hash.AddValue(Tags);
        hash.AddValue(TrackingOverrides);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
