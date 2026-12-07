using System;
using System.Text.Json.Serialization;
using AmazonGroundStation.Core.Enum;

namespace AmazonGroundStation.Models.Enums;

/// <summary>
/// Status of a contact.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ContactStatus>))]
public sealed class ContactStatus : OpenStringEnum<ContactStatus>
{
    private ContactStatus(string value) : base(value)
    {
    }

    public static readonly ContactStatus Scheduling = new("SCHEDULING");

    public static readonly ContactStatus FailedToSchedule = new("FAILED_TO_SCHEDULE");

    public static readonly ContactStatus Scheduled = new("SCHEDULED");

    public static readonly ContactStatus Cancelled = new("CANCELLED");

    public static readonly ContactStatus AwsCancelled = new("AWS_CANCELLED");

    public static readonly ContactStatus Prepass = new("PREPASS");

    public static readonly ContactStatus Pass = new("PASS");

    public static readonly ContactStatus Postpass = new("POSTPASS");

    public static readonly ContactStatus Completed = new("COMPLETED");

    public static readonly ContactStatus Failed = new("FAILED");

    public static readonly ContactStatus Available = new("AVAILABLE");

    public static readonly ContactStatus Cancelling = new("CANCELLING");

    public static readonly ContactStatus AwsFailed = new("AWS_FAILED");

    public TResult Match<TResult>(Func<TResult> onScheduling,
        Func<TResult> onFailedToSchedule,
        Func<TResult> onScheduled,
        Func<TResult> onCancelled,
        Func<TResult> onAwsCancelled,
        Func<TResult> onPrepass,
        Func<TResult> onPass,
        Func<TResult> onPostpass,
        Func<TResult> onCompleted,
        Func<TResult> onFailed,
        Func<TResult> onAvailable,
        Func<TResult> onCancelling,
        Func<TResult> onAwsFailed,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Scheduling => onScheduling(),
            _ when this == FailedToSchedule => onFailedToSchedule(),
            _ when this == Scheduled => onScheduled(),
            _ when this == Cancelled => onCancelled(),
            _ when this == AwsCancelled => onAwsCancelled(),
            _ when this == Prepass => onPrepass(),
            _ when this == Pass => onPass(),
            _ when this == Postpass => onPostpass(),
            _ when this == Completed => onCompleted(),
            _ when this == Failed => onFailed(),
            _ when this == Available => onAvailable(),
            _ when this == Cancelling => onCancelling(),
            _ when this == AwsFailed => onAwsFailed(),
            _ => otherwise(Value)
        };

    public void Match(Action onScheduling,
        Action onFailedToSchedule,
        Action onScheduled,
        Action onCancelled,
        Action onAwsCancelled,
        Action onPrepass,
        Action onPass,
        Action onPostpass,
        Action onCompleted,
        Action onFailed,
        Action onAvailable,
        Action onCancelling,
        Action onAwsFailed,
        Action<string> otherwise)
    {
        if (this == Scheduling) onScheduling();
        else if (this == FailedToSchedule) onFailedToSchedule();
        else if (this == Scheduled) onScheduled();
        else if (this == Cancelled) onCancelled();
        else if (this == AwsCancelled) onAwsCancelled();
        else if (this == Prepass) onPrepass();
        else if (this == Pass) onPass();
        else if (this == Postpass) onPostpass();
        else if (this == Completed) onCompleted();
        else if (this == Failed) onFailed();
        else if (this == Available) onAvailable();
        else if (this == Cancelling) onCancelling();
        else if (this == AwsFailed) onAwsFailed();
        else otherwise(Value);
    }
}
