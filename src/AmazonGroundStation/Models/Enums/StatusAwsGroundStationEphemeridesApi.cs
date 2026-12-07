using System;
using System.Text.Json.Serialization;
using AmazonGroundStation.Core.Enum;

namespace AmazonGroundStation.Models.Enums;

/// <summary>
/// The status of the ephemeris.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StatusAwsGroundStationEphemeridesApi>))]
public sealed class StatusAwsGroundStationEphemeridesApi : OpenStringEnum<StatusAwsGroundStationEphemeridesApi>
{
    private StatusAwsGroundStationEphemeridesApi(string value) : base(value)
    {
    }

    public static readonly StatusAwsGroundStationEphemeridesApi Validating = new("VALIDATING");

    public static readonly StatusAwsGroundStationEphemeridesApi Invalid = new("INVALID");

    public static readonly StatusAwsGroundStationEphemeridesApi Error = new("ERROR");

    public static readonly StatusAwsGroundStationEphemeridesApi Enabled = new("ENABLED");

    public static readonly StatusAwsGroundStationEphemeridesApi Disabled = new("DISABLED");

    public static readonly StatusAwsGroundStationEphemeridesApi Expired = new("EXPIRED");

    public TResult Match<TResult>(Func<TResult> onValidating,
        Func<TResult> onInvalid,
        Func<TResult> onError,
        Func<TResult> onEnabled,
        Func<TResult> onDisabled,
        Func<TResult> onExpired,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Validating => onValidating(),
            _ when this == Invalid => onInvalid(),
            _ when this == Error => onError(),
            _ when this == Enabled => onEnabled(),
            _ when this == Disabled => onDisabled(),
            _ when this == Expired => onExpired(),
            _ => otherwise(Value)
        };

    public void Match(Action onValidating,
        Action onInvalid,
        Action onError,
        Action onEnabled,
        Action onDisabled,
        Action onExpired,
        Action<string> otherwise)
    {
        if (this == Validating) onValidating();
        else if (this == Invalid) onInvalid();
        else if (this == Error) onError();
        else if (this == Enabled) onEnabled();
        else if (this == Disabled) onDisabled();
        else if (this == Expired) onExpired();
        else otherwise(Value);
    }
}
