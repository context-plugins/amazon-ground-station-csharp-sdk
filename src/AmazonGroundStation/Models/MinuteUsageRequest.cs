using System.Text.Json.Serialization;
using AmazonGroundStation.Core.Models;

namespace AmazonGroundStation.Models;

public record MinuteUsageRequest
{
    /// <summary>
    /// The month being requested, with a value of 1-12.
    /// </summary>
    [JsonPropertyName("month")]
    public required int Month { get; init; }

    /// <summary>
    /// The year being requested, in the format of YYYY.
    /// </summary>
    [JsonPropertyName("year")]
    public required int Year { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
