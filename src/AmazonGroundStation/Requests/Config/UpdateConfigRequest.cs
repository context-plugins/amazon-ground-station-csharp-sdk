using AmazonGroundStation.Models;
using AmazonGroundStation.Models.Enums;

namespace AmazonGroundStation.Requests.Config;

/// <summary>
/// The inputs of the UpdateConfig operation.
/// </summary>
public sealed record UpdateConfigRequest
{
    /// <summary>
    /// UUID of a Config.
    /// </summary>
    public required string ConfigId { get; init; }

    /// <summary>
    /// Type of a Config.
    /// </summary>
    public required ConfigTypeVariantFzpmzj ConfigType { get; init; }

    public ConfigRequestUpdateConfig? Body { get; init; }
}
