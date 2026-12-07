using System;
using System.Text.Json.Serialization;
using AmazonGroundStation.Core.Enum;

namespace AmazonGroundStation.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<HealthReason>))]
public sealed class HealthReason : OpenStringEnum<HealthReason>
{
    private HealthReason(string value) : base(value)
    {
    }

    public static readonly HealthReason NoRegisteredAgent = new("NO_REGISTERED_AGENT");

    public static readonly HealthReason InvalidIpOwnership = new("INVALID_IP_OWNERSHIP");

    public static readonly HealthReason NotAuthorizedToCreateSlr = new("NOT_AUTHORIZED_TO_CREATE_SLR");

    public static readonly HealthReason UnverifiedIpOwnership = new("UNVERIFIED_IP_OWNERSHIP");

    public static readonly HealthReason InitializingDataplane = new("INITIALIZING_DATAPLANE");

    public static readonly HealthReason DataplaneFailure = new("DATAPLANE_FAILURE");

    public static readonly HealthReason Healthy = new("HEALTHY");

    public TResult Match<TResult>(Func<TResult> onNoRegisteredAgent,
        Func<TResult> onInvalidIpOwnership,
        Func<TResult> onNotAuthorizedToCreateSlr,
        Func<TResult> onUnverifiedIpOwnership,
        Func<TResult> onInitializingDataplane,
        Func<TResult> onDataplaneFailure,
        Func<TResult> onHealthy,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == NoRegisteredAgent => onNoRegisteredAgent(),
            _ when this == InvalidIpOwnership => onInvalidIpOwnership(),
            _ when this == NotAuthorizedToCreateSlr => onNotAuthorizedToCreateSlr(),
            _ when this == UnverifiedIpOwnership => onUnverifiedIpOwnership(),
            _ when this == InitializingDataplane => onInitializingDataplane(),
            _ when this == DataplaneFailure => onDataplaneFailure(),
            _ when this == Healthy => onHealthy(),
            _ => otherwise(Value)
        };

    public void Match(Action onNoRegisteredAgent,
        Action onInvalidIpOwnership,
        Action onNotAuthorizedToCreateSlr,
        Action onUnverifiedIpOwnership,
        Action onInitializingDataplane,
        Action onDataplaneFailure,
        Action onHealthy,
        Action<string> otherwise)
    {
        if (this == NoRegisteredAgent) onNoRegisteredAgent();
        else if (this == InvalidIpOwnership) onInvalidIpOwnership();
        else if (this == NotAuthorizedToCreateSlr) onNotAuthorizedToCreateSlr();
        else if (this == UnverifiedIpOwnership) onUnverifiedIpOwnership();
        else if (this == InitializingDataplane) onInitializingDataplane();
        else if (this == DataplaneFailure) onDataplaneFailure();
        else if (this == Healthy) onHealthy();
        else otherwise(Value);
    }
}
