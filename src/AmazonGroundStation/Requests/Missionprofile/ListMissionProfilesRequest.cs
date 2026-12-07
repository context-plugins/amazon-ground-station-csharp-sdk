namespace AmazonGroundStation.Requests.Missionprofile;

/// <summary>
/// The inputs of the ListMissionProfiles operation.
/// </summary>
public sealed record ListMissionProfilesRequest
{
    /// <summary>
    /// Maximum number of mission profiles returned.
    /// </summary>
    public int? MaxResults { get; init; }

    /// <summary>
    /// Next token returned in the request of a previous ListMissionProfiles call. Used to get the next page of results.
    /// </summary>
    public string? NextToken { get; init; }
}
