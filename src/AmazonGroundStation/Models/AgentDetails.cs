using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonGroundStation.Core.Extensions;
using AmazonGroundStation.Core.Models;

namespace AmazonGroundStation.Models;

public record AgentDetails
{
    /// <summary>
    /// Current agent version.
    /// </summary>
    [JsonPropertyName("agentVersion")]
    public required string AgentVersion
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// ID of EC2 instance agent is running on.
    /// </summary>
    [JsonPropertyName("instanceId")]
    public required string InstanceId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Type of EC2 instance agent is running on.
    /// </summary>
    [JsonPropertyName("instanceType")]
    public required string InstanceType
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// This field should not be used. Use agentCpuCores instead. List of CPU cores reserved for processes other than the agent running on the EC2 instance.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("reservedCpuCores")]
    public IReadOnlyList<int>? ReservedCpuCores { get; init; }

    /// <summary>
    /// List of CPU cores reserved for the agent.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("agentCpuCores")]
    public IReadOnlyList<int>? AgentCpuCores { get; init; }

    /// <summary>
    /// List of versions being used by agent components.
    /// </summary>
    [JsonPropertyName("componentVersions")]
    public required IReadOnlyList<ComponentVersion> ComponentVersions
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(AgentDetails? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return AgentVersion.ValueEquals(other.AgentVersion)
            && InstanceId.ValueEquals(other.InstanceId)
            && InstanceType.ValueEquals(other.InstanceType)
            && ReservedCpuCores.ValueEquals(other.ReservedCpuCores)
            && AgentCpuCores.ValueEquals(other.AgentCpuCores)
            && ComponentVersions.ValueEquals(other.ComponentVersions)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(AgentVersion);
        hash.AddValue(InstanceId);
        hash.AddValue(InstanceType);
        hash.AddValue(ReservedCpuCores);
        hash.AddValue(AgentCpuCores);
        hash.AddValue(ComponentVersions);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
