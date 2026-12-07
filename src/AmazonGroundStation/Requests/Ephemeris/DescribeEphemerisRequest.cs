namespace AmazonGroundStation.Requests.Ephemeris;

/// <summary>
/// The inputs of the DescribeEphemeris operation.
/// </summary>
public sealed record DescribeEphemerisRequest
{
    /// <summary>
    /// The AWS Ground Station ephemeris ID.
    /// </summary>
    public required string EphemerisId { get; init; }
}
