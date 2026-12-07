using System;
using System.Text.Json.Serialization;
using AmazonGamelift.Core.Enum;

namespace AmazonGamelift.Models.Enums;

/// <summary>
/// Indicates health status of the game server. A request that includes this parameter updates the game server's LastHealthCheckTime timestamp.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<HealthCheck>))]
public sealed class HealthCheck : OpenStringEnum<HealthCheck>
{
    private HealthCheck(string value) : base(value)
    {
    }

    public static readonly HealthCheck Healthy = new("HEALTHY");

    public TResult Match<TResult>(Func<TResult> onHealthy, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Healthy => onHealthy(),
            _ => otherwise(Value)
        };

    public void Match(Action onHealthy, Action<string> otherwise)
    {
        if (this == Healthy) onHealthy();
        else otherwise(Value);
    }
}
