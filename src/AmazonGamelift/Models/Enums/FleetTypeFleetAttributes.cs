using System;
using System.Text.Json.Serialization;
using AmazonGamelift.Core.Enum;

namespace AmazonGamelift.Models.Enums;

/// <summary>
/// Indicates whether the fleet uses On-Demand or Spot instances. For more information, see On-Demand versus Spot Instances. This fleet property can't be changed after the fleet is created.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<FleetTypeFleetAttributes>))]
public sealed class FleetTypeFleetAttributes : OpenStringEnum<FleetTypeFleetAttributes>
{
    private FleetTypeFleetAttributes(string value) : base(value)
    {
    }

    public static readonly FleetTypeFleetAttributes OnDemand = new("ON_DEMAND");

    public static readonly FleetTypeFleetAttributes Spot = new("SPOT");

    public TResult Match<TResult>(Func<TResult> onOnDemand, Func<TResult> onSpot, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == OnDemand => onOnDemand(),
            _ when this == Spot => onSpot(),
            _ => otherwise(Value)
        };

    public void Match(Action onOnDemand, Action onSpot, Action<string> otherwise)
    {
        if (this == OnDemand) onOnDemand();
        else if (this == Spot) onSpot();
        else otherwise(Value);
    }
}
