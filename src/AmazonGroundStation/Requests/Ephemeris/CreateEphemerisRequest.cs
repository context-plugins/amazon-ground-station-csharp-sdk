using AmazonGroundStation.Models;

namespace AmazonGroundStation.Requests.Ephemeris;

/// <summary>
/// The inputs of the CreateEphemeris operation.
/// </summary>
public sealed record CreateEphemerisRequest
{
    public EphemerisRequest? Body { get; init; }
}
