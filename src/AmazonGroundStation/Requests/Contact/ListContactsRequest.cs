using AmazonGroundStation.Models;

namespace AmazonGroundStation.Requests.Contact;

/// <summary>
/// The inputs of the ListContacts operation.
/// </summary>
public sealed record ListContactsRequest
{
    public ContactsRequest? Body { get; init; }
}
