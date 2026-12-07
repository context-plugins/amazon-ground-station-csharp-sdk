using AmazonGroundStation.Models;

namespace AmazonGroundStation.Requests.Agent;

/// <summary>
/// The inputs of the UpdateAgentStatus operation.
/// </summary>
public sealed record UpdateAgentStatusRequest
{
    /// <summary>
    /// UUID of agent to update.
    /// </summary>
    public required string AgentId { get; init; }

    public AgentRequestUpdateAgentStatus? Body { get; init; }
}
