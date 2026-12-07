using System;
using System.Text.Json.Serialization;
using AmazonGroundStation.Core.Enum;

namespace AmazonGroundStation.Models.Enums;

/// <summary>
/// Status of the agent associated with the downlink dataflow endpoint
/// </summary>
[JsonConverter(typeof(StringEnumConverter<AgentStatusDownlinkAwsGroundStationAgentEndpointDetails>))]
public sealed class AgentStatusDownlinkAwsGroundStationAgentEndpointDetails : OpenStringEnum<AgentStatusDownlinkAwsGroundStationAgentEndpointDetails>
{
    private AgentStatusDownlinkAwsGroundStationAgentEndpointDetails(string value) : base(value)
    {
    }

    public static readonly AgentStatusDownlinkAwsGroundStationAgentEndpointDetails Success = new("SUCCESS");

    public static readonly AgentStatusDownlinkAwsGroundStationAgentEndpointDetails Failed = new("FAILED");

    public static readonly AgentStatusDownlinkAwsGroundStationAgentEndpointDetails Active = new("ACTIVE");

    public static readonly AgentStatusDownlinkAwsGroundStationAgentEndpointDetails Inactive = new("INACTIVE");

    public TResult Match<TResult>(Func<TResult> onSuccess,
        Func<TResult> onFailed,
        Func<TResult> onActive,
        Func<TResult> onInactive,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Success => onSuccess(),
            _ when this == Failed => onFailed(),
            _ when this == Active => onActive(),
            _ when this == Inactive => onInactive(),
            _ => otherwise(Value)
        };

    public void Match(Action onSuccess, Action onFailed, Action onActive, Action onInactive, Action<string> otherwise)
    {
        if (this == Success) onSuccess();
        else if (this == Failed) onFailed();
        else if (this == Active) onActive();
        else if (this == Inactive) onInactive();
        else otherwise(Value);
    }
}
