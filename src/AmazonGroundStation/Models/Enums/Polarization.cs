using System;
using System.Text.Json.Serialization;
using AmazonGroundStation.Core.Enum;

namespace AmazonGroundStation.Models.Enums;

/// <summary>
/// Polarization of a spectral Config. Capturing both "RIGHT_HAND" and "LEFT_HAND" polarization requires two separate configs.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<Polarization>))]
public sealed class Polarization : OpenStringEnum<Polarization>
{
    private Polarization(string value) : base(value)
    {
    }

    public static readonly Polarization RightHand = new("RIGHT_HAND");

    public static readonly Polarization LeftHand = new("LEFT_HAND");

    public static readonly Polarization None = new("NONE");

    public TResult Match<TResult>(Func<TResult> onRightHand,
        Func<TResult> onLeftHand,
        Func<TResult> onNone,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == RightHand => onRightHand(),
            _ when this == LeftHand => onLeftHand(),
            _ when this == None => onNone(),
            _ => otherwise(Value)
        };

    public void Match(Action onRightHand, Action onLeftHand, Action onNone, Action<string> otherwise)
    {
        if (this == RightHand) onRightHand();
        else if (this == LeftHand) onLeftHand();
        else if (this == None) onNone();
        else otherwise(Value);
    }
}
