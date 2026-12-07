using System;
using System.Text.Json.Serialization;
using AmazonGamelift.Core.Enum;

namespace AmazonGamelift.Models.Enums;

/// <summary>
/// The strategy Amazon GameLift Servers will use to automatically scale your capacity to and from zero instances in response to game session activity. Game session activity refers to any active running sessions or game session requests. Possible ZeroCapacityStrategy types include: MANUAL -- (default value) Amazon GameLift Servers will not update capacity to and from zero on your behalf. SCALE_TO_AND_FROM_ZERO -- Amazon GameLift Servers will automatically scale out MinSize and DesiredInstances from 0 to 1 in response to a game session request, and will scale in MinSize and DesiredInstances to 0 af
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ZeroCapacityStrategy>))]
public sealed class ZeroCapacityStrategy : OpenStringEnum<ZeroCapacityStrategy>
{
    private ZeroCapacityStrategy(string value) : base(value)
    {
    }

    public static readonly ZeroCapacityStrategy Manual = new("MANUAL");

    public static readonly ZeroCapacityStrategy ScaleToAndFromZero = new("SCALE_TO_AND_FROM_ZERO");

    public TResult Match<TResult>(Func<TResult> onManual,
        Func<TResult> onScaleToAndFromZero,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Manual => onManual(),
            _ when this == ScaleToAndFromZero => onScaleToAndFromZero(),
            _ => otherwise(Value)
        };

    public void Match(Action onManual, Action onScaleToAndFromZero, Action<string> otherwise)
    {
        if (this == Manual) onManual();
        else if (this == ScaleToAndFromZero) onScaleToAndFromZero();
        else otherwise(Value);
    }
}
