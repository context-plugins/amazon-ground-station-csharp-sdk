using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonGroundStation.Core.Extensions;
using AmazonGroundStation.Core.Models;

namespace AmazonGroundStation.Models;

public record ListDataflowEndpointGroupsResponse
{
    /// <summary>
    /// Next token returned in the response of a previous ListDataflowEndpointGroups call. Used to get the next page of results.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("nextToken")]
    public string? NextToken { get; init; }

    /// <summary>
    /// A list of dataflow endpoint groups.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("dataflowEndpointGroupList")]
    public IReadOnlyList<DataflowEndpointListItem>? DataflowEndpointGroupList { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ListDataflowEndpointGroupsResponse? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return NextToken.ValueEquals(other.NextToken)
            && DataflowEndpointGroupList.ValueEquals(other.DataflowEndpointGroupList)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(NextToken);
        hash.AddValue(DataflowEndpointGroupList);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
