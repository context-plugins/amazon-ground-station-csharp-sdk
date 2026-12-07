using System;
using System.Text.Json.Serialization;
using AmazonGroundStation.Core.Models;

namespace AmazonGroundStation.Models;

public record GetAgentTaskResponseUrlResponse
{
    /// <summary>
    /// UUID of the agent.
    /// </summary>
    [JsonPropertyName("agentId")]
    public required string AgentId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// GUID of the agent task.
    /// </summary>
    [JsonPropertyName("taskId")]
    public required string TaskId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Presigned URL for uploading agent task response logs.
    /// </summary>
    [JsonPropertyName("presignedLogUrl")]
    public required string PresignedLogUrl
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
