using AmazonGroundStation.Models;

namespace AmazonGroundStation.Requests.Contacts;

/// <summary>
/// The inputs of the ListContacts2 operation.
/// </summary>
public sealed record ListContacts2Request
{
    public ContactsRequest? Body { get; init; }
}
