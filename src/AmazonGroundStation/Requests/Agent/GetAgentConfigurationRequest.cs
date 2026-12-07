namespace AmazonGroundStation.Requests.Agent;

/// <summary>
/// The inputs of the GetAgentConfiguration operation.
/// </summary>
public sealed record GetAgentConfigurationRequest
{
    /// <summary>
    /// UUID of agent to get configuration information for.
    /// </summary>
    public required string AgentId { get; init; }
}
