using System;
using System.Text.Json.Serialization;
using AmazonGamelift.Core.Enum;

namespace AmazonGamelift.Models.Enums;

/// <summary>
/// Determines what actions to take if a deployment fails validation. If the fleet is multi-location, this strategy applies across all fleet locations. ROLLBACK -- Returns all of the fleet's containers to the last successful deployment. MAINTAIN -- Keeps the containers that failed validation in place so that you can inspect them, and returns all other containers to the last successful deployment. Use this option when you're deploying a container image that you want to be able to debug on failure. Default value: MAINTAIN
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ImpairmentStrategy>))]
public sealed class ImpairmentStrategy : OpenStringEnum<ImpairmentStrategy>
{
    private ImpairmentStrategy(string value) : base(value)
    {
    }

    public static readonly ImpairmentStrategy Maintain = new("MAINTAIN");

    public static readonly ImpairmentStrategy Rollback = new("ROLLBACK");

    public TResult Match<TResult>(Func<TResult> onMaintain,
        Func<TResult> onRollback,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Maintain => onMaintain(),
            _ when this == Rollback => onRollback(),
            _ => otherwise(Value)
        };

    public void Match(Action onMaintain, Action onRollback, Action<string> otherwise)
    {
        if (this == Maintain) onMaintain();
        else if (this == Rollback) onRollback();
        else otherwise(Value);
    }
}
