using System;
using System.Text.Json.Serialization;
using AmazonGamelift.Core.Enum;

namespace AmazonGamelift.Models.Enums;

/// <summary>
/// The current status of the application resource. Possible statuses include the following: INITIALIZED: Amazon GameLift Streams has received the request and is initiating the work flow to create an application. PROCESSING: The create application work flow is in process. Amazon GameLift Streams is copying the content and caching for future deployment in a stream group. READY: The application is ready to deploy in a stream group. ERROR: An error occurred when setting up the application. See StatusReason for more information. DELETING: Amazon GameLift Streams is in the process of deleting the appli
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StatusVariantLtvzng>))]
public sealed class StatusVariantLtvzng : OpenStringEnum<StatusVariantLtvzng>
{
    private StatusVariantLtvzng(string value) : base(value)
    {
    }

    public static readonly StatusVariantLtvzng Initialized = new("INITIALIZED");

    public static readonly StatusVariantLtvzng Processing = new("PROCESSING");

    public static readonly StatusVariantLtvzng Ready = new("READY");

    public static readonly StatusVariantLtvzng Deleting = new("DELETING");

    public static readonly StatusVariantLtvzng Error = new("ERROR");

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
