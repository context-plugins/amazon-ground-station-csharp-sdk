using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonGroundStation.Core.Extensions;
using AmazonGroundStation.Core.Models;
using AmazonGroundStation.Models.Enums;

namespace AmazonGroundStation.Models;

public record AzElSegments
{
    /// <summary>
    /// The unit of measure for azimuth and elevation angles. All angles in all segments must use the same unit.
    /// </summary>
    [JsonPropertyName("angleUnit")]
    public required AngleUnit AngleUnit
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// List of azimuth elevation segments. Must contain between 1 and 100 segments. Segments must be in chronological order with no overlaps.
    /// </summary>
    [JsonPropertyName("azElSegmentList")]
    public required IReadOnlyList<AzElSegment> AzElSegmentList
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(AzElSegments? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return AngleUnit.ValueEquals(other.AngleUnit)
            && AzElSegmentList.ValueEquals(other.AzElSegmentList)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(AngleUnit);
        hash.AddValue(AzElSegmentList);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
