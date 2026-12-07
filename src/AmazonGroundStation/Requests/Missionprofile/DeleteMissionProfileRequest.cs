namespace AmazonGroundStation.Requests.Missionprofile;

/// <summary>
/// The inputs of the DeleteMissionProfile operation.
/// </summary>
public sealed record DeleteMissionProfileRequest
{
    /// <summary>
    /// UUID of a mission profile.
    /// </summary>
    public required string MissionProfileId { get; init; }
}
