using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonGroundStation.Core.Extensions;
using AmazonGroundStation.Core.Models;

namespace AmazonGroundStation.Models;

public record AgentRequestUpdateAgentStatus
{
    /// <summary>
    /// GUID of agent task.
    /// </summary>
    [JsonPropertyName("taskId")]
    public required string TaskId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("aggregateStatus")]
    public required AggregateStatus AggregateStatus
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// List of component statuses for agent.
    /// </summary>
    [JsonPropertyName("componentStatuses")]
    public required IReadOnlyList<ComponentStatusData> ComponentStatuses
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(AgentRequestUpdateAgentStatus? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return TaskId.ValueEquals(other.TaskId)
            && AggregateStatus.ValueEquals(other.AggregateStatus)
            && ComponentStatuses.ValueEquals(other.ComponentStatuses)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(TaskId);
        hash.AddValue(AggregateStatus);
        hash.AddValue(ComponentStatuses);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
