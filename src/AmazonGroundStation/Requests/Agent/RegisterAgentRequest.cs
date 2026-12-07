using AmazonGroundStation.Models;

namespace AmazonGroundStation.Requests.Agent;

/// <summary>
/// The inputs of the RegisterAgent operation.
/// </summary>
public sealed record RegisterAgentRequest
{
    public AgentRequest? Body { get; init; }
}
