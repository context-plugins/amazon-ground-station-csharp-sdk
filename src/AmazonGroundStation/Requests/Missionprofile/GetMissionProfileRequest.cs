namespace AmazonGroundStation.Requests.Missionprofile;

/// <summary>
/// The inputs of the GetMissionProfile operation.
/// </summary>
public sealed record GetMissionProfileRequest
{
    /// <summary>
    /// UUID of a mission profile.
    /// </summary>
    public required string MissionProfileId { get; init; }
}
