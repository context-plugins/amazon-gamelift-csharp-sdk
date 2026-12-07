using System;
using System.Text.Json.Serialization;
using AmazonGamelift.Core.Enum;

namespace AmazonGamelift.Models.Enums;

/// <summary>
/// The type of Amazon Web Services resource that receives the game session placement insight logs. This value is required. Valid values are: CLOUDWATCH -- an Amazon CloudWatch Logs log group. S3 -- an Amazon S3 bucket. FIREHOSE -- an Amazon Data Firehose delivery stream.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<LogDestination>))]
public sealed class LogDestination : OpenStringEnum<LogDestination>
{
    private LogDestination(string value) : base(value)
    {
    }

    public static readonly LogDestination Cloudwatch = new("CLOUDWATCH");

    public static readonly LogDestination S3 = new("S3");

    public static readonly LogDestination Firehose = new("FIREHOSE");

    public TResult Match<TResult>(Func<TResult> onCloudwatch,
        Func<TResult> onS3,
        Func<TResult> onFirehose,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Cloudwatch => onCloudwatch(),
            _ when this == S3 => onS3(),
            _ when this == Firehose => onFirehose(),
            _ => otherwise(Value)
        };

    public void Match(Action onCloudwatch, Action onS3, Action onFirehose, Action<string> otherwise)
    {
        if (this == Cloudwatch) onCloudwatch();
        else if (this == S3) onS3();
        else if (this == Firehose) onFirehose();
        else otherwise(Value);
    }
}
