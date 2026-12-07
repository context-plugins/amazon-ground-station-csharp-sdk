namespace AmazonGroundStation.Requests.Contact;

/// <summary>
/// The inputs of the CancelContact operation.
/// </summary>
public sealed record CancelContactRequest
{
    /// <summary>
    /// UUID of a contact.
    /// </summary>
    public required string ContactId { get; init; }
}
