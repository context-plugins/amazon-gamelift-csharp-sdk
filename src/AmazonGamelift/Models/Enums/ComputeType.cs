using System;
using System.Text.Json.Serialization;
using AmazonGamelift.Core.Enum;

namespace AmazonGamelift.Models.Enums;

/// <summary>
/// The type of compute resource used to host your game servers. EC2 – The game server build is deployed to Amazon EC2 instances for cloud hosting. This is the default setting. ANYWHERE – Game servers and supporting software are deployed to compute resources that you provide and manage. With this compute type, you can also set the AnywhereConfiguration parameter.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ComputeType>))]
public sealed class ComputeType : OpenStringEnum<ComputeType>
{
    private ComputeType(string value) : base(value)
    {
    }

    public static readonly ComputeType Ec2 = new("EC2");

    public static readonly ComputeType Anywhere = new("ANYWHERE");

    public TResult Match<TResult>(Func<TResult> onEc2, Func<TResult> onAnywhere, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Ec2 => onEc2(),
            _ when this == Anywhere => onAnywhere(),
            _ => otherwise(Value)
        };

    public void Match(Action onEc2, Action onAnywhere, Action<string> otherwise)
    {
        if (this == Ec2) onEc2();
        else if (this == Anywhere) onAnywhere();
        else otherwise(Value);
    }
}
