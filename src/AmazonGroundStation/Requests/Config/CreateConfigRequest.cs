using AmazonGroundStation.Models;

namespace AmazonGroundStation.Requests.Config;

/// <summary>
/// The inputs of the CreateConfig operation.
/// </summary>
public sealed record CreateConfigRequest
{
    public ConfigRequest? Body { get; init; }
}
