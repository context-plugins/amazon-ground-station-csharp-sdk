using System;
using System.Text.Json.Serialization;
using AmazonGroundStation.Core.Enum;

namespace AmazonGroundStation.Models.Enums;

/// <summary>
/// The EphemerisSource that generated a given ephemeris.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<SourceAwsGroundStationSatelliteApi>))]
public sealed class SourceAwsGroundStationSatelliteApi : OpenStringEnum<SourceAwsGroundStationSatelliteApi>
{
    private SourceAwsGroundStationSatelliteApi(string value) : base(value)
    {
    }

    public static readonly SourceAwsGroundStationSatelliteApi CustomerProvided = new("CUSTOMER_PROVIDED");

    public static readonly SourceAwsGroundStationSatelliteApi SpaceTrack = new("SPACE_TRACK");

    public TResult Match<TResult>(Func<TResult> onCustomerProvided,
        Func<TResult> onSpaceTrack,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == CustomerProvided => onCustomerProvided(),
            _ when this == SpaceTrack => onSpaceTrack(),
            _ => otherwise(Value)
        };

    public void Match(Action onCustomerProvided, Action onSpaceTrack, Action<string> otherwise)
    {
        if (this == CustomerProvided) onCustomerProvided();
        else if (this == SpaceTrack) onSpaceTrack();
        else otherwise(Value);
    }
}
