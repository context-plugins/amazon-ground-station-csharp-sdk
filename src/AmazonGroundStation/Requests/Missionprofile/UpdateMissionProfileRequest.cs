using AmazonGroundStation.Models;

namespace AmazonGroundStation.Requests.Missionprofile;

/// <summary>
/// The inputs of the UpdateMissionProfile operation.
/// </summary>
public sealed record UpdateMissionProfileRequest
{
    /// <summary>
    /// UUID of a mission profile.
    /// </summary>
    public required string MissionProfileId { get; init; }

    public MissionprofileRequestUpdateMissionProfile? Body { get; init; }
}
