using System;
using System.Text.Json.Serialization;
using AmazonGamelift.Core.Enum;

namespace AmazonGamelift.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<PriorityOrder>))]
public sealed class PriorityOrder : OpenStringEnum<PriorityOrder>
{
    private PriorityOrder(string value) : base(value)
    {
    }

    public static readonly PriorityOrder Latency = new("LATENCY");

    public static readonly PriorityOrder Cost = new("COST");

    public static readonly PriorityOrder Destination = new("DESTINATION");

    public static readonly PriorityOrder Location = new("LOCATION");

    public TResult Match<TResult>(Func<TResult> onLatency,
        Func<TResult> onCost,
        Func<TResult> onDestination,
        Func<TResult> onLocation,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Latency => onLatency(),
            _ when this == Cost => onCost(),
            _ when this == Destination => onDestination(),
            _ when this == Location => onLocation(),
            _ => otherwise(Value)
        };

    public void Match(Action onLatency,
        Action onCost,
        Action onDestination,
        Action onLocation,
        Action<string> otherwise)
    {
        if (this == Latency) onLatency();
        else if (this == Cost) onCost();
        else if (this == Destination) onDestination();
        else if (this == Location) onLocation();
        else otherwise(Value);
    }
}
