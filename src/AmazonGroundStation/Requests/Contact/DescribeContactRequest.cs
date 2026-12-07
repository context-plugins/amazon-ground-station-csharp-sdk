namespace AmazonGroundStation.Requests.Contact;

/// <summary>
/// The inputs of the DescribeContact operation.
/// </summary>
public sealed record DescribeContactRequest
{
    /// <summary>
    /// UUID of a contact.
    /// </summary>
    public required string ContactId { get; init; }
}
