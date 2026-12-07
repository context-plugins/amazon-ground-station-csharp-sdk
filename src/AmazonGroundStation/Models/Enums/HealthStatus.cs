using System;
using System.Text.Json.Serialization;
using AmazonGroundStation.Core.Enum;

namespace AmazonGroundStation.Models.Enums;

/// <summary>
/// A dataflow endpoint health status. This field is ignored when calling CreateDataflowEndpointGroup.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<HealthStatus>))]
public sealed class HealthStatus : OpenStringEnum<HealthStatus>
{
    private HealthStatus(string value) : base(value)
    {
    }

    public static readonly HealthStatus Healthy = new("HEALTHY");

    public static readonly HealthStatus Unhealthy = new("UNHEALTHY");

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
