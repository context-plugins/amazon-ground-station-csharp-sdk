using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonGroundStation.Core.Extensions;
using AmazonGroundStation.Core.Models;
using AmazonGroundStation.Models.Enums;

namespace AmazonGroundStation.Models;

public record DescribeContactVersionResponse
{
    /// <summary>
    /// UUID of a contact.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("contactId")]
    public string? ContactId { get; init; }

    /// <summary>
    /// ARN of the contact's mission profile.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("missionProfileArn")]
    public string? MissionProfileArn { get; init; }

    /// <summary>
    /// ARN of a satellite.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("satelliteArn")]
    public string? SatelliteArn { get; init; }

    /// <summary>
    /// Start time of a contact in UTC.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("startTime")]
    public string? StartTime { get; init; }

    /// <summary>
    /// End time of a contact in UTC.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("endTime")]
    public string? EndTime { get; init; }

    /// <summary>
    /// Start time in UTC of the pre-pass period, at which you receive a CloudWatch event indicating an upcoming pass.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("prePassStartTime")]
    public string? PrePassStartTime { get; init; }

    /// <summary>
    /// End time in UTC of the post-pass period, at which you receive a CloudWatch event indicating the pass has finished.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("postPassEndTime")]
    public string? PostPassEndTime { get; init; }

    /// <summary>
    /// Ground station for a contact.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("groundStation")]
    public string? GroundStation { get; init; }

    /// <summary>
    /// Status of a contact.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("contactStatus")]
    public ContactStatus? ContactStatus { get; init; }

    /// <summary>
    /// Error message for a contact.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("errorMessage")]
    public string? ErrorMessage { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("maximumElevation")]
    public Elevation? MaximumElevation { get; init; }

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

    /// <summary>
    /// Region where the ReserveContact API was called to schedule this contact.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("region")]
    public string? Region { get; init; }

    /// <summary>
    /// List describing source and destination details for each dataflow edge.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("dataflowList")]
    public IReadOnlyList<DataflowDetail>? DataflowList { get; init; }

    /// <summary>
    /// Projected time in UTC your satellite will rise above the receive mask. This time is based on the satellite's current active ephemeris for future contacts and the ephemeris that was active during contact execution for completed contacts.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("visibilityStartTime")]
    public string? VisibilityStartTime { get; init; }

    /// <summary>
    /// Projected time in UTC your satellite will set below the receive mask. This time is based on the satellite's current active ephemeris for future contacts and the ephemeris that was active during contact execution for completed contacts.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("visibilityEndTime")]
    public string? VisibilityEndTime { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("trackingOverrides")]
    public TrackingOverrides? TrackingOverrides { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ephemeris")]
    public EphemerisResponseData? Ephemeris { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("version")]
    public ContactVersion? Version { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(DescribeContactVersionResponse? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return ContactId.ValueEquals(other.ContactId)
            && MissionProfileArn.ValueEquals(other.MissionProfileArn)
            && SatelliteArn.ValueEquals(other.SatelliteArn)
            && StartTime.ValueEquals(other.StartTime)
            && EndTime.ValueEquals(other.EndTime)
            && PrePassStartTime.ValueEquals(other.PrePassStartTime)
            && PostPassEndTime.ValueEquals(other.PostPassEndTime)
            && GroundStation.ValueEquals(other.GroundStation)
            && ContactStatus.ValueEquals(other.ContactStatus)
            && ErrorMessage.ValueEquals(other.ErrorMessage)
            && MaximumElevation.ValueEquals(other.MaximumElevation)
            && Tags.ValueEquals(other.Tags)
            && Region.ValueEquals(other.Region)
            && DataflowList.ValueEquals(other.DataflowList)
            && VisibilityStartTime.ValueEquals(other.VisibilityStartTime)
            && VisibilityEndTime.ValueEquals(other.VisibilityEndTime)
            && TrackingOverrides.ValueEquals(other.TrackingOverrides)
            && Ephemeris.ValueEquals(other.Ephemeris)
            && Version.ValueEquals(other.Version)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(ContactId);
        hash.AddValue(MissionProfileArn);
        hash.AddValue(SatelliteArn);
        hash.AddValue(StartTime);
        hash.AddValue(EndTime);
        hash.AddValue(PrePassStartTime);
        hash.AddValue(PostPassEndTime);
        hash.AddValue(GroundStation);
        hash.AddValue(ContactStatus);
        hash.AddValue(ErrorMessage);
        hash.AddValue(MaximumElevation);
        hash.AddValue(Tags);
        hash.AddValue(Region);
        hash.AddValue(DataflowList);
        hash.AddValue(VisibilityStartTime);
        hash.AddValue(VisibilityEndTime);
        hash.AddValue(TrackingOverrides);
        hash.AddValue(Ephemeris);
        hash.AddValue(Version);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
