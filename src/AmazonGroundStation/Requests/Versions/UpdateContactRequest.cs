using AmazonGroundStation.Models;

namespace AmazonGroundStation.Requests.Versions;

/// <summary>
/// The inputs of the UpdateContact operation.
/// </summary>
public sealed record UpdateContactRequest
{
    /// <summary>
    /// UUID of a contact.
    /// </summary>
    public required string ContactId { get; init; }

    public ContactVersionsRequest? Body { get; init; }
}
