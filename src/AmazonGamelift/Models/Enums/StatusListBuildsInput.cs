using System;
using System.Text.Json.Serialization;
using AmazonGamelift.Core.Enum;

namespace AmazonGamelift.Models.Enums;

/// <summary>
/// Build status to filter results by. To retrieve all builds, leave this parameter empty. Possible build statuses include the following: INITIALIZED -- A new build has been defined, but no files have been uploaded. You cannot create fleets for builds that are in this status. When a build is successfully created, the build status is set to this value. READY -- The game build has been successfully uploaded. You can now create new fleets for this build. FAILED -- The game build upload failed. You cannot create new fleets for this build.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StatusListBuildsInput>))]
public sealed class StatusListBuildsInput : OpenStringEnum<StatusListBuildsInput>
{
    private StatusListBuildsInput(string value) : base(value)
    {
    }

    public static readonly StatusListBuildsInput Initialized = new("INITIALIZED");

    public static readonly StatusListBuildsInput Ready = new("READY");

    public static readonly StatusListBuildsInput Failed = new("FAILED");

    public TResult Match<TResult>(Func<TResult> onInitialized,
        Func<TResult> onReady,
        Func<TResult> onFailed,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Initialized => onInitialized(),
            _ when this == Ready => onReady(),
            _ when this == Failed => onFailed(),
            _ => otherwise(Value)
        };

    public void Match(Action onInitialized, Action onReady, Action onFailed, Action<string> otherwise)
    {
        if (this == Initialized) onInitialized();
        else if (this == Ready) onReady();
        else if (this == Failed) onFailed();
        else otherwise(Value);
    }
}
