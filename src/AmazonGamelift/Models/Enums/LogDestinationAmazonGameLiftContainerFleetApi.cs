using System;
using System.Text.Json.Serialization;
using AmazonGamelift.Core.Enum;

namespace AmazonGamelift.Models.Enums;

/// <summary>
/// The type of log collection to use for a fleet. CLOUDWATCH -- (default value) Send logs to an Amazon CloudWatch log group that you define. Each container emits a log stream, which is organized in the log group. S3 -- Store logs in an Amazon S3 bucket that you define. This bucket must reside in the fleet's home Amazon Web Services Region. NONE -- Don't collect container logs.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<LogDestinationAmazonGameLiftContainerFleetApi>))]
public sealed class LogDestinationAmazonGameLiftContainerFleetApi : OpenStringEnum<LogDestinationAmazonGameLiftContainerFleetApi>
{
    private LogDestinationAmazonGameLiftContainerFleetApi(string value) : base(value)
    {
    }

    public static readonly LogDestinationAmazonGameLiftContainerFleetApi None = new("NONE");

    public static readonly LogDestinationAmazonGameLiftContainerFleetApi Cloudwatch = new("CLOUDWATCH");

    public static readonly LogDestinationAmazonGameLiftContainerFleetApi S3 = new("S3");

    public TResult Match<TResult>(Func<TResult> onNone,
        Func<TResult> onCloudwatch,
        Func<TResult> onS3,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == None => onNone(),
            _ when this == Cloudwatch => onCloudwatch(),
            _ when this == S3 => onS3(),
            _ => otherwise(Value)
        };

    public void Match(Action onNone, Action onCloudwatch, Action onS3, Action<string> otherwise)
    {
        if (this == None) onNone();
        else if (this == Cloudwatch) onCloudwatch();
        else if (this == S3) onS3();
        else otherwise(Value);
    }
}
