using System;
using System.Text.Json.Serialization;
using AmazonGroundStation.Core.Enum;

namespace AmazonGroundStation.Models.Enums;

/// <summary>
/// The error code identifying the type of validation failure. See the Troubleshooting Invalid Ephemerides guide for error code details.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ErrorCode>))]
public sealed class ErrorCode : OpenStringEnum<ErrorCode>
{
    private ErrorCode(string value) : base(value)
    {
    }

    public static readonly ErrorCode InternalError = new("INTERNAL_ERROR");

    public static readonly ErrorCode MismatchedSatcatId = new("MISMATCHED_SATCAT_ID");

    public static readonly ErrorCode OemVersionUnsupported = new("OEM_VERSION_UNSUPPORTED");

    public static readonly ErrorCode OriginatorMissing = new("ORIGINATOR_MISSING");

    public static readonly ErrorCode CreationDateMissing = new("CREATION_DATE_MISSING");

    public static readonly ErrorCode ObjectNameMissing = new("OBJECT_NAME_MISSING");

    public static readonly ErrorCode ObjectIdMissing = new("OBJECT_ID_MISSING");

    public static readonly ErrorCode RefFrameUnsupported = new("REF_FRAME_UNSUPPORTED");

    public static readonly ErrorCode RefFrameEpochUnsupported = new("REF_FRAME_EPOCH_UNSUPPORTED");

    public static readonly ErrorCode TimeSystemUnsupported = new("TIME_SYSTEM_UNSUPPORTED");

    public static readonly ErrorCode CenterBodyUnsupported = new("CENTER_BODY_UNSUPPORTED");

    public static readonly ErrorCode InterpolationMissing = new("INTERPOLATION_MISSING");

    public static readonly ErrorCode InterpolationDegreeInvalid = new("INTERPOLATION_DEGREE_INVALID");

    public static readonly ErrorCode AzElSegmentListMissing = new("AZ_EL_SEGMENT_LIST_MISSING");

    public static readonly ErrorCode InsufficientTimeAzEl = new("INSUFFICIENT_TIME_AZ_EL");

    public static readonly ErrorCode StartTimeInFuture = new("START_TIME_IN_FUTURE");

    public static readonly ErrorCode EndTimeInPast = new("END_TIME_IN_PAST");

    public static readonly ErrorCode ExpirationTimeTooEarly = new("EXPIRATION_TIME_TOO_EARLY");

    public static readonly ErrorCode StartTimeMetadataTooEarly = new("START_TIME_METADATA_TOO_EARLY");

    public static readonly ErrorCode StopTimeMetadataTooLate = new("STOP_TIME_METADATA_TOO_LATE");

    public static readonly ErrorCode AzElSegmentEndTimeBeforeStartTime = new(
        "AZ_EL_SEGMENT_END_TIME_BEFORE_START_TIME");

    public static readonly ErrorCode AzElSegmentTimesOverlap = new("AZ_EL_SEGMENT_TIMES_OVERLAP");

    public static readonly ErrorCode AzElSegmentsOutOfOrder = new("AZ_EL_SEGMENTS_OUT_OF_ORDER");

    public static readonly ErrorCode TimeAzElItemsOutOfOrder = new("TIME_AZ_EL_ITEMS_OUT_OF_ORDER");

    public static readonly ErrorCode MeanMotionInvalid = new("MEAN_MOTION_INVALID");

    public static readonly ErrorCode TimeAzElAzRadianRangeInvalid = new("TIME_AZ_EL_AZ_RADIAN_RANGE_INVALID");

    public static readonly ErrorCode TimeAzElElRadianRangeInvalid = new("TIME_AZ_EL_EL_RADIAN_RANGE_INVALID");

    public static readonly ErrorCode TimeAzElAzDegreeRangeInvalid = new("TIME_AZ_EL_AZ_DEGREE_RANGE_INVALID");

    public static readonly ErrorCode TimeAzElElDegreeRangeInvalid = new("TIME_AZ_EL_EL_DEGREE_RANGE_INVALID");

    public static readonly ErrorCode TimeAzElAngleUnitsInvalid = new("TIME_AZ_EL_ANGLE_UNITS_INVALID");

    public static readonly ErrorCode InsufficientKmsPermissions = new("INSUFFICIENT_KMS_PERMISSIONS");

    public static readonly ErrorCode FileFormatInvalid = new("FILE_FORMAT_INVALID");

    public static readonly ErrorCode AzElSegmentReferenceEpochInvalid = new("AZ_EL_SEGMENT_REFERENCE_EPOCH_INVALID");

    public static readonly ErrorCode AzElSegmentStartTimeInvalid = new("AZ_EL_SEGMENT_START_TIME_INVALID");

    public static readonly ErrorCode AzElSegmentEndTimeInvalid = new("AZ_EL_SEGMENT_END_TIME_INVALID");

    public static readonly ErrorCode AzElSegmentValidTimeRangeInvalid = new("AZ_EL_SEGMENT_VALID_TIME_RANGE_INVALID");

    public static readonly ErrorCode AzElSegmentEndTimeTooLate = new("AZ_EL_SEGMENT_END_TIME_TOO_LATE");

    public static readonly ErrorCode AzElTotalDurationExceeded = new("AZ_EL_TOTAL_DURATION_EXCEEDED");

    public TResult Match<TResult>(Func<TResult> onInternalError,
        Func<TResult> onMismatchedSatcatId,
        Func<TResult> onOemVersionUnsupported,
        Func<TResult> onOriginatorMissing,
        Func<TResult> onCreationDateMissing,
        Func<TResult> onObjectNameMissing,
        Func<TResult> onObjectIdMissing,
        Func<TResult> onRefFrameUnsupported,
        Func<TResult> onRefFrameEpochUnsupported,
        Func<TResult> onTimeSystemUnsupported,
        Func<TResult> onCenterBodyUnsupported,
        Func<TResult> onInterpolationMissing,
        Func<TResult> onInterpolationDegreeInvalid,
        Func<TResult> onAzElSegmentListMissing,
        Func<TResult> onInsufficientTimeAzEl,
        Func<TResult> onStartTimeInFuture,
        Func<TResult> onEndTimeInPast,
        Func<TResult> onExpirationTimeTooEarly,
        Func<TResult> onStartTimeMetadataTooEarly,
        Func<TResult> onStopTimeMetadataTooLate,
        Func<TResult> onAzElSegmentEndTimeBeforeStartTime,
        Func<TResult> onAzElSegmentTimesOverlap,
        Func<TResult> onAzElSegmentsOutOfOrder,
        Func<TResult> onTimeAzElItemsOutOfOrder,
        Func<TResult> onMeanMotionInvalid,
        Func<TResult> onTimeAzElAzRadianRangeInvalid,
        Func<TResult> onTimeAzElElRadianRangeInvalid,
        Func<TResult> onTimeAzElAzDegreeRangeInvalid,
        Func<TResult> onTimeAzElElDegreeRangeInvalid,
        Func<TResult> onTimeAzElAngleUnitsInvalid,
        Func<TResult> onInsufficientKmsPermissions,
        Func<TResult> onFileFormatInvalid,
        Func<TResult> onAzElSegmentReferenceEpochInvalid,
        Func<TResult> onAzElSegmentStartTimeInvalid,
        Func<TResult> onAzElSegmentEndTimeInvalid,
        Func<TResult> onAzElSegmentValidTimeRangeInvalid,
        Func<TResult> onAzElSegmentEndTimeTooLate,
        Func<TResult> onAzElTotalDurationExceeded,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == InternalError => onInternalError(),
            _ when this == MismatchedSatcatId => onMismatchedSatcatId(),
            _ when this == OemVersionUnsupported => onOemVersionUnsupported(),
            _ when this == OriginatorMissing => onOriginatorMissing(),
            _ when this == CreationDateMissing => onCreationDateMissing(),
            _ when this == ObjectNameMissing => onObjectNameMissing(),
            _ when this == ObjectIdMissing => onObjectIdMissing(),
            _ when this == RefFrameUnsupported => onRefFrameUnsupported(),
            _ when this == RefFrameEpochUnsupported => onRefFrameEpochUnsupported(),
            _ when this == TimeSystemUnsupported => onTimeSystemUnsupported(),
            _ when this == CenterBodyUnsupported => onCenterBodyUnsupported(),
            _ when this == InterpolationMissing => onInterpolationMissing(),
            _ when this == InterpolationDegreeInvalid => onInterpolationDegreeInvalid(),
            _ when this == AzElSegmentListMissing => onAzElSegmentListMissing(),
            _ when this == InsufficientTimeAzEl => onInsufficientTimeAzEl(),
            _ when this == StartTimeInFuture => onStartTimeInFuture(),
            _ when this == EndTimeInPast => onEndTimeInPast(),
            _ when this == ExpirationTimeTooEarly => onExpirationTimeTooEarly(),
            _ when this == StartTimeMetadataTooEarly => onStartTimeMetadataTooEarly(),
            _ when this == StopTimeMetadataTooLate => onStopTimeMetadataTooLate(),
            _ when this == AzElSegmentEndTimeBeforeStartTime => onAzElSegmentEndTimeBeforeStartTime(),
            _ when this == AzElSegmentTimesOverlap => onAzElSegmentTimesOverlap(),
            _ when this == AzElSegmentsOutOfOrder => onAzElSegmentsOutOfOrder(),
            _ when this == TimeAzElItemsOutOfOrder => onTimeAzElItemsOutOfOrder(),
            _ when this == MeanMotionInvalid => onMeanMotionInvalid(),
            _ when this == TimeAzElAzRadianRangeInvalid => onTimeAzElAzRadianRangeInvalid(),
            _ when this == TimeAzElElRadianRangeInvalid => onTimeAzElElRadianRangeInvalid(),
            _ when this == TimeAzElAzDegreeRangeInvalid => onTimeAzElAzDegreeRangeInvalid(),
            _ when this == TimeAzElElDegreeRangeInvalid => onTimeAzElElDegreeRangeInvalid(),
            _ when this == TimeAzElAngleUnitsInvalid => onTimeAzElAngleUnitsInvalid(),
            _ when this == InsufficientKmsPermissions => onInsufficientKmsPermissions(),
            _ when this == FileFormatInvalid => onFileFormatInvalid(),
            _ when this == AzElSegmentReferenceEpochInvalid => onAzElSegmentReferenceEpochInvalid(),
            _ when this == AzElSegmentStartTimeInvalid => onAzElSegmentStartTimeInvalid(),
            _ when this == AzElSegmentEndTimeInvalid => onAzElSegmentEndTimeInvalid(),
            _ when this == AzElSegmentValidTimeRangeInvalid => onAzElSegmentValidTimeRangeInvalid(),
            _ when this == AzElSegmentEndTimeTooLate => onAzElSegmentEndTimeTooLate(),
            _ when this == AzElTotalDurationExceeded => onAzElTotalDurationExceeded(),
            _ => otherwise(Value)
        };

    public void Match(Action onInternalError,
        Action onMismatchedSatcatId,
        Action onOemVersionUnsupported,
        Action onOriginatorMissing,
        Action onCreationDateMissing,
        Action onObjectNameMissing,
        Action onObjectIdMissing,
        Action onRefFrameUnsupported,
        Action onRefFrameEpochUnsupported,
        Action onTimeSystemUnsupported,
        Action onCenterBodyUnsupported,
        Action onInterpolationMissing,
        Action onInterpolationDegreeInvalid,
        Action onAzElSegmentListMissing,
        Action onInsufficientTimeAzEl,
        Action onStartTimeInFuture,
        Action onEndTimeInPast,
        Action onExpirationTimeTooEarly,
        Action onStartTimeMetadataTooEarly,
        Action onStopTimeMetadataTooLate,
        Action onAzElSegmentEndTimeBeforeStartTime,
        Action onAzElSegmentTimesOverlap,
        Action onAzElSegmentsOutOfOrder,
        Action onTimeAzElItemsOutOfOrder,
        Action onMeanMotionInvalid,
        Action onTimeAzElAzRadianRangeInvalid,
        Action onTimeAzElElRadianRangeInvalid,
        Action onTimeAzElAzDegreeRangeInvalid,
        Action onTimeAzElElDegreeRangeInvalid,
        Action onTimeAzElAngleUnitsInvalid,
        Action onInsufficientKmsPermissions,
        Action onFileFormatInvalid,
        Action onAzElSegmentReferenceEpochInvalid,
        Action onAzElSegmentStartTimeInvalid,
        Action onAzElSegmentEndTimeInvalid,
        Action onAzElSegmentValidTimeRangeInvalid,
        Action onAzElSegmentEndTimeTooLate,
        Action onAzElTotalDurationExceeded,
        Action<string> otherwise)
    {
        if (this == InternalError) onInternalError();
        else if (this == MismatchedSatcatId) onMismatchedSatcatId();
        else if (this == OemVersionUnsupported) onOemVersionUnsupported();
        else if (this == OriginatorMissing) onOriginatorMissing();
        else if (this == CreationDateMissing) onCreationDateMissing();
        else if (this == ObjectNameMissing) onObjectNameMissing();
        else if (this == ObjectIdMissing) onObjectIdMissing();
        else if (this == RefFrameUnsupported) onRefFrameUnsupported();
        else if (this == RefFrameEpochUnsupported) onRefFrameEpochUnsupported();
        else if (this == TimeSystemUnsupported) onTimeSystemUnsupported();
        else if (this == CenterBodyUnsupported) onCenterBodyUnsupported();
        else if (this == InterpolationMissing) onInterpolationMissing();
        else if (this == InterpolationDegreeInvalid) onInterpolationDegreeInvalid();
        else if (this == AzElSegmentListMissing) onAzElSegmentListMissing();
        else if (this == InsufficientTimeAzEl) onInsufficientTimeAzEl();
        else if (this == StartTimeInFuture) onStartTimeInFuture();
        else if (this == EndTimeInPast) onEndTimeInPast();
        else if (this == ExpirationTimeTooEarly) onExpirationTimeTooEarly();
        else if (this == StartTimeMetadataTooEarly) onStartTimeMetadataTooEarly();
        else if (this == StopTimeMetadataTooLate) onStopTimeMetadataTooLate();
        else if (this == AzElSegmentEndTimeBeforeStartTime) onAzElSegmentEndTimeBeforeStartTime();
        else if (this == AzElSegmentTimesOverlap) onAzElSegmentTimesOverlap();
        else if (this == AzElSegmentsOutOfOrder) onAzElSegmentsOutOfOrder();
        else if (this == TimeAzElItemsOutOfOrder) onTimeAzElItemsOutOfOrder();
        else if (this == MeanMotionInvalid) onMeanMotionInvalid();
        else if (this == TimeAzElAzRadianRangeInvalid) onTimeAzElAzRadianRangeInvalid();
        else if (this == TimeAzElElRadianRangeInvalid) onTimeAzElElRadianRangeInvalid();
        else if (this == TimeAzElAzDegreeRangeInvalid) onTimeAzElAzDegreeRangeInvalid();
        else if (this == TimeAzElElDegreeRangeInvalid) onTimeAzElElDegreeRangeInvalid();
        else if (this == TimeAzElAngleUnitsInvalid) onTimeAzElAngleUnitsInvalid();
        else if (this == InsufficientKmsPermissions) onInsufficientKmsPermissions();
        else if (this == FileFormatInvalid) onFileFormatInvalid();
        else if (this == AzElSegmentReferenceEpochInvalid) onAzElSegmentReferenceEpochInvalid();
        else if (this == AzElSegmentStartTimeInvalid) onAzElSegmentStartTimeInvalid();
        else if (this == AzElSegmentEndTimeInvalid) onAzElSegmentEndTimeInvalid();
        else if (this == AzElSegmentValidTimeRangeInvalid) onAzElSegmentValidTimeRangeInvalid();
        else if (this == AzElSegmentEndTimeTooLate) onAzElSegmentEndTimeTooLate();
        else if (this == AzElTotalDurationExceeded) onAzElTotalDurationExceeded();
        else otherwise(Value);
    }
}
