using System;
using System.Text.Json.Serialization;
using AmazonGroundStation.Core.Models;
using AmazonGroundStation.Models.Enums;

namespace AmazonGroundStation.Models;

public record ComponentStatusData
{
    /// <summary>
    /// The Component type.
    /// </summary>
    [JsonPropertyName("componentType")]
    public required string ComponentType
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Capability ARN of the component.
    /// </summary>
    [JsonPropertyName("capabilityArn")]
    public required string CapabilityArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Component status.
    /// </summary>
    [JsonPropertyName("status")]
    public required StatusComponentStatusData Status
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Bytes sent by the component.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("bytesSent")]
    public int? BytesSent { get; init; }

    /// <summary>
    /// Bytes received by the component.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("bytesReceived")]
    public int? BytesReceived { get; init; }

    /// <summary>
    /// Packets dropped by component.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("packetsDropped")]
    public int? PacketsDropped { get; init; }

    /// <summary>
    /// Dataflow UUID associated with the component.
    /// </summary>
    [JsonPropertyName("dataflowId")]
    public required string DataflowId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
