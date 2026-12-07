using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonGroundStation.Core.Extensions;
using AmazonGroundStation.Core.Models;

namespace AmazonGroundStation.Models;

public record MissionprofileRequestUpdateMissionProfile
{
    /// <summary>
    /// Name of a mission profile.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("name")]
    public string? Name { get; init; }

    /// <summary>
    /// Amount of time after a contact ends that you'd like to receive a Ground Station Contact State Change event indicating the pass has finished.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("contactPrePassDurationSeconds")]
    public int? ContactPrePassDurationSeconds { get; init; }

    /// <summary>
    /// Amount of time after a contact ends that you'd like to receive a Ground Station Contact State Change event indicating the pass has finished.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("contactPostPassDurationSeconds")]
    public int? ContactPostPassDurationSeconds { get; init; }

    /// <summary>
    /// Smallest amount of time in seconds that you'd like to see for an available contact. AWS Ground Station will not present you with contacts shorter than this duration.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("minimumViableContactDurationSeconds")]
    public int? MinimumViableContactDurationSeconds { get; init; }

    /// <summary>
    /// A list of lists of ARNs. Each list of ARNs is an edge, with a from Config and a to Config.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("dataflowEdges")]
    public IReadOnlyList<IReadOnlyList<string>>? DataflowEdges { get; init; }

    /// <summary>
    /// ARN of a tracking Config.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("trackingConfigArn")]
    public string? TrackingConfigArn { get; init; }

    /// <summary>
    /// ARN of a telemetry sink Config.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("telemetrySinkConfigArn")]
    public string? TelemetrySinkConfigArn { get; init; }

    /// <summary>
    /// Exactly one member is set.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("streamsKmsKey")]
    public KmsKey? StreamsKmsKey { get; init; }

    /// <summary>
    /// Role to use for encrypting streams with KMS key.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("streamsKmsRole")]
    public string? StreamsKmsRole { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(MissionprofileRequestUpdateMissionProfile? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Name.ValueEquals(other.Name)
            && ContactPrePassDurationSeconds.ValueEquals(other.ContactPrePassDurationSeconds)
            && ContactPostPassDurationSeconds.ValueEquals(other.ContactPostPassDurationSeconds)
            && MinimumViableContactDurationSeconds.ValueEquals(other.MinimumViableContactDurationSeconds)
            && DataflowEdges.ValueEquals(other.DataflowEdges)
            && TrackingConfigArn.ValueEquals(other.TrackingConfigArn)
            && TelemetrySinkConfigArn.ValueEquals(other.TelemetrySinkConfigArn)
            && StreamsKmsKey.ValueEquals(other.StreamsKmsKey)
            && StreamsKmsRole.ValueEquals(other.StreamsKmsRole)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Name);
        hash.AddValue(ContactPrePassDurationSeconds);
        hash.AddValue(ContactPostPassDurationSeconds);
        hash.AddValue(MinimumViableContactDurationSeconds);
        hash.AddValue(DataflowEdges);
        hash.AddValue(TrackingConfigArn);
        hash.AddValue(TelemetrySinkConfigArn);
        hash.AddValue(StreamsKmsKey);
        hash.AddValue(StreamsKmsRole);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
