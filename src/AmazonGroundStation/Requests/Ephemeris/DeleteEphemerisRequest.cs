namespace AmazonGroundStation.Requests.Ephemeris;

/// <summary>
/// The inputs of the DeleteEphemeris operation.
/// </summary>
public sealed record DeleteEphemerisRequest
{
    /// <summary>
    /// The AWS Ground Station ephemeris ID.
    /// </summary>
    public required string EphemerisId { get; init; }
}
