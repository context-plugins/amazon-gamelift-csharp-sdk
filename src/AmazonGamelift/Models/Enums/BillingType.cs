using System;
using System.Text.Json.Serialization;
using AmazonGamelift.Core.Enum;

namespace AmazonGamelift.Models.Enums;

/// <summary>
/// Indicates whether the fleet uses On-Demand or Spot instances for this fleet. Learn more about when to use On-Demand versus Spot Instances. You can't update this fleet property. By default, this property is set to ON_DEMAND.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<BillingType>))]
public sealed class BillingType : OpenStringEnum<BillingType>
{
    private BillingType(string value) : base(value)
    {
    }

    public static readonly BillingType OnDemand = new("ON_DEMAND");

    public static readonly BillingType Spot = new("SPOT");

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
