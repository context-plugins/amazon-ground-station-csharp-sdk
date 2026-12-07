using System;
using System.Text.Json.Serialization;
using AmazonGroundStation.Core.Enum;

namespace AmazonGroundStation.Models.Enums;

/// <summary>
/// Elevation angle units.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<Unit>))]
public sealed class Unit : OpenStringEnum<Unit>
{
    private Unit(string value) : base(value)
    {
    }

    public static readonly Unit DegreeAngle = new("DEGREE_ANGLE");

    public static readonly Unit Radian = new("RADIAN");

    public TResult Match<TResult>(Func<TResult> onDegreeAngle,
        Func<TResult> onRadian,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == DegreeAngle => onDegreeAngle(),
            _ when this == Radian => onRadian(),
            _ => otherwise(Value)
        };

    public void Match(Action onDegreeAngle, Action onRadian, Action<string> otherwise)
    {
        if (this == DegreeAngle) onDegreeAngle();
        else if (this == Radian) onRadian();
        else otherwise(Value);
    }
}
