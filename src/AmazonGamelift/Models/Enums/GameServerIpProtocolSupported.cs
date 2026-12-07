using System;
using System.Text.Json.Serialization;
using AmazonGamelift.Core.Enum;

namespace AmazonGamelift.Models.Enums;

/// <summary>
/// The IP protocol that your game servers support for player connections through player gateway. If the value is set to IPv4, GameLift will install and execute a lightweight IP translation software on fleet instances to receive and transform incoming IPv6 traffic to IPv4. If the value is set to DUAL_STACK, the lightweight IP translation software will not be installed on fleet instances. DUAL_STACK provides slightly better performance than IPv4.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<GameServerIpProtocolSupported>))]
public sealed class GameServerIpProtocolSupported : OpenStringEnum<GameServerIpProtocolSupported>
{
    private GameServerIpProtocolSupported(string value) : base(value)
    {
    }

    public static readonly GameServerIpProtocolSupported IPv4 = new("IPv4");

    public static readonly GameServerIpProtocolSupported DualStack = new("DUAL_STACK");

    public TResult Match<TResult>(Func<TResult> onIPv4, Func<TResult> onDualStack, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == IPv4 => onIPv4(),
            _ when this == DualStack => onDualStack(),
            _ => otherwise(Value)
        };

    public void Match(Action onIPv4, Action onDualStack, Action<string> otherwise)
    {
        if (this == IPv4) onIPv4();
        else if (this == DualStack) onDualStack();
        else otherwise(Value);
    }
}
