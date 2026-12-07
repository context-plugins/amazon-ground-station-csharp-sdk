using System.Text.Json.Serialization;
using AmazonGroundStation.Core.Models;

namespace AmazonGroundStation.Models;

public record OemEphemeris
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("s3Object")]
    public S3Object? S3Object { get; init; }

    /// <summary>
    /// OEM data that you provide directly instead of using an Amazon S3 object.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("oemData")]
    public string? OemData { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
