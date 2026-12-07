using System.Text.Json.Serialization;
using AmazonGroundStation.Core.Models;

namespace AmazonGroundStation.Models;

public record DataflowEndpointGroupIdResponse
{
    /// <summary>
    /// UUID of a dataflow endpoint group.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("dataflowEndpointGroupId")]
    public string? DataflowEndpointGroupId { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
