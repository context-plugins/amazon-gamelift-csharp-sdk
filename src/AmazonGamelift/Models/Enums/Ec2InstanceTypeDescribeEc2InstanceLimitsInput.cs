using System;
using System.Text.Json.Serialization;
using AmazonGamelift.Core.Enum;

namespace AmazonGamelift.Models.Enums;

/// <summary>
/// Name of an Amazon EC2 instance type that is supported in Amazon GameLift Servers. A fleet instance type determines the computing resources of each instance in the fleet, including CPU, memory, storage, and networking capacity. Do not specify a value for this parameter to retrieve limits for all instance types.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<Ec2InstanceTypeDescribeEc2InstanceLimitsInput>))]
public sealed class Ec2InstanceTypeDescribeEc2InstanceLimitsInput : OpenStringEnum<Ec2InstanceTypeDescribeEc2InstanceLimitsInput>
{
    private Ec2InstanceTypeDescribeEc2InstanceLimitsInput(string value) : base(value)
    {
    }

    public static readonly Ec2InstanceTypeDescribeEc2InstanceLimitsInput T2Micro = new("t2.micro");

    public static readonly Ec2InstanceTypeDescribeEc2InstanceLimitsInput T2Small = new("t2.small");

    public static readonly Ec2InstanceTypeDescribeEc2InstanceLimitsInput T2Medium = new("t2.medium");

    public static readonly Ec2InstanceTypeDescribeEc2InstanceLimitsInput T2Large = new("t2.large");

    public static readonly Ec2InstanceTypeDescribeEc2InstanceLimitsInput C3Large = new("c3.large");

    public static readonly Ec2InstanceTypeDescribeEc2InstanceLimitsInput C3Xlarge = new("c3.xlarge");

    public static readonly Ec2InstanceTypeDescribeEc2InstanceLimitsInput C32Xlarge = new("c3.2xlarge");

    public static readonly Ec2InstanceTypeDescribeEc2InstanceLimitsInput C34Xlarge = new("c3.4xlarge");

    public static readonly Ec2InstanceTypeDescribeEc2InstanceLimitsInput C38Xlarge = new("c3.8xlarge");

    public static readonly Ec2InstanceTypeDescribeEc2InstanceLimitsInput C4Large = new("c4.large");

    public static readonly Ec2InstanceTypeDescribeEc2InstanceLimitsInput C4Xlarge = new("c4.xlarge");

    public static readonly Ec2InstanceTypeDescribeEc2InstanceLimitsInput C42Xlarge = new("c4.2xlarge");

    public static readonly Ec2InstanceTypeDescribeEc2InstanceLimitsInput C44Xlarge = new("c4.4xlarge");

    public static readonly Ec2InstanceTypeDescribeEc2InstanceLimitsInput C48Xlarge = new("c4.8xlarge");

    public static readonly Ec2InstanceTypeDescribeEc2InstanceLimitsInput C5Large = new("c5.large");

    public static readonly Ec2InstanceTypeDescribeEc2InstanceLimitsInput C5Xlarge = new("c5.xlarge");

    public static readonly Ec2InstanceTypeDescribeEc2InstanceLimitsInput C52Xlarge = new("c5.2xlarge");

    public static readonly Ec2InstanceTypeDescribeEc2InstanceLimitsInput C54Xlarge = new("c5.4xlarge");

    public static readonly Ec2InstanceTypeDescribeEc2InstanceLimitsInput C59Xlarge = new("c5.9xlarge");

    public static readonly Ec2InstanceTypeDescribeEc2InstanceLimitsInput C512Xlarge = new("c5.12xlarge");

    public static readonly Ec2InstanceTypeDescribeEc2InstanceLimitsInput C518Xlarge = new("c5.18xlarge");

    public static readonly Ec2InstanceTypeDescribeEc2InstanceLimitsInput C524Xlarge = new("c5.24xlarge");

    public static readonly Ec2InstanceTypeDescribeEc2InstanceLimitsInput C5ALarge = new("c5a.large");

    public static readonly Ec2InstanceTypeDescribeEc2InstanceLimitsInput C5AXlarge = new("c5a.xlarge");

    public static readonly Ec2InstanceTypeDescribeEc2InstanceLimitsInput C5A2Xlarge = new("c5a.2xlarge");

    public static readonly Ec2InstanceTypeDescribeEc2InstanceLimitsInput C5A4Xlarge = new("c5a.4xlarge");

    public static readonly Ec2InstanceTypeDescribeEc2InstanceLimitsInput C5A8Xlarge = new("c5a.8xlarge");

    public static readonly Ec2InstanceTypeDescribeEc2InstanceLimitsInput C5A12Xlarge = new("c5a.12xlarge");

    public static readonly Ec2InstanceTypeDescribeEc2InstanceLimitsInput C5A16Xlarge = new("c5a.16xlarge");

    public static readonly Ec2InstanceTypeDescribeEc2InstanceLimitsInput C5A24Xlarge = new("c5a.24xlarge");

    public static readonly Ec2InstanceTypeDescribeEc2InstanceLimitsInput R3Large = new("r3.large");

    public static readonly Ec2InstanceTypeDescribeEc2InstanceLimitsInput R3Xlarge = new("r3.xlarge");

    public static readonly Ec2InstanceTypeDescribeEc2InstanceLimitsInput R32Xlarge = new("r3.2xlarge");

    public static readonly Ec2InstanceTypeDescribeEc2InstanceLimitsInput R34Xlarge = new("r3.4xlarge");

    public static readonly Ec2InstanceTypeDescribeEc2InstanceLimitsInput R38Xlarge = new("r3.8xlarge");

    public static readonly Ec2InstanceTypeDescribeEc2InstanceLimitsInput R4Large = new("r4.large");

    public static readonly Ec2InstanceTypeDescribeEc2InstanceLimitsInput R4Xlarge = new("r4.xlarge");

    public static readonly Ec2InstanceTypeDescribeEc2InstanceLimitsInput R42Xlarge = new("r4.2xlarge");

    public static readonly Ec2InstanceTypeDescribeEc2InstanceLimitsInput R44Xlarge = new("r4.4xlarge");

    public static readonly Ec2InstanceTypeDescribeEc2InstanceLimitsInput R48Xlarge = new("r4.8xlarge");

    public static readonly Ec2InstanceTypeDescribeEc2InstanceLimitsInput R416Xlarge = new("r4.16xlarge");

    public static readonly Ec2InstanceTypeDescribeEc2InstanceLimitsInput R5Large = new("r5.large");

    public static readonly Ec2InstanceTypeDescribeEc2InstanceLimitsInput R5Xlarge = new("r5.xlarge");

    public static readonly Ec2InstanceTypeDescribeEc2InstanceLimitsInput R52Xlarge = new("r5.2xlarge");

    public static readonly Ec2InstanceTypeDescribeEc2InstanceLimitsInput R54Xlarge = new("r5.4xlarge");

    public static readonly Ec2InstanceTypeDescribeEc2InstanceLimitsInput R58Xlarge = new("r5.8xlarge");

    public static readonly Ec2InstanceTypeDescribeEc2InstanceLimitsInput R512Xlarge = new("r5.12xlarge");

    public static readonly Ec2InstanceTypeDescribeEc2InstanceLimitsInput R516Xlarge = new("r5.16xlarge");

    public static readonly Ec2InstanceTypeDescribeEc2InstanceLimitsInput R524Xlarge = new("r5.24xlarge");

    public static readonly Ec2InstanceTypeDescribeEc2InstanceLimitsInput R5ALarge = new("r5a.large");

    public static readonly Ec2InstanceTypeDescribeEc2InstanceLimitsInput R5AXlarge = new("r5a.xlarge");

    public static readonly Ec2InstanceTypeDescribeEc2InstanceLimitsInput R5A2Xlarge = new("r5a.2xlarge");

    public static readonly Ec2InstanceTypeDescribeEc2InstanceLimitsInput R5A4Xlarge = new("r5a.4xlarge");

    public static readonly Ec2InstanceTypeDescribeEc2InstanceLimitsInput R5A8Xlarge = new("r5a.8xlarge");

    public static readonly Ec2InstanceTypeDescribeEc2InstanceLimitsInput R5A12Xlarge = new("r5a.12xlarge");

    public static readonly Ec2InstanceTypeDescribeEc2InstanceLimitsInput R5A16Xlarge = new("r5a.16xlarge");

    public static readonly Ec2InstanceTypeDescribeEc2InstanceLimitsInput R5A24Xlarge = new("r5a.24xlarge");

    public static readonly Ec2InstanceTypeDescribeEc2InstanceLimitsInput M3Medium = new("m3.medium");

    public static readonly Ec2InstanceTypeDescribeEc2InstanceLimitsInput M3Large = new("m3.large");

    public static readonly Ec2InstanceTypeDescribeEc2InstanceLimitsInput M3Xlarge = new("m3.xlarge");

    public static readonly Ec2InstanceTypeDescribeEc2InstanceLimitsInput M32Xlarge = new("m3.2xlarge");

    public static readonly Ec2InstanceTypeDescribeEc2InstanceLimitsInput M4Large = new("m4.large");

    public static readonly Ec2InstanceTypeDescribeEc2InstanceLimitsInput M4Xlarge = new("m4.xlarge");

    public static readonly Ec2InstanceTypeDescribeEc2InstanceLimitsInput M42Xlarge = new("m4.2xlarge");

    public static readonly Ec2InstanceTypeDescribeEc2InstanceLimitsInput M44Xlarge = new("m4.4xlarge");

    public static readonly Ec2InstanceTypeDescribeEc2InstanceLimitsInput M410Xlarge = new("m4.10xlarge");

    public static readonly Ec2InstanceTypeDescribeEc2InstanceLimitsInput M5Large = new("m5.large");

    public static readonly Ec2InstanceTypeDescribeEc2InstanceLimitsInput M5Xlarge = new("m5.xlarge");

    public static readonly Ec2InstanceTypeDescribeEc2InstanceLimitsInput M52Xlarge = new("m5.2xlarge");

    public static readonly Ec2InstanceTypeDescribeEc2InstanceLimitsInput M54Xlarge = new("m5.4xlarge");

    public static readonly Ec2InstanceTypeDescribeEc2InstanceLimitsInput M58Xlarge = new("m5.8xlarge");

    public static readonly Ec2InstanceTypeDescribeEc2InstanceLimitsInput M512Xlarge = new("m5.12xlarge");

    public static readonly Ec2InstanceTypeDescribeEc2InstanceLimitsInput M516Xlarge = new("m5.16xlarge");

    public static readonly Ec2InstanceTypeDescribeEc2InstanceLimitsInput M524Xlarge = new("m5.24xlarge");

    public static readonly Ec2InstanceTypeDescribeEc2InstanceLimitsInput M5ALarge = new("m5a.large");

    public static readonly Ec2InstanceTypeDescribeEc2InstanceLimitsInput M5AXlarge = new("m5a.xlarge");

    public static readonly Ec2InstanceTypeDescribeEc2InstanceLimitsInput M5A2Xlarge = new("m5a.2xlarge");

    public static readonly Ec2InstanceTypeDescribeEc2InstanceLimitsInput M5A4Xlarge = new("m5a.4xlarge");

    public static readonly Ec2InstanceTypeDescribeEc2InstanceLimitsInput M5A8Xlarge = new("m5a.8xlarge");

    public static readonly Ec2InstanceTypeDescribeEc2InstanceLimitsInput M5A12Xlarge = new("m5a.12xlarge");

    public static readonly Ec2InstanceTypeDescribeEc2InstanceLimitsInput M5A16Xlarge = new("m5a.16xlarge");

    public static readonly Ec2InstanceTypeDescribeEc2InstanceLimitsInput M5A24Xlarge = new("m5a.24xlarge");

    public static readonly Ec2InstanceTypeDescribeEc2InstanceLimitsInput C5DLarge = new("c5d.large");

    public static readonly Ec2InstanceTypeDescribeEc2InstanceLimitsInput C5DXlarge = new("c5d.xlarge");

    public static readonly Ec2InstanceTypeDescribeEc2InstanceLimitsInput C5D2Xlarge = new("c5d.2xlarge");

    public static readonly Ec2InstanceTypeDescribeEc2InstanceLimitsInput C5D4Xlarge = new("c5d.4xlarge");

    public static readonly Ec2InstanceTypeDescribeEc2InstanceLimitsInput C5D9Xlarge = new("c5d.9xlarge");

    public static readonly Ec2InstanceTypeDescribeEc2InstanceLimitsInput C5D12Xlarge = new("c5d.12xlarge");

    public static readonly Ec2InstanceTypeDescribeEc2InstanceLimitsInput C5D18Xlarge = new("c5d.18xlarge");

    public static readonly Ec2InstanceTypeDescribeEc2InstanceLimitsInput C5D24Xlarge = new("c5d.24xlarge");

    public static readonly Ec2InstanceTypeDescribeEc2InstanceLimitsInput C6ALarge = new("c6a.large");

    public static readonly Ec2InstanceTypeDescribeEc2InstanceLimitsInput C6AXlarge = new("c6a.xlarge");

    public static readonly Ec2InstanceTypeDescribeEc2InstanceLimitsInput C6A2Xlarge = new("c6a.2xlarge");

    public static readonly Ec2InstanceTypeDescribeEc2InstanceLimitsInput C6A4Xlarge = new("c6a.4xlarge");

    public static readonly Ec2InstanceTypeDescribeEc2InstanceLimitsInput C6A8Xlarge = new("c6a.8xlarge");

    public static readonly Ec2InstanceTypeDescribeEc2InstanceLimitsInput C6A12Xlarge = new("c6a.12xlarge");

    public static readonly Ec2InstanceTypeDescribeEc2InstanceLimitsInput C6A16Xlarge = new("c6a.16xlarge");

    public static readonly Ec2InstanceTypeDescribeEc2InstanceLimitsInput C6A24Xlarge = new("c6a.24xlarge");

    public static readonly Ec2InstanceTypeDescribeEc2InstanceLimitsInput C6ILarge = new("c6i.large");

    public static readonly Ec2InstanceTypeDescribeEc2InstanceLimitsInput C6IXlarge = new("c6i.xlarge");

    public static readonly Ec2InstanceTypeDescribeEc2InstanceLimitsInput C6I2Xlarge = new("c6i.2xlarge");

    public static readonly Ec2InstanceTypeDescribeEc2InstanceLimitsInput C6I4Xlarge = new("c6i.4xlarge");

    public static readonly Ec2InstanceTypeDescribeEc2InstanceLimitsInput C6I8Xlarge = new("c6i.8xlarge");

    public static readonly Ec2InstanceTypeDescribeEc2InstanceLimitsInput C6I12Xlarge = new("c6i.12xlarge");

    public static readonly Ec2InstanceTypeDescribeEc2InstanceLimitsInput C6I16Xlarge = new("c6i.16xlarge");

    public static readonly Ec2InstanceTypeDescribeEc2InstanceLimitsInput C6I24Xlarge = new("c6i.24xlarge");

    public static readonly Ec2InstanceTypeDescribeEc2InstanceLimitsInput R5DLarge = new("r5d.large");

    public static readonly Ec2InstanceTypeDescribeEc2InstanceLimitsInput R5DXlarge = new("r5d.xlarge");

    public static readonly Ec2InstanceTypeDescribeEc2InstanceLimitsInput R5D2Xlarge = new("r5d.2xlarge");

    public static readonly Ec2InstanceTypeDescribeEc2InstanceLimitsInput R5D4Xlarge = new("r5d.4xlarge");

    public static readonly Ec2InstanceTypeDescribeEc2InstanceLimitsInput R5D8Xlarge = new("r5d.8xlarge");

    public static readonly Ec2InstanceTypeDescribeEc2InstanceLimitsInput R5D12Xlarge = new("r5d.12xlarge");

    public static readonly Ec2InstanceTypeDescribeEc2InstanceLimitsInput R5D16Xlarge = new("r5d.16xlarge");

    public static readonly Ec2InstanceTypeDescribeEc2InstanceLimitsInput R5D24Xlarge = new("r5d.24xlarge");

    public static readonly Ec2InstanceTypeDescribeEc2InstanceLimitsInput M6GMedium = new("m6g.medium");

    public static readonly Ec2InstanceTypeDescribeEc2InstanceLimitsInput M6GLarge = new("m6g.large");

    public static readonly Ec2InstanceTypeDescribeEc2InstanceLimitsInput M6GXlarge = new("m6g.xlarge");

    public static readonly Ec2InstanceTypeDescribeEc2InstanceLimitsInput M6G2Xlarge = new("m6g.2xlarge");

    public static readonly Ec2InstanceTypeDescribeEc2InstanceLimitsInput M6G4Xlarge = new("m6g.4xlarge");

    public static readonly Ec2InstanceTypeDescribeEc2InstanceLimitsInput M6G8Xlarge = new("m6g.8xlarge");

    public static readonly Ec2InstanceTypeDescribeEc2InstanceLimitsInput M6G12Xlarge = new("m6g.12xlarge");

    public static readonly Ec2InstanceTypeDescribeEc2InstanceLimitsInput M6G16Xlarge = new("m6g.16xlarge");

    public static readonly Ec2InstanceTypeDescribeEc2InstanceLimitsInput C6GMedium = new("c6g.medium");

    public static readonly Ec2InstanceTypeDescribeEc2InstanceLimitsInput C6GLarge = new("c6g.large");

    public static readonly Ec2InstanceTypeDescribeEc2InstanceLimitsInput C6GXlarge = new("c6g.xlarge");

    public static readonly Ec2InstanceTypeDescribeEc2InstanceLimitsInput C6G2Xlarge = new("c6g.2xlarge");

    public static readonly Ec2InstanceTypeDescribeEc2InstanceLimitsInput C6G4Xlarge = new("c6g.4xlarge");

    public static readonly Ec2InstanceTypeDescribeEc2InstanceLimitsInput C6G8Xlarge = new("c6g.8xlarge");

    public static readonly Ec2InstanceTypeDescribeEc2InstanceLimitsInput C6G12Xlarge = new("c6g.12xlarge");

    public static readonly Ec2InstanceTypeDescribeEc2InstanceLimitsInput C6G16Xlarge = new("c6g.16xlarge");

    public static readonly Ec2InstanceTypeDescribeEc2InstanceLimitsInput R6GMedium = new("r6g.medium");

    public static readonly Ec2InstanceTypeDescribeEc2InstanceLimitsInput R6GLarge = new("r6g.large");

    public static readonly Ec2InstanceTypeDescribeEc2InstanceLimitsInput R6GXlarge = new("r6g.xlarge");

    public static readonly Ec2InstanceTypeDescribeEc2InstanceLimitsInput R6G2Xlarge = new("r6g.2xlarge");

    public static readonly Ec2InstanceTypeDescribeEc2InstanceLimitsInput R6G4Xlarge = new("r6g.4xlarge");

    public static readonly Ec2InstanceTypeDescribeEc2InstanceLimitsInput R6G8Xlarge = new("r6g.8xlarge");

    public static readonly Ec2InstanceTypeDescribeEc2InstanceLimitsInput R6G12Xlarge = new("r6g.12xlarge");

    public static readonly Ec2InstanceTypeDescribeEc2InstanceLimitsInput R6G16Xlarge = new("r6g.16xlarge");

    public static readonly Ec2InstanceTypeDescribeEc2InstanceLimitsInput C6GnMedium = new("c6gn.medium");

    public static readonly Ec2InstanceTypeDescribeEc2InstanceLimitsInput C6GnLarge = new("c6gn.large");

    public static readonly Ec2InstanceTypeDescribeEc2InstanceLimitsInput C6GnXlarge = new("c6gn.xlarge");

    public static readonly Ec2InstanceTypeDescribeEc2InstanceLimitsInput C6Gn2Xlarge = new("c6gn.2xlarge");

    public static readonly Ec2InstanceTypeDescribeEc2InstanceLimitsInput C6Gn4Xlarge = new("c6gn.4xlarge");

    public static readonly Ec2InstanceTypeDescribeEc2InstanceLimitsInput C6Gn8Xlarge = new("c6gn.8xlarge");

    public static readonly Ec2InstanceTypeDescribeEc2InstanceLimitsInput C6Gn12Xlarge = new("c6gn.12xlarge");

    public static readonly Ec2InstanceTypeDescribeEc2InstanceLimitsInput C6Gn16Xlarge = new("c6gn.16xlarge");

    public static readonly Ec2InstanceTypeDescribeEc2InstanceLimitsInput C7GMedium = new("c7g.medium");

    public static readonly Ec2InstanceTypeDescribeEc2InstanceLimitsInput C7GLarge = new("c7g.large");

    public static readonly Ec2InstanceTypeDescribeEc2InstanceLimitsInput C7GXlarge = new("c7g.xlarge");

    public static readonly Ec2InstanceTypeDescribeEc2InstanceLimitsInput C7G2Xlarge = new("c7g.2xlarge");

    public static readonly Ec2InstanceTypeDescribeEc2InstanceLimitsInput C7G4Xlarge = new("c7g.4xlarge");

    public static readonly Ec2InstanceTypeDescribeEc2InstanceLimitsInput C7G8Xlarge = new("c7g.8xlarge");

    public static readonly Ec2InstanceTypeDescribeEc2InstanceLimitsInput C7G12Xlarge = new("c7g.12xlarge");

    public static readonly Ec2InstanceTypeDescribeEc2InstanceLimitsInput C7G16Xlarge = new("c7g.16xlarge");

    public static readonly Ec2InstanceTypeDescribeEc2InstanceLimitsInput R7GMedium = new("r7g.medium");

    public static readonly Ec2InstanceTypeDescribeEc2InstanceLimitsInput R7GLarge = new("r7g.large");

    public static readonly Ec2InstanceTypeDescribeEc2InstanceLimitsInput R7GXlarge = new("r7g.xlarge");

    public static readonly Ec2InstanceTypeDescribeEc2InstanceLimitsInput R7G2Xlarge = new("r7g.2xlarge");

    public static readonly Ec2InstanceTypeDescribeEc2InstanceLimitsInput R7G4Xlarge = new("r7g.4xlarge");

    public static readonly Ec2InstanceTypeDescribeEc2InstanceLimitsInput R7G8Xlarge = new("r7g.8xlarge");

    public static readonly Ec2InstanceTypeDescribeEc2InstanceLimitsInput R7G12Xlarge = new("r7g.12xlarge");

    public static readonly Ec2InstanceTypeDescribeEc2InstanceLimitsInput R7G16Xlarge = new("r7g.16xlarge");

    public static readonly Ec2InstanceTypeDescribeEc2InstanceLimitsInput M7GMedium = new("m7g.medium");

    public static readonly Ec2InstanceTypeDescribeEc2InstanceLimitsInput M7GLarge = new("m7g.large");

    public static readonly Ec2InstanceTypeDescribeEc2InstanceLimitsInput M7GXlarge = new("m7g.xlarge");

    public static readonly Ec2InstanceTypeDescribeEc2InstanceLimitsInput M7G2Xlarge = new("m7g.2xlarge");

    public static readonly Ec2InstanceTypeDescribeEc2InstanceLimitsInput M7G4Xlarge = new("m7g.4xlarge");

    public static readonly Ec2InstanceTypeDescribeEc2InstanceLimitsInput M7G8Xlarge = new("m7g.8xlarge");

    public static readonly Ec2InstanceTypeDescribeEc2InstanceLimitsInput M7G12Xlarge = new("m7g.12xlarge");

    public static readonly Ec2InstanceTypeDescribeEc2InstanceLimitsInput M7G16Xlarge = new("m7g.16xlarge");

    public static readonly Ec2InstanceTypeDescribeEc2InstanceLimitsInput G5GXlarge = new("g5g.xlarge");

    public static readonly Ec2InstanceTypeDescribeEc2InstanceLimitsInput G5G2Xlarge = new("g5g.2xlarge");

    public static readonly Ec2InstanceTypeDescribeEc2InstanceLimitsInput G5G4Xlarge = new("g5g.4xlarge");

    public static readonly Ec2InstanceTypeDescribeEc2InstanceLimitsInput G5G8Xlarge = new("g5g.8xlarge");

    public static readonly Ec2InstanceTypeDescribeEc2InstanceLimitsInput G5G16Xlarge = new("g5g.16xlarge");

    public static readonly Ec2InstanceTypeDescribeEc2InstanceLimitsInput R6ILarge = new("r6i.large");

    public static readonly Ec2InstanceTypeDescribeEc2InstanceLimitsInput R6IXlarge = new("r6i.xlarge");

    public static readonly Ec2InstanceTypeDescribeEc2InstanceLimitsInput R6I2Xlarge = new("r6i.2xlarge");

    public static readonly Ec2InstanceTypeDescribeEc2InstanceLimitsInput R6I4Xlarge = new("r6i.4xlarge");

    public static readonly Ec2InstanceTypeDescribeEc2InstanceLimitsInput R6I8Xlarge = new("r6i.8xlarge");

    public static readonly Ec2InstanceTypeDescribeEc2InstanceLimitsInput R6I12Xlarge = new("r6i.12xlarge");

    public static readonly Ec2InstanceTypeDescribeEc2InstanceLimitsInput R6I16Xlarge = new("r6i.16xlarge");

    public static readonly Ec2InstanceTypeDescribeEc2InstanceLimitsInput C6GdMedium = new("c6gd.medium");

    public static readonly Ec2InstanceTypeDescribeEc2InstanceLimitsInput C6GdLarge = new("c6gd.large");

    public static readonly Ec2InstanceTypeDescribeEc2InstanceLimitsInput C6GdXlarge = new("c6gd.xlarge");

    public static readonly Ec2InstanceTypeDescribeEc2InstanceLimitsInput C6Gd2Xlarge = new("c6gd.2xlarge");

    public static readonly Ec2InstanceTypeDescribeEc2InstanceLimitsInput C6Gd4Xlarge = new("c6gd.4xlarge");

    public static readonly Ec2InstanceTypeDescribeEc2InstanceLimitsInput C6Gd8Xlarge = new("c6gd.8xlarge");

    public static readonly Ec2InstanceTypeDescribeEc2InstanceLimitsInput C6Gd12Xlarge = new("c6gd.12xlarge");

    public static readonly Ec2InstanceTypeDescribeEc2InstanceLimitsInput C6Gd16Xlarge = new("c6gd.16xlarge");

    public static readonly Ec2InstanceTypeDescribeEc2InstanceLimitsInput C6InLarge = new("c6in.large");

    public static readonly Ec2InstanceTypeDescribeEc2InstanceLimitsInput C6InXlarge = new("c6in.xlarge");

    public static readonly Ec2InstanceTypeDescribeEc2InstanceLimitsInput C6In2Xlarge = new("c6in.2xlarge");

    public static readonly Ec2InstanceTypeDescribeEc2InstanceLimitsInput C6In4Xlarge = new("c6in.4xlarge");

    public static readonly Ec2InstanceTypeDescribeEc2InstanceLimitsInput C6In8Xlarge = new("c6in.8xlarge");

    public static readonly Ec2InstanceTypeDescribeEc2InstanceLimitsInput C6In12Xlarge = new("c6in.12xlarge");

    public static readonly Ec2InstanceTypeDescribeEc2InstanceLimitsInput C6In16Xlarge = new("c6in.16xlarge");

    public static readonly Ec2InstanceTypeDescribeEc2InstanceLimitsInput C7AMedium = new("c7a.medium");

    public static readonly Ec2InstanceTypeDescribeEc2InstanceLimitsInput C7ALarge = new("c7a.large");

    public static readonly Ec2InstanceTypeDescribeEc2InstanceLimitsInput C7AXlarge = new("c7a.xlarge");

    public static readonly Ec2InstanceTypeDescribeEc2InstanceLimitsInput C7A2Xlarge = new("c7a.2xlarge");

    public static readonly Ec2InstanceTypeDescribeEc2InstanceLimitsInput C7A4Xlarge = new("c7a.4xlarge");

    public static readonly Ec2InstanceTypeDescribeEc2InstanceLimitsInput C7A8Xlarge = new("c7a.8xlarge");

    public static readonly Ec2InstanceTypeDescribeEc2InstanceLimitsInput C7A12Xlarge = new("c7a.12xlarge");

    public static readonly Ec2InstanceTypeDescribeEc2InstanceLimitsInput C7A16Xlarge = new("c7a.16xlarge");

    public static readonly Ec2InstanceTypeDescribeEc2InstanceLimitsInput C7GdMedium = new("c7gd.medium");

    public static readonly Ec2InstanceTypeDescribeEc2InstanceLimitsInput C7GdLarge = new("c7gd.large");

    public static readonly Ec2InstanceTypeDescribeEc2InstanceLimitsInput C7GdXlarge = new("c7gd.xlarge");

    public static readonly Ec2InstanceTypeDescribeEc2InstanceLimitsInput C7Gd2Xlarge = new("c7gd.2xlarge");

    public static readonly Ec2InstanceTypeDescribeEc2InstanceLimitsInput C7Gd4Xlarge = new("c7gd.4xlarge");

    public static readonly Ec2InstanceTypeDescribeEc2InstanceLimitsInput C7Gd8Xlarge = new("c7gd.8xlarge");

    public static readonly Ec2InstanceTypeDescribeEc2InstanceLimitsInput C7Gd12Xlarge = new("c7gd.12xlarge");

    public static readonly Ec2InstanceTypeDescribeEc2InstanceLimitsInput C7Gd16Xlarge = new("c7gd.16xlarge");

    public static readonly Ec2InstanceTypeDescribeEc2InstanceLimitsInput C7GnMedium = new("c7gn.medium");

    public static readonly Ec2InstanceTypeDescribeEc2InstanceLimitsInput C7GnLarge = new("c7gn.large");

    public static readonly Ec2InstanceTypeDescribeEc2InstanceLimitsInput C7GnXlarge = new("c7gn.xlarge");

    public static readonly Ec2InstanceTypeDescribeEc2InstanceLimitsInput C7Gn2Xlarge = new("c7gn.2xlarge");

    public static readonly Ec2InstanceTypeDescribeEc2InstanceLimitsInput C7Gn4Xlarge = new("c7gn.4xlarge");

    public static readonly Ec2InstanceTypeDescribeEc2InstanceLimitsInput C7Gn8Xlarge = new("c7gn.8xlarge");

    public static readonly Ec2InstanceTypeDescribeEc2InstanceLimitsInput C7Gn12Xlarge = new("c7gn.12xlarge");

    public static readonly Ec2InstanceTypeDescribeEc2InstanceLimitsInput C7Gn16Xlarge = new("c7gn.16xlarge");

    public static readonly Ec2InstanceTypeDescribeEc2InstanceLimitsInput C7ILarge = new("c7i.large");

    public static readonly Ec2InstanceTypeDescribeEc2InstanceLimitsInput C7IXlarge = new("c7i.xlarge");

    public static readonly Ec2InstanceTypeDescribeEc2InstanceLimitsInput C7I2Xlarge = new("c7i.2xlarge");

    public static readonly Ec2InstanceTypeDescribeEc2InstanceLimitsInput C7I4Xlarge = new("c7i.4xlarge");

    public static readonly Ec2InstanceTypeDescribeEc2InstanceLimitsInput C7I8Xlarge = new("c7i.8xlarge");

    public static readonly Ec2InstanceTypeDescribeEc2InstanceLimitsInput C7I12Xlarge = new("c7i.12xlarge");

    public static readonly Ec2InstanceTypeDescribeEc2InstanceLimitsInput C7I16Xlarge = new("c7i.16xlarge");

    public static readonly Ec2InstanceTypeDescribeEc2InstanceLimitsInput M6ALarge = new("m6a.large");

    public static readonly Ec2InstanceTypeDescribeEc2InstanceLimitsInput M6AXlarge = new("m6a.xlarge");

    public static readonly Ec2InstanceTypeDescribeEc2InstanceLimitsInput M6A2Xlarge = new("m6a.2xlarge");

    public static readonly Ec2InstanceTypeDescribeEc2InstanceLimitsInput M6A4Xlarge = new("m6a.4xlarge");

    public static readonly Ec2InstanceTypeDescribeEc2InstanceLimitsInput M6A8Xlarge = new("m6a.8xlarge");

    public static readonly Ec2InstanceTypeDescribeEc2InstanceLimitsInput M6A12Xlarge = new("m6a.12xlarge");

    public static readonly Ec2InstanceTypeDescribeEc2InstanceLimitsInput M6A16Xlarge = new("m6a.16xlarge");

    public static readonly Ec2InstanceTypeDescribeEc2InstanceLimitsInput M6GdMedium = new("m6gd.medium");

    public static readonly Ec2InstanceTypeDescribeEc2InstanceLimitsInput M6GdLarge = new("m6gd.large");

    public static readonly Ec2InstanceTypeDescribeEc2InstanceLimitsInput M6GdXlarge = new("m6gd.xlarge");

    public static readonly Ec2InstanceTypeDescribeEc2InstanceLimitsInput M6Gd2Xlarge = new("m6gd.2xlarge");

    public static readonly Ec2InstanceTypeDescribeEc2InstanceLimitsInput M6Gd4Xlarge = new("m6gd.4xlarge");

    public static readonly Ec2InstanceTypeDescribeEc2InstanceLimitsInput M6Gd8Xlarge = new("m6gd.8xlarge");

    public static readonly Ec2InstanceTypeDescribeEc2InstanceLimitsInput M6Gd12Xlarge = new("m6gd.12xlarge");

    public static readonly Ec2InstanceTypeDescribeEc2InstanceLimitsInput M6Gd16Xlarge = new("m6gd.16xlarge");

    public static readonly Ec2InstanceTypeDescribeEc2InstanceLimitsInput M6ILarge = new("m6i.large");

    public static readonly Ec2InstanceTypeDescribeEc2InstanceLimitsInput M6IXlarge = new("m6i.xlarge");

    public static readonly Ec2InstanceTypeDescribeEc2InstanceLimitsInput M6I2Xlarge = new("m6i.2xlarge");

    public static readonly Ec2InstanceTypeDescribeEc2InstanceLimitsInput M6I4Xlarge = new("m6i.4xlarge");

    public static readonly Ec2InstanceTypeDescribeEc2InstanceLimitsInput M6I8Xlarge = new("m6i.8xlarge");

    public static readonly Ec2InstanceTypeDescribeEc2InstanceLimitsInput M6I12Xlarge = new("m6i.12xlarge");

    public static readonly Ec2InstanceTypeDescribeEc2InstanceLimitsInput M6I16Xlarge = new("m6i.16xlarge");

    public static readonly Ec2InstanceTypeDescribeEc2InstanceLimitsInput M7AMedium = new("m7a.medium");

    public static readonly Ec2InstanceTypeDescribeEc2InstanceLimitsInput M7ALarge = new("m7a.large");

    public static readonly Ec2InstanceTypeDescribeEc2InstanceLimitsInput M7AXlarge = new("m7a.xlarge");

    public static readonly Ec2InstanceTypeDescribeEc2InstanceLimitsInput M7A2Xlarge = new("m7a.2xlarge");

    public static readonly Ec2InstanceTypeDescribeEc2InstanceLimitsInput M7A4Xlarge = new("m7a.4xlarge");

    public static readonly Ec2InstanceTypeDescribeEc2InstanceLimitsInput M7A8Xlarge = new("m7a.8xlarge");

    public static readonly Ec2InstanceTypeDescribeEc2InstanceLimitsInput M7A12Xlarge = new("m7a.12xlarge");

    public static readonly Ec2InstanceTypeDescribeEc2InstanceLimitsInput M7A16Xlarge = new("m7a.16xlarge");

    public static readonly Ec2InstanceTypeDescribeEc2InstanceLimitsInput M7GdMedium = new("m7gd.medium");

    public static readonly Ec2InstanceTypeDescribeEc2InstanceLimitsInput M7GdLarge = new("m7gd.large");

    public static readonly Ec2InstanceTypeDescribeEc2InstanceLimitsInput M7GdXlarge = new("m7gd.xlarge");

    public static readonly Ec2InstanceTypeDescribeEc2InstanceLimitsInput M7Gd2Xlarge = new("m7gd.2xlarge");

    public static readonly Ec2InstanceTypeDescribeEc2InstanceLimitsInput M7Gd4Xlarge = new("m7gd.4xlarge");

    public static readonly Ec2InstanceTypeDescribeEc2InstanceLimitsInput M7Gd8Xlarge = new("m7gd.8xlarge");

    public static readonly Ec2InstanceTypeDescribeEc2InstanceLimitsInput M7Gd12Xlarge = new("m7gd.12xlarge");

    public static readonly Ec2InstanceTypeDescribeEc2InstanceLimitsInput M7Gd16Xlarge = new("m7gd.16xlarge");

    public static readonly Ec2InstanceTypeDescribeEc2InstanceLimitsInput M7ILarge = new("m7i.large");

    public static readonly Ec2InstanceTypeDescribeEc2InstanceLimitsInput M7IXlarge = new("m7i.xlarge");

    public static readonly Ec2InstanceTypeDescribeEc2InstanceLimitsInput M7I2Xlarge = new("m7i.2xlarge");

    public static readonly Ec2InstanceTypeDescribeEc2InstanceLimitsInput M7I4Xlarge = new("m7i.4xlarge");

    public static readonly Ec2InstanceTypeDescribeEc2InstanceLimitsInput M7I8Xlarge = new("m7i.8xlarge");

    public static readonly Ec2InstanceTypeDescribeEc2InstanceLimitsInput M7I12Xlarge = new("m7i.12xlarge");

    public static readonly Ec2InstanceTypeDescribeEc2InstanceLimitsInput M7I16Xlarge = new("m7i.16xlarge");

    public static readonly Ec2InstanceTypeDescribeEc2InstanceLimitsInput R6GdMedium = new("r6gd.medium");

    public static readonly Ec2InstanceTypeDescribeEc2InstanceLimitsInput R6GdLarge = new("r6gd.large");

    public static readonly Ec2InstanceTypeDescribeEc2InstanceLimitsInput R6GdXlarge = new("r6gd.xlarge");

    public static readonly Ec2InstanceTypeDescribeEc2InstanceLimitsInput R6Gd2Xlarge = new("r6gd.2xlarge");

    public static readonly Ec2InstanceTypeDescribeEc2InstanceLimitsInput R6Gd4Xlarge = new("r6gd.4xlarge");

    public static readonly Ec2InstanceTypeDescribeEc2InstanceLimitsInput R6Gd8Xlarge = new("r6gd.8xlarge");

    public static readonly Ec2InstanceTypeDescribeEc2InstanceLimitsInput R6Gd12Xlarge = new("r6gd.12xlarge");

    public static readonly Ec2InstanceTypeDescribeEc2InstanceLimitsInput R6Gd16Xlarge = new("r6gd.16xlarge");

    public static readonly Ec2InstanceTypeDescribeEc2InstanceLimitsInput R7AMedium = new("r7a.medium");

    public static readonly Ec2InstanceTypeDescribeEc2InstanceLimitsInput R7ALarge = new("r7a.large");

    public static readonly Ec2InstanceTypeDescribeEc2InstanceLimitsInput R7AXlarge = new("r7a.xlarge");

    public static readonly Ec2InstanceTypeDescribeEc2InstanceLimitsInput R7A2Xlarge = new("r7a.2xlarge");

    public static readonly Ec2InstanceTypeDescribeEc2InstanceLimitsInput R7A4Xlarge = new("r7a.4xlarge");

    public static readonly Ec2InstanceTypeDescribeEc2InstanceLimitsInput R7A8Xlarge = new("r7a.8xlarge");

    public static readonly Ec2InstanceTypeDescribeEc2InstanceLimitsInput R7A12Xlarge = new("r7a.12xlarge");

    public static readonly Ec2InstanceTypeDescribeEc2InstanceLimitsInput R7A16Xlarge = new("r7a.16xlarge");

    public static readonly Ec2InstanceTypeDescribeEc2InstanceLimitsInput R7GdMedium = new("r7gd.medium");

    public static readonly Ec2InstanceTypeDescribeEc2InstanceLimitsInput R7GdLarge = new("r7gd.large");

    public static readonly Ec2InstanceTypeDescribeEc2InstanceLimitsInput R7GdXlarge = new("r7gd.xlarge");

    public static readonly Ec2InstanceTypeDescribeEc2InstanceLimitsInput R7Gd2Xlarge = new("r7gd.2xlarge");

    public static readonly Ec2InstanceTypeDescribeEc2InstanceLimitsInput R7Gd4Xlarge = new("r7gd.4xlarge");

    public static readonly Ec2InstanceTypeDescribeEc2InstanceLimitsInput R7Gd8Xlarge = new("r7gd.8xlarge");

    public static readonly Ec2InstanceTypeDescribeEc2InstanceLimitsInput R7Gd12Xlarge = new("r7gd.12xlarge");

    public static readonly Ec2InstanceTypeDescribeEc2InstanceLimitsInput R7Gd16Xlarge = new("r7gd.16xlarge");

    public static readonly Ec2InstanceTypeDescribeEc2InstanceLimitsInput R7ILarge = new("r7i.large");

    public static readonly Ec2InstanceTypeDescribeEc2InstanceLimitsInput R7IXlarge = new("r7i.xlarge");

    public static readonly Ec2InstanceTypeDescribeEc2InstanceLimitsInput R7I2Xlarge = new("r7i.2xlarge");

    public static readonly Ec2InstanceTypeDescribeEc2InstanceLimitsInput R7I4Xlarge = new("r7i.4xlarge");

    public static readonly Ec2InstanceTypeDescribeEc2InstanceLimitsInput R7I8Xlarge = new("r7i.8xlarge");

    public static readonly Ec2InstanceTypeDescribeEc2InstanceLimitsInput R7I12Xlarge = new("r7i.12xlarge");

    public static readonly Ec2InstanceTypeDescribeEc2InstanceLimitsInput R7I16Xlarge = new("r7i.16xlarge");

    public static readonly Ec2InstanceTypeDescribeEc2InstanceLimitsInput R7I24Xlarge = new("r7i.24xlarge");

    public static readonly Ec2InstanceTypeDescribeEc2InstanceLimitsInput R7I48Xlarge = new("r7i.48xlarge");

    public static readonly Ec2InstanceTypeDescribeEc2InstanceLimitsInput C5AdLarge = new("c5ad.large");

    public static readonly Ec2InstanceTypeDescribeEc2InstanceLimitsInput C5AdXlarge = new("c5ad.xlarge");

    public static readonly Ec2InstanceTypeDescribeEc2InstanceLimitsInput C5Ad2Xlarge = new("c5ad.2xlarge");

    public static readonly Ec2InstanceTypeDescribeEc2InstanceLimitsInput C5Ad4Xlarge = new("c5ad.4xlarge");

    public static readonly Ec2InstanceTypeDescribeEc2InstanceLimitsInput C5Ad8Xlarge = new("c5ad.8xlarge");

    public static readonly Ec2InstanceTypeDescribeEc2InstanceLimitsInput C5Ad12Xlarge = new("c5ad.12xlarge");

    public static readonly Ec2InstanceTypeDescribeEc2InstanceLimitsInput C5Ad16Xlarge = new("c5ad.16xlarge");

    public static readonly Ec2InstanceTypeDescribeEc2InstanceLimitsInput C5Ad24Xlarge = new("c5ad.24xlarge");

    public static readonly Ec2InstanceTypeDescribeEc2InstanceLimitsInput C5NLarge = new("c5n.large");

    public static readonly Ec2InstanceTypeDescribeEc2InstanceLimitsInput C5NXlarge = new("c5n.xlarge");

    public static readonly Ec2InstanceTypeDescribeEc2InstanceLimitsInput C5N2Xlarge = new("c5n.2xlarge");

    public static readonly Ec2InstanceTypeDescribeEc2InstanceLimitsInput C5N4Xlarge = new("c5n.4xlarge");

    public static readonly Ec2InstanceTypeDescribeEc2InstanceLimitsInput C5N9Xlarge = new("c5n.9xlarge");

    public static readonly Ec2InstanceTypeDescribeEc2InstanceLimitsInput C5N18Xlarge = new("c5n.18xlarge");

    public static readonly Ec2InstanceTypeDescribeEc2InstanceLimitsInput R5AdLarge = new("r5ad.large");

    public static readonly Ec2InstanceTypeDescribeEc2InstanceLimitsInput R5AdXlarge = new("r5ad.xlarge");

    public static readonly Ec2InstanceTypeDescribeEc2InstanceLimitsInput R5Ad2Xlarge = new("r5ad.2xlarge");

    public static readonly Ec2InstanceTypeDescribeEc2InstanceLimitsInput R5Ad4Xlarge = new("r5ad.4xlarge");

    public static readonly Ec2InstanceTypeDescribeEc2InstanceLimitsInput R5Ad8Xlarge = new("r5ad.8xlarge");

    public static readonly Ec2InstanceTypeDescribeEc2InstanceLimitsInput R5Ad12Xlarge = new("r5ad.12xlarge");

    public static readonly Ec2InstanceTypeDescribeEc2InstanceLimitsInput R5Ad16Xlarge = new("r5ad.16xlarge");

    public static readonly Ec2InstanceTypeDescribeEc2InstanceLimitsInput R5Ad24Xlarge = new("r5ad.24xlarge");

    public static readonly Ec2InstanceTypeDescribeEc2InstanceLimitsInput C6IdLarge = new("c6id.large");

    public static readonly Ec2InstanceTypeDescribeEc2InstanceLimitsInput C6IdXlarge = new("c6id.xlarge");

    public static readonly Ec2InstanceTypeDescribeEc2InstanceLimitsInput C6Id2Xlarge = new("c6id.2xlarge");

    public static readonly Ec2InstanceTypeDescribeEc2InstanceLimitsInput C6Id4Xlarge = new("c6id.4xlarge");

    public static readonly Ec2InstanceTypeDescribeEc2InstanceLimitsInput C6Id8Xlarge = new("c6id.8xlarge");

    public static readonly Ec2InstanceTypeDescribeEc2InstanceLimitsInput C6Id12Xlarge = new("c6id.12xlarge");

    public static readonly Ec2InstanceTypeDescribeEc2InstanceLimitsInput C6Id16Xlarge = new("c6id.16xlarge");

    public static readonly Ec2InstanceTypeDescribeEc2InstanceLimitsInput C6Id24Xlarge = new("c6id.24xlarge");

    public static readonly Ec2InstanceTypeDescribeEc2InstanceLimitsInput C6Id32Xlarge = new("c6id.32xlarge");

    public static readonly Ec2InstanceTypeDescribeEc2InstanceLimitsInput C8GMedium = new("c8g.medium");

    public static readonly Ec2InstanceTypeDescribeEc2InstanceLimitsInput C8GLarge = new("c8g.large");

    public static readonly Ec2InstanceTypeDescribeEc2InstanceLimitsInput C8GXlarge = new("c8g.xlarge");

    public static readonly Ec2InstanceTypeDescribeEc2InstanceLimitsInput C8G2Xlarge = new("c8g.2xlarge");

    public static readonly Ec2InstanceTypeDescribeEc2InstanceLimitsInput C8G4Xlarge = new("c8g.4xlarge");

    public static readonly Ec2InstanceTypeDescribeEc2InstanceLimitsInput C8G8Xlarge = new("c8g.8xlarge");

    public static readonly Ec2InstanceTypeDescribeEc2InstanceLimitsInput C8G12Xlarge = new("c8g.12xlarge");

    public static readonly Ec2InstanceTypeDescribeEc2InstanceLimitsInput C8G16Xlarge = new("c8g.16xlarge");

    public static readonly Ec2InstanceTypeDescribeEc2InstanceLimitsInput C8G24Xlarge = new("c8g.24xlarge");

    public static readonly Ec2InstanceTypeDescribeEc2InstanceLimitsInput C8G48Xlarge = new("c8g.48xlarge");

    public static readonly Ec2InstanceTypeDescribeEc2InstanceLimitsInput M5AdLarge = new("m5ad.large");

    public static readonly Ec2InstanceTypeDescribeEc2InstanceLimitsInput M5AdXlarge = new("m5ad.xlarge");

    public static readonly Ec2InstanceTypeDescribeEc2InstanceLimitsInput M5Ad2Xlarge = new("m5ad.2xlarge");

    public static readonly Ec2InstanceTypeDescribeEc2InstanceLimitsInput M5Ad4Xlarge = new("m5ad.4xlarge");

    public static readonly Ec2InstanceTypeDescribeEc2InstanceLimitsInput M5Ad8Xlarge = new("m5ad.8xlarge");

    public static readonly Ec2InstanceTypeDescribeEc2InstanceLimitsInput M5Ad12Xlarge = new("m5ad.12xlarge");

    public static readonly Ec2InstanceTypeDescribeEc2InstanceLimitsInput M5Ad16Xlarge = new("m5ad.16xlarge");

    public static readonly Ec2InstanceTypeDescribeEc2InstanceLimitsInput M5Ad24Xlarge = new("m5ad.24xlarge");

    public static readonly Ec2InstanceTypeDescribeEc2InstanceLimitsInput M5DLarge = new("m5d.large");

    public static readonly Ec2InstanceTypeDescribeEc2InstanceLimitsInput M5DXlarge = new("m5d.xlarge");

    public static readonly Ec2InstanceTypeDescribeEc2InstanceLimitsInput M5D2Xlarge = new("m5d.2xlarge");

    public static readonly Ec2InstanceTypeDescribeEc2InstanceLimitsInput M5D4Xlarge = new("m5d.4xlarge");

    public static readonly Ec2InstanceTypeDescribeEc2InstanceLimitsInput M5D8Xlarge = new("m5d.8xlarge");

    public static readonly Ec2InstanceTypeDescribeEc2InstanceLimitsInput M5D12Xlarge = new("m5d.12xlarge");

    public static readonly Ec2InstanceTypeDescribeEc2InstanceLimitsInput M5D16Xlarge = new("m5d.16xlarge");

    public static readonly Ec2InstanceTypeDescribeEc2InstanceLimitsInput M5D24Xlarge = new("m5d.24xlarge");

    public static readonly Ec2InstanceTypeDescribeEc2InstanceLimitsInput M5DnLarge = new("m5dn.large");

    public static readonly Ec2InstanceTypeDescribeEc2InstanceLimitsInput M5DnXlarge = new("m5dn.xlarge");

    public static readonly Ec2InstanceTypeDescribeEc2InstanceLimitsInput M5Dn2Xlarge = new("m5dn.2xlarge");

    public static readonly Ec2InstanceTypeDescribeEc2InstanceLimitsInput M5Dn4Xlarge = new("m5dn.4xlarge");

    public static readonly Ec2InstanceTypeDescribeEc2InstanceLimitsInput M5Dn8Xlarge = new("m5dn.8xlarge");

    public static readonly Ec2InstanceTypeDescribeEc2InstanceLimitsInput M5Dn12Xlarge = new("m5dn.12xlarge");

    public static readonly Ec2InstanceTypeDescribeEc2InstanceLimitsInput M5Dn16Xlarge = new("m5dn.16xlarge");

    public static readonly Ec2InstanceTypeDescribeEc2InstanceLimitsInput M5Dn24Xlarge = new("m5dn.24xlarge");

    public static readonly Ec2InstanceTypeDescribeEc2InstanceLimitsInput M5NLarge = new("m5n.large");

    public static readonly Ec2InstanceTypeDescribeEc2InstanceLimitsInput M5NXlarge = new("m5n.xlarge");

    public static readonly Ec2InstanceTypeDescribeEc2InstanceLimitsInput M5N2Xlarge = new("m5n.2xlarge");

    public static readonly Ec2InstanceTypeDescribeEc2InstanceLimitsInput M5N4Xlarge = new("m5n.4xlarge");

    public static readonly Ec2InstanceTypeDescribeEc2InstanceLimitsInput M5N8Xlarge = new("m5n.8xlarge");

    public static readonly Ec2InstanceTypeDescribeEc2InstanceLimitsInput M5N12Xlarge = new("m5n.12xlarge");

    public static readonly Ec2InstanceTypeDescribeEc2InstanceLimitsInput M5N16Xlarge = new("m5n.16xlarge");

    public static readonly Ec2InstanceTypeDescribeEc2InstanceLimitsInput M5N24Xlarge = new("m5n.24xlarge");

    public static readonly Ec2InstanceTypeDescribeEc2InstanceLimitsInput M6IdLarge = new("m6id.large");

    public static readonly Ec2InstanceTypeDescribeEc2InstanceLimitsInput M6IdXlarge = new("m6id.xlarge");

    public static readonly Ec2InstanceTypeDescribeEc2InstanceLimitsInput M6Id2Xlarge = new("m6id.2xlarge");

    public static readonly Ec2InstanceTypeDescribeEc2InstanceLimitsInput M6Id4Xlarge = new("m6id.4xlarge");

    public static readonly Ec2InstanceTypeDescribeEc2InstanceLimitsInput M6Id8Xlarge = new("m6id.8xlarge");

    public static readonly Ec2InstanceTypeDescribeEc2InstanceLimitsInput M6Id12Xlarge = new("m6id.12xlarge");

    public static readonly Ec2InstanceTypeDescribeEc2InstanceLimitsInput M6Id16Xlarge = new("m6id.16xlarge");

    public static readonly Ec2InstanceTypeDescribeEc2InstanceLimitsInput M6Id24Xlarge = new("m6id.24xlarge");

    public static readonly Ec2InstanceTypeDescribeEc2InstanceLimitsInput M6Id32Xlarge = new("m6id.32xlarge");

    public static readonly Ec2InstanceTypeDescribeEc2InstanceLimitsInput M6IdnLarge = new("m6idn.large");

    public static readonly Ec2InstanceTypeDescribeEc2InstanceLimitsInput M6IdnXlarge = new("m6idn.xlarge");

    public static readonly Ec2InstanceTypeDescribeEc2InstanceLimitsInput M6Idn2Xlarge = new("m6idn.2xlarge");

    public static readonly Ec2InstanceTypeDescribeEc2InstanceLimitsInput M6Idn4Xlarge = new("m6idn.4xlarge");

    public static readonly Ec2InstanceTypeDescribeEc2InstanceLimitsInput M6Idn8Xlarge = new("m6idn.8xlarge");

    public static readonly Ec2InstanceTypeDescribeEc2InstanceLimitsInput M6Idn12Xlarge = new("m6idn.12xlarge");

    public static readonly Ec2InstanceTypeDescribeEc2InstanceLimitsInput M6Idn16Xlarge = new("m6idn.16xlarge");

    public static readonly Ec2InstanceTypeDescribeEc2InstanceLimitsInput M6Idn24Xlarge = new("m6idn.24xlarge");

    public static readonly Ec2InstanceTypeDescribeEc2InstanceLimitsInput M6Idn32Xlarge = new("m6idn.32xlarge");

    public static readonly Ec2InstanceTypeDescribeEc2InstanceLimitsInput M6InLarge = new("m6in.large");

    public static readonly Ec2InstanceTypeDescribeEc2InstanceLimitsInput M6InXlarge = new("m6in.xlarge");

    public static readonly Ec2InstanceTypeDescribeEc2InstanceLimitsInput M6In2Xlarge = new("m6in.2xlarge");

    public static readonly Ec2InstanceTypeDescribeEc2InstanceLimitsInput M6In4Xlarge = new("m6in.4xlarge");

    public static readonly Ec2InstanceTypeDescribeEc2InstanceLimitsInput M6In8Xlarge = new("m6in.8xlarge");

    public static readonly Ec2InstanceTypeDescribeEc2InstanceLimitsInput M6In12Xlarge = new("m6in.12xlarge");

    public static readonly Ec2InstanceTypeDescribeEc2InstanceLimitsInput M6In16Xlarge = new("m6in.16xlarge");

    public static readonly Ec2InstanceTypeDescribeEc2InstanceLimitsInput M6In24Xlarge = new("m6in.24xlarge");

    public static readonly Ec2InstanceTypeDescribeEc2InstanceLimitsInput M6In32Xlarge = new("m6in.32xlarge");

    public static readonly Ec2InstanceTypeDescribeEc2InstanceLimitsInput M8GMedium = new("m8g.medium");

    public static readonly Ec2InstanceTypeDescribeEc2InstanceLimitsInput M8GLarge = new("m8g.large");

    public static readonly Ec2InstanceTypeDescribeEc2InstanceLimitsInput M8GXlarge = new("m8g.xlarge");

    public static readonly Ec2InstanceTypeDescribeEc2InstanceLimitsInput M8G2Xlarge = new("m8g.2xlarge");

    public static readonly Ec2InstanceTypeDescribeEc2InstanceLimitsInput M8G4Xlarge = new("m8g.4xlarge");

    public static readonly Ec2InstanceTypeDescribeEc2InstanceLimitsInput M8G8Xlarge = new("m8g.8xlarge");

    public static readonly Ec2InstanceTypeDescribeEc2InstanceLimitsInput M8G12Xlarge = new("m8g.12xlarge");

    public static readonly Ec2InstanceTypeDescribeEc2InstanceLimitsInput M8G16Xlarge = new("m8g.16xlarge");

    public static readonly Ec2InstanceTypeDescribeEc2InstanceLimitsInput M8G24Xlarge = new("m8g.24xlarge");

    public static readonly Ec2InstanceTypeDescribeEc2InstanceLimitsInput M8G48Xlarge = new("m8g.48xlarge");

    public static readonly Ec2InstanceTypeDescribeEc2InstanceLimitsInput R5DnLarge = new("r5dn.large");

    public static readonly Ec2InstanceTypeDescribeEc2InstanceLimitsInput R5DnXlarge = new("r5dn.xlarge");

    public static readonly Ec2InstanceTypeDescribeEc2InstanceLimitsInput R5Dn2Xlarge = new("r5dn.2xlarge");

    public static readonly Ec2InstanceTypeDescribeEc2InstanceLimitsInput R5Dn4Xlarge = new("r5dn.4xlarge");

    public static readonly Ec2InstanceTypeDescribeEc2InstanceLimitsInput R5Dn8Xlarge = new("r5dn.8xlarge");

    public static readonly Ec2InstanceTypeDescribeEc2InstanceLimitsInput R5Dn12Xlarge = new("r5dn.12xlarge");

    public static readonly Ec2InstanceTypeDescribeEc2InstanceLimitsInput R5Dn16Xlarge = new("r5dn.16xlarge");

    public static readonly Ec2InstanceTypeDescribeEc2InstanceLimitsInput R5Dn24Xlarge = new("r5dn.24xlarge");

    public static readonly Ec2InstanceTypeDescribeEc2InstanceLimitsInput R5NLarge = new("r5n.large");

    public static readonly Ec2InstanceTypeDescribeEc2InstanceLimitsInput R5NXlarge = new("r5n.xlarge");

    public static readonly Ec2InstanceTypeDescribeEc2InstanceLimitsInput R5N2Xlarge = new("r5n.2xlarge");

    public static readonly Ec2InstanceTypeDescribeEc2InstanceLimitsInput R5N4Xlarge = new("r5n.4xlarge");

    public static readonly Ec2InstanceTypeDescribeEc2InstanceLimitsInput R5N8Xlarge = new("r5n.8xlarge");

    public static readonly Ec2InstanceTypeDescribeEc2InstanceLimitsInput R5N12Xlarge = new("r5n.12xlarge");

    public static readonly Ec2InstanceTypeDescribeEc2InstanceLimitsInput R5N16Xlarge = new("r5n.16xlarge");

    public static readonly Ec2InstanceTypeDescribeEc2InstanceLimitsInput R5N24Xlarge = new("r5n.24xlarge");

    public static readonly Ec2InstanceTypeDescribeEc2InstanceLimitsInput R6ALarge = new("r6a.large");

    public static readonly Ec2InstanceTypeDescribeEc2InstanceLimitsInput R6AXlarge = new("r6a.xlarge");

    public static readonly Ec2InstanceTypeDescribeEc2InstanceLimitsInput R6A2Xlarge = new("r6a.2xlarge");

    public static readonly Ec2InstanceTypeDescribeEc2InstanceLimitsInput R6A4Xlarge = new("r6a.4xlarge");

    public static readonly Ec2InstanceTypeDescribeEc2InstanceLimitsInput R6A8Xlarge = new("r6a.8xlarge");

    public static readonly Ec2InstanceTypeDescribeEc2InstanceLimitsInput R6A12Xlarge = new("r6a.12xlarge");

    public static readonly Ec2InstanceTypeDescribeEc2InstanceLimitsInput R6A16Xlarge = new("r6a.16xlarge");

    public static readonly Ec2InstanceTypeDescribeEc2InstanceLimitsInput R6A24Xlarge = new("r6a.24xlarge");

    public static readonly Ec2InstanceTypeDescribeEc2InstanceLimitsInput R6A32Xlarge = new("r6a.32xlarge");

    public static readonly Ec2InstanceTypeDescribeEc2InstanceLimitsInput R6A48Xlarge = new("r6a.48xlarge");

    public static readonly Ec2InstanceTypeDescribeEc2InstanceLimitsInput R6IdLarge = new("r6id.large");

    public static readonly Ec2InstanceTypeDescribeEc2InstanceLimitsInput R6IdXlarge = new("r6id.xlarge");

    public static readonly Ec2InstanceTypeDescribeEc2InstanceLimitsInput R6Id2Xlarge = new("r6id.2xlarge");

    public static readonly Ec2InstanceTypeDescribeEc2InstanceLimitsInput R6Id4Xlarge = new("r6id.4xlarge");

    public static readonly Ec2InstanceTypeDescribeEc2InstanceLimitsInput R6Id8Xlarge = new("r6id.8xlarge");

    public static readonly Ec2InstanceTypeDescribeEc2InstanceLimitsInput R6Id12Xlarge = new("r6id.12xlarge");

    public static readonly Ec2InstanceTypeDescribeEc2InstanceLimitsInput R6Id16Xlarge = new("r6id.16xlarge");

    public static readonly Ec2InstanceTypeDescribeEc2InstanceLimitsInput R6Id24Xlarge = new("r6id.24xlarge");

    public static readonly Ec2InstanceTypeDescribeEc2InstanceLimitsInput R6Id32Xlarge = new("r6id.32xlarge");

    public static readonly Ec2InstanceTypeDescribeEc2InstanceLimitsInput R6IdnLarge = new("r6idn.large");

    public static readonly Ec2InstanceTypeDescribeEc2InstanceLimitsInput R6IdnXlarge = new("r6idn.xlarge");

    public static readonly Ec2InstanceTypeDescribeEc2InstanceLimitsInput R6Idn2Xlarge = new("r6idn.2xlarge");

    public static readonly Ec2InstanceTypeDescribeEc2InstanceLimitsInput R6Idn4Xlarge = new("r6idn.4xlarge");

    public static readonly Ec2InstanceTypeDescribeEc2InstanceLimitsInput R6Idn8Xlarge = new("r6idn.8xlarge");

    public static readonly Ec2InstanceTypeDescribeEc2InstanceLimitsInput R6Idn12Xlarge = new("r6idn.12xlarge");

    public static readonly Ec2InstanceTypeDescribeEc2InstanceLimitsInput R6Idn16Xlarge = new("r6idn.16xlarge");

    public static readonly Ec2InstanceTypeDescribeEc2InstanceLimitsInput R6Idn24Xlarge = new("r6idn.24xlarge");

    public static readonly Ec2InstanceTypeDescribeEc2InstanceLimitsInput R6Idn32Xlarge = new("r6idn.32xlarge");

    public static readonly Ec2InstanceTypeDescribeEc2InstanceLimitsInput R6InLarge = new("r6in.large");

    public static readonly Ec2InstanceTypeDescribeEc2InstanceLimitsInput R6InXlarge = new("r6in.xlarge");

    public static readonly Ec2InstanceTypeDescribeEc2InstanceLimitsInput R6In2Xlarge = new("r6in.2xlarge");

    public static readonly Ec2InstanceTypeDescribeEc2InstanceLimitsInput R6In4Xlarge = new("r6in.4xlarge");

    public static readonly Ec2InstanceTypeDescribeEc2InstanceLimitsInput R6In8Xlarge = new("r6in.8xlarge");

    public static readonly Ec2InstanceTypeDescribeEc2InstanceLimitsInput R6In12Xlarge = new("r6in.12xlarge");

    public static readonly Ec2InstanceTypeDescribeEc2InstanceLimitsInput R6In16Xlarge = new("r6in.16xlarge");

    public static readonly Ec2InstanceTypeDescribeEc2InstanceLimitsInput R6In24Xlarge = new("r6in.24xlarge");

    public static readonly Ec2InstanceTypeDescribeEc2InstanceLimitsInput R6In32Xlarge = new("r6in.32xlarge");

    public static readonly Ec2InstanceTypeDescribeEc2InstanceLimitsInput R8GMedium = new("r8g.medium");

    public static readonly Ec2InstanceTypeDescribeEc2InstanceLimitsInput R8GLarge = new("r8g.large");

    public static readonly Ec2InstanceTypeDescribeEc2InstanceLimitsInput R8GXlarge = new("r8g.xlarge");

    public static readonly Ec2InstanceTypeDescribeEc2InstanceLimitsInput R8G2Xlarge = new("r8g.2xlarge");

    public static readonly Ec2InstanceTypeDescribeEc2InstanceLimitsInput R8G4Xlarge = new("r8g.4xlarge");

    public static readonly Ec2InstanceTypeDescribeEc2InstanceLimitsInput R8G8Xlarge = new("r8g.8xlarge");

    public static readonly Ec2InstanceTypeDescribeEc2InstanceLimitsInput R8G12Xlarge = new("r8g.12xlarge");

    public static readonly Ec2InstanceTypeDescribeEc2InstanceLimitsInput R8G16Xlarge = new("r8g.16xlarge");

    public static readonly Ec2InstanceTypeDescribeEc2InstanceLimitsInput R8G24Xlarge = new("r8g.24xlarge");

    public static readonly Ec2InstanceTypeDescribeEc2InstanceLimitsInput R8G48Xlarge = new("r8g.48xlarge");

    public static readonly Ec2InstanceTypeDescribeEc2InstanceLimitsInput M416Xlarge = new("m4.16xlarge");

    public static readonly Ec2InstanceTypeDescribeEc2InstanceLimitsInput C6A32Xlarge = new("c6a.32xlarge");

    public static readonly Ec2InstanceTypeDescribeEc2InstanceLimitsInput C6A48Xlarge = new("c6a.48xlarge");

    public static readonly Ec2InstanceTypeDescribeEc2InstanceLimitsInput C6I32Xlarge = new("c6i.32xlarge");

    public static readonly Ec2InstanceTypeDescribeEc2InstanceLimitsInput R6I24Xlarge = new("r6i.24xlarge");

    public static readonly Ec2InstanceTypeDescribeEc2InstanceLimitsInput R6I32Xlarge = new("r6i.32xlarge");

    public static readonly Ec2InstanceTypeDescribeEc2InstanceLimitsInput C6In24Xlarge = new("c6in.24xlarge");

    public static readonly Ec2InstanceTypeDescribeEc2InstanceLimitsInput C6In32Xlarge = new("c6in.32xlarge");

    public static readonly Ec2InstanceTypeDescribeEc2InstanceLimitsInput C7A24Xlarge = new("c7a.24xlarge");

    public static readonly Ec2InstanceTypeDescribeEc2InstanceLimitsInput C7A32Xlarge = new("c7a.32xlarge");

    public static readonly Ec2InstanceTypeDescribeEc2InstanceLimitsInput C7A48Xlarge = new("c7a.48xlarge");

    public static readonly Ec2InstanceTypeDescribeEc2InstanceLimitsInput C7I24Xlarge = new("c7i.24xlarge");

    public static readonly Ec2InstanceTypeDescribeEc2InstanceLimitsInput C7I48Xlarge = new("c7i.48xlarge");

    public static readonly Ec2InstanceTypeDescribeEc2InstanceLimitsInput M6A24Xlarge = new("m6a.24xlarge");

    public static readonly Ec2InstanceTypeDescribeEc2InstanceLimitsInput M6A32Xlarge = new("m6a.32xlarge");

    public static readonly Ec2InstanceTypeDescribeEc2InstanceLimitsInput M6A48Xlarge = new("m6a.48xlarge");

    public static readonly Ec2InstanceTypeDescribeEc2InstanceLimitsInput M6I24Xlarge = new("m6i.24xlarge");

    public static readonly Ec2InstanceTypeDescribeEc2InstanceLimitsInput M6I32Xlarge = new("m6i.32xlarge");

    public static readonly Ec2InstanceTypeDescribeEc2InstanceLimitsInput M7A24Xlarge = new("m7a.24xlarge");

    public static readonly Ec2InstanceTypeDescribeEc2InstanceLimitsInput M7A32Xlarge = new("m7a.32xlarge");

    public static readonly Ec2InstanceTypeDescribeEc2InstanceLimitsInput M7A48Xlarge = new("m7a.48xlarge");

    public static readonly Ec2InstanceTypeDescribeEc2InstanceLimitsInput M7I24Xlarge = new("m7i.24xlarge");

    public static readonly Ec2InstanceTypeDescribeEc2InstanceLimitsInput M7I48Xlarge = new("m7i.48xlarge");

    public static readonly Ec2InstanceTypeDescribeEc2InstanceLimitsInput R7A24Xlarge = new("r7a.24xlarge");

    public static readonly Ec2InstanceTypeDescribeEc2InstanceLimitsInput R7A32Xlarge = new("r7a.32xlarge");

    public static readonly Ec2InstanceTypeDescribeEc2InstanceLimitsInput R7A48Xlarge = new("r7a.48xlarge");

    public static readonly Ec2InstanceTypeDescribeEc2InstanceLimitsInput C8AMedium = new("c8a.medium");

    public static readonly Ec2InstanceTypeDescribeEc2InstanceLimitsInput C8ALarge = new("c8a.large");

    public static readonly Ec2InstanceTypeDescribeEc2InstanceLimitsInput C8AXlarge = new("c8a.xlarge");

    public static readonly Ec2InstanceTypeDescribeEc2InstanceLimitsInput C8A2Xlarge = new("c8a.2xlarge");

    public static readonly Ec2InstanceTypeDescribeEc2InstanceLimitsInput C8A4Xlarge = new("c8a.4xlarge");

    public static readonly Ec2InstanceTypeDescribeEc2InstanceLimitsInput C8A8Xlarge = new("c8a.8xlarge");

    public static readonly Ec2InstanceTypeDescribeEc2InstanceLimitsInput C8ILarge = new("c8i.large");

    public static readonly Ec2InstanceTypeDescribeEc2InstanceLimitsInput C8IXlarge = new("c8i.xlarge");

    public static readonly Ec2InstanceTypeDescribeEc2InstanceLimitsInput C8I2Xlarge = new("c8i.2xlarge");

    public static readonly Ec2InstanceTypeDescribeEc2InstanceLimitsInput C8I4Xlarge = new("c8i.4xlarge");

    public static readonly Ec2InstanceTypeDescribeEc2InstanceLimitsInput C8I8Xlarge = new("c8i.8xlarge");

    public static readonly Ec2InstanceTypeDescribeEc2InstanceLimitsInput C9GMedium = new("c9g.medium");

    public static readonly Ec2InstanceTypeDescribeEc2InstanceLimitsInput C9GLarge = new("c9g.large");

    public static readonly Ec2InstanceTypeDescribeEc2InstanceLimitsInput C9GXlarge = new("c9g.xlarge");

    public static readonly Ec2InstanceTypeDescribeEc2InstanceLimitsInput C9G2Xlarge = new("c9g.2xlarge");

    public static readonly Ec2InstanceTypeDescribeEc2InstanceLimitsInput C9G4Xlarge = new("c9g.4xlarge");

    public static readonly Ec2InstanceTypeDescribeEc2InstanceLimitsInput C9G8Xlarge = new("c9g.8xlarge");

    public static readonly Ec2InstanceTypeDescribeEc2InstanceLimitsInput M8AMedium = new("m8a.medium");

    public static readonly Ec2InstanceTypeDescribeEc2InstanceLimitsInput M8ALarge = new("m8a.large");

    public static readonly Ec2InstanceTypeDescribeEc2InstanceLimitsInput M8AXlarge = new("m8a.xlarge");

    public static readonly Ec2InstanceTypeDescribeEc2InstanceLimitsInput M8A2Xlarge = new("m8a.2xlarge");

    public static readonly Ec2InstanceTypeDescribeEc2InstanceLimitsInput M8A4Xlarge = new("m8a.4xlarge");

    public static readonly Ec2InstanceTypeDescribeEc2InstanceLimitsInput M8A8Xlarge = new("m8a.8xlarge");

    public static readonly Ec2InstanceTypeDescribeEc2InstanceLimitsInput M8ILarge = new("m8i.large");

    public static readonly Ec2InstanceTypeDescribeEc2InstanceLimitsInput M8IXlarge = new("m8i.xlarge");

    public static readonly Ec2InstanceTypeDescribeEc2InstanceLimitsInput M8I2Xlarge = new("m8i.2xlarge");

    public static readonly Ec2InstanceTypeDescribeEc2InstanceLimitsInput M8I4Xlarge = new("m8i.4xlarge");

    public static readonly Ec2InstanceTypeDescribeEc2InstanceLimitsInput M8I8Xlarge = new("m8i.8xlarge");

    public static readonly Ec2InstanceTypeDescribeEc2InstanceLimitsInput M9GMedium = new("m9g.medium");

    public static readonly Ec2InstanceTypeDescribeEc2InstanceLimitsInput M9GLarge = new("m9g.large");

    public static readonly Ec2InstanceTypeDescribeEc2InstanceLimitsInput M9GXlarge = new("m9g.xlarge");

    public static readonly Ec2InstanceTypeDescribeEc2InstanceLimitsInput M9G2Xlarge = new("m9g.2xlarge");

    public static readonly Ec2InstanceTypeDescribeEc2InstanceLimitsInput M9G4Xlarge = new("m9g.4xlarge");

    public static readonly Ec2InstanceTypeDescribeEc2InstanceLimitsInput M9G8Xlarge = new("m9g.8xlarge");

    public TResult Match<TResult>(Func<TResult> onT2Micro,
        Func<TResult> onT2Small,
        Func<TResult> onT2Medium,
        Func<TResult> onT2Large,
        Func<TResult> onC3Large,
        Func<TResult> onC3Xlarge,
        Func<TResult> onC32Xlarge,
        Func<TResult> onC34Xlarge,
        Func<TResult> onC38Xlarge,
        Func<TResult> onC4Large,
        Func<TResult> onC4Xlarge,
        Func<TResult> onC42Xlarge,
        Func<TResult> onC44Xlarge,
        Func<TResult> onC48Xlarge,
        Func<TResult> onC5Large,
        Func<TResult> onC5Xlarge,
        Func<TResult> onC52Xlarge,
        Func<TResult> onC54Xlarge,
        Func<TResult> onC59Xlarge,
        Func<TResult> onC512Xlarge,
        Func<TResult> onC518Xlarge,
        Func<TResult> onC524Xlarge,
        Func<TResult> onC5ALarge,
        Func<TResult> onC5AXlarge,
        Func<TResult> onC5A2Xlarge,
        Func<TResult> onC5A4Xlarge,
        Func<TResult> onC5A8Xlarge,
        Func<TResult> onC5A12Xlarge,
        Func<TResult> onC5A16Xlarge,
        Func<TResult> onC5A24Xlarge,
        Func<TResult> onR3Large,
        Func<TResult> onR3Xlarge,
        Func<TResult> onR32Xlarge,
        Func<TResult> onR34Xlarge,
        Func<TResult> onR38Xlarge,
        Func<TResult> onR4Large,
        Func<TResult> onR4Xlarge,
        Func<TResult> onR42Xlarge,
        Func<TResult> onR44Xlarge,
        Func<TResult> onR48Xlarge,
        Func<TResult> onR416Xlarge,
        Func<TResult> onR5Large,
        Func<TResult> onR5Xlarge,
        Func<TResult> onR52Xlarge,
        Func<TResult> onR54Xlarge,
        Func<TResult> onR58Xlarge,
        Func<TResult> onR512Xlarge,
        Func<TResult> onR516Xlarge,
        Func<TResult> onR524Xlarge,
        Func<TResult> onR5ALarge,
        Func<TResult> onR5AXlarge,
        Func<TResult> onR5A2Xlarge,
        Func<TResult> onR5A4Xlarge,
        Func<TResult> onR5A8Xlarge,
        Func<TResult> onR5A12Xlarge,
        Func<TResult> onR5A16Xlarge,
        Func<TResult> onR5A24Xlarge,
        Func<TResult> onM3Medium,
        Func<TResult> onM3Large,
        Func<TResult> onM3Xlarge,
        Func<TResult> onM32Xlarge,
        Func<TResult> onM4Large,
        Func<TResult> onM4Xlarge,
        Func<TResult> onM42Xlarge,
        Func<TResult> onM44Xlarge,
        Func<TResult> onM410Xlarge,
        Func<TResult> onM5Large,
        Func<TResult> onM5Xlarge,
        Func<TResult> onM52Xlarge,
        Func<TResult> onM54Xlarge,
        Func<TResult> onM58Xlarge,
        Func<TResult> onM512Xlarge,
        Func<TResult> onM516Xlarge,
        Func<TResult> onM524Xlarge,
        Func<TResult> onM5ALarge,
        Func<TResult> onM5AXlarge,
        Func<TResult> onM5A2Xlarge,
        Func<TResult> onM5A4Xlarge,
        Func<TResult> onM5A8Xlarge,
        Func<TResult> onM5A12Xlarge,
        Func<TResult> onM5A16Xlarge,
        Func<TResult> onM5A24Xlarge,
        Func<TResult> onC5DLarge,
        Func<TResult> onC5DXlarge,
        Func<TResult> onC5D2Xlarge,
        Func<TResult> onC5D4Xlarge,
        Func<TResult> onC5D9Xlarge,
        Func<TResult> onC5D12Xlarge,
        Func<TResult> onC5D18Xlarge,
        Func<TResult> onC5D24Xlarge,
        Func<TResult> onC6ALarge,
        Func<TResult> onC6AXlarge,
        Func<TResult> onC6A2Xlarge,
        Func<TResult> onC6A4Xlarge,
        Func<TResult> onC6A8Xlarge,
        Func<TResult> onC6A12Xlarge,
        Func<TResult> onC6A16Xlarge,
        Func<TResult> onC6A24Xlarge,
        Func<TResult> onC6ILarge,
        Func<TResult> onC6IXlarge,
        Func<TResult> onC6I2Xlarge,
        Func<TResult> onC6I4Xlarge,
        Func<TResult> onC6I8Xlarge,
        Func<TResult> onC6I12Xlarge,
        Func<TResult> onC6I16Xlarge,
        Func<TResult> onC6I24Xlarge,
        Func<TResult> onR5DLarge,
        Func<TResult> onR5DXlarge,
        Func<TResult> onR5D2Xlarge,
        Func<TResult> onR5D4Xlarge,
        Func<TResult> onR5D8Xlarge,
        Func<TResult> onR5D12Xlarge,
        Func<TResult> onR5D16Xlarge,
        Func<TResult> onR5D24Xlarge,
        Func<TResult> onM6GMedium,
        Func<TResult> onM6GLarge,
        Func<TResult> onM6GXlarge,
        Func<TResult> onM6G2Xlarge,
        Func<TResult> onM6G4Xlarge,
        Func<TResult> onM6G8Xlarge,
        Func<TResult> onM6G12Xlarge,
        Func<TResult> onM6G16Xlarge,
        Func<TResult> onC6GMedium,
        Func<TResult> onC6GLarge,
        Func<TResult> onC6GXlarge,
        Func<TResult> onC6G2Xlarge,
        Func<TResult> onC6G4Xlarge,
        Func<TResult> onC6G8Xlarge,
        Func<TResult> onC6G12Xlarge,
        Func<TResult> onC6G16Xlarge,
        Func<TResult> onR6GMedium,
        Func<TResult> onR6GLarge,
        Func<TResult> onR6GXlarge,
        Func<TResult> onR6G2Xlarge,
        Func<TResult> onR6G4Xlarge,
        Func<TResult> onR6G8Xlarge,
        Func<TResult> onR6G12Xlarge,
        Func<TResult> onR6G16Xlarge,
        Func<TResult> onC6GnMedium,
        Func<TResult> onC6GnLarge,
        Func<TResult> onC6GnXlarge,
        Func<TResult> onC6Gn2Xlarge,
        Func<TResult> onC6Gn4Xlarge,
        Func<TResult> onC6Gn8Xlarge,
        Func<TResult> onC6Gn12Xlarge,
        Func<TResult> onC6Gn16Xlarge,
        Func<TResult> onC7GMedium,
        Func<TResult> onC7GLarge,
        Func<TResult> onC7GXlarge,
        Func<TResult> onC7G2Xlarge,
        Func<TResult> onC7G4Xlarge,
        Func<TResult> onC7G8Xlarge,
        Func<TResult> onC7G12Xlarge,
        Func<TResult> onC7G16Xlarge,
        Func<TResult> onR7GMedium,
        Func<TResult> onR7GLarge,
        Func<TResult> onR7GXlarge,
        Func<TResult> onR7G2Xlarge,
        Func<TResult> onR7G4Xlarge,
        Func<TResult> onR7G8Xlarge,
        Func<TResult> onR7G12Xlarge,
        Func<TResult> onR7G16Xlarge,
        Func<TResult> onM7GMedium,
        Func<TResult> onM7GLarge,
        Func<TResult> onM7GXlarge,
        Func<TResult> onM7G2Xlarge,
        Func<TResult> onM7G4Xlarge,
        Func<TResult> onM7G8Xlarge,
        Func<TResult> onM7G12Xlarge,
        Func<TResult> onM7G16Xlarge,
        Func<TResult> onG5GXlarge,
        Func<TResult> onG5G2Xlarge,
        Func<TResult> onG5G4Xlarge,
        Func<TResult> onG5G8Xlarge,
        Func<TResult> onG5G16Xlarge,
        Func<TResult> onR6ILarge,
        Func<TResult> onR6IXlarge,
        Func<TResult> onR6I2Xlarge,
        Func<TResult> onR6I4Xlarge,
        Func<TResult> onR6I8Xlarge,
        Func<TResult> onR6I12Xlarge,
        Func<TResult> onR6I16Xlarge,
        Func<TResult> onC6GdMedium,
        Func<TResult> onC6GdLarge,
        Func<TResult> onC6GdXlarge,
        Func<TResult> onC6Gd2Xlarge,
        Func<TResult> onC6Gd4Xlarge,
        Func<TResult> onC6Gd8Xlarge,
        Func<TResult> onC6Gd12Xlarge,
        Func<TResult> onC6Gd16Xlarge,
        Func<TResult> onC6InLarge,
        Func<TResult> onC6InXlarge,
        Func<TResult> onC6In2Xlarge,
        Func<TResult> onC6In4Xlarge,
        Func<TResult> onC6In8Xlarge,
        Func<TResult> onC6In12Xlarge,
        Func<TResult> onC6In16Xlarge,
        Func<TResult> onC7AMedium,
        Func<TResult> onC7ALarge,
        Func<TResult> onC7AXlarge,
        Func<TResult> onC7A2Xlarge,
        Func<TResult> onC7A4Xlarge,
        Func<TResult> onC7A8Xlarge,
        Func<TResult> onC7A12Xlarge,
        Func<TResult> onC7A16Xlarge,
        Func<TResult> onC7GdMedium,
        Func<TResult> onC7GdLarge,
        Func<TResult> onC7GdXlarge,
        Func<TResult> onC7Gd2Xlarge,
        Func<TResult> onC7Gd4Xlarge,
        Func<TResult> onC7Gd8Xlarge,
        Func<TResult> onC7Gd12Xlarge,
        Func<TResult> onC7Gd16Xlarge,
        Func<TResult> onC7GnMedium,
        Func<TResult> onC7GnLarge,
        Func<TResult> onC7GnXlarge,
        Func<TResult> onC7Gn2Xlarge,
        Func<TResult> onC7Gn4Xlarge,
        Func<TResult> onC7Gn8Xlarge,
        Func<TResult> onC7Gn12Xlarge,
        Func<TResult> onC7Gn16Xlarge,
        Func<TResult> onC7ILarge,
        Func<TResult> onC7IXlarge,
        Func<TResult> onC7I2Xlarge,
        Func<TResult> onC7I4Xlarge,
        Func<TResult> onC7I8Xlarge,
        Func<TResult> onC7I12Xlarge,
        Func<TResult> onC7I16Xlarge,
        Func<TResult> onM6ALarge,
        Func<TResult> onM6AXlarge,
        Func<TResult> onM6A2Xlarge,
        Func<TResult> onM6A4Xlarge,
        Func<TResult> onM6A8Xlarge,
        Func<TResult> onM6A12Xlarge,
        Func<TResult> onM6A16Xlarge,
        Func<TResult> onM6GdMedium,
        Func<TResult> onM6GdLarge,
        Func<TResult> onM6GdXlarge,
        Func<TResult> onM6Gd2Xlarge,
        Func<TResult> onM6Gd4Xlarge,
        Func<TResult> onM6Gd8Xlarge,
        Func<TResult> onM6Gd12Xlarge,
        Func<TResult> onM6Gd16Xlarge,
        Func<TResult> onM6ILarge,
        Func<TResult> onM6IXlarge,
        Func<TResult> onM6I2Xlarge,
        Func<TResult> onM6I4Xlarge,
        Func<TResult> onM6I8Xlarge,
        Func<TResult> onM6I12Xlarge,
        Func<TResult> onM6I16Xlarge,
        Func<TResult> onM7AMedium,
        Func<TResult> onM7ALarge,
        Func<TResult> onM7AXlarge,
        Func<TResult> onM7A2Xlarge,
        Func<TResult> onM7A4Xlarge,
        Func<TResult> onM7A8Xlarge,
        Func<TResult> onM7A12Xlarge,
        Func<TResult> onM7A16Xlarge,
        Func<TResult> onM7GdMedium,
        Func<TResult> onM7GdLarge,
        Func<TResult> onM7GdXlarge,
        Func<TResult> onM7Gd2Xlarge,
        Func<TResult> onM7Gd4Xlarge,
        Func<TResult> onM7Gd8Xlarge,
        Func<TResult> onM7Gd12Xlarge,
        Func<TResult> onM7Gd16Xlarge,
        Func<TResult> onM7ILarge,
        Func<TResult> onM7IXlarge,
        Func<TResult> onM7I2Xlarge,
        Func<TResult> onM7I4Xlarge,
        Func<TResult> onM7I8Xlarge,
        Func<TResult> onM7I12Xlarge,
        Func<TResult> onM7I16Xlarge,
        Func<TResult> onR6GdMedium,
        Func<TResult> onR6GdLarge,
        Func<TResult> onR6GdXlarge,
        Func<TResult> onR6Gd2Xlarge,
        Func<TResult> onR6Gd4Xlarge,
        Func<TResult> onR6Gd8Xlarge,
        Func<TResult> onR6Gd12Xlarge,
        Func<TResult> onR6Gd16Xlarge,
        Func<TResult> onR7AMedium,
        Func<TResult> onR7ALarge,
        Func<TResult> onR7AXlarge,
        Func<TResult> onR7A2Xlarge,
        Func<TResult> onR7A4Xlarge,
        Func<TResult> onR7A8Xlarge,
        Func<TResult> onR7A12Xlarge,
        Func<TResult> onR7A16Xlarge,
        Func<TResult> onR7GdMedium,
        Func<TResult> onR7GdLarge,
        Func<TResult> onR7GdXlarge,
        Func<TResult> onR7Gd2Xlarge,
        Func<TResult> onR7Gd4Xlarge,
        Func<TResult> onR7Gd8Xlarge,
        Func<TResult> onR7Gd12Xlarge,
        Func<TResult> onR7Gd16Xlarge,
        Func<TResult> onR7ILarge,
        Func<TResult> onR7IXlarge,
        Func<TResult> onR7I2Xlarge,
        Func<TResult> onR7I4Xlarge,
        Func<TResult> onR7I8Xlarge,
        Func<TResult> onR7I12Xlarge,
        Func<TResult> onR7I16Xlarge,
        Func<TResult> onR7I24Xlarge,
        Func<TResult> onR7I48Xlarge,
        Func<TResult> onC5AdLarge,
        Func<TResult> onC5AdXlarge,
        Func<TResult> onC5Ad2Xlarge,
        Func<TResult> onC5Ad4Xlarge,
        Func<TResult> onC5Ad8Xlarge,
        Func<TResult> onC5Ad12Xlarge,
        Func<TResult> onC5Ad16Xlarge,
        Func<TResult> onC5Ad24Xlarge,
        Func<TResult> onC5NLarge,
        Func<TResult> onC5NXlarge,
        Func<TResult> onC5N2Xlarge,
        Func<TResult> onC5N4Xlarge,
        Func<TResult> onC5N9Xlarge,
        Func<TResult> onC5N18Xlarge,
        Func<TResult> onR5AdLarge,
        Func<TResult> onR5AdXlarge,
        Func<TResult> onR5Ad2Xlarge,
        Func<TResult> onR5Ad4Xlarge,
        Func<TResult> onR5Ad8Xlarge,
        Func<TResult> onR5Ad12Xlarge,
        Func<TResult> onR5Ad16Xlarge,
        Func<TResult> onR5Ad24Xlarge,
        Func<TResult> onC6IdLarge,
        Func<TResult> onC6IdXlarge,
        Func<TResult> onC6Id2Xlarge,
        Func<TResult> onC6Id4Xlarge,
        Func<TResult> onC6Id8Xlarge,
        Func<TResult> onC6Id12Xlarge,
        Func<TResult> onC6Id16Xlarge,
        Func<TResult> onC6Id24Xlarge,
        Func<TResult> onC6Id32Xlarge,
        Func<TResult> onC8GMedium,
        Func<TResult> onC8GLarge,
        Func<TResult> onC8GXlarge,
        Func<TResult> onC8G2Xlarge,
        Func<TResult> onC8G4Xlarge,
        Func<TResult> onC8G8Xlarge,
        Func<TResult> onC8G12Xlarge,
        Func<TResult> onC8G16Xlarge,
        Func<TResult> onC8G24Xlarge,
        Func<TResult> onC8G48Xlarge,
        Func<TResult> onM5AdLarge,
        Func<TResult> onM5AdXlarge,
        Func<TResult> onM5Ad2Xlarge,
        Func<TResult> onM5Ad4Xlarge,
        Func<TResult> onM5Ad8Xlarge,
        Func<TResult> onM5Ad12Xlarge,
        Func<TResult> onM5Ad16Xlarge,
        Func<TResult> onM5Ad24Xlarge,
        Func<TResult> onM5DLarge,
        Func<TResult> onM5DXlarge,
        Func<TResult> onM5D2Xlarge,
        Func<TResult> onM5D4Xlarge,
        Func<TResult> onM5D8Xlarge,
        Func<TResult> onM5D12Xlarge,
        Func<TResult> onM5D16Xlarge,
        Func<TResult> onM5D24Xlarge,
        Func<TResult> onM5DnLarge,
        Func<TResult> onM5DnXlarge,
        Func<TResult> onM5Dn2Xlarge,
        Func<TResult> onM5Dn4Xlarge,
        Func<TResult> onM5Dn8Xlarge,
        Func<TResult> onM5Dn12Xlarge,
        Func<TResult> onM5Dn16Xlarge,
        Func<TResult> onM5Dn24Xlarge,
        Func<TResult> onM5NLarge,
        Func<TResult> onM5NXlarge,
        Func<TResult> onM5N2Xlarge,
        Func<TResult> onM5N4Xlarge,
        Func<TResult> onM5N8Xlarge,
        Func<TResult> onM5N12Xlarge,
        Func<TResult> onM5N16Xlarge,
        Func<TResult> onM5N24Xlarge,
        Func<TResult> onM6IdLarge,
        Func<TResult> onM6IdXlarge,
        Func<TResult> onM6Id2Xlarge,
        Func<TResult> onM6Id4Xlarge,
        Func<TResult> onM6Id8Xlarge,
        Func<TResult> onM6Id12Xlarge,
        Func<TResult> onM6Id16Xlarge,
        Func<TResult> onM6Id24Xlarge,
        Func<TResult> onM6Id32Xlarge,
        Func<TResult> onM6IdnLarge,
        Func<TResult> onM6IdnXlarge,
        Func<TResult> onM6Idn2Xlarge,
        Func<TResult> onM6Idn4Xlarge,
        Func<TResult> onM6Idn8Xlarge,
        Func<TResult> onM6Idn12Xlarge,
        Func<TResult> onM6Idn16Xlarge,
        Func<TResult> onM6Idn24Xlarge,
        Func<TResult> onM6Idn32Xlarge,
        Func<TResult> onM6InLarge,
        Func<TResult> onM6InXlarge,
        Func<TResult> onM6In2Xlarge,
        Func<TResult> onM6In4Xlarge,
        Func<TResult> onM6In8Xlarge,
        Func<TResult> onM6In12Xlarge,
        Func<TResult> onM6In16Xlarge,
        Func<TResult> onM6In24Xlarge,
        Func<TResult> onM6In32Xlarge,
        Func<TResult> onM8GMedium,
        Func<TResult> onM8GLarge,
        Func<TResult> onM8GXlarge,
        Func<TResult> onM8G2Xlarge,
        Func<TResult> onM8G4Xlarge,
        Func<TResult> onM8G8Xlarge,
        Func<TResult> onM8G12Xlarge,
        Func<TResult> onM8G16Xlarge,
        Func<TResult> onM8G24Xlarge,
        Func<TResult> onM8G48Xlarge,
        Func<TResult> onR5DnLarge,
        Func<TResult> onR5DnXlarge,
        Func<TResult> onR5Dn2Xlarge,
        Func<TResult> onR5Dn4Xlarge,
        Func<TResult> onR5Dn8Xlarge,
        Func<TResult> onR5Dn12Xlarge,
        Func<TResult> onR5Dn16Xlarge,
        Func<TResult> onR5Dn24Xlarge,
        Func<TResult> onR5NLarge,
        Func<TResult> onR5NXlarge,
        Func<TResult> onR5N2Xlarge,
        Func<TResult> onR5N4Xlarge,
        Func<TResult> onR5N8Xlarge,
        Func<TResult> onR5N12Xlarge,
        Func<TResult> onR5N16Xlarge,
        Func<TResult> onR5N24Xlarge,
        Func<TResult> onR6ALarge,
        Func<TResult> onR6AXlarge,
        Func<TResult> onR6A2Xlarge,
        Func<TResult> onR6A4Xlarge,
        Func<TResult> onR6A8Xlarge,
        Func<TResult> onR6A12Xlarge,
        Func<TResult> onR6A16Xlarge,
        Func<TResult> onR6A24Xlarge,
        Func<TResult> onR6A32Xlarge,
        Func<TResult> onR6A48Xlarge,
        Func<TResult> onR6IdLarge,
        Func<TResult> onR6IdXlarge,
        Func<TResult> onR6Id2Xlarge,
        Func<TResult> onR6Id4Xlarge,
        Func<TResult> onR6Id8Xlarge,
        Func<TResult> onR6Id12Xlarge,
        Func<TResult> onR6Id16Xlarge,
        Func<TResult> onR6Id24Xlarge,
        Func<TResult> onR6Id32Xlarge,
        Func<TResult> onR6IdnLarge,
        Func<TResult> onR6IdnXlarge,
        Func<TResult> onR6Idn2Xlarge,
        Func<TResult> onR6Idn4Xlarge,
        Func<TResult> onR6Idn8Xlarge,
        Func<TResult> onR6Idn12Xlarge,
        Func<TResult> onR6Idn16Xlarge,
        Func<TResult> onR6Idn24Xlarge,
        Func<TResult> onR6Idn32Xlarge,
        Func<TResult> onR6InLarge,
        Func<TResult> onR6InXlarge,
        Func<TResult> onR6In2Xlarge,
        Func<TResult> onR6In4Xlarge,
        Func<TResult> onR6In8Xlarge,
        Func<TResult> onR6In12Xlarge,
        Func<TResult> onR6In16Xlarge,
        Func<TResult> onR6In24Xlarge,
        Func<TResult> onR6In32Xlarge,
        Func<TResult> onR8GMedium,
        Func<TResult> onR8GLarge,
        Func<TResult> onR8GXlarge,
        Func<TResult> onR8G2Xlarge,
        Func<TResult> onR8G4Xlarge,
        Func<TResult> onR8G8Xlarge,
        Func<TResult> onR8G12Xlarge,
        Func<TResult> onR8G16Xlarge,
        Func<TResult> onR8G24Xlarge,
        Func<TResult> onR8G48Xlarge,
        Func<TResult> onM416Xlarge,
        Func<TResult> onC6A32Xlarge,
        Func<TResult> onC6A48Xlarge,
        Func<TResult> onC6I32Xlarge,
        Func<TResult> onR6I24Xlarge,
        Func<TResult> onR6I32Xlarge,
        Func<TResult> onC6In24Xlarge,
        Func<TResult> onC6In32Xlarge,
        Func<TResult> onC7A24Xlarge,
        Func<TResult> onC7A32Xlarge,
        Func<TResult> onC7A48Xlarge,
        Func<TResult> onC7I24Xlarge,
        Func<TResult> onC7I48Xlarge,
        Func<TResult> onM6A24Xlarge,
        Func<TResult> onM6A32Xlarge,
        Func<TResult> onM6A48Xlarge,
        Func<TResult> onM6I24Xlarge,
        Func<TResult> onM6I32Xlarge,
        Func<TResult> onM7A24Xlarge,
        Func<TResult> onM7A32Xlarge,
        Func<TResult> onM7A48Xlarge,
        Func<TResult> onM7I24Xlarge,
        Func<TResult> onM7I48Xlarge,
        Func<TResult> onR7A24Xlarge,
        Func<TResult> onR7A32Xlarge,
        Func<TResult> onR7A48Xlarge,
        Func<TResult> onC8AMedium,
        Func<TResult> onC8ALarge,
        Func<TResult> onC8AXlarge,
        Func<TResult> onC8A2Xlarge,
        Func<TResult> onC8A4Xlarge,
        Func<TResult> onC8A8Xlarge,
        Func<TResult> onC8ILarge,
        Func<TResult> onC8IXlarge,
        Func<TResult> onC8I2Xlarge,
        Func<TResult> onC8I4Xlarge,
        Func<TResult> onC8I8Xlarge,
        Func<TResult> onC9GMedium,
        Func<TResult> onC9GLarge,
        Func<TResult> onC9GXlarge,
        Func<TResult> onC9G2Xlarge,
        Func<TResult> onC9G4Xlarge,
        Func<TResult> onC9G8Xlarge,
        Func<TResult> onM8AMedium,
        Func<TResult> onM8ALarge,
        Func<TResult> onM8AXlarge,
        Func<TResult> onM8A2Xlarge,
        Func<TResult> onM8A4Xlarge,
        Func<TResult> onM8A8Xlarge,
        Func<TResult> onM8ILarge,
        Func<TResult> onM8IXlarge,
        Func<TResult> onM8I2Xlarge,
        Func<TResult> onM8I4Xlarge,
        Func<TResult> onM8I8Xlarge,
        Func<TResult> onM9GMedium,
        Func<TResult> onM9GLarge,
        Func<TResult> onM9GXlarge,
        Func<TResult> onM9G2Xlarge,
        Func<TResult> onM9G4Xlarge,
        Func<TResult> onM9G8Xlarge,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == T2Micro => onT2Micro(),
            _ when this == T2Small => onT2Small(),
            _ when this == T2Medium => onT2Medium(),
            _ when this == T2Large => onT2Large(),
            _ when this == C3Large => onC3Large(),
            _ when this == C3Xlarge => onC3Xlarge(),
            _ when this == C32Xlarge => onC32Xlarge(),
            _ when this == C34Xlarge => onC34Xlarge(),
            _ when this == C38Xlarge => onC38Xlarge(),
            _ when this == C4Large => onC4Large(),
            _ when this == C4Xlarge => onC4Xlarge(),
            _ when this == C42Xlarge => onC42Xlarge(),
            _ when this == C44Xlarge => onC44Xlarge(),
            _ when this == C48Xlarge => onC48Xlarge(),
            _ when this == C5Large => onC5Large(),
            _ when this == C5Xlarge => onC5Xlarge(),
            _ when this == C52Xlarge => onC52Xlarge(),
            _ when this == C54Xlarge => onC54Xlarge(),
            _ when this == C59Xlarge => onC59Xlarge(),
            _ when this == C512Xlarge => onC512Xlarge(),
            _ when this == C518Xlarge => onC518Xlarge(),
            _ when this == C524Xlarge => onC524Xlarge(),
            _ when this == C5ALarge => onC5ALarge(),
            _ when this == C5AXlarge => onC5AXlarge(),
            _ when this == C5A2Xlarge => onC5A2Xlarge(),
            _ when this == C5A4Xlarge => onC5A4Xlarge(),
            _ when this == C5A8Xlarge => onC5A8Xlarge(),
            _ when this == C5A12Xlarge => onC5A12Xlarge(),
            _ when this == C5A16Xlarge => onC5A16Xlarge(),
            _ when this == C5A24Xlarge => onC5A24Xlarge(),
            _ when this == R3Large => onR3Large(),
            _ when this == R3Xlarge => onR3Xlarge(),
            _ when this == R32Xlarge => onR32Xlarge(),
            _ when this == R34Xlarge => onR34Xlarge(),
            _ when this == R38Xlarge => onR38Xlarge(),
            _ when this == R4Large => onR4Large(),
            _ when this == R4Xlarge => onR4Xlarge(),
            _ when this == R42Xlarge => onR42Xlarge(),
            _ when this == R44Xlarge => onR44Xlarge(),
            _ when this == R48Xlarge => onR48Xlarge(),
            _ when this == R416Xlarge => onR416Xlarge(),
            _ when this == R5Large => onR5Large(),
            _ when this == R5Xlarge => onR5Xlarge(),
            _ when this == R52Xlarge => onR52Xlarge(),
            _ when this == R54Xlarge => onR54Xlarge(),
            _ when this == R58Xlarge => onR58Xlarge(),
            _ when this == R512Xlarge => onR512Xlarge(),
            _ when this == R516Xlarge => onR516Xlarge(),
            _ when this == R524Xlarge => onR524Xlarge(),
            _ when this == R5ALarge => onR5ALarge(),
            _ when this == R5AXlarge => onR5AXlarge(),
            _ when this == R5A2Xlarge => onR5A2Xlarge(),
            _ when this == R5A4Xlarge => onR5A4Xlarge(),
            _ when this == R5A8Xlarge => onR5A8Xlarge(),
            _ when this == R5A12Xlarge => onR5A12Xlarge(),
            _ when this == R5A16Xlarge => onR5A16Xlarge(),
            _ when this == R5A24Xlarge => onR5A24Xlarge(),
            _ when this == M3Medium => onM3Medium(),
            _ when this == M3Large => onM3Large(),
            _ when this == M3Xlarge => onM3Xlarge(),
            _ when this == M32Xlarge => onM32Xlarge(),
            _ when this == M4Large => onM4Large(),
            _ when this == M4Xlarge => onM4Xlarge(),
            _ when this == M42Xlarge => onM42Xlarge(),
            _ when this == M44Xlarge => onM44Xlarge(),
            _ when this == M410Xlarge => onM410Xlarge(),
            _ when this == M5Large => onM5Large(),
            _ when this == M5Xlarge => onM5Xlarge(),
            _ when this == M52Xlarge => onM52Xlarge(),
            _ when this == M54Xlarge => onM54Xlarge(),
            _ when this == M58Xlarge => onM58Xlarge(),
            _ when this == M512Xlarge => onM512Xlarge(),
            _ when this == M516Xlarge => onM516Xlarge(),
            _ when this == M524Xlarge => onM524Xlarge(),
            _ when this == M5ALarge => onM5ALarge(),
            _ when this == M5AXlarge => onM5AXlarge(),
            _ when this == M5A2Xlarge => onM5A2Xlarge(),
            _ when this == M5A4Xlarge => onM5A4Xlarge(),
            _ when this == M5A8Xlarge => onM5A8Xlarge(),
            _ when this == M5A12Xlarge => onM5A12Xlarge(),
            _ when this == M5A16Xlarge => onM5A16Xlarge(),
            _ when this == M5A24Xlarge => onM5A24Xlarge(),
            _ when this == C5DLarge => onC5DLarge(),
            _ when this == C5DXlarge => onC5DXlarge(),
            _ when this == C5D2Xlarge => onC5D2Xlarge(),
            _ when this == C5D4Xlarge => onC5D4Xlarge(),
            _ when this == C5D9Xlarge => onC5D9Xlarge(),
            _ when this == C5D12Xlarge => onC5D12Xlarge(),
            _ when this == C5D18Xlarge => onC5D18Xlarge(),
            _ when this == C5D24Xlarge => onC5D24Xlarge(),
            _ when this == C6ALarge => onC6ALarge(),
            _ when this == C6AXlarge => onC6AXlarge(),
            _ when this == C6A2Xlarge => onC6A2Xlarge(),
            _ when this == C6A4Xlarge => onC6A4Xlarge(),
            _ when this == C6A8Xlarge => onC6A8Xlarge(),
            _ when this == C6A12Xlarge => onC6A12Xlarge(),
            _ when this == C6A16Xlarge => onC6A16Xlarge(),
            _ when this == C6A24Xlarge => onC6A24Xlarge(),
            _ when this == C6ILarge => onC6ILarge(),
            _ when this == C6IXlarge => onC6IXlarge(),
            _ when this == C6I2Xlarge => onC6I2Xlarge(),
            _ when this == C6I4Xlarge => onC6I4Xlarge(),
            _ when this == C6I8Xlarge => onC6I8Xlarge(),
            _ when this == C6I12Xlarge => onC6I12Xlarge(),
            _ when this == C6I16Xlarge => onC6I16Xlarge(),
            _ when this == C6I24Xlarge => onC6I24Xlarge(),
            _ when this == R5DLarge => onR5DLarge(),
            _ when this == R5DXlarge => onR5DXlarge(),
            _ when this == R5D2Xlarge => onR5D2Xlarge(),
            _ when this == R5D4Xlarge => onR5D4Xlarge(),
            _ when this == R5D8Xlarge => onR5D8Xlarge(),
            _ when this == R5D12Xlarge => onR5D12Xlarge(),
            _ when this == R5D16Xlarge => onR5D16Xlarge(),
            _ when this == R5D24Xlarge => onR5D24Xlarge(),
            _ when this == M6GMedium => onM6GMedium(),
            _ when this == M6GLarge => onM6GLarge(),
            _ when this == M6GXlarge => onM6GXlarge(),
            _ when this == M6G2Xlarge => onM6G2Xlarge(),
            _ when this == M6G4Xlarge => onM6G4Xlarge(),
            _ when this == M6G8Xlarge => onM6G8Xlarge(),
            _ when this == M6G12Xlarge => onM6G12Xlarge(),
            _ when this == M6G16Xlarge => onM6G16Xlarge(),
            _ when this == C6GMedium => onC6GMedium(),
            _ when this == C6GLarge => onC6GLarge(),
            _ when this == C6GXlarge => onC6GXlarge(),
            _ when this == C6G2Xlarge => onC6G2Xlarge(),
            _ when this == C6G4Xlarge => onC6G4Xlarge(),
            _ when this == C6G8Xlarge => onC6G8Xlarge(),
            _ when this == C6G12Xlarge => onC6G12Xlarge(),
            _ when this == C6G16Xlarge => onC6G16Xlarge(),
            _ when this == R6GMedium => onR6GMedium(),
            _ when this == R6GLarge => onR6GLarge(),
            _ when this == R6GXlarge => onR6GXlarge(),
            _ when this == R6G2Xlarge => onR6G2Xlarge(),
            _ when this == R6G4Xlarge => onR6G4Xlarge(),
            _ when this == R6G8Xlarge => onR6G8Xlarge(),
            _ when this == R6G12Xlarge => onR6G12Xlarge(),
            _ when this == R6G16Xlarge => onR6G16Xlarge(),
            _ when this == C6GnMedium => onC6GnMedium(),
            _ when this == C6GnLarge => onC6GnLarge(),
            _ when this == C6GnXlarge => onC6GnXlarge(),
            _ when this == C6Gn2Xlarge => onC6Gn2Xlarge(),
            _ when this == C6Gn4Xlarge => onC6Gn4Xlarge(),
            _ when this == C6Gn8Xlarge => onC6Gn8Xlarge(),
            _ when this == C6Gn12Xlarge => onC6Gn12Xlarge(),
            _ when this == C6Gn16Xlarge => onC6Gn16Xlarge(),
            _ when this == C7GMedium => onC7GMedium(),
            _ when this == C7GLarge => onC7GLarge(),
            _ when this == C7GXlarge => onC7GXlarge(),
            _ when this == C7G2Xlarge => onC7G2Xlarge(),
            _ when this == C7G4Xlarge => onC7G4Xlarge(),
            _ when this == C7G8Xlarge => onC7G8Xlarge(),
            _ when this == C7G12Xlarge => onC7G12Xlarge(),
            _ when this == C7G16Xlarge => onC7G16Xlarge(),
            _ when this == R7GMedium => onR7GMedium(),
            _ when this == R7GLarge => onR7GLarge(),
            _ when this == R7GXlarge => onR7GXlarge(),
            _ when this == R7G2Xlarge => onR7G2Xlarge(),
            _ when this == R7G4Xlarge => onR7G4Xlarge(),
            _ when this == R7G8Xlarge => onR7G8Xlarge(),
            _ when this == R7G12Xlarge => onR7G12Xlarge(),
            _ when this == R7G16Xlarge => onR7G16Xlarge(),
            _ when this == M7GMedium => onM7GMedium(),
            _ when this == M7GLarge => onM7GLarge(),
            _ when this == M7GXlarge => onM7GXlarge(),
            _ when this == M7G2Xlarge => onM7G2Xlarge(),
            _ when this == M7G4Xlarge => onM7G4Xlarge(),
            _ when this == M7G8Xlarge => onM7G8Xlarge(),
            _ when this == M7G12Xlarge => onM7G12Xlarge(),
            _ when this == M7G16Xlarge => onM7G16Xlarge(),
            _ when this == G5GXlarge => onG5GXlarge(),
            _ when this == G5G2Xlarge => onG5G2Xlarge(),
            _ when this == G5G4Xlarge => onG5G4Xlarge(),
            _ when this == G5G8Xlarge => onG5G8Xlarge(),
            _ when this == G5G16Xlarge => onG5G16Xlarge(),
            _ when this == R6ILarge => onR6ILarge(),
            _ when this == R6IXlarge => onR6IXlarge(),
            _ when this == R6I2Xlarge => onR6I2Xlarge(),
            _ when this == R6I4Xlarge => onR6I4Xlarge(),
            _ when this == R6I8Xlarge => onR6I8Xlarge(),
            _ when this == R6I12Xlarge => onR6I12Xlarge(),
            _ when this == R6I16Xlarge => onR6I16Xlarge(),
            _ when this == C6GdMedium => onC6GdMedium(),
            _ when this == C6GdLarge => onC6GdLarge(),
            _ when this == C6GdXlarge => onC6GdXlarge(),
            _ when this == C6Gd2Xlarge => onC6Gd2Xlarge(),
            _ when this == C6Gd4Xlarge => onC6Gd4Xlarge(),
            _ when this == C6Gd8Xlarge => onC6Gd8Xlarge(),
            _ when this == C6Gd12Xlarge => onC6Gd12Xlarge(),
            _ when this == C6Gd16Xlarge => onC6Gd16Xlarge(),
            _ when this == C6InLarge => onC6InLarge(),
            _ when this == C6InXlarge => onC6InXlarge(),
            _ when this == C6In2Xlarge => onC6In2Xlarge(),
            _ when this == C6In4Xlarge => onC6In4Xlarge(),
            _ when this == C6In8Xlarge => onC6In8Xlarge(),
            _ when this == C6In12Xlarge => onC6In12Xlarge(),
            _ when this == C6In16Xlarge => onC6In16Xlarge(),
            _ when this == C7AMedium => onC7AMedium(),
            _ when this == C7ALarge => onC7ALarge(),
            _ when this == C7AXlarge => onC7AXlarge(),
            _ when this == C7A2Xlarge => onC7A2Xlarge(),
            _ when this == C7A4Xlarge => onC7A4Xlarge(),
            _ when this == C7A8Xlarge => onC7A8Xlarge(),
            _ when this == C7A12Xlarge => onC7A12Xlarge(),
            _ when this == C7A16Xlarge => onC7A16Xlarge(),
            _ when this == C7GdMedium => onC7GdMedium(),
            _ when this == C7GdLarge => onC7GdLarge(),
            _ when this == C7GdXlarge => onC7GdXlarge(),
            _ when this == C7Gd2Xlarge => onC7Gd2Xlarge(),
            _ when this == C7Gd4Xlarge => onC7Gd4Xlarge(),
            _ when this == C7Gd8Xlarge => onC7Gd8Xlarge(),
            _ when this == C7Gd12Xlarge => onC7Gd12Xlarge(),
            _ when this == C7Gd16Xlarge => onC7Gd16Xlarge(),
            _ when this == C7GnMedium => onC7GnMedium(),
            _ when this == C7GnLarge => onC7GnLarge(),
            _ when this == C7GnXlarge => onC7GnXlarge(),
            _ when this == C7Gn2Xlarge => onC7Gn2Xlarge(),
            _ when this == C7Gn4Xlarge => onC7Gn4Xlarge(),
            _ when this == C7Gn8Xlarge => onC7Gn8Xlarge(),
            _ when this == C7Gn12Xlarge => onC7Gn12Xlarge(),
            _ when this == C7Gn16Xlarge => onC7Gn16Xlarge(),
            _ when this == C7ILarge => onC7ILarge(),
            _ when this == C7IXlarge => onC7IXlarge(),
            _ when this == C7I2Xlarge => onC7I2Xlarge(),
            _ when this == C7I4Xlarge => onC7I4Xlarge(),
            _ when this == C7I8Xlarge => onC7I8Xlarge(),
            _ when this == C7I12Xlarge => onC7I12Xlarge(),
            _ when this == C7I16Xlarge => onC7I16Xlarge(),
            _ when this == M6ALarge => onM6ALarge(),
            _ when this == M6AXlarge => onM6AXlarge(),
            _ when this == M6A2Xlarge => onM6A2Xlarge(),
            _ when this == M6A4Xlarge => onM6A4Xlarge(),
            _ when this == M6A8Xlarge => onM6A8Xlarge(),
            _ when this == M6A12Xlarge => onM6A12Xlarge(),
            _ when this == M6A16Xlarge => onM6A16Xlarge(),
            _ when this == M6GdMedium => onM6GdMedium(),
            _ when this == M6GdLarge => onM6GdLarge(),
            _ when this == M6GdXlarge => onM6GdXlarge(),
            _ when this == M6Gd2Xlarge => onM6Gd2Xlarge(),
            _ when this == M6Gd4Xlarge => onM6Gd4Xlarge(),
            _ when this == M6Gd8Xlarge => onM6Gd8Xlarge(),
            _ when this == M6Gd12Xlarge => onM6Gd12Xlarge(),
            _ when this == M6Gd16Xlarge => onM6Gd16Xlarge(),
            _ when this == M6ILarge => onM6ILarge(),
            _ when this == M6IXlarge => onM6IXlarge(),
            _ when this == M6I2Xlarge => onM6I2Xlarge(),
            _ when this == M6I4Xlarge => onM6I4Xlarge(),
            _ when this == M6I8Xlarge => onM6I8Xlarge(),
            _ when this == M6I12Xlarge => onM6I12Xlarge(),
            _ when this == M6I16Xlarge => onM6I16Xlarge(),
            _ when this == M7AMedium => onM7AMedium(),
            _ when this == M7ALarge => onM7ALarge(),
            _ when this == M7AXlarge => onM7AXlarge(),
            _ when this == M7A2Xlarge => onM7A2Xlarge(),
            _ when this == M7A4Xlarge => onM7A4Xlarge(),
            _ when this == M7A8Xlarge => onM7A8Xlarge(),
            _ when this == M7A12Xlarge => onM7A12Xlarge(),
            _ when this == M7A16Xlarge => onM7A16Xlarge(),
            _ when this == M7GdMedium => onM7GdMedium(),
            _ when this == M7GdLarge => onM7GdLarge(),
            _ when this == M7GdXlarge => onM7GdXlarge(),
            _ when this == M7Gd2Xlarge => onM7Gd2Xlarge(),
            _ when this == M7Gd4Xlarge => onM7Gd4Xlarge(),
            _ when this == M7Gd8Xlarge => onM7Gd8Xlarge(),
            _ when this == M7Gd12Xlarge => onM7Gd12Xlarge(),
            _ when this == M7Gd16Xlarge => onM7Gd16Xlarge(),
            _ when this == M7ILarge => onM7ILarge(),
            _ when this == M7IXlarge => onM7IXlarge(),
            _ when this == M7I2Xlarge => onM7I2Xlarge(),
            _ when this == M7I4Xlarge => onM7I4Xlarge(),
            _ when this == M7I8Xlarge => onM7I8Xlarge(),
            _ when this == M7I12Xlarge => onM7I12Xlarge(),
            _ when this == M7I16Xlarge => onM7I16Xlarge(),
            _ when this == R6GdMedium => onR6GdMedium(),
            _ when this == R6GdLarge => onR6GdLarge(),
            _ when this == R6GdXlarge => onR6GdXlarge(),
            _ when this == R6Gd2Xlarge => onR6Gd2Xlarge(),
            _ when this == R6Gd4Xlarge => onR6Gd4Xlarge(),
            _ when this == R6Gd8Xlarge => onR6Gd8Xlarge(),
            _ when this == R6Gd12Xlarge => onR6Gd12Xlarge(),
            _ when this == R6Gd16Xlarge => onR6Gd16Xlarge(),
            _ when this == R7AMedium => onR7AMedium(),
            _ when this == R7ALarge => onR7ALarge(),
            _ when this == R7AXlarge => onR7AXlarge(),
            _ when this == R7A2Xlarge => onR7A2Xlarge(),
            _ when this == R7A4Xlarge => onR7A4Xlarge(),
            _ when this == R7A8Xlarge => onR7A8Xlarge(),
            _ when this == R7A12Xlarge => onR7A12Xlarge(),
            _ when this == R7A16Xlarge => onR7A16Xlarge(),
            _ when this == R7GdMedium => onR7GdMedium(),
            _ when this == R7GdLarge => onR7GdLarge(),
            _ when this == R7GdXlarge => onR7GdXlarge(),
            _ when this == R7Gd2Xlarge => onR7Gd2Xlarge(),
            _ when this == R7Gd4Xlarge => onR7Gd4Xlarge(),
            _ when this == R7Gd8Xlarge => onR7Gd8Xlarge(),
            _ when this == R7Gd12Xlarge => onR7Gd12Xlarge(),
            _ when this == R7Gd16Xlarge => onR7Gd16Xlarge(),
            _ when this == R7ILarge => onR7ILarge(),
            _ when this == R7IXlarge => onR7IXlarge(),
            _ when this == R7I2Xlarge => onR7I2Xlarge(),
            _ when this == R7I4Xlarge => onR7I4Xlarge(),
            _ when this == R7I8Xlarge => onR7I8Xlarge(),
            _ when this == R7I12Xlarge => onR7I12Xlarge(),
            _ when this == R7I16Xlarge => onR7I16Xlarge(),
            _ when this == R7I24Xlarge => onR7I24Xlarge(),
            _ when this == R7I48Xlarge => onR7I48Xlarge(),
            _ when this == C5AdLarge => onC5AdLarge(),
            _ when this == C5AdXlarge => onC5AdXlarge(),
            _ when this == C5Ad2Xlarge => onC5Ad2Xlarge(),
            _ when this == C5Ad4Xlarge => onC5Ad4Xlarge(),
            _ when this == C5Ad8Xlarge => onC5Ad8Xlarge(),
            _ when this == C5Ad12Xlarge => onC5Ad12Xlarge(),
            _ when this == C5Ad16Xlarge => onC5Ad16Xlarge(),
            _ when this == C5Ad24Xlarge => onC5Ad24Xlarge(),
            _ when this == C5NLarge => onC5NLarge(),
            _ when this == C5NXlarge => onC5NXlarge(),
            _ when this == C5N2Xlarge => onC5N2Xlarge(),
            _ when this == C5N4Xlarge => onC5N4Xlarge(),
            _ when this == C5N9Xlarge => onC5N9Xlarge(),
            _ when this == C5N18Xlarge => onC5N18Xlarge(),
            _ when this == R5AdLarge => onR5AdLarge(),
            _ when this == R5AdXlarge => onR5AdXlarge(),
            _ when this == R5Ad2Xlarge => onR5Ad2Xlarge(),
            _ when this == R5Ad4Xlarge => onR5Ad4Xlarge(),
            _ when this == R5Ad8Xlarge => onR5Ad8Xlarge(),
            _ when this == R5Ad12Xlarge => onR5Ad12Xlarge(),
            _ when this == R5Ad16Xlarge => onR5Ad16Xlarge(),
            _ when this == R5Ad24Xlarge => onR5Ad24Xlarge(),
            _ when this == C6IdLarge => onC6IdLarge(),
            _ when this == C6IdXlarge => onC6IdXlarge(),
            _ when this == C6Id2Xlarge => onC6Id2Xlarge(),
            _ when this == C6Id4Xlarge => onC6Id4Xlarge(),
            _ when this == C6Id8Xlarge => onC6Id8Xlarge(),
            _ when this == C6Id12Xlarge => onC6Id12Xlarge(),
            _ when this == C6Id16Xlarge => onC6Id16Xlarge(),
            _ when this == C6Id24Xlarge => onC6Id24Xlarge(),
            _ when this == C6Id32Xlarge => onC6Id32Xlarge(),
            _ when this == C8GMedium => onC8GMedium(),
            _ when this == C8GLarge => onC8GLarge(),
            _ when this == C8GXlarge => onC8GXlarge(),
            _ when this == C8G2Xlarge => onC8G2Xlarge(),
            _ when this == C8G4Xlarge => onC8G4Xlarge(),
            _ when this == C8G8Xlarge => onC8G8Xlarge(),
            _ when this == C8G12Xlarge => onC8G12Xlarge(),
            _ when this == C8G16Xlarge => onC8G16Xlarge(),
            _ when this == C8G24Xlarge => onC8G24Xlarge(),
            _ when this == C8G48Xlarge => onC8G48Xlarge(),
            _ when this == M5AdLarge => onM5AdLarge(),
            _ when this == M5AdXlarge => onM5AdXlarge(),
            _ when this == M5Ad2Xlarge => onM5Ad2Xlarge(),
            _ when this == M5Ad4Xlarge => onM5Ad4Xlarge(),
            _ when this == M5Ad8Xlarge => onM5Ad8Xlarge(),
            _ when this == M5Ad12Xlarge => onM5Ad12Xlarge(),
            _ when this == M5Ad16Xlarge => onM5Ad16Xlarge(),
            _ when this == M5Ad24Xlarge => onM5Ad24Xlarge(),
            _ when this == M5DLarge => onM5DLarge(),
            _ when this == M5DXlarge => onM5DXlarge(),
            _ when this == M5D2Xlarge => onM5D2Xlarge(),
            _ when this == M5D4Xlarge => onM5D4Xlarge(),
            _ when this == M5D8Xlarge => onM5D8Xlarge(),
            _ when this == M5D12Xlarge => onM5D12Xlarge(),
            _ when this == M5D16Xlarge => onM5D16Xlarge(),
            _ when this == M5D24Xlarge => onM5D24Xlarge(),
            _ when this == M5DnLarge => onM5DnLarge(),
            _ when this == M5DnXlarge => onM5DnXlarge(),
            _ when this == M5Dn2Xlarge => onM5Dn2Xlarge(),
            _ when this == M5Dn4Xlarge => onM5Dn4Xlarge(),
            _ when this == M5Dn8Xlarge => onM5Dn8Xlarge(),
            _ when this == M5Dn12Xlarge => onM5Dn12Xlarge(),
            _ when this == M5Dn16Xlarge => onM5Dn16Xlarge(),
            _ when this == M5Dn24Xlarge => onM5Dn24Xlarge(),
            _ when this == M5NLarge => onM5NLarge(),
            _ when this == M5NXlarge => onM5NXlarge(),
            _ when this == M5N2Xlarge => onM5N2Xlarge(),
            _ when this == M5N4Xlarge => onM5N4Xlarge(),
            _ when this == M5N8Xlarge => onM5N8Xlarge(),
            _ when this == M5N12Xlarge => onM5N12Xlarge(),
            _ when this == M5N16Xlarge => onM5N16Xlarge(),
            _ when this == M5N24Xlarge => onM5N24Xlarge(),
            _ when this == M6IdLarge => onM6IdLarge(),
            _ when this == M6IdXlarge => onM6IdXlarge(),
            _ when this == M6Id2Xlarge => onM6Id2Xlarge(),
            _ when this == M6Id4Xlarge => onM6Id4Xlarge(),
            _ when this == M6Id8Xlarge => onM6Id8Xlarge(),
            _ when this == M6Id12Xlarge => onM6Id12Xlarge(),
            _ when this == M6Id16Xlarge => onM6Id16Xlarge(),
            _ when this == M6Id24Xlarge => onM6Id24Xlarge(),
            _ when this == M6Id32Xlarge => onM6Id32Xlarge(),
            _ when this == M6IdnLarge => onM6IdnLarge(),
            _ when this == M6IdnXlarge => onM6IdnXlarge(),
            _ when this == M6Idn2Xlarge => onM6Idn2Xlarge(),
            _ when this == M6Idn4Xlarge => onM6Idn4Xlarge(),
            _ when this == M6Idn8Xlarge => onM6Idn8Xlarge(),
            _ when this == M6Idn12Xlarge => onM6Idn12Xlarge(),
            _ when this == M6Idn16Xlarge => onM6Idn16Xlarge(),
            _ when this == M6Idn24Xlarge => onM6Idn24Xlarge(),
            _ when this == M6Idn32Xlarge => onM6Idn32Xlarge(),
            _ when this == M6InLarge => onM6InLarge(),
            _ when this == M6InXlarge => onM6InXlarge(),
            _ when this == M6In2Xlarge => onM6In2Xlarge(),
            _ when this == M6In4Xlarge => onM6In4Xlarge(),
            _ when this == M6In8Xlarge => onM6In8Xlarge(),
            _ when this == M6In12Xlarge => onM6In12Xlarge(),
            _ when this == M6In16Xlarge => onM6In16Xlarge(),
            _ when this == M6In24Xlarge => onM6In24Xlarge(),
            _ when this == M6In32Xlarge => onM6In32Xlarge(),
            _ when this == M8GMedium => onM8GMedium(),
            _ when this == M8GLarge => onM8GLarge(),
            _ when this == M8GXlarge => onM8GXlarge(),
            _ when this == M8G2Xlarge => onM8G2Xlarge(),
            _ when this == M8G4Xlarge => onM8G4Xlarge(),
            _ when this == M8G8Xlarge => onM8G8Xlarge(),
            _ when this == M8G12Xlarge => onM8G12Xlarge(),
            _ when this == M8G16Xlarge => onM8G16Xlarge(),
            _ when this == M8G24Xlarge => onM8G24Xlarge(),
            _ when this == M8G48Xlarge => onM8G48Xlarge(),
            _ when this == R5DnLarge => onR5DnLarge(),
            _ when this == R5DnXlarge => onR5DnXlarge(),
            _ when this == R5Dn2Xlarge => onR5Dn2Xlarge(),
            _ when this == R5Dn4Xlarge => onR5Dn4Xlarge(),
            _ when this == R5Dn8Xlarge => onR5Dn8Xlarge(),
            _ when this == R5Dn12Xlarge => onR5Dn12Xlarge(),
            _ when this == R5Dn16Xlarge => onR5Dn16Xlarge(),
            _ when this == R5Dn24Xlarge => onR5Dn24Xlarge(),
            _ when this == R5NLarge => onR5NLarge(),
            _ when this == R5NXlarge => onR5NXlarge(),
            _ when this == R5N2Xlarge => onR5N2Xlarge(),
            _ when this == R5N4Xlarge => onR5N4Xlarge(),
            _ when this == R5N8Xlarge => onR5N8Xlarge(),
            _ when this == R5N12Xlarge => onR5N12Xlarge(),
            _ when this == R5N16Xlarge => onR5N16Xlarge(),
            _ when this == R5N24Xlarge => onR5N24Xlarge(),
            _ when this == R6ALarge => onR6ALarge(),
            _ when this == R6AXlarge => onR6AXlarge(),
            _ when this == R6A2Xlarge => onR6A2Xlarge(),
            _ when this == R6A4Xlarge => onR6A4Xlarge(),
            _ when this == R6A8Xlarge => onR6A8Xlarge(),
            _ when this == R6A12Xlarge => onR6A12Xlarge(),
            _ when this == R6A16Xlarge => onR6A16Xlarge(),
            _ when this == R6A24Xlarge => onR6A24Xlarge(),
            _ when this == R6A32Xlarge => onR6A32Xlarge(),
            _ when this == R6A48Xlarge => onR6A48Xlarge(),
            _ when this == R6IdLarge => onR6IdLarge(),
            _ when this == R6IdXlarge => onR6IdXlarge(),
            _ when this == R6Id2Xlarge => onR6Id2Xlarge(),
            _ when this == R6Id4Xlarge => onR6Id4Xlarge(),
            _ when this == R6Id8Xlarge => onR6Id8Xlarge(),
            _ when this == R6Id12Xlarge => onR6Id12Xlarge(),
            _ when this == R6Id16Xlarge => onR6Id16Xlarge(),
            _ when this == R6Id24Xlarge => onR6Id24Xlarge(),
            _ when this == R6Id32Xlarge => onR6Id32Xlarge(),
            _ when this == R6IdnLarge => onR6IdnLarge(),
            _ when this == R6IdnXlarge => onR6IdnXlarge(),
            _ when this == R6Idn2Xlarge => onR6Idn2Xlarge(),
            _ when this == R6Idn4Xlarge => onR6Idn4Xlarge(),
            _ when this == R6Idn8Xlarge => onR6Idn8Xlarge(),
            _ when this == R6Idn12Xlarge => onR6Idn12Xlarge(),
            _ when this == R6Idn16Xlarge => onR6Idn16Xlarge(),
            _ when this == R6Idn24Xlarge => onR6Idn24Xlarge(),
            _ when this == R6Idn32Xlarge => onR6Idn32Xlarge(),
            _ when this == R6InLarge => onR6InLarge(),
            _ when this == R6InXlarge => onR6InXlarge(),
            _ when this == R6In2Xlarge => onR6In2Xlarge(),
            _ when this == R6In4Xlarge => onR6In4Xlarge(),
            _ when this == R6In8Xlarge => onR6In8Xlarge(),
            _ when this == R6In12Xlarge => onR6In12Xlarge(),
            _ when this == R6In16Xlarge => onR6In16Xlarge(),
            _ when this == R6In24Xlarge => onR6In24Xlarge(),
            _ when this == R6In32Xlarge => onR6In32Xlarge(),
            _ when this == R8GMedium => onR8GMedium(),
            _ when this == R8GLarge => onR8GLarge(),
            _ when this == R8GXlarge => onR8GXlarge(),
            _ when this == R8G2Xlarge => onR8G2Xlarge(),
            _ when this == R8G4Xlarge => onR8G4Xlarge(),
            _ when this == R8G8Xlarge => onR8G8Xlarge(),
            _ when this == R8G12Xlarge => onR8G12Xlarge(),
            _ when this == R8G16Xlarge => onR8G16Xlarge(),
            _ when this == R8G24Xlarge => onR8G24Xlarge(),
            _ when this == R8G48Xlarge => onR8G48Xlarge(),
            _ when this == M416Xlarge => onM416Xlarge(),
            _ when this == C6A32Xlarge => onC6A32Xlarge(),
            _ when this == C6A48Xlarge => onC6A48Xlarge(),
            _ when this == C6I32Xlarge => onC6I32Xlarge(),
            _ when this == R6I24Xlarge => onR6I24Xlarge(),
            _ when this == R6I32Xlarge => onR6I32Xlarge(),
            _ when this == C6In24Xlarge => onC6In24Xlarge(),
            _ when this == C6In32Xlarge => onC6In32Xlarge(),
            _ when this == C7A24Xlarge => onC7A24Xlarge(),
            _ when this == C7A32Xlarge => onC7A32Xlarge(),
            _ when this == C7A48Xlarge => onC7A48Xlarge(),
            _ when this == C7I24Xlarge => onC7I24Xlarge(),
            _ when this == C7I48Xlarge => onC7I48Xlarge(),
            _ when this == M6A24Xlarge => onM6A24Xlarge(),
            _ when this == M6A32Xlarge => onM6A32Xlarge(),
            _ when this == M6A48Xlarge => onM6A48Xlarge(),
            _ when this == M6I24Xlarge => onM6I24Xlarge(),
            _ when this == M6I32Xlarge => onM6I32Xlarge(),
            _ when this == M7A24Xlarge => onM7A24Xlarge(),
            _ when this == M7A32Xlarge => onM7A32Xlarge(),
            _ when this == M7A48Xlarge => onM7A48Xlarge(),
            _ when this == M7I24Xlarge => onM7I24Xlarge(),
            _ when this == M7I48Xlarge => onM7I48Xlarge(),
            _ when this == R7A24Xlarge => onR7A24Xlarge(),
            _ when this == R7A32Xlarge => onR7A32Xlarge(),
            _ when this == R7A48Xlarge => onR7A48Xlarge(),
            _ when this == C8AMedium => onC8AMedium(),
            _ when this == C8ALarge => onC8ALarge(),
            _ when this == C8AXlarge => onC8AXlarge(),
            _ when this == C8A2Xlarge => onC8A2Xlarge(),
            _ when this == C8A4Xlarge => onC8A4Xlarge(),
            _ when this == C8A8Xlarge => onC8A8Xlarge(),
            _ when this == C8ILarge => onC8ILarge(),
            _ when this == C8IXlarge => onC8IXlarge(),
            _ when this == C8I2Xlarge => onC8I2Xlarge(),
            _ when this == C8I4Xlarge => onC8I4Xlarge(),
            _ when this == C8I8Xlarge => onC8I8Xlarge(),
            _ when this == C9GMedium => onC9GMedium(),
            _ when this == C9GLarge => onC9GLarge(),
            _ when this == C9GXlarge => onC9GXlarge(),
            _ when this == C9G2Xlarge => onC9G2Xlarge(),
            _ when this == C9G4Xlarge => onC9G4Xlarge(),
            _ when this == C9G8Xlarge => onC9G8Xlarge(),
            _ when this == M8AMedium => onM8AMedium(),
            _ when this == M8ALarge => onM8ALarge(),
            _ when this == M8AXlarge => onM8AXlarge(),
            _ when this == M8A2Xlarge => onM8A2Xlarge(),
            _ when this == M8A4Xlarge => onM8A4Xlarge(),
            _ when this == M8A8Xlarge => onM8A8Xlarge(),
            _ when this == M8ILarge => onM8ILarge(),
            _ when this == M8IXlarge => onM8IXlarge(),
            _ when this == M8I2Xlarge => onM8I2Xlarge(),
            _ when this == M8I4Xlarge => onM8I4Xlarge(),
            _ when this == M8I8Xlarge => onM8I8Xlarge(),
            _ when this == M9GMedium => onM9GMedium(),
            _ when this == M9GLarge => onM9GLarge(),
            _ when this == M9GXlarge => onM9GXlarge(),
            _ when this == M9G2Xlarge => onM9G2Xlarge(),
            _ when this == M9G4Xlarge => onM9G4Xlarge(),
            _ when this == M9G8Xlarge => onM9G8Xlarge(),
            _ => otherwise(Value)
        };

    public void Match(Action onT2Micro,
        Action onT2Small,
        Action onT2Medium,
        Action onT2Large,
        Action onC3Large,
        Action onC3Xlarge,
        Action onC32Xlarge,
        Action onC34Xlarge,
        Action onC38Xlarge,
        Action onC4Large,
        Action onC4Xlarge,
        Action onC42Xlarge,
        Action onC44Xlarge,
        Action onC48Xlarge,
        Action onC5Large,
        Action onC5Xlarge,
        Action onC52Xlarge,
        Action onC54Xlarge,
        Action onC59Xlarge,
        Action onC512Xlarge,
        Action onC518Xlarge,
        Action onC524Xlarge,
        Action onC5ALarge,
        Action onC5AXlarge,
        Action onC5A2Xlarge,
        Action onC5A4Xlarge,
        Action onC5A8Xlarge,
        Action onC5A12Xlarge,
        Action onC5A16Xlarge,
        Action onC5A24Xlarge,
        Action onR3Large,
        Action onR3Xlarge,
        Action onR32Xlarge,
        Action onR34Xlarge,
        Action onR38Xlarge,
        Action onR4Large,
        Action onR4Xlarge,
        Action onR42Xlarge,
        Action onR44Xlarge,
        Action onR48Xlarge,
        Action onR416Xlarge,
        Action onR5Large,
        Action onR5Xlarge,
        Action onR52Xlarge,
        Action onR54Xlarge,
        Action onR58Xlarge,
        Action onR512Xlarge,
        Action onR516Xlarge,
        Action onR524Xlarge,
        Action onR5ALarge,
        Action onR5AXlarge,
        Action onR5A2Xlarge,
        Action onR5A4Xlarge,
        Action onR5A8Xlarge,
        Action onR5A12Xlarge,
        Action onR5A16Xlarge,
        Action onR5A24Xlarge,
        Action onM3Medium,
        Action onM3Large,
        Action onM3Xlarge,
        Action onM32Xlarge,
        Action onM4Large,
        Action onM4Xlarge,
        Action onM42Xlarge,
        Action onM44Xlarge,
        Action onM410Xlarge,
        Action onM5Large,
        Action onM5Xlarge,
        Action onM52Xlarge,
        Action onM54Xlarge,
        Action onM58Xlarge,
        Action onM512Xlarge,
        Action onM516Xlarge,
        Action onM524Xlarge,
        Action onM5ALarge,
        Action onM5AXlarge,
        Action onM5A2Xlarge,
        Action onM5A4Xlarge,
        Action onM5A8Xlarge,
        Action onM5A12Xlarge,
        Action onM5A16Xlarge,
        Action onM5A24Xlarge,
        Action onC5DLarge,
        Action onC5DXlarge,
        Action onC5D2Xlarge,
        Action onC5D4Xlarge,
        Action onC5D9Xlarge,
        Action onC5D12Xlarge,
        Action onC5D18Xlarge,
        Action onC5D24Xlarge,
        Action onC6ALarge,
        Action onC6AXlarge,
        Action onC6A2Xlarge,
        Action onC6A4Xlarge,
        Action onC6A8Xlarge,
        Action onC6A12Xlarge,
        Action onC6A16Xlarge,
        Action onC6A24Xlarge,
        Action onC6ILarge,
        Action onC6IXlarge,
        Action onC6I2Xlarge,
        Action onC6I4Xlarge,
        Action onC6I8Xlarge,
        Action onC6I12Xlarge,
        Action onC6I16Xlarge,
        Action onC6I24Xlarge,
        Action onR5DLarge,
        Action onR5DXlarge,
        Action onR5D2Xlarge,
        Action onR5D4Xlarge,
        Action onR5D8Xlarge,
        Action onR5D12Xlarge,
        Action onR5D16Xlarge,
        Action onR5D24Xlarge,
        Action onM6GMedium,
        Action onM6GLarge,
        Action onM6GXlarge,
        Action onM6G2Xlarge,
        Action onM6G4Xlarge,
        Action onM6G8Xlarge,
        Action onM6G12Xlarge,
        Action onM6G16Xlarge,
        Action onC6GMedium,
        Action onC6GLarge,
        Action onC6GXlarge,
        Action onC6G2Xlarge,
        Action onC6G4Xlarge,
        Action onC6G8Xlarge,
        Action onC6G12Xlarge,
        Action onC6G16Xlarge,
        Action onR6GMedium,
        Action onR6GLarge,
        Action onR6GXlarge,
        Action onR6G2Xlarge,
        Action onR6G4Xlarge,
        Action onR6G8Xlarge,
        Action onR6G12Xlarge,
        Action onR6G16Xlarge,
        Action onC6GnMedium,
        Action onC6GnLarge,
        Action onC6GnXlarge,
        Action onC6Gn2Xlarge,
        Action onC6Gn4Xlarge,
        Action onC6Gn8Xlarge,
        Action onC6Gn12Xlarge,
        Action onC6Gn16Xlarge,
        Action onC7GMedium,
        Action onC7GLarge,
        Action onC7GXlarge,
        Action onC7G2Xlarge,
        Action onC7G4Xlarge,
        Action onC7G8Xlarge,
        Action onC7G12Xlarge,
        Action onC7G16Xlarge,
        Action onR7GMedium,
        Action onR7GLarge,
        Action onR7GXlarge,
        Action onR7G2Xlarge,
        Action onR7G4Xlarge,
        Action onR7G8Xlarge,
        Action onR7G12Xlarge,
        Action onR7G16Xlarge,
        Action onM7GMedium,
        Action onM7GLarge,
        Action onM7GXlarge,
        Action onM7G2Xlarge,
        Action onM7G4Xlarge,
        Action onM7G8Xlarge,
        Action onM7G12Xlarge,
        Action onM7G16Xlarge,
        Action onG5GXlarge,
        Action onG5G2Xlarge,
        Action onG5G4Xlarge,
        Action onG5G8Xlarge,
        Action onG5G16Xlarge,
        Action onR6ILarge,
        Action onR6IXlarge,
        Action onR6I2Xlarge,
        Action onR6I4Xlarge,
        Action onR6I8Xlarge,
        Action onR6I12Xlarge,
        Action onR6I16Xlarge,
        Action onC6GdMedium,
        Action onC6GdLarge,
        Action onC6GdXlarge,
        Action onC6Gd2Xlarge,
        Action onC6Gd4Xlarge,
        Action onC6Gd8Xlarge,
        Action onC6Gd12Xlarge,
        Action onC6Gd16Xlarge,
        Action onC6InLarge,
        Action onC6InXlarge,
        Action onC6In2Xlarge,
        Action onC6In4Xlarge,
        Action onC6In8Xlarge,
        Action onC6In12Xlarge,
        Action onC6In16Xlarge,
        Action onC7AMedium,
        Action onC7ALarge,
        Action onC7AXlarge,
        Action onC7A2Xlarge,
        Action onC7A4Xlarge,
        Action onC7A8Xlarge,
        Action onC7A12Xlarge,
        Action onC7A16Xlarge,
        Action onC7GdMedium,
        Action onC7GdLarge,
        Action onC7GdXlarge,
        Action onC7Gd2Xlarge,
        Action onC7Gd4Xlarge,
        Action onC7Gd8Xlarge,
        Action onC7Gd12Xlarge,
        Action onC7Gd16Xlarge,
        Action onC7GnMedium,
        Action onC7GnLarge,
        Action onC7GnXlarge,
        Action onC7Gn2Xlarge,
        Action onC7Gn4Xlarge,
        Action onC7Gn8Xlarge,
        Action onC7Gn12Xlarge,
        Action onC7Gn16Xlarge,
        Action onC7ILarge,
        Action onC7IXlarge,
        Action onC7I2Xlarge,
        Action onC7I4Xlarge,
        Action onC7I8Xlarge,
        Action onC7I12Xlarge,
        Action onC7I16Xlarge,
        Action onM6ALarge,
        Action onM6AXlarge,
        Action onM6A2Xlarge,
        Action onM6A4Xlarge,
        Action onM6A8Xlarge,
        Action onM6A12Xlarge,
        Action onM6A16Xlarge,
        Action onM6GdMedium,
        Action onM6GdLarge,
        Action onM6GdXlarge,
        Action onM6Gd2Xlarge,
        Action onM6Gd4Xlarge,
        Action onM6Gd8Xlarge,
        Action onM6Gd12Xlarge,
        Action onM6Gd16Xlarge,
        Action onM6ILarge,
        Action onM6IXlarge,
        Action onM6I2Xlarge,
        Action onM6I4Xlarge,
        Action onM6I8Xlarge,
        Action onM6I12Xlarge,
        Action onM6I16Xlarge,
        Action onM7AMedium,
        Action onM7ALarge,
        Action onM7AXlarge,
        Action onM7A2Xlarge,
        Action onM7A4Xlarge,
        Action onM7A8Xlarge,
        Action onM7A12Xlarge,
        Action onM7A16Xlarge,
        Action onM7GdMedium,
        Action onM7GdLarge,
        Action onM7GdXlarge,
        Action onM7Gd2Xlarge,
        Action onM7Gd4Xlarge,
        Action onM7Gd8Xlarge,
        Action onM7Gd12Xlarge,
        Action onM7Gd16Xlarge,
        Action onM7ILarge,
        Action onM7IXlarge,
        Action onM7I2Xlarge,
        Action onM7I4Xlarge,
        Action onM7I8Xlarge,
        Action onM7I12Xlarge,
        Action onM7I16Xlarge,
        Action onR6GdMedium,
        Action onR6GdLarge,
        Action onR6GdXlarge,
        Action onR6Gd2Xlarge,
        Action onR6Gd4Xlarge,
        Action onR6Gd8Xlarge,
        Action onR6Gd12Xlarge,
        Action onR6Gd16Xlarge,
        Action onR7AMedium,
        Action onR7ALarge,
        Action onR7AXlarge,
        Action onR7A2Xlarge,
        Action onR7A4Xlarge,
        Action onR7A8Xlarge,
        Action onR7A12Xlarge,
        Action onR7A16Xlarge,
        Action onR7GdMedium,
        Action onR7GdLarge,
        Action onR7GdXlarge,
        Action onR7Gd2Xlarge,
        Action onR7Gd4Xlarge,
        Action onR7Gd8Xlarge,
        Action onR7Gd12Xlarge,
        Action onR7Gd16Xlarge,
        Action onR7ILarge,
        Action onR7IXlarge,
        Action onR7I2Xlarge,
        Action onR7I4Xlarge,
        Action onR7I8Xlarge,
        Action onR7I12Xlarge,
        Action onR7I16Xlarge,
        Action onR7I24Xlarge,
        Action onR7I48Xlarge,
        Action onC5AdLarge,
        Action onC5AdXlarge,
        Action onC5Ad2Xlarge,
        Action onC5Ad4Xlarge,
        Action onC5Ad8Xlarge,
        Action onC5Ad12Xlarge,
        Action onC5Ad16Xlarge,
        Action onC5Ad24Xlarge,
        Action onC5NLarge,
        Action onC5NXlarge,
        Action onC5N2Xlarge,
        Action onC5N4Xlarge,
        Action onC5N9Xlarge,
        Action onC5N18Xlarge,
        Action onR5AdLarge,
        Action onR5AdXlarge,
        Action onR5Ad2Xlarge,
        Action onR5Ad4Xlarge,
        Action onR5Ad8Xlarge,
        Action onR5Ad12Xlarge,
        Action onR5Ad16Xlarge,
        Action onR5Ad24Xlarge,
        Action onC6IdLarge,
        Action onC6IdXlarge,
        Action onC6Id2Xlarge,
        Action onC6Id4Xlarge,
        Action onC6Id8Xlarge,
        Action onC6Id12Xlarge,
        Action onC6Id16Xlarge,
        Action onC6Id24Xlarge,
        Action onC6Id32Xlarge,
        Action onC8GMedium,
        Action onC8GLarge,
        Action onC8GXlarge,
        Action onC8G2Xlarge,
        Action onC8G4Xlarge,
        Action onC8G8Xlarge,
        Action onC8G12Xlarge,
        Action onC8G16Xlarge,
        Action onC8G24Xlarge,
        Action onC8G48Xlarge,
        Action onM5AdLarge,
        Action onM5AdXlarge,
        Action onM5Ad2Xlarge,
        Action onM5Ad4Xlarge,
        Action onM5Ad8Xlarge,
        Action onM5Ad12Xlarge,
        Action onM5Ad16Xlarge,
        Action onM5Ad24Xlarge,
        Action onM5DLarge,
        Action onM5DXlarge,
        Action onM5D2Xlarge,
        Action onM5D4Xlarge,
        Action onM5D8Xlarge,
        Action onM5D12Xlarge,
        Action onM5D16Xlarge,
        Action onM5D24Xlarge,
        Action onM5DnLarge,
        Action onM5DnXlarge,
        Action onM5Dn2Xlarge,
        Action onM5Dn4Xlarge,
        Action onM5Dn8Xlarge,
        Action onM5Dn12Xlarge,
        Action onM5Dn16Xlarge,
        Action onM5Dn24Xlarge,
        Action onM5NLarge,
        Action onM5NXlarge,
        Action onM5N2Xlarge,
        Action onM5N4Xlarge,
        Action onM5N8Xlarge,
        Action onM5N12Xlarge,
        Action onM5N16Xlarge,
        Action onM5N24Xlarge,
        Action onM6IdLarge,
        Action onM6IdXlarge,
        Action onM6Id2Xlarge,
        Action onM6Id4Xlarge,
        Action onM6Id8Xlarge,
        Action onM6Id12Xlarge,
        Action onM6Id16Xlarge,
        Action onM6Id24Xlarge,
        Action onM6Id32Xlarge,
        Action onM6IdnLarge,
        Action onM6IdnXlarge,
        Action onM6Idn2Xlarge,
        Action onM6Idn4Xlarge,
        Action onM6Idn8Xlarge,
        Action onM6Idn12Xlarge,
        Action onM6Idn16Xlarge,
        Action onM6Idn24Xlarge,
        Action onM6Idn32Xlarge,
        Action onM6InLarge,
        Action onM6InXlarge,
        Action onM6In2Xlarge,
        Action onM6In4Xlarge,
        Action onM6In8Xlarge,
        Action onM6In12Xlarge,
        Action onM6In16Xlarge,
        Action onM6In24Xlarge,
        Action onM6In32Xlarge,
        Action onM8GMedium,
        Action onM8GLarge,
        Action onM8GXlarge,
        Action onM8G2Xlarge,
        Action onM8G4Xlarge,
        Action onM8G8Xlarge,
        Action onM8G12Xlarge,
        Action onM8G16Xlarge,
        Action onM8G24Xlarge,
        Action onM8G48Xlarge,
        Action onR5DnLarge,
        Action onR5DnXlarge,
        Action onR5Dn2Xlarge,
        Action onR5Dn4Xlarge,
        Action onR5Dn8Xlarge,
        Action onR5Dn12Xlarge,
        Action onR5Dn16Xlarge,
        Action onR5Dn24Xlarge,
        Action onR5NLarge,
        Action onR5NXlarge,
        Action onR5N2Xlarge,
        Action onR5N4Xlarge,
        Action onR5N8Xlarge,
        Action onR5N12Xlarge,
        Action onR5N16Xlarge,
        Action onR5N24Xlarge,
        Action onR6ALarge,
        Action onR6AXlarge,
        Action onR6A2Xlarge,
        Action onR6A4Xlarge,
        Action onR6A8Xlarge,
        Action onR6A12Xlarge,
        Action onR6A16Xlarge,
        Action onR6A24Xlarge,
        Action onR6A32Xlarge,
        Action onR6A48Xlarge,
        Action onR6IdLarge,
        Action onR6IdXlarge,
        Action onR6Id2Xlarge,
        Action onR6Id4Xlarge,
        Action onR6Id8Xlarge,
        Action onR6Id12Xlarge,
        Action onR6Id16Xlarge,
        Action onR6Id24Xlarge,
        Action onR6Id32Xlarge,
        Action onR6IdnLarge,
        Action onR6IdnXlarge,
        Action onR6Idn2Xlarge,
        Action onR6Idn4Xlarge,
        Action onR6Idn8Xlarge,
        Action onR6Idn12Xlarge,
        Action onR6Idn16Xlarge,
        Action onR6Idn24Xlarge,
        Action onR6Idn32Xlarge,
        Action onR6InLarge,
        Action onR6InXlarge,
        Action onR6In2Xlarge,
        Action onR6In4Xlarge,
        Action onR6In8Xlarge,
        Action onR6In12Xlarge,
        Action onR6In16Xlarge,
        Action onR6In24Xlarge,
        Action onR6In32Xlarge,
        Action onR8GMedium,
        Action onR8GLarge,
        Action onR8GXlarge,
        Action onR8G2Xlarge,
        Action onR8G4Xlarge,
        Action onR8G8Xlarge,
        Action onR8G12Xlarge,
        Action onR8G16Xlarge,
        Action onR8G24Xlarge,
        Action onR8G48Xlarge,
        Action onM416Xlarge,
        Action onC6A32Xlarge,
        Action onC6A48Xlarge,
        Action onC6I32Xlarge,
        Action onR6I24Xlarge,
        Action onR6I32Xlarge,
        Action onC6In24Xlarge,
        Action onC6In32Xlarge,
        Action onC7A24Xlarge,
        Action onC7A32Xlarge,
        Action onC7A48Xlarge,
        Action onC7I24Xlarge,
        Action onC7I48Xlarge,
        Action onM6A24Xlarge,
        Action onM6A32Xlarge,
        Action onM6A48Xlarge,
        Action onM6I24Xlarge,
        Action onM6I32Xlarge,
        Action onM7A24Xlarge,
        Action onM7A32Xlarge,
        Action onM7A48Xlarge,
        Action onM7I24Xlarge,
        Action onM7I48Xlarge,
        Action onR7A24Xlarge,
        Action onR7A32Xlarge,
        Action onR7A48Xlarge,
        Action onC8AMedium,
        Action onC8ALarge,
        Action onC8AXlarge,
        Action onC8A2Xlarge,
        Action onC8A4Xlarge,
        Action onC8A8Xlarge,
        Action onC8ILarge,
        Action onC8IXlarge,
        Action onC8I2Xlarge,
        Action onC8I4Xlarge,
        Action onC8I8Xlarge,
        Action onC9GMedium,
        Action onC9GLarge,
        Action onC9GXlarge,
        Action onC9G2Xlarge,
        Action onC9G4Xlarge,
        Action onC9G8Xlarge,
        Action onM8AMedium,
        Action onM8ALarge,
        Action onM8AXlarge,
        Action onM8A2Xlarge,
        Action onM8A4Xlarge,
        Action onM8A8Xlarge,
        Action onM8ILarge,
        Action onM8IXlarge,
        Action onM8I2Xlarge,
        Action onM8I4Xlarge,
        Action onM8I8Xlarge,
        Action onM9GMedium,
        Action onM9GLarge,
        Action onM9GXlarge,
        Action onM9G2Xlarge,
        Action onM9G4Xlarge,
        Action onM9G8Xlarge,
        Action<string> otherwise)
    {
        if (this == T2Micro) onT2Micro();
        else if (this == T2Small) onT2Small();
        else if (this == T2Medium) onT2Medium();
        else if (this == T2Large) onT2Large();
        else if (this == C3Large) onC3Large();
        else if (this == C3Xlarge) onC3Xlarge();
        else if (this == C32Xlarge) onC32Xlarge();
        else if (this == C34Xlarge) onC34Xlarge();
        else if (this == C38Xlarge) onC38Xlarge();
        else if (this == C4Large) onC4Large();
        else if (this == C4Xlarge) onC4Xlarge();
        else if (this == C42Xlarge) onC42Xlarge();
        else if (this == C44Xlarge) onC44Xlarge();
        else if (this == C48Xlarge) onC48Xlarge();
        else if (this == C5Large) onC5Large();
        else if (this == C5Xlarge) onC5Xlarge();
        else if (this == C52Xlarge) onC52Xlarge();
        else if (this == C54Xlarge) onC54Xlarge();
        else if (this == C59Xlarge) onC59Xlarge();
        else if (this == C512Xlarge) onC512Xlarge();
        else if (this == C518Xlarge) onC518Xlarge();
        else if (this == C524Xlarge) onC524Xlarge();
        else if (this == C5ALarge) onC5ALarge();
        else if (this == C5AXlarge) onC5AXlarge();
        else if (this == C5A2Xlarge) onC5A2Xlarge();
        else if (this == C5A4Xlarge) onC5A4Xlarge();
        else if (this == C5A8Xlarge) onC5A8Xlarge();
        else if (this == C5A12Xlarge) onC5A12Xlarge();
        else if (this == C5A16Xlarge) onC5A16Xlarge();
        else if (this == C5A24Xlarge) onC5A24Xlarge();
        else if (this == R3Large) onR3Large();
        else if (this == R3Xlarge) onR3Xlarge();
        else if (this == R32Xlarge) onR32Xlarge();
        else if (this == R34Xlarge) onR34Xlarge();
        else if (this == R38Xlarge) onR38Xlarge();
        else if (this == R4Large) onR4Large();
        else if (this == R4Xlarge) onR4Xlarge();
        else if (this == R42Xlarge) onR42Xlarge();
        else if (this == R44Xlarge) onR44Xlarge();
        else if (this == R48Xlarge) onR48Xlarge();
        else if (this == R416Xlarge) onR416Xlarge();
        else if (this == R5Large) onR5Large();
        else if (this == R5Xlarge) onR5Xlarge();
        else if (this == R52Xlarge) onR52Xlarge();
        else if (this == R54Xlarge) onR54Xlarge();
        else if (this == R58Xlarge) onR58Xlarge();
        else if (this == R512Xlarge) onR512Xlarge();
        else if (this == R516Xlarge) onR516Xlarge();
        else if (this == R524Xlarge) onR524Xlarge();
        else if (this == R5ALarge) onR5ALarge();
        else if (this == R5AXlarge) onR5AXlarge();
        else if (this == R5A2Xlarge) onR5A2Xlarge();
        else if (this == R5A4Xlarge) onR5A4Xlarge();
        else if (this == R5A8Xlarge) onR5A8Xlarge();
        else if (this == R5A12Xlarge) onR5A12Xlarge();
        else if (this == R5A16Xlarge) onR5A16Xlarge();
        else if (this == R5A24Xlarge) onR5A24Xlarge();
        else if (this == M3Medium) onM3Medium();
        else if (this == M3Large) onM3Large();
        else if (this == M3Xlarge) onM3Xlarge();
        else if (this == M32Xlarge) onM32Xlarge();
        else if (this == M4Large) onM4Large();
        else if (this == M4Xlarge) onM4Xlarge();
        else if (this == M42Xlarge) onM42Xlarge();
        else if (this == M44Xlarge) onM44Xlarge();
        else if (this == M410Xlarge) onM410Xlarge();
        else if (this == M5Large) onM5Large();
        else if (this == M5Xlarge) onM5Xlarge();
        else if (this == M52Xlarge) onM52Xlarge();
        else if (this == M54Xlarge) onM54Xlarge();
        else if (this == M58Xlarge) onM58Xlarge();
        else if (this == M512Xlarge) onM512Xlarge();
        else if (this == M516Xlarge) onM516Xlarge();
        else if (this == M524Xlarge) onM524Xlarge();
        else if (this == M5ALarge) onM5ALarge();
        else if (this == M5AXlarge) onM5AXlarge();
        else if (this == M5A2Xlarge) onM5A2Xlarge();
        else if (this == M5A4Xlarge) onM5A4Xlarge();
        else if (this == M5A8Xlarge) onM5A8Xlarge();
        else if (this == M5A12Xlarge) onM5A12Xlarge();
        else if (this == M5A16Xlarge) onM5A16Xlarge();
        else if (this == M5A24Xlarge) onM5A24Xlarge();
        else if (this == C5DLarge) onC5DLarge();
        else if (this == C5DXlarge) onC5DXlarge();
        else if (this == C5D2Xlarge) onC5D2Xlarge();
        else if (this == C5D4Xlarge) onC5D4Xlarge();
        else if (this == C5D9Xlarge) onC5D9Xlarge();
        else if (this == C5D12Xlarge) onC5D12Xlarge();
        else if (this == C5D18Xlarge) onC5D18Xlarge();
        else if (this == C5D24Xlarge) onC5D24Xlarge();
        else if (this == C6ALarge) onC6ALarge();
        else if (this == C6AXlarge) onC6AXlarge();
        else if (this == C6A2Xlarge) onC6A2Xlarge();
        else if (this == C6A4Xlarge) onC6A4Xlarge();
        else if (this == C6A8Xlarge) onC6A8Xlarge();
        else if (this == C6A12Xlarge) onC6A12Xlarge();
        else if (this == C6A16Xlarge) onC6A16Xlarge();
        else if (this == C6A24Xlarge) onC6A24Xlarge();
        else if (this == C6ILarge) onC6ILarge();
        else if (this == C6IXlarge) onC6IXlarge();
        else if (this == C6I2Xlarge) onC6I2Xlarge();
        else if (this == C6I4Xlarge) onC6I4Xlarge();
        else if (this == C6I8Xlarge) onC6I8Xlarge();
        else if (this == C6I12Xlarge) onC6I12Xlarge();
        else if (this == C6I16Xlarge) onC6I16Xlarge();
        else if (this == C6I24Xlarge) onC6I24Xlarge();
        else if (this == R5DLarge) onR5DLarge();
        else if (this == R5DXlarge) onR5DXlarge();
        else if (this == R5D2Xlarge) onR5D2Xlarge();
        else if (this == R5D4Xlarge) onR5D4Xlarge();
        else if (this == R5D8Xlarge) onR5D8Xlarge();
        else if (this == R5D12Xlarge) onR5D12Xlarge();
        else if (this == R5D16Xlarge) onR5D16Xlarge();
        else if (this == R5D24Xlarge) onR5D24Xlarge();
        else if (this == M6GMedium) onM6GMedium();
        else if (this == M6GLarge) onM6GLarge();
        else if (this == M6GXlarge) onM6GXlarge();
        else if (this == M6G2Xlarge) onM6G2Xlarge();
        else if (this == M6G4Xlarge) onM6G4Xlarge();
        else if (this == M6G8Xlarge) onM6G8Xlarge();
        else if (this == M6G12Xlarge) onM6G12Xlarge();
        else if (this == M6G16Xlarge) onM6G16Xlarge();
        else if (this == C6GMedium) onC6GMedium();
        else if (this == C6GLarge) onC6GLarge();
        else if (this == C6GXlarge) onC6GXlarge();
        else if (this == C6G2Xlarge) onC6G2Xlarge();
        else if (this == C6G4Xlarge) onC6G4Xlarge();
        else if (this == C6G8Xlarge) onC6G8Xlarge();
        else if (this == C6G12Xlarge) onC6G12Xlarge();
        else if (this == C6G16Xlarge) onC6G16Xlarge();
        else if (this == R6GMedium) onR6GMedium();
        else if (this == R6GLarge) onR6GLarge();
        else if (this == R6GXlarge) onR6GXlarge();
        else if (this == R6G2Xlarge) onR6G2Xlarge();
        else if (this == R6G4Xlarge) onR6G4Xlarge();
        else if (this == R6G8Xlarge) onR6G8Xlarge();
        else if (this == R6G12Xlarge) onR6G12Xlarge();
        else if (this == R6G16Xlarge) onR6G16Xlarge();
        else if (this == C6GnMedium) onC6GnMedium();
        else if (this == C6GnLarge) onC6GnLarge();
        else if (this == C6GnXlarge) onC6GnXlarge();
        else if (this == C6Gn2Xlarge) onC6Gn2Xlarge();
        else if (this == C6Gn4Xlarge) onC6Gn4Xlarge();
        else if (this == C6Gn8Xlarge) onC6Gn8Xlarge();
        else if (this == C6Gn12Xlarge) onC6Gn12Xlarge();
        else if (this == C6Gn16Xlarge) onC6Gn16Xlarge();
        else if (this == C7GMedium) onC7GMedium();
        else if (this == C7GLarge) onC7GLarge();
        else if (this == C7GXlarge) onC7GXlarge();
        else if (this == C7G2Xlarge) onC7G2Xlarge();
        else if (this == C7G4Xlarge) onC7G4Xlarge();
        else if (this == C7G8Xlarge) onC7G8Xlarge();
        else if (this == C7G12Xlarge) onC7G12Xlarge();
        else if (this == C7G16Xlarge) onC7G16Xlarge();
        else if (this == R7GMedium) onR7GMedium();
        else if (this == R7GLarge) onR7GLarge();
        else if (this == R7GXlarge) onR7GXlarge();
        else if (this == R7G2Xlarge) onR7G2Xlarge();
        else if (this == R7G4Xlarge) onR7G4Xlarge();
        else if (this == R7G8Xlarge) onR7G8Xlarge();
        else if (this == R7G12Xlarge) onR7G12Xlarge();
        else if (this == R7G16Xlarge) onR7G16Xlarge();
        else if (this == M7GMedium) onM7GMedium();
        else if (this == M7GLarge) onM7GLarge();
        else if (this == M7GXlarge) onM7GXlarge();
        else if (this == M7G2Xlarge) onM7G2Xlarge();
        else if (this == M7G4Xlarge) onM7G4Xlarge();
        else if (this == M7G8Xlarge) onM7G8Xlarge();
        else if (this == M7G12Xlarge) onM7G12Xlarge();
        else if (this == M7G16Xlarge) onM7G16Xlarge();
        else if (this == G5GXlarge) onG5GXlarge();
        else if (this == G5G2Xlarge) onG5G2Xlarge();
        else if (this == G5G4Xlarge) onG5G4Xlarge();
        else if (this == G5G8Xlarge) onG5G8Xlarge();
        else if (this == G5G16Xlarge) onG5G16Xlarge();
        else if (this == R6ILarge) onR6ILarge();
        else if (this == R6IXlarge) onR6IXlarge();
        else if (this == R6I2Xlarge) onR6I2Xlarge();
        else if (this == R6I4Xlarge) onR6I4Xlarge();
        else if (this == R6I8Xlarge) onR6I8Xlarge();
        else if (this == R6I12Xlarge) onR6I12Xlarge();
        else if (this == R6I16Xlarge) onR6I16Xlarge();
        else if (this == C6GdMedium) onC6GdMedium();
        else if (this == C6GdLarge) onC6GdLarge();
        else if (this == C6GdXlarge) onC6GdXlarge();
        else if (this == C6Gd2Xlarge) onC6Gd2Xlarge();
        else if (this == C6Gd4Xlarge) onC6Gd4Xlarge();
        else if (this == C6Gd8Xlarge) onC6Gd8Xlarge();
        else if (this == C6Gd12Xlarge) onC6Gd12Xlarge();
        else if (this == C6Gd16Xlarge) onC6Gd16Xlarge();
        else if (this == C6InLarge) onC6InLarge();
        else if (this == C6InXlarge) onC6InXlarge();
        else if (this == C6In2Xlarge) onC6In2Xlarge();
        else if (this == C6In4Xlarge) onC6In4Xlarge();
        else if (this == C6In8Xlarge) onC6In8Xlarge();
        else if (this == C6In12Xlarge) onC6In12Xlarge();
        else if (this == C6In16Xlarge) onC6In16Xlarge();
        else if (this == C7AMedium) onC7AMedium();
        else if (this == C7ALarge) onC7ALarge();
        else if (this == C7AXlarge) onC7AXlarge();
        else if (this == C7A2Xlarge) onC7A2Xlarge();
        else if (this == C7A4Xlarge) onC7A4Xlarge();
        else if (this == C7A8Xlarge) onC7A8Xlarge();
        else if (this == C7A12Xlarge) onC7A12Xlarge();
        else if (this == C7A16Xlarge) onC7A16Xlarge();
        else if (this == C7GdMedium) onC7GdMedium();
        else if (this == C7GdLarge) onC7GdLarge();
        else if (this == C7GdXlarge) onC7GdXlarge();
        else if (this == C7Gd2Xlarge) onC7Gd2Xlarge();
        else if (this == C7Gd4Xlarge) onC7Gd4Xlarge();
        else if (this == C7Gd8Xlarge) onC7Gd8Xlarge();
        else if (this == C7Gd12Xlarge) onC7Gd12Xlarge();
        else if (this == C7Gd16Xlarge) onC7Gd16Xlarge();
        else if (this == C7GnMedium) onC7GnMedium();
        else if (this == C7GnLarge) onC7GnLarge();
        else if (this == C7GnXlarge) onC7GnXlarge();
        else if (this == C7Gn2Xlarge) onC7Gn2Xlarge();
        else if (this == C7Gn4Xlarge) onC7Gn4Xlarge();
        else if (this == C7Gn8Xlarge) onC7Gn8Xlarge();
        else if (this == C7Gn12Xlarge) onC7Gn12Xlarge();
        else if (this == C7Gn16Xlarge) onC7Gn16Xlarge();
        else if (this == C7ILarge) onC7ILarge();
        else if (this == C7IXlarge) onC7IXlarge();
        else if (this == C7I2Xlarge) onC7I2Xlarge();
        else if (this == C7I4Xlarge) onC7I4Xlarge();
        else if (this == C7I8Xlarge) onC7I8Xlarge();
        else if (this == C7I12Xlarge) onC7I12Xlarge();
        else if (this == C7I16Xlarge) onC7I16Xlarge();
        else if (this == M6ALarge) onM6ALarge();
        else if (this == M6AXlarge) onM6AXlarge();
        else if (this == M6A2Xlarge) onM6A2Xlarge();
        else if (this == M6A4Xlarge) onM6A4Xlarge();
        else if (this == M6A8Xlarge) onM6A8Xlarge();
        else if (this == M6A12Xlarge) onM6A12Xlarge();
        else if (this == M6A16Xlarge) onM6A16Xlarge();
        else if (this == M6GdMedium) onM6GdMedium();
        else if (this == M6GdLarge) onM6GdLarge();
        else if (this == M6GdXlarge) onM6GdXlarge();
        else if (this == M6Gd2Xlarge) onM6Gd2Xlarge();
        else if (this == M6Gd4Xlarge) onM6Gd4Xlarge();
        else if (this == M6Gd8Xlarge) onM6Gd8Xlarge();
        else if (this == M6Gd12Xlarge) onM6Gd12Xlarge();
        else if (this == M6Gd16Xlarge) onM6Gd16Xlarge();
        else if (this == M6ILarge) onM6ILarge();
        else if (this == M6IXlarge) onM6IXlarge();
        else if (this == M6I2Xlarge) onM6I2Xlarge();
        else if (this == M6I4Xlarge) onM6I4Xlarge();
        else if (this == M6I8Xlarge) onM6I8Xlarge();
        else if (this == M6I12Xlarge) onM6I12Xlarge();
        else if (this == M6I16Xlarge) onM6I16Xlarge();
        else if (this == M7AMedium) onM7AMedium();
        else if (this == M7ALarge) onM7ALarge();
        else if (this == M7AXlarge) onM7AXlarge();
        else if (this == M7A2Xlarge) onM7A2Xlarge();
        else if (this == M7A4Xlarge) onM7A4Xlarge();
        else if (this == M7A8Xlarge) onM7A8Xlarge();
        else if (this == M7A12Xlarge) onM7A12Xlarge();
        else if (this == M7A16Xlarge) onM7A16Xlarge();
        else if (this == M7GdMedium) onM7GdMedium();
        else if (this == M7GdLarge) onM7GdLarge();
        else if (this == M7GdXlarge) onM7GdXlarge();
        else if (this == M7Gd2Xlarge) onM7Gd2Xlarge();
        else if (this == M7Gd4Xlarge) onM7Gd4Xlarge();
        else if (this == M7Gd8Xlarge) onM7Gd8Xlarge();
        else if (this == M7Gd12Xlarge) onM7Gd12Xlarge();
        else if (this == M7Gd16Xlarge) onM7Gd16Xlarge();
        else if (this == M7ILarge) onM7ILarge();
        else if (this == M7IXlarge) onM7IXlarge();
        else if (this == M7I2Xlarge) onM7I2Xlarge();
        else if (this == M7I4Xlarge) onM7I4Xlarge();
        else if (this == M7I8Xlarge) onM7I8Xlarge();
        else if (this == M7I12Xlarge) onM7I12Xlarge();
        else if (this == M7I16Xlarge) onM7I16Xlarge();
        else if (this == R6GdMedium) onR6GdMedium();
        else if (this == R6GdLarge) onR6GdLarge();
        else if (this == R6GdXlarge) onR6GdXlarge();
        else if (this == R6Gd2Xlarge) onR6Gd2Xlarge();
        else if (this == R6Gd4Xlarge) onR6Gd4Xlarge();
        else if (this == R6Gd8Xlarge) onR6Gd8Xlarge();
        else if (this == R6Gd12Xlarge) onR6Gd12Xlarge();
        else if (this == R6Gd16Xlarge) onR6Gd16Xlarge();
        else if (this == R7AMedium) onR7AMedium();
        else if (this == R7ALarge) onR7ALarge();
        else if (this == R7AXlarge) onR7AXlarge();
        else if (this == R7A2Xlarge) onR7A2Xlarge();
        else if (this == R7A4Xlarge) onR7A4Xlarge();
        else if (this == R7A8Xlarge) onR7A8Xlarge();
        else if (this == R7A12Xlarge) onR7A12Xlarge();
        else if (this == R7A16Xlarge) onR7A16Xlarge();
        else if (this == R7GdMedium) onR7GdMedium();
        else if (this == R7GdLarge) onR7GdLarge();
        else if (this == R7GdXlarge) onR7GdXlarge();
        else if (this == R7Gd2Xlarge) onR7Gd2Xlarge();
        else if (this == R7Gd4Xlarge) onR7Gd4Xlarge();
        else if (this == R7Gd8Xlarge) onR7Gd8Xlarge();
        else if (this == R7Gd12Xlarge) onR7Gd12Xlarge();
        else if (this == R7Gd16Xlarge) onR7Gd16Xlarge();
        else if (this == R7ILarge) onR7ILarge();
        else if (this == R7IXlarge) onR7IXlarge();
        else if (this == R7I2Xlarge) onR7I2Xlarge();
        else if (this == R7I4Xlarge) onR7I4Xlarge();
        else if (this == R7I8Xlarge) onR7I8Xlarge();
        else if (this == R7I12Xlarge) onR7I12Xlarge();
        else if (this == R7I16Xlarge) onR7I16Xlarge();
        else if (this == R7I24Xlarge) onR7I24Xlarge();
        else if (this == R7I48Xlarge) onR7I48Xlarge();
        else if (this == C5AdLarge) onC5AdLarge();
        else if (this == C5AdXlarge) onC5AdXlarge();
        else if (this == C5Ad2Xlarge) onC5Ad2Xlarge();
        else if (this == C5Ad4Xlarge) onC5Ad4Xlarge();
        else if (this == C5Ad8Xlarge) onC5Ad8Xlarge();
        else if (this == C5Ad12Xlarge) onC5Ad12Xlarge();
        else if (this == C5Ad16Xlarge) onC5Ad16Xlarge();
        else if (this == C5Ad24Xlarge) onC5Ad24Xlarge();
        else if (this == C5NLarge) onC5NLarge();
        else if (this == C5NXlarge) onC5NXlarge();
        else if (this == C5N2Xlarge) onC5N2Xlarge();
        else if (this == C5N4Xlarge) onC5N4Xlarge();
        else if (this == C5N9Xlarge) onC5N9Xlarge();
        else if (this == C5N18Xlarge) onC5N18Xlarge();
        else if (this == R5AdLarge) onR5AdLarge();
        else if (this == R5AdXlarge) onR5AdXlarge();
        else if (this == R5Ad2Xlarge) onR5Ad2Xlarge();
        else if (this == R5Ad4Xlarge) onR5Ad4Xlarge();
        else if (this == R5Ad8Xlarge) onR5Ad8Xlarge();
        else if (this == R5Ad12Xlarge) onR5Ad12Xlarge();
        else if (this == R5Ad16Xlarge) onR5Ad16Xlarge();
        else if (this == R5Ad24Xlarge) onR5Ad24Xlarge();
        else if (this == C6IdLarge) onC6IdLarge();
        else if (this == C6IdXlarge) onC6IdXlarge();
        else if (this == C6Id2Xlarge) onC6Id2Xlarge();
        else if (this == C6Id4Xlarge) onC6Id4Xlarge();
        else if (this == C6Id8Xlarge) onC6Id8Xlarge();
        else if (this == C6Id12Xlarge) onC6Id12Xlarge();
        else if (this == C6Id16Xlarge) onC6Id16Xlarge();
        else if (this == C6Id24Xlarge) onC6Id24Xlarge();
        else if (this == C6Id32Xlarge) onC6Id32Xlarge();
        else if (this == C8GMedium) onC8GMedium();
        else if (this == C8GLarge) onC8GLarge();
        else if (this == C8GXlarge) onC8GXlarge();
        else if (this == C8G2Xlarge) onC8G2Xlarge();
        else if (this == C8G4Xlarge) onC8G4Xlarge();
        else if (this == C8G8Xlarge) onC8G8Xlarge();
        else if (this == C8G12Xlarge) onC8G12Xlarge();
        else if (this == C8G16Xlarge) onC8G16Xlarge();
        else if (this == C8G24Xlarge) onC8G24Xlarge();
        else if (this == C8G48Xlarge) onC8G48Xlarge();
        else if (this == M5AdLarge) onM5AdLarge();
        else if (this == M5AdXlarge) onM5AdXlarge();
        else if (this == M5Ad2Xlarge) onM5Ad2Xlarge();
        else if (this == M5Ad4Xlarge) onM5Ad4Xlarge();
        else if (this == M5Ad8Xlarge) onM5Ad8Xlarge();
        else if (this == M5Ad12Xlarge) onM5Ad12Xlarge();
        else if (this == M5Ad16Xlarge) onM5Ad16Xlarge();
        else if (this == M5Ad24Xlarge) onM5Ad24Xlarge();
        else if (this == M5DLarge) onM5DLarge();
        else if (this == M5DXlarge) onM5DXlarge();
        else if (this == M5D2Xlarge) onM5D2Xlarge();
        else if (this == M5D4Xlarge) onM5D4Xlarge();
        else if (this == M5D8Xlarge) onM5D8Xlarge();
        else if (this == M5D12Xlarge) onM5D12Xlarge();
        else if (this == M5D16Xlarge) onM5D16Xlarge();
        else if (this == M5D24Xlarge) onM5D24Xlarge();
        else if (this == M5DnLarge) onM5DnLarge();
        else if (this == M5DnXlarge) onM5DnXlarge();
        else if (this == M5Dn2Xlarge) onM5Dn2Xlarge();
        else if (this == M5Dn4Xlarge) onM5Dn4Xlarge();
        else if (this == M5Dn8Xlarge) onM5Dn8Xlarge();
        else if (this == M5Dn12Xlarge) onM5Dn12Xlarge();
        else if (this == M5Dn16Xlarge) onM5Dn16Xlarge();
        else if (this == M5Dn24Xlarge) onM5Dn24Xlarge();
        else if (this == M5NLarge) onM5NLarge();
        else if (this == M5NXlarge) onM5NXlarge();
        else if (this == M5N2Xlarge) onM5N2Xlarge();
        else if (this == M5N4Xlarge) onM5N4Xlarge();
        else if (this == M5N8Xlarge) onM5N8Xlarge();
        else if (this == M5N12Xlarge) onM5N12Xlarge();
        else if (this == M5N16Xlarge) onM5N16Xlarge();
        else if (this == M5N24Xlarge) onM5N24Xlarge();
        else if (this == M6IdLarge) onM6IdLarge();
        else if (this == M6IdXlarge) onM6IdXlarge();
        else if (this == M6Id2Xlarge) onM6Id2Xlarge();
        else if (this == M6Id4Xlarge) onM6Id4Xlarge();
        else if (this == M6Id8Xlarge) onM6Id8Xlarge();
        else if (this == M6Id12Xlarge) onM6Id12Xlarge();
        else if (this == M6Id16Xlarge) onM6Id16Xlarge();
        else if (this == M6Id24Xlarge) onM6Id24Xlarge();
        else if (this == M6Id32Xlarge) onM6Id32Xlarge();
        else if (this == M6IdnLarge) onM6IdnLarge();
        else if (this == M6IdnXlarge) onM6IdnXlarge();
        else if (this == M6Idn2Xlarge) onM6Idn2Xlarge();
        else if (this == M6Idn4Xlarge) onM6Idn4Xlarge();
        else if (this == M6Idn8Xlarge) onM6Idn8Xlarge();
        else if (this == M6Idn12Xlarge) onM6Idn12Xlarge();
        else if (this == M6Idn16Xlarge) onM6Idn16Xlarge();
        else if (this == M6Idn24Xlarge) onM6Idn24Xlarge();
        else if (this == M6Idn32Xlarge) onM6Idn32Xlarge();
        else if (this == M6InLarge) onM6InLarge();
        else if (this == M6InXlarge) onM6InXlarge();
        else if (this == M6In2Xlarge) onM6In2Xlarge();
        else if (this == M6In4Xlarge) onM6In4Xlarge();
        else if (this == M6In8Xlarge) onM6In8Xlarge();
        else if (this == M6In12Xlarge) onM6In12Xlarge();
        else if (this == M6In16Xlarge) onM6In16Xlarge();
        else if (this == M6In24Xlarge) onM6In24Xlarge();
        else if (this == M6In32Xlarge) onM6In32Xlarge();
        else if (this == M8GMedium) onM8GMedium();
        else if (this == M8GLarge) onM8GLarge();
        else if (this == M8GXlarge) onM8GXlarge();
        else if (this == M8G2Xlarge) onM8G2Xlarge();
        else if (this == M8G4Xlarge) onM8G4Xlarge();
        else if (this == M8G8Xlarge) onM8G8Xlarge();
        else if (this == M8G12Xlarge) onM8G12Xlarge();
        else if (this == M8G16Xlarge) onM8G16Xlarge();
        else if (this == M8G24Xlarge) onM8G24Xlarge();
        else if (this == M8G48Xlarge) onM8G48Xlarge();
        else if (this == R5DnLarge) onR5DnLarge();
        else if (this == R5DnXlarge) onR5DnXlarge();
        else if (this == R5Dn2Xlarge) onR5Dn2Xlarge();
        else if (this == R5Dn4Xlarge) onR5Dn4Xlarge();
        else if (this == R5Dn8Xlarge) onR5Dn8Xlarge();
        else if (this == R5Dn12Xlarge) onR5Dn12Xlarge();
        else if (this == R5Dn16Xlarge) onR5Dn16Xlarge();
        else if (this == R5Dn24Xlarge) onR5Dn24Xlarge();
        else if (this == R5NLarge) onR5NLarge();
        else if (this == R5NXlarge) onR5NXlarge();
        else if (this == R5N2Xlarge) onR5N2Xlarge();
        else if (this == R5N4Xlarge) onR5N4Xlarge();
        else if (this == R5N8Xlarge) onR5N8Xlarge();
        else if (this == R5N12Xlarge) onR5N12Xlarge();
        else if (this == R5N16Xlarge) onR5N16Xlarge();
        else if (this == R5N24Xlarge) onR5N24Xlarge();
        else if (this == R6ALarge) onR6ALarge();
        else if (this == R6AXlarge) onR6AXlarge();
        else if (this == R6A2Xlarge) onR6A2Xlarge();
        else if (this == R6A4Xlarge) onR6A4Xlarge();
        else if (this == R6A8Xlarge) onR6A8Xlarge();
        else if (this == R6A12Xlarge) onR6A12Xlarge();
        else if (this == R6A16Xlarge) onR6A16Xlarge();
        else if (this == R6A24Xlarge) onR6A24Xlarge();
        else if (this == R6A32Xlarge) onR6A32Xlarge();
        else if (this == R6A48Xlarge) onR6A48Xlarge();
        else if (this == R6IdLarge) onR6IdLarge();
        else if (this == R6IdXlarge) onR6IdXlarge();
        else if (this == R6Id2Xlarge) onR6Id2Xlarge();
        else if (this == R6Id4Xlarge) onR6Id4Xlarge();
        else if (this == R6Id8Xlarge) onR6Id8Xlarge();
        else if (this == R6Id12Xlarge) onR6Id12Xlarge();
        else if (this == R6Id16Xlarge) onR6Id16Xlarge();
        else if (this == R6Id24Xlarge) onR6Id24Xlarge();
        else if (this == R6Id32Xlarge) onR6Id32Xlarge();
        else if (this == R6IdnLarge) onR6IdnLarge();
        else if (this == R6IdnXlarge) onR6IdnXlarge();
        else if (this == R6Idn2Xlarge) onR6Idn2Xlarge();
        else if (this == R6Idn4Xlarge) onR6Idn4Xlarge();
        else if (this == R6Idn8Xlarge) onR6Idn8Xlarge();
        else if (this == R6Idn12Xlarge) onR6Idn12Xlarge();
        else if (this == R6Idn16Xlarge) onR6Idn16Xlarge();
        else if (this == R6Idn24Xlarge) onR6Idn24Xlarge();
        else if (this == R6Idn32Xlarge) onR6Idn32Xlarge();
        else if (this == R6InLarge) onR6InLarge();
        else if (this == R6InXlarge) onR6InXlarge();
        else if (this == R6In2Xlarge) onR6In2Xlarge();
        else if (this == R6In4Xlarge) onR6In4Xlarge();
        else if (this == R6In8Xlarge) onR6In8Xlarge();
        else if (this == R6In12Xlarge) onR6In12Xlarge();
        else if (this == R6In16Xlarge) onR6In16Xlarge();
        else if (this == R6In24Xlarge) onR6In24Xlarge();
        else if (this == R6In32Xlarge) onR6In32Xlarge();
        else if (this == R8GMedium) onR8GMedium();
        else if (this == R8GLarge) onR8GLarge();
        else if (this == R8GXlarge) onR8GXlarge();
        else if (this == R8G2Xlarge) onR8G2Xlarge();
        else if (this == R8G4Xlarge) onR8G4Xlarge();
        else if (this == R8G8Xlarge) onR8G8Xlarge();
        else if (this == R8G12Xlarge) onR8G12Xlarge();
        else if (this == R8G16Xlarge) onR8G16Xlarge();
        else if (this == R8G24Xlarge) onR8G24Xlarge();
        else if (this == R8G48Xlarge) onR8G48Xlarge();
        else if (this == M416Xlarge) onM416Xlarge();
        else if (this == C6A32Xlarge) onC6A32Xlarge();
        else if (this == C6A48Xlarge) onC6A48Xlarge();
        else if (this == C6I32Xlarge) onC6I32Xlarge();
        else if (this == R6I24Xlarge) onR6I24Xlarge();
        else if (this == R6I32Xlarge) onR6I32Xlarge();
        else if (this == C6In24Xlarge) onC6In24Xlarge();
        else if (this == C6In32Xlarge) onC6In32Xlarge();
        else if (this == C7A24Xlarge) onC7A24Xlarge();
        else if (this == C7A32Xlarge) onC7A32Xlarge();
        else if (this == C7A48Xlarge) onC7A48Xlarge();
        else if (this == C7I24Xlarge) onC7I24Xlarge();
        else if (this == C7I48Xlarge) onC7I48Xlarge();
        else if (this == M6A24Xlarge) onM6A24Xlarge();
        else if (this == M6A32Xlarge) onM6A32Xlarge();
        else if (this == M6A48Xlarge) onM6A48Xlarge();
        else if (this == M6I24Xlarge) onM6I24Xlarge();
        else if (this == M6I32Xlarge) onM6I32Xlarge();
        else if (this == M7A24Xlarge) onM7A24Xlarge();
        else if (this == M7A32Xlarge) onM7A32Xlarge();
        else if (this == M7A48Xlarge) onM7A48Xlarge();
        else if (this == M7I24Xlarge) onM7I24Xlarge();
        else if (this == M7I48Xlarge) onM7I48Xlarge();
        else if (this == R7A24Xlarge) onR7A24Xlarge();
        else if (this == R7A32Xlarge) onR7A32Xlarge();
        else if (this == R7A48Xlarge) onR7A48Xlarge();
        else if (this == C8AMedium) onC8AMedium();
        else if (this == C8ALarge) onC8ALarge();
        else if (this == C8AXlarge) onC8AXlarge();
        else if (this == C8A2Xlarge) onC8A2Xlarge();
        else if (this == C8A4Xlarge) onC8A4Xlarge();
        else if (this == C8A8Xlarge) onC8A8Xlarge();
        else if (this == C8ILarge) onC8ILarge();
        else if (this == C8IXlarge) onC8IXlarge();
        else if (this == C8I2Xlarge) onC8I2Xlarge();
        else if (this == C8I4Xlarge) onC8I4Xlarge();
        else if (this == C8I8Xlarge) onC8I8Xlarge();
        else if (this == C9GMedium) onC9GMedium();
        else if (this == C9GLarge) onC9GLarge();
        else if (this == C9GXlarge) onC9GXlarge();
        else if (this == C9G2Xlarge) onC9G2Xlarge();
        else if (this == C9G4Xlarge) onC9G4Xlarge();
        else if (this == C9G8Xlarge) onC9G8Xlarge();
        else if (this == M8AMedium) onM8AMedium();
        else if (this == M8ALarge) onM8ALarge();
        else if (this == M8AXlarge) onM8AXlarge();
        else if (this == M8A2Xlarge) onM8A2Xlarge();
        else if (this == M8A4Xlarge) onM8A4Xlarge();
        else if (this == M8A8Xlarge) onM8A8Xlarge();
        else if (this == M8ILarge) onM8ILarge();
        else if (this == M8IXlarge) onM8IXlarge();
        else if (this == M8I2Xlarge) onM8I2Xlarge();
        else if (this == M8I4Xlarge) onM8I4Xlarge();
        else if (this == M8I8Xlarge) onM8I8Xlarge();
        else if (this == M9GMedium) onM9GMedium();
        else if (this == M9GLarge) onM9GLarge();
        else if (this == M9GXlarge) onM9GXlarge();
        else if (this == M9G2Xlarge) onM9G2Xlarge();
        else if (this == M9G4Xlarge) onM9G4Xlarge();
        else if (this == M9G8Xlarge) onM9G8Xlarge();
        else otherwise(Value);
    }
}
