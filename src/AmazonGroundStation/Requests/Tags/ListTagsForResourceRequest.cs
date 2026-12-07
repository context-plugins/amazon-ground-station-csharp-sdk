namespace AmazonGroundStation.Requests.Tags;

/// <summary>
/// The inputs of the ListTagsForResource operation.
/// </summary>
public sealed record ListTagsForResourceRequest
{
    /// <summary>
    /// ARN of a resource.
    /// </summary>
    public required string ResourceArn { get; init; }
}
