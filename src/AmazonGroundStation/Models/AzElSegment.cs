using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonGroundStation.Core.Extensions;
using AmazonGroundStation.Core.Models;

namespace AmazonGroundStation.Models;

public record AzElSegment
{
    /// <summary>
    /// The reference time for this segment in ISO 8601 format in Coordinated Universal Time (UTC). All time values within the segment's AzElSegment$azElList are specified as offsets in atomic seconds from this reference epoch. Example: 2024-01-15T12:00:00.000Z
    /// </summary>
    [JsonPropertyName("referenceEpoch")]
    public required string ReferenceEpoch
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("validTimeRange")]
    public required Iso8601TimeRange ValidTimeRange
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// List of time-tagged azimuth elevation data points. Must contain at least five points to support 4th order Lagrange interpolation. Points must be in chronological order with no duplicates.
    /// </summary>
    [JsonPropertyName("azElList")]
    public required IReadOnlyList<TimeAzEl> AzElList
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(AzElSegment? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return ReferenceEpoch.ValueEquals(other.ReferenceEpoch)
            && ValidTimeRange.ValueEquals(other.ValidTimeRange)
            && AzElList.ValueEquals(other.AzElList)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(ReferenceEpoch);
        hash.AddValue(ValidTimeRange);
        hash.AddValue(AzElList);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
