using System;
using System.Text.Json.Serialization;
using AmazonGroundStation.Core.Enum;

namespace AmazonGroundStation.Models.Enums;

/// <summary>
/// Reason that an ephemeris failed validation. Appears only when the status is INVALID.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<InvalidReason>))]
public sealed class InvalidReason : OpenStringEnum<InvalidReason>
{
    private InvalidReason(string value) : base(value)
    {
    }

    public static readonly InvalidReason MetadataInvalid = new("METADATA_INVALID");

    public static readonly InvalidReason TimeRangeInvalid = new("TIME_RANGE_INVALID");

    public static readonly InvalidReason TrajectoryInvalid = new("TRAJECTORY_INVALID");

    public static readonly InvalidReason KmsKeyInvalid = new("KMS_KEY_INVALID");

    public static readonly InvalidReason ValidationError = new("VALIDATION_ERROR");

    public TResult Match<TResult>(Func<TResult> onMetadataInvalid,
        Func<TResult> onTimeRangeInvalid,
        Func<TResult> onTrajectoryInvalid,
        Func<TResult> onKmsKeyInvalid,
        Func<TResult> onValidationError,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == MetadataInvalid => onMetadataInvalid(),
            _ when this == TimeRangeInvalid => onTimeRangeInvalid(),
            _ when this == TrajectoryInvalid => onTrajectoryInvalid(),
            _ when this == KmsKeyInvalid => onKmsKeyInvalid(),
            _ when this == ValidationError => onValidationError(),
            _ => otherwise(Value)
        };

    public void Match(Action onMetadataInvalid,
        Action onTimeRangeInvalid,
        Action onTrajectoryInvalid,
        Action onKmsKeyInvalid,
        Action onValidationError,
        Action<string> otherwise)
    {
        if (this == MetadataInvalid) onMetadataInvalid();
        else if (this == TimeRangeInvalid) onTimeRangeInvalid();
        else if (this == TrajectoryInvalid) onTrajectoryInvalid();
        else if (this == KmsKeyInvalid) onKmsKeyInvalid();
        else if (this == ValidationError) onValidationError();
        else otherwise(Value);
    }
}
