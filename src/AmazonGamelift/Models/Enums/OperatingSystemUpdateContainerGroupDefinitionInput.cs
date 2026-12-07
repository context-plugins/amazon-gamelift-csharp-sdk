using System;
using System.Text.Json.Serialization;
using AmazonGamelift.Core.Enum;

namespace AmazonGamelift.Models.Enums;

/// <summary>
/// The platform that all containers in the group use. Containers in a group must run on the same operating system. Amazon Linux 2 (AL2) will reach end of support on 6/30/2026. See more details in the Amazon Linux 2 FAQs. For game servers that are hosted on AL2 and use server SDK version 4.x for Amazon GameLift Servers, first update the game server build to server SDK 5.x, and then deploy to AL2023 instances. See Migrate to server SDK version 5.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<OperatingSystemUpdateContainerGroupDefinitionInput>))]
public sealed class OperatingSystemUpdateContainerGroupDefinitionInput : OpenStringEnum<OperatingSystemUpdateContainerGroupDefinitionInput>
{
    private OperatingSystemUpdateContainerGroupDefinitionInput(string value) : base(value)
    {
    }

    public static readonly OperatingSystemUpdateContainerGroupDefinitionInput AmazonLinux2023 = new(
        "AMAZON_LINUX_2023");

    public TResult Match<TResult>(Func<TResult> onAmazonLinux2023, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == AmazonLinux2023 => onAmazonLinux2023(),
            _ => otherwise(Value)
        };

    public void Match(Action onAmazonLinux2023, Action<string> otherwise)
    {
        if (this == AmazonLinux2023) onAmazonLinux2023();
        else otherwise(Value);
    }
}
