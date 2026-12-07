namespace AmazonGroundStation.Requests.DataflowEndpointGroup;

/// <summary>
/// The inputs of the ListDataflowEndpointGroups operation.
/// </summary>
public sealed record ListDataflowEndpointGroupsRequest
{
    /// <summary>
    /// Maximum number of dataflow endpoint groups returned.
    /// </summary>
    public int? MaxResults { get; init; }

    /// <summary>
    /// Next token returned in the request of a previous ListDataflowEndpointGroups call. Used to get the next page of results.
    /// </summary>
    public string? NextToken { get; init; }
}
