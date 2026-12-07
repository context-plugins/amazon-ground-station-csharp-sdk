using System.Text.Json.Serialization;
using AmazonGroundStation.Core.Models;

namespace AmazonGroundStation.Models;

public record GetMinuteUsageResponse
{
    /// <summary>
    /// Returns whether or not an account has signed up for the reserved minutes pricing plan, specific to the month being requested.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("isReservedMinutesCustomer")]
    public bool? IsReservedMinutesCustomer { get; init; }

    /// <summary>
    /// Total number of reserved minutes allocated, specific to the month being requested.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("totalReservedMinuteAllocation")]
    public int? TotalReservedMinuteAllocation { get; init; }

    /// <summary>
    /// Upcoming minutes scheduled for an account, specific to the month being requested.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("upcomingMinutesScheduled")]
    public int? UpcomingMinutesScheduled { get; init; }

    /// <summary>
    /// Total scheduled minutes for an account, specific to the month being requested.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("totalScheduledMinutes")]
    public int? TotalScheduledMinutes { get; init; }

    /// <summary>
    /// Estimated number of minutes remaining for an account, specific to the month being requested.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("estimatedMinutesRemaining")]
    public int? EstimatedMinutesRemaining { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
