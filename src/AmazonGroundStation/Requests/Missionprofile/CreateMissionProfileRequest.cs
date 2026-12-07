using AmazonGroundStation.Models;

namespace AmazonGroundStation.Requests.Missionprofile;

/// <summary>
/// The inputs of the CreateMissionProfile operation.
/// </summary>
public sealed record CreateMissionProfileRequest
{
    public MissionprofileRequest? Body { get; init; }
}
