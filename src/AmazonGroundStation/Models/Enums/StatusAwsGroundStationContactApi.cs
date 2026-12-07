using System;
using System.Text.Json.Serialization;
using AmazonGroundStation.Core.Enum;

namespace AmazonGroundStation.Models.Enums;

/// <summary>
/// Status of a dataflow endpoint.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StatusAwsGroundStationContactApi>))]
public sealed class StatusAwsGroundStationContactApi : OpenStringEnum<StatusAwsGroundStationContactApi>
{
    private StatusAwsGroundStationContactApi(string value) : base(value)
    {
    }

    public static readonly StatusAwsGroundStationContactApi Created = new("created");

    public static readonly StatusAwsGroundStationContactApi Creating = new("creating");

    public static readonly StatusAwsGroundStationContactApi Deleted = new("deleted");

    public static readonly StatusAwsGroundStationContactApi Deleting = new("deleting");

    public static readonly StatusAwsGroundStationContactApi Failed = new("failed");

    public TResult Match<TResult>(Func<TResult> onCreated,
        Func<TResult> onCreating,
        Func<TResult> onDeleted,
        Func<TResult> onDeleting,
        Func<TResult> onFailed,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Created => onCreated(),
            _ when this == Creating => onCreating(),
            _ when this == Deleted => onDeleted(),
            _ when this == Deleting => onDeleting(),
            _ when this == Failed => onFailed(),
            _ => otherwise(Value)
        };

    public void Match(Action onCreated,
        Action onCreating,
        Action onDeleted,
        Action onDeleting,
        Action onFailed,
        Action<string> otherwise)
    {
        if (this == Created) onCreated();
        else if (this == Creating) onCreating();
        else if (this == Deleted) onDeleted();
        else if (this == Deleting) onDeleting();
        else if (this == Failed) onFailed();
        else otherwise(Value);
    }
}
