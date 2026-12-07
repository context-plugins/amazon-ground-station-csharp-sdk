namespace AmazonGroundStation.Requests.DataflowEndpointGroup;

/// <summary>
/// The inputs of the GetDataflowEndpointGroup operation.
/// </summary>
public sealed record GetDataflowEndpointGroupRequest
{
    /// <summary>
    /// UUID of a dataflow endpoint group.
    /// </summary>
    public required string DataflowEndpointGroupId { get; init; }
}
