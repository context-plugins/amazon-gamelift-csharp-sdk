using System;
using System.Text.Json.Serialization;
using AmazonGamelift.Core.Enum;

namespace AmazonGamelift.Models.Enums;

/// <summary>
/// The operating system and other drivers. For Proton, this also includes the Proton compatibility layer.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<TypeAmazonGameLiftApplicationsApi>))]
public sealed class TypeAmazonGameLiftApplicationsApi : OpenStringEnum<TypeAmazonGameLiftApplicationsApi>
{
    private TypeAmazonGameLiftApplicationsApi(string value) : base(value)
    {
    }

    public static readonly TypeAmazonGameLiftApplicationsApi Proton = new("PROTON");

    public static readonly TypeAmazonGameLiftApplicationsApi Windows = new("WINDOWS");

    public static readonly TypeAmazonGameLiftApplicationsApi Ubuntu = new("UBUNTU");

    public TResult Match<TResult>(Func<TResult> onProton,
        Func<TResult> onWindows,
        Func<TResult> onUbuntu,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Proton => onProton(),
            _ when this == Windows => onWindows(),
            _ when this == Ubuntu => onUbuntu(),
            _ => otherwise(Value)
        };

    public void Match(Action onProton, Action onWindows, Action onUbuntu, Action<string> otherwise)
    {
        if (this == Proton) onProton();
        else if (this == Windows) onWindows();
        else if (this == Ubuntu) onUbuntu();
        else otherwise(Value);
    }
}
