using AmazonGroundStation.Models;

namespace AmazonGroundStation.Requests.Ephemeris;

/// <summary>
/// The inputs of the UpdateEphemeris operation.
/// </summary>
public sealed record UpdateEphemerisRequest
{
    /// <summary>
    /// The AWS Ground Station ephemeris ID.
    /// </summary>
    public required string EphemerisId { get; init; }

    public EphemerisRequestUpdateEphemeris? Body { get; init; }
}
