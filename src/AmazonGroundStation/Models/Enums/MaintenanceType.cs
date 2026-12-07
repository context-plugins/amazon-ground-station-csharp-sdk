using System;
using System.Text.Json.Serialization;
using AmazonGroundStation.Core.Enum;

namespace AmazonGroundStation.Models.Enums;

/// <summary>
/// Type of maintenance.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<MaintenanceType>))]
public sealed class MaintenanceType : OpenStringEnum<MaintenanceType>
{
    private MaintenanceType(string value) : base(value)
    {
    }

    public static readonly MaintenanceType Planned = new("PLANNED");

    public static readonly MaintenanceType Unplanned = new("UNPLANNED");

    public TResult Match<TResult>(Func<TResult> onPlanned,
        Func<TResult> onUnplanned,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Planned => onPlanned(),
            _ when this == Unplanned => onUnplanned(),
            _ => otherwise(Value)
        };

    public void Match(Action onPlanned, Action onUnplanned, Action<string> otherwise)
    {
        if (this == Planned) onPlanned();
        else if (this == Unplanned) onUnplanned();
        else otherwise(Value);
    }
}
