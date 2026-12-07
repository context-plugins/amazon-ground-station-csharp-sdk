using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonGroundStation.Core.Extensions;
using AmazonGroundStation.Core.Models;
using AmazonGroundStation.Models.Enums;

namespace AmazonGroundStation.Models;

public record DescribeEphemerisResponse
{
    /// <summary>
    /// The AWS Ground Station ephemeris ID.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ephemerisId")]
    public string? EphemerisId { get; init; }

    /// <summary>
    /// The AWS Ground Station satellite ID associated with ephemeris.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("satelliteId")]
    public string? SatelliteId { get; init; }

    /// <summary>
    /// The status of the ephemeris.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("status")]
    public StatusAwsGroundStationEphemeridesApi? Status { get; init; }

    /// <summary>
    /// A priority score that determines which ephemeris to use when multiple ephemerides overlap. Higher numbers take precedence. The default is 1. Must be 1 or greater.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("priority")]
    public int? Priority { get; init; }

    /// <summary>
    /// The time the ephemeris was uploaded in UTC.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("creationTime")]
    public string? CreationTime { get; init; }

    /// <summary>
    /// Whether or not the ephemeris is enabled.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("enabled")]
    public bool? Enabled { get; init; }

    /// <summary>
    /// A name that you can use to identify the ephemeris.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("name")]
    public string? Name { get; init; }

    /// <summary>
    /// Tags assigned to an ephemeris.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("tags")]
    public IReadOnlyDictionary<string, string>? Tags
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    /// <summary>
    /// Exactly one member is set.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("suppliedData")]
    public EphemerisTypeDescription? SuppliedData { get; init; }

    /// <summary>
    /// Reason that an ephemeris failed validation. Appears only when the status is INVALID.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("invalidReason")]
    public InvalidReason? InvalidReason { get; init; }

    /// <summary>
    /// Detailed error information for ephemerides with INVALID status. Provides specific error codes and messages to help diagnose validation failures.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("errorReasons")]
    public IReadOnlyList<EphemerisErrorReason>? ErrorReasons { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(DescribeEphemerisResponse? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return EphemerisId.ValueEquals(other.EphemerisId)
            && SatelliteId.ValueEquals(other.SatelliteId)
            && Status.ValueEquals(other.Status)
            && Priority.ValueEquals(other.Priority)
            && CreationTime.ValueEquals(other.CreationTime)
            && Enabled.ValueEquals(other.Enabled)
            && Name.ValueEquals(other.Name)
            && Tags.ValueEquals(other.Tags)
            && SuppliedData.ValueEquals(other.SuppliedData)
            && InvalidReason.ValueEquals(other.InvalidReason)
            && ErrorReasons.ValueEquals(other.ErrorReasons)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(EphemerisId);
        hash.AddValue(SatelliteId);
        hash.AddValue(Status);
        hash.AddValue(Priority);
        hash.AddValue(CreationTime);
        hash.AddValue(Enabled);
        hash.AddValue(Name);
        hash.AddValue(Tags);
        hash.AddValue(SuppliedData);
        hash.AddValue(InvalidReason);
        hash.AddValue(ErrorReasons);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
