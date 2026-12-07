using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonGroundStation.Core.Extensions;
using AmazonGroundStation.Core.Models;

namespace AmazonGroundStation.Models;

public record MissionprofileRequest
{
    /// <summary>
    /// Name of a mission profile.
    /// </summary>
    [JsonPropertyName("name")]
    public required string Name
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Amount of time prior to contact start you'd like to receive a Ground Station Contact State Change event indicating an upcoming pass.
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
    [JsonPropertyName("minimumViableContactDurationSeconds")]
    public required int MinimumViableContactDurationSeconds { get; init; }

    /// <summary>
    /// A list of lists of ARNs. Each list of ARNs is an edge, with a from Config and a to Config.
    /// </summary>
    [JsonPropertyName("dataflowEdges")]
    public required IReadOnlyList<IReadOnlyList<string>> DataflowEdges
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// ARN of a tracking Config.
    /// </summary>
    [JsonPropertyName("trackingConfigArn")]
    public required string TrackingConfigArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// ARN of a telemetry sink Config.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("telemetrySinkConfigArn")]
    public string? TelemetrySinkConfigArn { get; init; }

    /// <summary>
    /// Tags assigned to a mission profile.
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

    public virtual bool Equals(MissionprofileRequest? other)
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
            && Tags.ValueEquals(other.Tags)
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
        hash.AddValue(Tags);
        hash.AddValue(StreamsKmsKey);
        hash.AddValue(StreamsKmsRole);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
