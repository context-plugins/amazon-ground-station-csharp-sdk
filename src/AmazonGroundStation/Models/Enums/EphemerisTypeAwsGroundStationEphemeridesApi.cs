using System;
using System.Text.Json.Serialization;
using AmazonGroundStation.Core.Enum;

namespace AmazonGroundStation.Models.Enums;

/// <summary>
/// The type of ephemeris.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<EphemerisTypeAwsGroundStationEphemeridesApi>))]
public sealed class EphemerisTypeAwsGroundStationEphemeridesApi : OpenStringEnum<EphemerisTypeAwsGroundStationEphemeridesApi>
{
    private EphemerisTypeAwsGroundStationEphemeridesApi(string value) : base(value)
    {
    }

    public static readonly EphemerisTypeAwsGroundStationEphemeridesApi Tle = new("TLE");

    public static readonly EphemerisTypeAwsGroundStationEphemeridesApi Oem = new("OEM");

    public static readonly EphemerisTypeAwsGroundStationEphemeridesApi AzEl = new("AZ_EL");

    public static readonly EphemerisTypeAwsGroundStationEphemeridesApi ServiceManaged = new("SERVICE_MANAGED");

    public TResult Match<TResult>(Func<TResult> onTle,
        Func<TResult> onOem,
        Func<TResult> onAzEl,
        Func<TResult> onServiceManaged,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Tle => onTle(),
            _ when this == Oem => onOem(),
            _ when this == AzEl => onAzEl(),
            _ when this == ServiceManaged => onServiceManaged(),
            _ => otherwise(Value)
        };

    public void Match(Action onTle, Action onOem, Action onAzEl, Action onServiceManaged, Action<string> otherwise)
    {
        if (this == Tle) onTle();
        else if (this == Oem) onOem();
        else if (this == AzEl) onAzEl();
        else if (this == ServiceManaged) onServiceManaged();
        else otherwise(Value);
    }
}
