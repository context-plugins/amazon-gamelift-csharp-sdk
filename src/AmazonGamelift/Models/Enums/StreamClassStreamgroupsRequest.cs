using System;
using System.Text.Json.Serialization;
using AmazonGamelift.Core.Enum;

namespace AmazonGamelift.Models.Enums;

/// <summary>
/// The target stream quality for sessions that are hosted in this stream group. Set a stream class that is appropriate to the type of content that you're streaming. Stream class determines the type of computing resources Amazon GameLift Streams uses and impacts the cost of streaming. The following options are available: A stream class can be one of the following: gen6n_pro_win2022 (NVIDIA, pro) Supports applications with extremely high 3D scene complexity which require maximum resources. Runs applications on Microsoft Windows Server 2022 Base and supports DirectX 12. Compatible with Unreal Engine
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StreamClassStreamgroupsRequest>))]
public sealed class StreamClassStreamgroupsRequest : OpenStringEnum<StreamClassStreamgroupsRequest>
{
    private StreamClassStreamgroupsRequest(string value) : base(value)
    {
    }

    public static readonly StreamClassStreamgroupsRequest Gen4NHigh = new("gen4n_high");

    public static readonly StreamClassStreamgroupsRequest Gen4NUltra = new("gen4n_ultra");

    public static readonly StreamClassStreamgroupsRequest Gen4NWin2022 = new("gen4n_win2022");

    public static readonly StreamClassStreamgroupsRequest Gen5NHigh = new("gen5n_high");

    public static readonly StreamClassStreamgroupsRequest Gen5NUltra = new("gen5n_ultra");

    public static readonly StreamClassStreamgroupsRequest Gen5NWin2022 = new("gen5n_win2022");

    public static readonly StreamClassStreamgroupsRequest Gen6NSmall = new("gen6n_small");

    public static readonly StreamClassStreamgroupsRequest Gen6NMedium = new("gen6n_medium");

    public static readonly StreamClassStreamgroupsRequest Gen6NHigh = new("gen6n_high");

    public static readonly StreamClassStreamgroupsRequest Gen6NUltra = new("gen6n_ultra");

    public static readonly StreamClassStreamgroupsRequest Gen6NUltraWin2022 = new("gen6n_ultra_win2022");

    public static readonly StreamClassStreamgroupsRequest Gen6NPro = new("gen6n_pro");

    public static readonly StreamClassStreamgroupsRequest Gen6NProWin2022 = new("gen6n_pro_win2022");

    public static readonly StreamClassStreamgroupsRequest Gen6NSmallWin2022 = new("gen6n_small_win2022");

    public static readonly StreamClassStreamgroupsRequest Gen6NMediumWin2022 = new("gen6n_medium_win2022");

    public static readonly StreamClassStreamgroupsRequest Gen6EPro = new("gen6e_pro");

    public static readonly StreamClassStreamgroupsRequest Gen6EProWin2022 = new("gen6e_pro_win2022");

    public TResult Match<TResult>(Func<TResult> onGen4NHigh,
        Func<TResult> onGen4NUltra,
        Func<TResult> onGen4NWin2022,
        Func<TResult> onGen5NHigh,
        Func<TResult> onGen5NUltra,
        Func<TResult> onGen5NWin2022,
        Func<TResult> onGen6NSmall,
        Func<TResult> onGen6NMedium,
        Func<TResult> onGen6NHigh,
        Func<TResult> onGen6NUltra,
        Func<TResult> onGen6NUltraWin2022,
        Func<TResult> onGen6NPro,
        Func<TResult> onGen6NProWin2022,
        Func<TResult> onGen6NSmallWin2022,
        Func<TResult> onGen6NMediumWin2022,
        Func<TResult> onGen6EPro,
        Func<TResult> onGen6EProWin2022,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Gen4NHigh => onGen4NHigh(),
            _ when this == Gen4NUltra => onGen4NUltra(),
            _ when this == Gen4NWin2022 => onGen4NWin2022(),
            _ when this == Gen5NHigh => onGen5NHigh(),
            _ when this == Gen5NUltra => onGen5NUltra(),
            _ when this == Gen5NWin2022 => onGen5NWin2022(),
            _ when this == Gen6NSmall => onGen6NSmall(),
            _ when this == Gen6NMedium => onGen6NMedium(),
            _ when this == Gen6NHigh => onGen6NHigh(),
            _ when this == Gen6NUltra => onGen6NUltra(),
            _ when this == Gen6NUltraWin2022 => onGen6NUltraWin2022(),
            _ when this == Gen6NPro => onGen6NPro(),
            _ when this == Gen6NProWin2022 => onGen6NProWin2022(),
            _ when this == Gen6NSmallWin2022 => onGen6NSmallWin2022(),
            _ when this == Gen6NMediumWin2022 => onGen6NMediumWin2022(),
            _ when this == Gen6EPro => onGen6EPro(),
            _ when this == Gen6EProWin2022 => onGen6EProWin2022(),
            _ => otherwise(Value)
        };

    public void Match(Action onGen4NHigh,
        Action onGen4NUltra,
        Action onGen4NWin2022,
        Action onGen5NHigh,
        Action onGen5NUltra,
        Action onGen5NWin2022,
        Action onGen6NSmall,
        Action onGen6NMedium,
        Action onGen6NHigh,
        Action onGen6NUltra,
        Action onGen6NUltraWin2022,
        Action onGen6NPro,
        Action onGen6NProWin2022,
        Action onGen6NSmallWin2022,
        Action onGen6NMediumWin2022,
        Action onGen6EPro,
        Action onGen6EProWin2022,
        Action<string> otherwise)
    {
        if (this == Gen4NHigh) onGen4NHigh();
        else if (this == Gen4NUltra) onGen4NUltra();
        else if (this == Gen4NWin2022) onGen4NWin2022();
        else if (this == Gen5NHigh) onGen5NHigh();
        else if (this == Gen5NUltra) onGen5NUltra();
        else if (this == Gen5NWin2022) onGen5NWin2022();
        else if (this == Gen6NSmall) onGen6NSmall();
        else if (this == Gen6NMedium) onGen6NMedium();
        else if (this == Gen6NHigh) onGen6NHigh();
        else if (this == Gen6NUltra) onGen6NUltra();
        else if (this == Gen6NUltraWin2022) onGen6NUltraWin2022();
        else if (this == Gen6NPro) onGen6NPro();
        else if (this == Gen6NProWin2022) onGen6NProWin2022();
        else if (this == Gen6NSmallWin2022) onGen6NSmallWin2022();
        else if (this == Gen6NMediumWin2022) onGen6NMediumWin2022();
        else if (this == Gen6EPro) onGen6EPro();
        else if (this == Gen6EProWin2022) onGen6EProWin2022();
        else otherwise(Value);
    }
}
