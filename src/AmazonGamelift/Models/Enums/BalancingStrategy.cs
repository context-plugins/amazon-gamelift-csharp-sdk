using System;
using System.Text.Json.Serialization;
using AmazonGamelift.Core.Enum;

namespace AmazonGamelift.Models.Enums;

/// <summary>
/// Indicates how Amazon GameLift Servers FleetIQ balances the use of Spot Instances and On-Demand Instances in the game server group. Method options include the following: SPOT_ONLY - Only Spot Instances are used in the game server group. If Spot Instances are unavailable or not viable for game hosting, the game server group provides no hosting capacity until Spot Instances can again be used. Until then, no new instances are started, and the existing nonviable Spot Instances are terminated (after current gameplay ends) and are not replaced. SPOT_PREFERRED - (default value) Spot Instances are used
/// </summary>
[JsonConverter(typeof(StringEnumConverter<BalancingStrategy>))]
public sealed class BalancingStrategy : OpenStringEnum<BalancingStrategy>
{
    private BalancingStrategy(string value) : base(value)
    {
    }

    public static readonly BalancingStrategy SpotOnly = new("SPOT_ONLY");

    public static readonly BalancingStrategy SpotPreferred = new("SPOT_PREFERRED");

    public static readonly BalancingStrategy OnDemandOnly = new("ON_DEMAND_ONLY");

    public TResult Match<TResult>(Func<TResult> onSpotOnly,
        Func<TResult> onSpotPreferred,
        Func<TResult> onOnDemandOnly,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == SpotOnly => onSpotOnly(),
            _ when this == SpotPreferred => onSpotPreferred(),
            _ when this == OnDemandOnly => onOnDemandOnly(),
            _ => otherwise(Value)
        };

    public void Match(Action onSpotOnly, Action onSpotPreferred, Action onOnDemandOnly, Action<string> otherwise)
    {
        if (this == SpotOnly) onSpotOnly();
        else if (this == SpotPreferred) onSpotPreferred();
        else if (this == OnDemandOnly) onOnDemandOnly();
        else otherwise(Value);
    }
}
