namespace AmazonGroundStation.Requests.Satellite;

/// <summary>
/// The inputs of the ListSatellites operation.
/// </summary>
public sealed record ListSatellitesRequest
{
    /// <summary>
    /// Maximum number of satellites returned.
    /// </summary>
    public int? MaxResults { get; init; }

    /// <summary>
    /// Next token that can be supplied in the next call to get the next page of satellites.
    /// </summary>
    public string? NextToken { get; init; }
}
