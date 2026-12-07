using AmazonGroundStation.Models;

namespace AmazonGroundStation.Requests.Ephemerides;

/// <summary>
/// The inputs of the ListEphemerides operation.
/// </summary>
public sealed record ListEphemeridesRequest
{
    /// <summary>
    /// Maximum number of ephemerides to return.
    /// </summary>
    public int? MaxResults { get; init; }

    /// <summary>
    /// Pagination token.
    /// </summary>
    public string? NextToken { get; init; }

    public EphemeridesRequest? Body { get; init; }
}
