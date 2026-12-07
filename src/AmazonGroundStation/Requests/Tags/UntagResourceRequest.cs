using System.Collections.Generic;

namespace AmazonGroundStation.Requests.Tags;

/// <summary>
/// The inputs of the UntagResource operation.
/// </summary>
public sealed record UntagResourceRequest
{
    /// <summary>
    /// ARN of a resource.
    /// </summary>
    public required string ResourceArn { get; init; }

    /// <summary>
    /// Keys of a resource tag.
    /// </summary>
    public required IReadOnlyList<string> TagKeys { get; init; }
}
