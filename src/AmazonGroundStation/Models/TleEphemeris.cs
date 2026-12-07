using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonGroundStation.Core.Extensions;
using AmazonGroundStation.Core.Models;

namespace AmazonGroundStation.Models;

public record TleEphemeris
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("s3Object")]
    public S3Object? S3Object { get; init; }

    /// <summary>
    /// TLE data that you provide directly instead of using an Amazon S3 object.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("tleData")]
    public IReadOnlyList<TleData>? TleData { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(TleEphemeris? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return S3Object.ValueEquals(other.S3Object)
            && TleData.ValueEquals(other.TleData)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(S3Object);
        hash.AddValue(TleData);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
