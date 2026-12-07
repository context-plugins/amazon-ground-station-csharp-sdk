using System;
using System.Text.Json.Serialization;
using AmazonGroundStation.Core.Enum;

namespace AmazonGroundStation.Models.Enums;

/// <summary>
/// The results of the audit.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<AuditResults>))]
public sealed class AuditResults : OpenStringEnum<AuditResults>
{
    private AuditResults(string value) : base(value)
    {
    }

    public static readonly AuditResults Healthy = new("HEALTHY");

    public static readonly AuditResults Unhealthy = new("UNHEALTHY");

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
