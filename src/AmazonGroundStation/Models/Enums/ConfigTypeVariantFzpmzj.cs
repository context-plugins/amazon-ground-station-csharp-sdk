using System;
using System.Text.Json.Serialization;
using AmazonGroundStation.Core.Enum;

namespace AmazonGroundStation.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<ConfigTypeVariantFzpmzj>))]
public sealed class ConfigTypeVariantFzpmzj : OpenStringEnum<ConfigTypeVariantFzpmzj>
{
    private ConfigTypeVariantFzpmzj(string value) : base(value)
    {
    }

    public static readonly ConfigTypeVariantFzpmzj AntennaDownlink = new("antenna-downlink");

    public static readonly ConfigTypeVariantFzpmzj AntennaDownlinkDemodDecode = new("antenna-downlink-demod-decode");

    public static readonly ConfigTypeVariantFzpmzj Tracking = new("tracking");

    public static readonly ConfigTypeVariantFzpmzj DataflowEndpoint = new("dataflow-endpoint");

    public static readonly ConfigTypeVariantFzpmzj AntennaUplink = new("antenna-uplink");

    public static readonly ConfigTypeVariantFzpmzj UplinkEcho = new("uplink-echo");

    public static readonly ConfigTypeVariantFzpmzj S3Recording = new("s3-recording");

    public static readonly ConfigTypeVariantFzpmzj TelemetrySink = new("telemetry-sink");

    public TResult Match<TResult>(Func<TResult> onAntennaDownlink,
        Func<TResult> onAntennaDownlinkDemodDecode,
        Func<TResult> onTracking,
        Func<TResult> onDataflowEndpoint,
        Func<TResult> onAntennaUplink,
        Func<TResult> onUplinkEcho,
        Func<TResult> onS3Recording,
        Func<TResult> onTelemetrySink,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == AntennaDownlink => onAntennaDownlink(),
            _ when this == AntennaDownlinkDemodDecode => onAntennaDownlinkDemodDecode(),
            _ when this == Tracking => onTracking(),
            _ when this == DataflowEndpoint => onDataflowEndpoint(),
            _ when this == AntennaUplink => onAntennaUplink(),
            _ when this == UplinkEcho => onUplinkEcho(),
            _ when this == S3Recording => onS3Recording(),
            _ when this == TelemetrySink => onTelemetrySink(),
            _ => otherwise(Value)
        };

    public void Match(Action onAntennaDownlink,
        Action onAntennaDownlinkDemodDecode,
        Action onTracking,
        Action onDataflowEndpoint,
        Action onAntennaUplink,
        Action onUplinkEcho,
        Action onS3Recording,
        Action onTelemetrySink,
        Action<string> otherwise)
    {
        if (this == AntennaDownlink) onAntennaDownlink();
        else if (this == AntennaDownlinkDemodDecode) onAntennaDownlinkDemodDecode();
        else if (this == Tracking) onTracking();
        else if (this == DataflowEndpoint) onDataflowEndpoint();
        else if (this == AntennaUplink) onAntennaUplink();
        else if (this == UplinkEcho) onUplinkEcho();
        else if (this == S3Recording) onS3Recording();
        else if (this == TelemetrySink) onTelemetrySink();
        else otherwise(Value);
    }
}
