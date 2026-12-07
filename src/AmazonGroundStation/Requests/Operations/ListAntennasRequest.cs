namespace AmazonGroundStation.Requests.Operations;

/// <summary>
/// The inputs of the ListAntennas operation.
/// </summary>
public sealed record ListAntennasRequest
{
    /// <summary>
    /// ID of a ground station.
    /// </summary>
    public required string GroundStationId { get; init; }

    /// <summary>
    /// Maximum number of antennas returned.
    /// </summary>
    public int? MaxResults { get; init; }

    /// <summary>
    /// Next token returned in the request of a previous ListAntennas call. Used to get the next page of results.
    /// </summary>
    public string? NextToken { get; init; }
}
