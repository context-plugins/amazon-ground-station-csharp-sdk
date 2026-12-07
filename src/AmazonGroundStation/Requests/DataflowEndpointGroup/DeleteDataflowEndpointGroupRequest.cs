namespace AmazonGroundStation.Requests.DataflowEndpointGroup;

/// <summary>
/// The inputs of the DeleteDataflowEndpointGroup operation.
/// </summary>
public sealed record DeleteDataflowEndpointGroupRequest
{
    /// <summary>
    /// UUID of a dataflow endpoint group.
    /// </summary>
    public required string DataflowEndpointGroupId { get; init; }
}
