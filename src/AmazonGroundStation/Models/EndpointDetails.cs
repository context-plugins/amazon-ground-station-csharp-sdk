using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonGroundStation.Core.Extensions;
using AmazonGroundStation.Core.Models;
using AmazonGroundStation.Models.Enums;

namespace AmazonGroundStation.Models;

public record EndpointDetails
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("securityDetails")]
    public SecurityDetails? SecurityDetails { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("endpoint")]
    public DataflowEndpoint? Endpoint { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("awsGroundStationAgentEndpoint")]
    public AwsGroundStationAgentEndpoint? AwsGroundStationAgentEndpoint { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("uplinkAwsGroundStationAgentEndpoint")]
    public UplinkAwsGroundStationAgentEndpointDetails? UplinkAwsGroundStationAgentEndpoint { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("downlinkAwsGroundStationAgentEndpoint")]
    public DownlinkAwsGroundStationAgentEndpointDetails? DownlinkAwsGroundStationAgentEndpoint { get; init; }

    /// <summary>
    /// A dataflow endpoint health status. This field is ignored when calling CreateDataflowEndpointGroup.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("healthStatus")]
    public HealthStatus? HealthStatus { get; init; }

    /// <summary>
    /// Health reasons for a dataflow endpoint. This field is ignored when calling CreateDataflowEndpointGroup.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("healthReasons")]
    public IReadOnlyList<HealthReason>? HealthReasons { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(EndpointDetails? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return SecurityDetails.ValueEquals(other.SecurityDetails)
            && Endpoint.ValueEquals(other.Endpoint)
            && AwsGroundStationAgentEndpoint.ValueEquals(other.AwsGroundStationAgentEndpoint)
            && UplinkAwsGroundStationAgentEndpoint.ValueEquals(other.UplinkAwsGroundStationAgentEndpoint)
            && DownlinkAwsGroundStationAgentEndpoint.ValueEquals(other.DownlinkAwsGroundStationAgentEndpoint)
            && HealthStatus.ValueEquals(other.HealthStatus)
            && HealthReasons.ValueEquals(other.HealthReasons)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(SecurityDetails);
        hash.AddValue(Endpoint);
        hash.AddValue(AwsGroundStationAgentEndpoint);
        hash.AddValue(UplinkAwsGroundStationAgentEndpoint);
        hash.AddValue(DownlinkAwsGroundStationAgentEndpoint);
        hash.AddValue(HealthStatus);
        hash.AddValue(HealthReasons);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
