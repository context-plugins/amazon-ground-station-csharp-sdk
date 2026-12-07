namespace AmazonGroundStation.Requests.Satellite;

/// <summary>
/// The inputs of the GetSatellite operation.
/// </summary>
public sealed record GetSatelliteRequest
{
    /// <summary>
    /// UUID of a satellite.
    /// </summary>
    public required string SatelliteId { get; init; }
}
