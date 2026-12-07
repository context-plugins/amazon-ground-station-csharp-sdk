using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonGroundStation.Core.Extensions;
using AmazonGroundStation.Core.Models;

namespace AmazonGroundStation.Models;

public record DiscoveryData
{
    /// <summary>
    /// List of public IP addresses to associate with agent.
    /// </summary>
    [JsonPropertyName("publicIpAddresses")]
    public required IReadOnlyList<string> PublicIpAddresses
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// List of private IP addresses to associate with agent.
    /// </summary>
    [JsonPropertyName("privateIpAddresses")]
    public required IReadOnlyList<string> PrivateIpAddresses
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// List of capabilities to associate with agent.
    /// </summary>
    [JsonPropertyName("capabilityArns")]
    public required IReadOnlyList<string> CapabilityArns
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(DiscoveryData? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return PublicIpAddresses.ValueEquals(other.PublicIpAddresses)
            && PrivateIpAddresses.ValueEquals(other.PrivateIpAddresses)
            && CapabilityArns.ValueEquals(other.CapabilityArns)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(PublicIpAddresses);
        hash.AddValue(PrivateIpAddresses);
        hash.AddValue(CapabilityArns);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
