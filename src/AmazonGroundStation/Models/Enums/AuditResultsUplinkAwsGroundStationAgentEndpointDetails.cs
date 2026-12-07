using System;
using System.Text.Json.Serialization;
using AmazonGroundStation.Core.Enum;

namespace AmazonGroundStation.Models.Enums;

/// <summary>
/// Health audit results for the uplink dataflow endpoint
/// </summary>
[JsonConverter(typeof(StringEnumConverter<AuditResultsUplinkAwsGroundStationAgentEndpointDetails>))]
public sealed class AuditResultsUplinkAwsGroundStationAgentEndpointDetails : OpenStringEnum<AuditResultsUplinkAwsGroundStationAgentEndpointDetails>
{
    private AuditResultsUplinkAwsGroundStationAgentEndpointDetails(string value) : base(value)
    {
    }

    public static readonly AuditResultsUplinkAwsGroundStationAgentEndpointDetails Healthy = new("HEALTHY");

    public static readonly AuditResultsUplinkAwsGroundStationAgentEndpointDetails Unhealthy = new("UNHEALTHY");

    public TResult Match<TResult>(Func<TResult> onHealthy,
        Func<TResult> onUnhealthy,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Healthy => onHealthy(),
            _ when this == Unhealthy => onUnhealthy(),
            _ => otherwise(Value)
        };

    public void Match(Action onHealthy, Action onUnhealthy, Action<string> otherwise)
    {
        if (this == Healthy) onHealthy();
        else if (this == Unhealthy) onUnhealthy();
        else otherwise(Value);
    }
}
