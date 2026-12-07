using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonGroundStation.Core.Extensions;
using AmazonGroundStation.Core.Models;

namespace AmazonGroundStation.Models;

public record ComponentVersion
{
    /// <summary>
    /// Component type.
    /// </summary>
    [JsonPropertyName("componentType")]
    public required string ComponentType
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// List of versions.
    /// </summary>
    [JsonPropertyName("versions")]
    public required IReadOnlyList<string> Versions
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ComponentVersion? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return ComponentType.ValueEquals(other.ComponentType)
            && Versions.ValueEquals(other.Versions)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(ComponentType);
        hash.AddValue(Versions);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
