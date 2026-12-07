using System;
using System.Text.Json.Serialization;
using AmazonGroundStation.Core.Models;

namespace AmazonGroundStation.Models;

public record DemodulationConfig
{
    /// <summary>
    /// Unvalidated JSON of a demodulation Config.
    /// </summary>
    [JsonPropertyName("unvalidatedJSON")]
    public required string UnvalidatedJson
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
