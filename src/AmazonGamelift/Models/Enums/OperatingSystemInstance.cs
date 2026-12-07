using System;
using System.Text.Json.Serialization;
using AmazonGamelift.Core.Enum;

namespace AmazonGamelift.Models.Enums;

/// <summary>
/// Operating system that is running on this EC2 instance. Amazon Linux 2 (AL2) will reach end of support on 6/30/2026. See more details in the Amazon Linux 2 FAQs. For game servers that are hosted on AL2 and use server SDK version 4.x for Amazon GameLift Servers, first update the game server build to server SDK 5.x, and then deploy to AL2023 instances. See Migrate to server SDK version 5.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<OperatingSystemInstance>))]
public sealed class OperatingSystemInstance : OpenStringEnum<OperatingSystemInstance>
{
    private OperatingSystemInstance(string value) : base(value)
    {
    }

    public static readonly OperatingSystemInstance Windows2012 = new("WINDOWS_2012");

    public static readonly OperatingSystemInstance AmazonLinux = new("AMAZON_LINUX");

    public static readonly OperatingSystemInstance AmazonLinux2 = new("AMAZON_LINUX_2");

    public static readonly OperatingSystemInstance Windows2016 = new("WINDOWS_2016");

    public static readonly OperatingSystemInstance AmazonLinux2023 = new("AMAZON_LINUX_2023");

    public static readonly OperatingSystemInstance Windows2022 = new("WINDOWS_2022");

    public TResult Match<TResult>(Func<TResult> onWindows2012,
        Func<TResult> onAmazonLinux,
        Func<TResult> onAmazonLinux2,
        Func<TResult> onWindows2016,
        Func<TResult> onAmazonLinux2023,
        Func<TResult> onWindows2022,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Windows2012 => onWindows2012(),
            _ when this == AmazonLinux => onAmazonLinux(),
            _ when this == AmazonLinux2 => onAmazonLinux2(),
            _ when this == Windows2016 => onWindows2016(),
            _ when this == AmazonLinux2023 => onAmazonLinux2023(),
            _ when this == Windows2022 => onWindows2022(),
            _ => otherwise(Value)
        };

    public void Match(Action onWindows2012,
        Action onAmazonLinux,
        Action onAmazonLinux2,
        Action onWindows2016,
        Action onAmazonLinux2023,
        Action onWindows2022,
        Action<string> otherwise)
    {
        if (this == Windows2012) onWindows2012();
        else if (this == AmazonLinux) onAmazonLinux();
        else if (this == AmazonLinux2) onAmazonLinux2();
        else if (this == Windows2016) onWindows2016();
        else if (this == AmazonLinux2023) onAmazonLinux2023();
        else if (this == Windows2022) onWindows2022();
        else otherwise(Value);
    }
}
