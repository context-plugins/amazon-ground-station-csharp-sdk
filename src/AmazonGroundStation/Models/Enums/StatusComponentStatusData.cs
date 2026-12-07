using System;
using System.Text.Json.Serialization;
using AmazonGroundStation.Core.Enum;

namespace AmazonGroundStation.Models.Enums;

/// <summary>
/// Component status.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StatusComponentStatusData>))]
public sealed class StatusComponentStatusData : OpenStringEnum<StatusComponentStatusData>
{
    private StatusComponentStatusData(string value) : base(value)
    {
    }

    public static readonly StatusComponentStatusData Success = new("SUCCESS");

    public static readonly StatusComponentStatusData Failed = new("FAILED");

    public static readonly StatusComponentStatusData Active = new("ACTIVE");

    public static readonly StatusComponentStatusData Inactive = new("INACTIVE");

    public TResult Match<TResult>(Func<TResult> onSuccess,
        Func<TResult> onFailed,
        Func<TResult> onActive,
        Func<TResult> onInactive,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Success => onSuccess(),
            _ when this == Failed => onFailed(),
            _ when this == Active => onActive(),
            _ when this == Inactive => onInactive(),
            _ => otherwise(Value)
        };

    public void Match(Action onSuccess, Action onFailed, Action onActive, Action onInactive, Action<string> otherwise)
    {
        if (this == Success) onSuccess();
        else if (this == Failed) onFailed();
        else if (this == Active) onActive();
        else if (this == Inactive) onInactive();
        else otherwise(Value);
    }
}
