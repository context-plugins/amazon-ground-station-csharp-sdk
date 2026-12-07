using System;
using System.Text.Json.Serialization;
using AmazonGroundStation.Core.Enum;

namespace AmazonGroundStation.Models.Enums;

/// <summary>
/// Health audit results for the downlink dataflow endpoint
/// </summary>
[JsonConverter(typeof(StringEnumConverter<AuditResultsDownlinkAwsGroundStationAgentEndpointDetails>))]
public sealed class AuditResultsDownlinkAwsGroundStationAgentEndpointDetails : OpenStringEnum<AuditResultsDownlinkAwsGroundStationAgentEndpointDetails>
{
    private AuditResultsDownlinkAwsGroundStationAgentEndpointDetails(string value) : base(value)
    {
    }

    public static readonly AuditResultsDownlinkAwsGroundStationAgentEndpointDetails Healthy = new("HEALTHY");

    public static readonly AuditResultsDownlinkAwsGroundStationAgentEndpointDetails Unhealthy = new("UNHEALTHY");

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
