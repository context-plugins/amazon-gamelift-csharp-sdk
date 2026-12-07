using System;
using System.Text.Json.Serialization;
using AmazonGamelift.Core.Enum;

namespace AmazonGamelift.Models.Enums;

/// <summary>
/// The current status of the shader cache. Possible statuses include the following: INITIALIZED: Amazon GameLift Streams received the request and is preparing the shader cache. PROCESSING: Amazon GameLift Streams is replicating the shader cache to the streaming locations in the associated stream groups. READY: The shader cache is replicated and available for use in stream sessions. DELETING: Amazon GameLift Streams is deleting the shader cache. ERROR: An error occurred during shader cache processing. Create a new shader cache to try again.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StatusShaderCacheSummary>))]
public sealed class StatusShaderCacheSummary : OpenStringEnum<StatusShaderCacheSummary>
{
    private StatusShaderCacheSummary(string value) : base(value)
    {
    }

    public static readonly StatusShaderCacheSummary Initialized = new("INITIALIZED");

    public static readonly StatusShaderCacheSummary Processing = new("PROCESSING");

    public static readonly StatusShaderCacheSummary Ready = new("READY");

    public static readonly StatusShaderCacheSummary Deleting = new("DELETING");

    public static readonly StatusShaderCacheSummary Error = new("ERROR");

    public TResult Match<TResult>(Func<TResult> onInitialized,
        Func<TResult> onProcessing,
        Func<TResult> onReady,
        Func<TResult> onDeleting,
        Func<TResult> onError,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Initialized => onInitialized(),
            _ when this == Processing => onProcessing(),
            _ when this == Ready => onReady(),
            _ when this == Deleting => onDeleting(),
            _ when this == Error => onError(),
            _ => otherwise(Value)
        };

    public void Match(Action onInitialized,
        Action onProcessing,
        Action onReady,
        Action onDeleting,
        Action onError,
        Action<string> otherwise)
    {
        if (this == Initialized) onInitialized();
        else if (this == Processing) onProcessing();
        else if (this == Ready) onReady();
        else if (this == Deleting) onDeleting();
        else if (this == Error) onError();
        else otherwise(Value);
    }
}
