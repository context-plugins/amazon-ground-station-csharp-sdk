using System;
using System.Text.Json.Serialization;
using AmazonGroundStation.Core.Models;

namespace AmazonGroundStation.Models;

public record DataflowEndpointConfig
{
    /// <summary>
    /// Name of a dataflow endpoint.
    /// </summary>
    [JsonPropertyName("dataflowEndpointName")]
    public required string DataflowEndpointName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Region of a dataflow endpoint.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("dataflowEndpointRegion")]
    public string? DataflowEndpointRegion { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
