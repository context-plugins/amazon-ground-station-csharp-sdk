using System;
using System.Text.Json.Serialization;
using AmazonGroundStation.Core.Enum;

namespace AmazonGroundStation.Models.Enums;

/// <summary>
/// Current setting for autotrack.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<Autotrack>))]
public sealed class Autotrack : OpenStringEnum<Autotrack>
{
    private Autotrack(string value) : base(value)
    {
    }

    public static readonly Autotrack Required = new("REQUIRED");

    public static readonly Autotrack Preferred = new("PREFERRED");

    public static readonly Autotrack Removed = new("REMOVED");

    public TResult Match<TResult>(Func<TResult> onRequired,
        Func<TResult> onPreferred,
        Func<TResult> onRemoved,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Required => onRequired(),
            _ when this == Preferred => onPreferred(),
            _ when this == Removed => onRemoved(),
            _ => otherwise(Value)
        };

    public void Match(Action onRequired, Action onPreferred, Action onRemoved, Action<string> otherwise)
    {
        if (this == Required) onRequired();
        else if (this == Preferred) onPreferred();
        else if (this == Removed) onRemoved();
        else otherwise(Value);
    }
}
