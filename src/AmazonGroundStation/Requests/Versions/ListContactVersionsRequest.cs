namespace AmazonGroundStation.Requests.Versions;

/// <summary>
/// The inputs of the ListContactVersions operation.
/// </summary>
public sealed record ListContactVersionsRequest
{
    /// <summary>
    /// UUID of a contact.
    /// </summary>
    public required string ContactId { get; init; }

    /// <summary>
    /// Maximum number of contact versions returned.
    /// </summary>
    public int? MaxResults { get; init; }

    /// <summary>
    /// Next token returned in the request of a previous ListContactVersions call. Used to get the next page of results.
    /// </summary>
    public string? NextToken { get; init; }
}
