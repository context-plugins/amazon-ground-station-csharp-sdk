using System;
using System.Text.Json.Serialization;
using AmazonGroundStation.Core.Enum;

namespace AmazonGroundStation.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<FailureCode>))]
public sealed class FailureCode : OpenStringEnum<FailureCode>
{
    private FailureCode(string value) : base(value)
    {
    }

    public static readonly FailureCode InternalError = new("INTERNAL_ERROR");

    public static readonly FailureCode InvalidSatelliteArn = new("INVALID_SATELLITE_ARN");

    public static readonly FailureCode InvalidUpdateContactRequest = new("INVALID_UPDATE_CONTACT_REQUEST");

    public static readonly FailureCode EphemerisNotFound = new("EPHEMERIS_NOT_FOUND");

    public static readonly FailureCode EphemerisTimeRangeInvalid = new("EPHEMERIS_TIME_RANGE_INVALID");

    public static readonly FailureCode EphemerisNotEnabled = new("EPHEMERIS_NOT_ENABLED");

    public static readonly FailureCode SatelliteDoesNotMatchEphemeris = new("SATELLITE_DOES_NOT_MATCH_EPHEMERIS");

    public static readonly FailureCode NotOnboardedToAzelEphemeris = new("NOT_ONBOARDED_TO_AZEL_EPHEMERIS");

    public static readonly FailureCode AzelEphemerisNotFound = new("AZEL_EPHEMERIS_NOT_FOUND");

    public static readonly FailureCode AzelEphemerisWrongGroundStation = new("AZEL_EPHEMERIS_WRONG_GROUND_STATION");

    public static readonly FailureCode AzelEphemerisInvalidStatus = new("AZEL_EPHEMERIS_INVALID_STATUS");

    public static readonly FailureCode AzelEphemerisTimeRangeInvalid = new("AZEL_EPHEMERIS_TIME_RANGE_INVALID");

    public TResult Match<TResult>(Func<TResult> onInternalError,
        Func<TResult> onInvalidSatelliteArn,
        Func<TResult> onInvalidUpdateContactRequest,
        Func<TResult> onEphemerisNotFound,
        Func<TResult> onEphemerisTimeRangeInvalid,
        Func<TResult> onEphemerisNotEnabled,
        Func<TResult> onSatelliteDoesNotMatchEphemeris,
        Func<TResult> onNotOnboardedToAzelEphemeris,
        Func<TResult> onAzelEphemerisNotFound,
        Func<TResult> onAzelEphemerisWrongGroundStation,
        Func<TResult> onAzelEphemerisInvalidStatus,
        Func<TResult> onAzelEphemerisTimeRangeInvalid,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == InternalError => onInternalError(),
            _ when this == InvalidSatelliteArn => onInvalidSatelliteArn(),
            _ when this == InvalidUpdateContactRequest => onInvalidUpdateContactRequest(),
            _ when this == EphemerisNotFound => onEphemerisNotFound(),
            _ when this == EphemerisTimeRangeInvalid => onEphemerisTimeRangeInvalid(),
            _ when this == EphemerisNotEnabled => onEphemerisNotEnabled(),
            _ when this == SatelliteDoesNotMatchEphemeris => onSatelliteDoesNotMatchEphemeris(),
            _ when this == NotOnboardedToAzelEphemeris => onNotOnboardedToAzelEphemeris(),
            _ when this == AzelEphemerisNotFound => onAzelEphemerisNotFound(),
            _ when this == AzelEphemerisWrongGroundStation => onAzelEphemerisWrongGroundStation(),
            _ when this == AzelEphemerisInvalidStatus => onAzelEphemerisInvalidStatus(),
            _ when this == AzelEphemerisTimeRangeInvalid => onAzelEphemerisTimeRangeInvalid(),
            _ => otherwise(Value)
        };

    public void Match(Action onInternalError,
        Action onInvalidSatelliteArn,
        Action onInvalidUpdateContactRequest,
        Action onEphemerisNotFound,
        Action onEphemerisTimeRangeInvalid,
        Action onEphemerisNotEnabled,
        Action onSatelliteDoesNotMatchEphemeris,
        Action onNotOnboardedToAzelEphemeris,
        Action onAzelEphemerisNotFound,
        Action onAzelEphemerisWrongGroundStation,
        Action onAzelEphemerisInvalidStatus,
        Action onAzelEphemerisTimeRangeInvalid,
        Action<string> otherwise)
    {
        if (this == InternalError) onInternalError();
        else if (this == InvalidSatelliteArn) onInvalidSatelliteArn();
        else if (this == InvalidUpdateContactRequest) onInvalidUpdateContactRequest();
        else if (this == EphemerisNotFound) onEphemerisNotFound();
        else if (this == EphemerisTimeRangeInvalid) onEphemerisTimeRangeInvalid();
        else if (this == EphemerisNotEnabled) onEphemerisNotEnabled();
        else if (this == SatelliteDoesNotMatchEphemeris) onSatelliteDoesNotMatchEphemeris();
        else if (this == NotOnboardedToAzelEphemeris) onNotOnboardedToAzelEphemeris();
        else if (this == AzelEphemerisNotFound) onAzelEphemerisNotFound();
        else if (this == AzelEphemerisWrongGroundStation) onAzelEphemerisWrongGroundStation();
        else if (this == AzelEphemerisInvalidStatus) onAzelEphemerisInvalidStatus();
        else if (this == AzelEphemerisTimeRangeInvalid) onAzelEphemerisTimeRangeInvalid();
        else otherwise(Value);
    }
}
