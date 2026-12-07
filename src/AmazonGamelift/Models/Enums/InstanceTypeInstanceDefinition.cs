using System;
using System.Text.Json.Serialization;
using AmazonGamelift.Core.Enum;

namespace AmazonGamelift.Models.Enums;

/// <summary>
/// An Amazon EC2 instance type designation.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<InstanceTypeInstanceDefinition>))]
public sealed class InstanceTypeInstanceDefinition : OpenStringEnum<InstanceTypeInstanceDefinition>
{
    private InstanceTypeInstanceDefinition(string value) : base(value)
    {
    }

    public static readonly InstanceTypeInstanceDefinition C4Large = new("c4.large");

    public static readonly InstanceTypeInstanceDefinition C4Xlarge = new("c4.xlarge");

    public static readonly InstanceTypeInstanceDefinition C42Xlarge = new("c4.2xlarge");

    public static readonly InstanceTypeInstanceDefinition C44Xlarge = new("c4.4xlarge");

    public static readonly InstanceTypeInstanceDefinition C48Xlarge = new("c4.8xlarge");

    public static readonly InstanceTypeInstanceDefinition C5Large = new("c5.large");

    public static readonly InstanceTypeInstanceDefinition C5Xlarge = new("c5.xlarge");

    public static readonly InstanceTypeInstanceDefinition C52Xlarge = new("c5.2xlarge");

    public static readonly InstanceTypeInstanceDefinition C54Xlarge = new("c5.4xlarge");

    public static readonly InstanceTypeInstanceDefinition C59Xlarge = new("c5.9xlarge");

    public static readonly InstanceTypeInstanceDefinition C512Xlarge = new("c5.12xlarge");

    public static readonly InstanceTypeInstanceDefinition C518Xlarge = new("c5.18xlarge");

    public static readonly InstanceTypeInstanceDefinition C524Xlarge = new("c5.24xlarge");

    public static readonly InstanceTypeInstanceDefinition C5ALarge = new("c5a.large");

    public static readonly InstanceTypeInstanceDefinition C5AXlarge = new("c5a.xlarge");

    public static readonly InstanceTypeInstanceDefinition C5A2Xlarge = new("c5a.2xlarge");

    public static readonly InstanceTypeInstanceDefinition C5A4Xlarge = new("c5a.4xlarge");

    public static readonly InstanceTypeInstanceDefinition C5A8Xlarge = new("c5a.8xlarge");

    public static readonly InstanceTypeInstanceDefinition C5A12Xlarge = new("c5a.12xlarge");

    public static readonly InstanceTypeInstanceDefinition C5A16Xlarge = new("c5a.16xlarge");

    public static readonly InstanceTypeInstanceDefinition C5A24Xlarge = new("c5a.24xlarge");

    public static readonly InstanceTypeInstanceDefinition C6GMedium = new("c6g.medium");

    public static readonly InstanceTypeInstanceDefinition C6GLarge = new("c6g.large");

    public static readonly InstanceTypeInstanceDefinition C6GXlarge = new("c6g.xlarge");

    public static readonly InstanceTypeInstanceDefinition C6G2Xlarge = new("c6g.2xlarge");

    public static readonly InstanceTypeInstanceDefinition C6G4Xlarge = new("c6g.4xlarge");

    public static readonly InstanceTypeInstanceDefinition C6G8Xlarge = new("c6g.8xlarge");

    public static readonly InstanceTypeInstanceDefinition C6G12Xlarge = new("c6g.12xlarge");

    public static readonly InstanceTypeInstanceDefinition C6G16Xlarge = new("c6g.16xlarge");

    public static readonly InstanceTypeInstanceDefinition R4Large = new("r4.large");

    public static readonly InstanceTypeInstanceDefinition R4Xlarge = new("r4.xlarge");

    public static readonly InstanceTypeInstanceDefinition R42Xlarge = new("r4.2xlarge");

    public static readonly InstanceTypeInstanceDefinition R44Xlarge = new("r4.4xlarge");

    public static readonly InstanceTypeInstanceDefinition R48Xlarge = new("r4.8xlarge");

    public static readonly InstanceTypeInstanceDefinition R416Xlarge = new("r4.16xlarge");

    public static readonly InstanceTypeInstanceDefinition R5Large = new("r5.large");

    public static readonly InstanceTypeInstanceDefinition R5Xlarge = new("r5.xlarge");

    public static readonly InstanceTypeInstanceDefinition R52Xlarge = new("r5.2xlarge");

    public static readonly InstanceTypeInstanceDefinition R54Xlarge = new("r5.4xlarge");

    public static readonly InstanceTypeInstanceDefinition R58Xlarge = new("r5.8xlarge");

    public static readonly InstanceTypeInstanceDefinition R512Xlarge = new("r5.12xlarge");

    public static readonly InstanceTypeInstanceDefinition R516Xlarge = new("r5.16xlarge");

    public static readonly InstanceTypeInstanceDefinition R524Xlarge = new("r5.24xlarge");

    public static readonly InstanceTypeInstanceDefinition R5ALarge = new("r5a.large");

    public static readonly InstanceTypeInstanceDefinition R5AXlarge = new("r5a.xlarge");

    public static readonly InstanceTypeInstanceDefinition R5A2Xlarge = new("r5a.2xlarge");

    public static readonly InstanceTypeInstanceDefinition R5A4Xlarge = new("r5a.4xlarge");

    public static readonly InstanceTypeInstanceDefinition R5A8Xlarge = new("r5a.8xlarge");

    public static readonly InstanceTypeInstanceDefinition R5A12Xlarge = new("r5a.12xlarge");

    public static readonly InstanceTypeInstanceDefinition R5A16Xlarge = new("r5a.16xlarge");

    public static readonly InstanceTypeInstanceDefinition R5A24Xlarge = new("r5a.24xlarge");

    public static readonly InstanceTypeInstanceDefinition R6GMedium = new("r6g.medium");

    public static readonly InstanceTypeInstanceDefinition R6GLarge = new("r6g.large");

    public static readonly InstanceTypeInstanceDefinition R6GXlarge = new("r6g.xlarge");

    public static readonly InstanceTypeInstanceDefinition R6G2Xlarge = new("r6g.2xlarge");

    public static readonly InstanceTypeInstanceDefinition R6G4Xlarge = new("r6g.4xlarge");

    public static readonly InstanceTypeInstanceDefinition R6G8Xlarge = new("r6g.8xlarge");

    public static readonly InstanceTypeInstanceDefinition R6G12Xlarge = new("r6g.12xlarge");

    public static readonly InstanceTypeInstanceDefinition R6G16Xlarge = new("r6g.16xlarge");

    public static readonly InstanceTypeInstanceDefinition M4Large = new("m4.large");

    public static readonly InstanceTypeInstanceDefinition M4Xlarge = new("m4.xlarge");

    public static readonly InstanceTypeInstanceDefinition M42Xlarge = new("m4.2xlarge");

    public static readonly InstanceTypeInstanceDefinition M44Xlarge = new("m4.4xlarge");

    public static readonly InstanceTypeInstanceDefinition M410Xlarge = new("m4.10xlarge");

    public static readonly InstanceTypeInstanceDefinition M5Large = new("m5.large");

    public static readonly InstanceTypeInstanceDefinition M5Xlarge = new("m5.xlarge");

    public static readonly InstanceTypeInstanceDefinition M52Xlarge = new("m5.2xlarge");

    public static readonly InstanceTypeInstanceDefinition M54Xlarge = new("m5.4xlarge");

    public static readonly InstanceTypeInstanceDefinition M58Xlarge = new("m5.8xlarge");

    public static readonly InstanceTypeInstanceDefinition M512Xlarge = new("m5.12xlarge");

    public static readonly InstanceTypeInstanceDefinition M516Xlarge = new("m5.16xlarge");

    public static readonly InstanceTypeInstanceDefinition M524Xlarge = new("m5.24xlarge");

    public static readonly InstanceTypeInstanceDefinition M5ALarge = new("m5a.large");

    public static readonly InstanceTypeInstanceDefinition M5AXlarge = new("m5a.xlarge");

    public static readonly InstanceTypeInstanceDefinition M5A2Xlarge = new("m5a.2xlarge");

    public static readonly InstanceTypeInstanceDefinition M5A4Xlarge = new("m5a.4xlarge");

    public static readonly InstanceTypeInstanceDefinition M5A8Xlarge = new("m5a.8xlarge");

    public static readonly InstanceTypeInstanceDefinition M5A12Xlarge = new("m5a.12xlarge");

    public static readonly InstanceTypeInstanceDefinition M5A16Xlarge = new("m5a.16xlarge");

    public static readonly InstanceTypeInstanceDefinition M5A24Xlarge = new("m5a.24xlarge");

    public static readonly InstanceTypeInstanceDefinition M6GMedium = new("m6g.medium");

    public static readonly InstanceTypeInstanceDefinition M6GLarge = new("m6g.large");

    public static readonly InstanceTypeInstanceDefinition M6GXlarge = new("m6g.xlarge");

    public static readonly InstanceTypeInstanceDefinition M6G2Xlarge = new("m6g.2xlarge");

    public static readonly InstanceTypeInstanceDefinition M6G4Xlarge = new("m6g.4xlarge");

    public static readonly InstanceTypeInstanceDefinition M6G8Xlarge = new("m6g.8xlarge");

    public static readonly InstanceTypeInstanceDefinition M6G12Xlarge = new("m6g.12xlarge");

    public static readonly InstanceTypeInstanceDefinition M6G16Xlarge = new("m6g.16xlarge");

    public TResult Match<TResult>(Func<TResult> onC4Large,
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
        Func<TResult> onC6GMedium,
        Func<TResult> onC6GLarge,
        Func<TResult> onC6GXlarge,
        Func<TResult> onC6G2Xlarge,
        Func<TResult> onC6G4Xlarge,
        Func<TResult> onC6G8Xlarge,
        Func<TResult> onC6G12Xlarge,
        Func<TResult> onC6G16Xlarge,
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
        Func<TResult> onR6GMedium,
        Func<TResult> onR6GLarge,
        Func<TResult> onR6GXlarge,
        Func<TResult> onR6G2Xlarge,
        Func<TResult> onR6G4Xlarge,
        Func<TResult> onR6G8Xlarge,
        Func<TResult> onR6G12Xlarge,
        Func<TResult> onR6G16Xlarge,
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
        Func<TResult> onM6GMedium,
        Func<TResult> onM6GLarge,
        Func<TResult> onM6GXlarge,
        Func<TResult> onM6G2Xlarge,
        Func<TResult> onM6G4Xlarge,
        Func<TResult> onM6G8Xlarge,
        Func<TResult> onM6G12Xlarge,
        Func<TResult> onM6G16Xlarge,
        Func<string, TResult> otherwise) =>
        this switch
        {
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
            _ when this == C6GMedium => onC6GMedium(),
            _ when this == C6GLarge => onC6GLarge(),
            _ when this == C6GXlarge => onC6GXlarge(),
            _ when this == C6G2Xlarge => onC6G2Xlarge(),
            _ when this == C6G4Xlarge => onC6G4Xlarge(),
            _ when this == C6G8Xlarge => onC6G8Xlarge(),
            _ when this == C6G12Xlarge => onC6G12Xlarge(),
            _ when this == C6G16Xlarge => onC6G16Xlarge(),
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
            _ when this == R6GMedium => onR6GMedium(),
            _ when this == R6GLarge => onR6GLarge(),
            _ when this == R6GXlarge => onR6GXlarge(),
            _ when this == R6G2Xlarge => onR6G2Xlarge(),
            _ when this == R6G4Xlarge => onR6G4Xlarge(),
            _ when this == R6G8Xlarge => onR6G8Xlarge(),
            _ when this == R6G12Xlarge => onR6G12Xlarge(),
            _ when this == R6G16Xlarge => onR6G16Xlarge(),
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
            _ when this == M6GMedium => onM6GMedium(),
            _ when this == M6GLarge => onM6GLarge(),
            _ when this == M6GXlarge => onM6GXlarge(),
            _ when this == M6G2Xlarge => onM6G2Xlarge(),
            _ when this == M6G4Xlarge => onM6G4Xlarge(),
            _ when this == M6G8Xlarge => onM6G8Xlarge(),
            _ when this == M6G12Xlarge => onM6G12Xlarge(),
            _ when this == M6G16Xlarge => onM6G16Xlarge(),
            _ => otherwise(Value)
        };

    public void Match(Action onC4Large,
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
        Action onC6GMedium,
        Action onC6GLarge,
        Action onC6GXlarge,
        Action onC6G2Xlarge,
        Action onC6G4Xlarge,
        Action onC6G8Xlarge,
        Action onC6G12Xlarge,
        Action onC6G16Xlarge,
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
        Action onR6GMedium,
        Action onR6GLarge,
        Action onR6GXlarge,
        Action onR6G2Xlarge,
        Action onR6G4Xlarge,
        Action onR6G8Xlarge,
        Action onR6G12Xlarge,
        Action onR6G16Xlarge,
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
        Action onM6GMedium,
        Action onM6GLarge,
        Action onM6GXlarge,
        Action onM6G2Xlarge,
        Action onM6G4Xlarge,
        Action onM6G8Xlarge,
        Action onM6G12Xlarge,
        Action onM6G16Xlarge,
        Action<string> otherwise)
    {
        if (this == C4Large) onC4Large();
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
        else if (this == C6GMedium) onC6GMedium();
        else if (this == C6GLarge) onC6GLarge();
        else if (this == C6GXlarge) onC6GXlarge();
        else if (this == C6G2Xlarge) onC6G2Xlarge();
        else if (this == C6G4Xlarge) onC6G4Xlarge();
        else if (this == C6G8Xlarge) onC6G8Xlarge();
        else if (this == C6G12Xlarge) onC6G12Xlarge();
        else if (this == C6G16Xlarge) onC6G16Xlarge();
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
        else if (this == R6GMedium) onR6GMedium();
        else if (this == R6GLarge) onR6GLarge();
        else if (this == R6GXlarge) onR6GXlarge();
        else if (this == R6G2Xlarge) onR6G2Xlarge();
        else if (this == R6G4Xlarge) onR6G4Xlarge();
        else if (this == R6G8Xlarge) onR6G8Xlarge();
        else if (this == R6G12Xlarge) onR6G12Xlarge();
        else if (this == R6G16Xlarge) onR6G16Xlarge();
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
        else if (this == M6GMedium) onM6GMedium();
        else if (this == M6GLarge) onM6GLarge();
        else if (this == M6GXlarge) onM6GXlarge();
        else if (this == M6G2Xlarge) onM6G2Xlarge();
        else if (this == M6G4Xlarge) onM6G4Xlarge();
        else if (this == M6G8Xlarge) onM6G8Xlarge();
        else if (this == M6G12Xlarge) onM6G12Xlarge();
        else if (this == M6G16Xlarge) onM6G16Xlarge();
        else otherwise(Value);
    }
}
