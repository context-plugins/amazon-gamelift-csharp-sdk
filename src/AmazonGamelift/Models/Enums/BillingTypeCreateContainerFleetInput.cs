using System;
using System.Text.Json.Serialization;
using AmazonGamelift.Core.Enum;

namespace AmazonGamelift.Models.Enums;

/// <summary>
/// Indicates whether to use On-Demand or Spot instances for this fleet. Learn more about when to use On-Demand versus Spot Instances. This fleet property can't be changed after the fleet is created. By default, this property is set to ON_DEMAND. You can't update this fleet property later.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<BillingTypeCreateContainerFleetInput>))]
public sealed class BillingTypeCreateContainerFleetInput : OpenStringEnum<BillingTypeCreateContainerFleetInput>
{
    private BillingTypeCreateContainerFleetInput(string value) : base(value)
    {
    }

    public static readonly BillingTypeCreateContainerFleetInput OnDemand = new("ON_DEMAND");

    public static readonly BillingTypeCreateContainerFleetInput Spot = new("SPOT");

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
