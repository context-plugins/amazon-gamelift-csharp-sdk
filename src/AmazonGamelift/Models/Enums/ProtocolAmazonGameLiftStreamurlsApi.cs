using System;
using System.Text.Json.Serialization;
using AmazonGamelift.Core.Enum;

namespace AmazonGamelift.Models.Enums;

/// <summary>
/// The data transport protocol used for stream sessions started from this stream URL.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ProtocolAmazonGameLiftStreamurlsApi>))]
public sealed class ProtocolAmazonGameLiftStreamurlsApi : OpenStringEnum<ProtocolAmazonGameLiftStreamurlsApi>
{
    private ProtocolAmazonGameLiftStreamurlsApi(string value) : base(value)
    {
    }

    public static readonly ProtocolAmazonGameLiftStreamurlsApi WebRtc = new("WebRTC");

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
