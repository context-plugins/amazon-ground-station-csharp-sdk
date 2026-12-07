using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonGroundStation.Core.Extensions;
using AmazonGroundStation.Core.Models;

namespace AmazonGroundStation.Models;

public record GetDataflowEndpointGroupResponse
{
    /// <summary>
    /// UUID of a dataflow endpoint group.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("dataflowEndpointGroupId")]
    public string? DataflowEndpointGroupId { get; init; }

    /// <summary>
    /// ARN of a dataflow endpoint group.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("dataflowEndpointGroupArn")]
    public string? DataflowEndpointGroupArn { get; init; }

    /// <summary>
    /// Details of a dataflow endpoint.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("endpointsDetails")]
    public IReadOnlyList<EndpointDetails>? EndpointsDetails { get; init; }

    /// <summary>
    /// Tags assigned to a dataflow endpoint group.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("tags")]
    public IReadOnlyDictionary<string, string>? Tags
    {
        get;
        init => field = value?.ToOrdinalDictionary();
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

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(GetDataflowEndpointGroupResponse? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return DataflowEndpointGroupId.ValueEquals(other.DataflowEndpointGroupId)
            && DataflowEndpointGroupArn.ValueEquals(other.DataflowEndpointGroupArn)
            && EndpointsDetails.ValueEquals(other.EndpointsDetails)
            && Tags.ValueEquals(other.Tags)
            && ContactPrePassDurationSeconds.ValueEquals(other.ContactPrePassDurationSeconds)
            && ContactPostPassDurationSeconds.ValueEquals(other.ContactPostPassDurationSeconds)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(DataflowEndpointGroupId);
        hash.AddValue(DataflowEndpointGroupArn);
        hash.AddValue(EndpointsDetails);
        hash.AddValue(Tags);
        hash.AddValue(ContactPrePassDurationSeconds);
        hash.AddValue(ContactPostPassDurationSeconds);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
