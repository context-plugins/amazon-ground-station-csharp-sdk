using System.Text.Json.Serialization;
using AmazonGroundStation.Core.Models;
using AmazonGroundStation.Models.Enums;

namespace AmazonGroundStation.Models;

public record Source
{
    /// <summary>
    /// Type of a Config.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("configType")]
    public ConfigType? ConfigType { get; init; }

    /// <summary>
    /// UUID of a Config.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("configId")]
    public string? ConfigId { get; init; }

    /// <summary>
    /// Exactly one member is set.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("configDetails")]
    public ConfigDetails? ConfigDetails { get; init; }

    /// <summary>
    /// Region of a dataflow source.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("dataflowSourceRegion")]
    public string? DataflowSourceRegion { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
