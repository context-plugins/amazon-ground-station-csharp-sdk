using AmazonGroundStation.Models;

namespace AmazonGroundStation.Requests.MinuteUsage;

/// <summary>
/// The inputs of the GetMinuteUsage operation.
/// </summary>
public sealed record GetMinuteUsageRequest
{
    public MinuteUsageRequest? Body { get; init; }
}
