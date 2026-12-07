using System;
using System.Text.Json.Serialization;
using AmazonGroundStation.Core.Enum;

namespace AmazonGroundStation.Models.Enums;

/// <summary>
/// Type of a ground station reservation.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ReservationType>))]
public sealed class ReservationType : OpenStringEnum<ReservationType>
{
    private ReservationType(string value) : base(value)
    {
    }

    public static readonly ReservationType Maintenance = new("MAINTENANCE");

    public static readonly ReservationType Contact = new("CONTACT");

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
