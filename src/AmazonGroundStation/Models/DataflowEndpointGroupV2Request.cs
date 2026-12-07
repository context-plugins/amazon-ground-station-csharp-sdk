using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonGroundStation.Core.Extensions;
using AmazonGroundStation.Core.Models;

namespace AmazonGroundStation.Models;

public record DataflowEndpointGroupV2Request
{
    /// <summary>
    /// Dataflow endpoint group's endpoint definitions
    /// </summary>
    [JsonPropertyName("endpoints")]
    public required IReadOnlyList<CreateEndpointDetails> Endpoints
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Amount of time, in seconds, before a contact starts that the Ground Station Dataflow Endpoint Group will be in a PREPASS state. A Ground Station Dataflow Endpoint Group State Change event will be emitted when the Dataflow Endpoint Group enters and exits the PREPASS state.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("contactPrePassDurationSeconds")]
    public int? ContactPrePassDurationSeconds { get; init; }

    /// <summary>
    /// Amount of time, in seconds, after a contact ends that the Ground Station Dataflow Endpoint Group will be in a POSTPASS state. A Ground Station Dataflow Endpoint Group State Change event will be emitted when the Dataflow Endpoint Group enters and exits the POSTPASS state.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("contactPostPassDurationSeconds")]
    public int? ContactPostPassDurationSeconds { get; init; }

    /// <summary>
    /// Tags of a V2 dataflow endpoint group.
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

    public virtual bool Equals(DataflowEndpointGroupV2Request? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Endpoints.ValueEquals(other.Endpoints)
            && ContactPrePassDurationSeconds.ValueEquals(other.ContactPrePassDurationSeconds)
            && ContactPostPassDurationSeconds.ValueEquals(other.ContactPostPassDurationSeconds)
            && Tags.ValueEquals(other.Tags)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Endpoints);
        hash.AddValue(ContactPrePassDurationSeconds);
        hash.AddValue(ContactPostPassDurationSeconds);
        hash.AddValue(Tags);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
