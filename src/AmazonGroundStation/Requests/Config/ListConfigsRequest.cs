namespace AmazonGroundStation.Requests.Config;

/// <summary>
/// The inputs of the ListConfigs operation.
/// </summary>
public sealed record ListConfigsRequest
{
    /// <summary>
    /// Maximum number of Configs returned.
    /// </summary>
    public int? MaxResults { get; init; }

    /// <summary>
    /// Next token returned in the request of a previous ListConfigs call. Used to get the next page of results.
    /// </summary>
    public string? NextToken { get; init; }
}
