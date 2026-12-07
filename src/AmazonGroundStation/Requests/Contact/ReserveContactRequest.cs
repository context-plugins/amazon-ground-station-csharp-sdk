using AmazonGroundStation.Models;

namespace AmazonGroundStation.Requests.Contact;

/// <summary>
/// The inputs of the ReserveContact operation.
/// </summary>
public sealed record ReserveContactRequest
{
    public ContactRequest? Body { get; init; }
}
