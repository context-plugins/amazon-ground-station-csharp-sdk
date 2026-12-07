using System;
using System.Text.Json.Serialization;
using AmazonGroundStation.Core.Models;

namespace AmazonGroundStation.Models;

public record TleData
{
    /// <summary>
    /// First line of two-line element set (TLE) data.
    /// </summary>
    [JsonPropertyName("tleLine1")]
    public required string TleLine1
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Second line of two-line element set (TLE) data.
    /// </summary>
    [JsonPropertyName("tleLine2")]
    public required string TleLine2
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("validTimeRange")]
    public required TimeRange ValidTimeRange
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
