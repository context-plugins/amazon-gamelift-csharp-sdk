using System;
using System.Text.Json.Serialization;
using AmazonGamelift.Core.Enum;

namespace AmazonGamelift.Models.Enums;

/// <summary>
/// A short description of the status reason when the application is in ERROR status.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StatusReasonAmazonGameLiftApplicationsApi>))]
public sealed class StatusReasonAmazonGameLiftApplicationsApi : OpenStringEnum<StatusReasonAmazonGameLiftApplicationsApi>
{
    private StatusReasonAmazonGameLiftApplicationsApi(string value) : base(value)
    {
    }

    public static readonly StatusReasonAmazonGameLiftApplicationsApi InternalError = new("internalError");

    public static readonly StatusReasonAmazonGameLiftApplicationsApi AccessDenied = new("accessDenied");

    public static readonly StatusReasonAmazonGameLiftApplicationsApi SourceModified = new("sourceModified");

    public TResult Match<TResult>(Func<TResult> onInternalError,
        Func<TResult> onAccessDenied,
        Func<TResult> onSourceModified,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == InternalError => onInternalError(),
            _ when this == AccessDenied => onAccessDenied(),
            _ when this == SourceModified => onSourceModified(),
            _ => otherwise(Value)
        };

    public void Match(Action onInternalError, Action onAccessDenied, Action onSourceModified, Action<string> otherwise)
    {
        if (this == InternalError) onInternalError();
        else if (this == AccessDenied) onAccessDenied();
        else if (this == SourceModified) onSourceModified();
        else otherwise(Value);
    }
}
