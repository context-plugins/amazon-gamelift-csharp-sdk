using System;
using System.Text.Json.Serialization;
using AmazonGamelift.Core.Enum;

namespace AmazonGamelift.Models.Enums;

/// <summary>
/// The type of compute resource used to host your game servers. You can use your own compute resources with Amazon GameLift Servers Anywhere or use Amazon EC2 instances with managed Amazon GameLift Servers.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ComputeTypeFleetAttributes>))]
public sealed class ComputeTypeFleetAttributes : OpenStringEnum<ComputeTypeFleetAttributes>
{
    private ComputeTypeFleetAttributes(string value) : base(value)
    {
    }

    public static readonly ComputeTypeFleetAttributes Ec2 = new("EC2");

    public static readonly ComputeTypeFleetAttributes Anywhere = new("ANYWHERE");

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
