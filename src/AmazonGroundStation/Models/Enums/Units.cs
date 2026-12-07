using System;
using System.Text.Json.Serialization;
using AmazonGroundStation.Core.Enum;

namespace AmazonGroundStation.Models.Enums;

/// <summary>
/// Frequency units.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<Units>))]
public sealed class Units : OpenStringEnum<Units>
{
    private Units(string value) : base(value)
    {
    }

    public static readonly Units GHz = new("GHz");

    public static readonly Units MHz = new("MHz");

    public static readonly Units KHz = new("kHz");

    public TResult Match<TResult>(Func<TResult> onGHz,
        Func<TResult> onMHz,
        Func<TResult> onKHz,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == GHz => onGHz(),
            _ when this == MHz => onMHz(),
            _ when this == KHz => onKHz(),
            _ => otherwise(Value)
        };

    public void Match(Action onGHz, Action onMHz, Action onKHz, Action<string> otherwise)
    {
        if (this == GHz) onGHz();
        else if (this == MHz) onMHz();
        else if (this == KHz) onKHz();
        else otherwise(Value);
    }
}
