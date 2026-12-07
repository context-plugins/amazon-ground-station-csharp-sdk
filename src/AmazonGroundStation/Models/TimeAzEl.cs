using System.Text.Json.Serialization;
using AmazonGroundStation.Core.Models;

namespace AmazonGroundStation.Models;

public record TimeAzEl
{
    /// <summary>
    /// Time offset in atomic seconds from the segment's reference epoch. All dt values within a segment must be in ascending order with no duplicates. dt values may be: negative expressed as fractions of a second expressed in scientific notation
    /// </summary>
    [JsonPropertyName("dt")]
    public required double Dt { get; init; }

    /// <summary>
    /// Azimuth angle at the specified time. Valid ranges by unit: DEGREE_ANGLE: -180 to 360 degrees, measured clockwise from true north RADIAN: -π to 2π radians, measured clockwise from true north
    /// </summary>
    [JsonPropertyName("az")]
    public required double Az { get; init; }

    /// <summary>
    /// Elevation angle at the specified time. Valid ranges by unit: DEGREE_ANGLE: -90 to 90 degrees, where 0 is the horizon, 90 is zenith, and negative values are below the horizon RADIAN: -π/2 to π/2 radians, where 0 is the horizon, π/2 is zenith, and negative values are below the horizon
    /// </summary>
    [JsonPropertyName("el")]
    public required double El { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
