using AmazonGroundStation.Models;

namespace AmazonGroundStation.Requests.Operations;

/// <summary>
/// The inputs of the CreateDataflowEndpointGroupV2 operation.
/// </summary>
public sealed record CreateDataflowEndpointGroupV2Request
{
    public DataflowEndpointGroupV2Request? Body { get; init; }
}
