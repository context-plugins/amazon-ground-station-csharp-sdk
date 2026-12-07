using AmazonGroundStation.Models.Enums;

namespace AmazonGroundStation.Requests.Config;

/// <summary>
/// The inputs of the GetConfig operation.
/// </summary>
public sealed record GetConfigRequest
{
    /// <summary>
    /// UUID of a Config.
    /// </summary>
    public required string ConfigId { get; init; }

    /// <summary>
    /// Type of a Config.
    /// </summary>
    public required ConfigTypeVariantFzpmzj ConfigType { get; init; }
}
