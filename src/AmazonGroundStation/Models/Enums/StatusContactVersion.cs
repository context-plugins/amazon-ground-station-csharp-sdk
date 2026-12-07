using System;
using System.Text.Json.Serialization;
using AmazonGroundStation.Core.Enum;

namespace AmazonGroundStation.Models.Enums;

/// <summary>
/// Status of the contact version.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StatusContactVersion>))]
public sealed class StatusContactVersion : OpenStringEnum<StatusContactVersion>
{
    private StatusContactVersion(string value) : base(value)
    {
    }

    public static readonly StatusContactVersion Updating = new("UPDATING");

    public static readonly StatusContactVersion Active = new("ACTIVE");

    public static readonly StatusContactVersion Superseded = new("SUPERSEDED");

    public static readonly StatusContactVersion FailedToUpdate = new("FAILED_TO_UPDATE");

    public TResult Match<TResult>(Func<TResult> onUpdating,
        Func<TResult> onActive,
        Func<TResult> onSuperseded,
        Func<TResult> onFailedToUpdate,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Updating => onUpdating(),
            _ when this == Active => onActive(),
            _ when this == Superseded => onSuperseded(),
            _ when this == FailedToUpdate => onFailedToUpdate(),
            _ => otherwise(Value)
        };

    public void Match(Action onUpdating,
        Action onActive,
        Action onSuperseded,
        Action onFailedToUpdate,
        Action<string> otherwise)
    {
        if (this == Updating) onUpdating();
        else if (this == Active) onActive();
        else if (this == Superseded) onSuperseded();
        else if (this == FailedToUpdate) onFailedToUpdate();
        else otherwise(Value);
    }
}
