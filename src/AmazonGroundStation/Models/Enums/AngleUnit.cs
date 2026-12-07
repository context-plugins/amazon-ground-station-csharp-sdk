using System;
using System.Text.Json.Serialization;
using AmazonGroundStation.Core.Enum;

namespace AmazonGroundStation.Models.Enums;

/// <summary>
/// The unit of measure for azimuth and elevation angles. All angles in all segments must use the same unit.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<AngleUnit>))]
public sealed class AngleUnit : OpenStringEnum<AngleUnit>
{
    private AngleUnit(string value) : base(value)
    {
    }

    public static readonly AngleUnit DegreeAngle = new("DEGREE_ANGLE");

    public static readonly AngleUnit Radian = new("RADIAN");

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
