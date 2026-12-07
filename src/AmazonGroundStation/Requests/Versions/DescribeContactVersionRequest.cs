namespace AmazonGroundStation.Requests.Versions;

/// <summary>
/// The inputs of the DescribeContactVersion operation.
/// </summary>
public sealed record DescribeContactVersionRequest
{
    /// <summary>
    /// UUID of a contact.
    /// </summary>
    public required string ContactId { get; init; }

    /// <summary>
    /// Version ID of a contact.
    /// </summary>
    public required int VersionId { get; init; }
}
