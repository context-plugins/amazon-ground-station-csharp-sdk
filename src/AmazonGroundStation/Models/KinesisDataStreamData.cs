using System;
using System.Text.Json.Serialization;
using AmazonGroundStation.Core.Models;

namespace AmazonGroundStation.Models;

public record KinesisDataStreamData
{
    /// <summary>
    /// ARN of the IAM Role used by AWS Ground Station to deliver telemetry.
    /// </summary>
    [JsonPropertyName("kinesisRoleArn")]
    public required string KinesisRoleArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// ARN of the Kinesis Data Stream to deliver telemetry to.
    /// </summary>
    [JsonPropertyName("kinesisDataStreamArn")]
    public required string KinesisDataStreamArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
