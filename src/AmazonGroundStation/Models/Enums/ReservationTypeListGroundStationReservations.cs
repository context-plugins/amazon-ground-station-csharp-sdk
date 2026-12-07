using System;
using System.Text.Json.Serialization;
using AmazonGroundStation.Core.Enum;

namespace AmazonGroundStation.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<ReservationTypeListGroundStationReservations>))]
public sealed class ReservationTypeListGroundStationReservations : OpenStringEnum<ReservationTypeListGroundStationReservations>
{
    private ReservationTypeListGroundStationReservations(string value) : base(value)
    {
    }

    public static readonly ReservationTypeListGroundStationReservations Maintenance = new("MAINTENANCE");

    public static readonly ReservationTypeListGroundStationReservations Contact = new("CONTACT");

    public TResult Match<TResult>(Func<TResult> onMaintenance,
        Func<TResult> onContact,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Maintenance => onMaintenance(),
            _ when this == Contact => onContact(),
            _ => otherwise(Value)
        };

    public void Match(Action onMaintenance, Action onContact, Action<string> otherwise)
    {
        if (this == Maintenance) onMaintenance();
        else if (this == Contact) onContact();
        else otherwise(Value);
    }
}
