namespace AmazonGroundStation.Requests.Groundstation;

/// <summary>
/// The inputs of the ListGroundStations operation.
/// </summary>
public sealed record ListGroundStationsRequest
{
    /// <summary>
    /// Satellite ID to retrieve on-boarded ground stations.
    /// </summary>
    public string? SatelliteId { get; init; }

    /// <summary>
    /// Maximum number of ground stations returned.
    /// </summary>
    public int? MaxResults { get; init; }

    /// <summary>
    /// Next token that can be supplied in the next call to get the next page of ground stations.
    /// </summary>
    public string? NextToken { get; init; }
}
