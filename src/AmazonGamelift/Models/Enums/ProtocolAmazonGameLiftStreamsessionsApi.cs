using System;
using System.Text.Json.Serialization;
using AmazonGamelift.Core.Enum;

namespace AmazonGamelift.Models.Enums;

/// <summary>
/// The data transfer protocol in use with the stream session.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ProtocolAmazonGameLiftStreamsessionsApi>))]
public sealed class ProtocolAmazonGameLiftStreamsessionsApi : OpenStringEnum<ProtocolAmazonGameLiftStreamsessionsApi>
{
    private ProtocolAmazonGameLiftStreamsessionsApi(string value) : base(value)
    {
    }

    public static readonly ProtocolAmazonGameLiftStreamsessionsApi WebRtc = new("WebRTC");

    public TResult Match<TResult>(Func<TResult> onWebRtc, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == WebRtc => onWebRtc(),
            _ => otherwise(Value)
        };

    public void Match(Action onWebRtc, Action<string> otherwise)
    {
        if (this == WebRtc) onWebRtc();
        else otherwise(Value);
    }
}
