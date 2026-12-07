using System;
using System.Text.Json.Serialization;
using AmazonGroundStation.Core.Models;
using AmazonGroundStation.Models.Enums;

namespace AmazonGroundStation.Models;

public record EphemerisErrorReason
{
    /// <summary>
    /// The error code identifying the type of validation failure. See the Troubleshooting Invalid Ephemerides guide for error code details.
    /// </summary>
    [JsonPropertyName("errorCode")]
    public required ErrorCode ErrorCode
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// A human-readable message describing the validation failure. Provides specific details about what failed and may include suggestions for remediation.
    /// </summary>
    [JsonPropertyName("errorMessage")]
    public required string ErrorMessage
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
