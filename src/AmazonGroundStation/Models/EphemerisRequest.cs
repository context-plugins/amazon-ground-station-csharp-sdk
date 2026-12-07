using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonGroundStation.Core.Extensions;
using AmazonGroundStation.Core.Models;

namespace AmazonGroundStation.Models;

public record EphemerisRequest
{
    /// <summary>
    /// The satellite ID that associates this ephemeris with a satellite in AWS Ground Station.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("satelliteId")]
    public string? SatelliteId { get; init; }

    /// <summary>
    /// Set to true to enable the ephemeris after validation. Set to false to keep it disabled.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("enabled")]
    public bool? Enabled { get; init; }

    /// <summary>
    /// A priority score that determines which ephemeris to use when multiple ephemerides overlap. Higher numbers take precedence. The default is 1. Must be 1 or greater.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("priority")]
    public int? Priority { get; init; }

    /// <summary>
    /// An overall expiration time for the ephemeris in UTC, after which it will become EXPIRED.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("expirationTime")]
    public string? ExpirationTime { get; init; }

    /// <summary>
    /// A name that you can use to identify the ephemeris.
    /// </summary>
    [JsonPropertyName("name")]
    public required string Name
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The ARN of the KMS key to use for encrypting the ephemeris.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("kmsKeyArn")]
    public string? KmsKeyArn { get; init; }

    /// <summary>
    /// Exactly one member is set.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ephemeris")]
    public EphemerisData? Ephemeris { get; init; }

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

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(EphemerisRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return SatelliteId.ValueEquals(other.SatelliteId)
            && Enabled.ValueEquals(other.Enabled)
            && Priority.ValueEquals(other.Priority)
            && ExpirationTime.ValueEquals(other.ExpirationTime)
            && Name.ValueEquals(other.Name)
            && KmsKeyArn.ValueEquals(other.KmsKeyArn)
            && Ephemeris.ValueEquals(other.Ephemeris)
            && Tags.ValueEquals(other.Tags)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(SatelliteId);
        hash.AddValue(Enabled);
        hash.AddValue(Priority);
        hash.AddValue(ExpirationTime);
        hash.AddValue(Name);
        hash.AddValue(KmsKeyArn);
        hash.AddValue(Ephemeris);
        hash.AddValue(Tags);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
