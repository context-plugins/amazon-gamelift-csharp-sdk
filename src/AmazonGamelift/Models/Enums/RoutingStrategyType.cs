using System;
using System.Text.Json.Serialization;
using AmazonGamelift.Core.Enum;

namespace AmazonGamelift.Models.Enums;

/// <summary>
/// The routing type to filter results on. Use this parameter to retrieve only aliases with a certain routing type. To retrieve all aliases, leave this parameter empty. Possible routing types include the following: SIMPLE -- The alias resolves to one specific fleet. Use this type when routing to active fleets. TERMINAL -- The alias does not resolve to a fleet but instead can be used to display a message to the user. A terminal alias throws a TerminalRoutingStrategyException with the RoutingStrategy message embedded.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<RoutingStrategyType>))]
public sealed class RoutingStrategyType : OpenStringEnum<RoutingStrategyType>
{
    private RoutingStrategyType(string value) : base(value)
    {
    }

    public static readonly RoutingStrategyType Simple = new("SIMPLE");

    public static readonly RoutingStrategyType Terminal = new("TERMINAL");

    public TResult Match<TResult>(Func<TResult> onSimple, Func<TResult> onTerminal, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Simple => onSimple(),
            _ when this == Terminal => onTerminal(),
            _ => otherwise(Value)
        };

    public void Match(Action onSimple, Action onTerminal, Action<string> otherwise)
    {
        if (this == Simple) onSimple();
        else if (this == Terminal) onTerminal();
        else otherwise(Value);
    }
}
