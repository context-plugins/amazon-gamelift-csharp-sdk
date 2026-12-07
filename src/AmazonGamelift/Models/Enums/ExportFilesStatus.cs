using System;
using System.Text.Json.Serialization;
using AmazonGamelift.Core.Enum;

namespace AmazonGamelift.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<ExportFilesStatus>))]
public sealed class ExportFilesStatus : OpenStringEnum<ExportFilesStatus>
{
    private ExportFilesStatus(string value) : base(value)
    {
    }

    public static readonly ExportFilesStatus Succeeded = new("SUCCEEDED");

    public static readonly ExportFilesStatus Failed = new("FAILED");

    public static readonly ExportFilesStatus Pending = new("PENDING");

    public TResult Match<TResult>(Func<TResult> onSucceeded,
        Func<TResult> onFailed,
        Func<TResult> onPending,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Succeeded => onSucceeded(),
            _ when this == Failed => onFailed(),
            _ when this == Pending => onPending(),
            _ => otherwise(Value)
        };

    public void Match(Action onSucceeded, Action onFailed, Action onPending, Action<string> otherwise)
    {
        if (this == Succeeded) onSucceeded();
        else if (this == Failed) onFailed();
        else if (this == Pending) onPending();
        else otherwise(Value);
    }
}
