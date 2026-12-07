namespace AmazonGroundStation.Requests.Operations;

/// <summary>
/// The inputs of the GetAgentTaskResponseUrl operation.
/// </summary>
public sealed record GetAgentTaskResponseUrlRequest
{
    /// <summary>
    /// UUID of agent requesting the response URL.
    /// </summary>
    public required string AgentId { get; init; }

    /// <summary>
    /// GUID of the agent task for which the response URL is being requested.
    /// </summary>
    public required string TaskId { get; init; }
}
