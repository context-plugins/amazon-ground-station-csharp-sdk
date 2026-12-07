using System;
using System.Text.Json.Serialization;
using AmazonGroundStation.Core.Models;
using AmazonGroundStation.Models.Enums;

namespace AmazonGroundStation.Models;

public record DownlinkAwsGroundStationAgentEndpointDetails
{
    /// <summary>
    /// Downlink dataflow endpoint name
    /// </summary>
    [JsonPropertyName("name")]
    public required string Name
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Exactly one member is set.
    /// </summary>
    [JsonPropertyName("dataflowDetails")]
    public required DownlinkDataflowDetails DataflowDetails
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Status of the agent associated with the downlink dataflow endpoint
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("agentStatus")]
    public AgentStatusDownlinkAwsGroundStationAgentEndpointDetails? AgentStatus { get; init; }

    /// <summary>
    /// Health audit results for the downlink dataflow endpoint
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("auditResults")]
    public AuditResultsDownlinkAwsGroundStationAgentEndpointDetails? AuditResults { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
