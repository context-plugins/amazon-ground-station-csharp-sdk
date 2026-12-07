using AmazonGroundStation.Models;

namespace AmazonGroundStation.Requests.DataflowEndpointGroup;

/// <summary>
/// The inputs of the CreateDataflowEndpointGroup operation.
/// </summary>
public sealed record CreateDataflowEndpointGroupRequest
{
    public DataflowEndpointGroupRequest? Body { get; init; }
}
