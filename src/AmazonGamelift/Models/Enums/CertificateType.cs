using System;
using System.Text.Json.Serialization;
using AmazonGamelift.Core.Enum;

namespace AmazonGamelift.Models.Enums;

/// <summary>
/// Indicates whether a TLS/SSL certificate is generated for a fleet. Valid values include: GENERATED - Generate a TLS/SSL certificate for this fleet. DISABLED - (default) Do not generate a TLS/SSL certificate for this fleet.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<CertificateType>))]
public sealed class CertificateType : OpenStringEnum<CertificateType>
{
    private CertificateType(string value) : base(value)
    {
    }

    public static readonly CertificateType Disabled = new("DISABLED");

    public static readonly CertificateType Generated = new("GENERATED");

    public TResult Match<TResult>(Func<TResult> onDisabled,
        Func<TResult> onGenerated,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Disabled => onDisabled(),
            _ when this == Generated => onGenerated(),
            _ => otherwise(Value)
        };

    public void Match(Action onDisabled, Action onGenerated, Action<string> otherwise)
    {
        if (this == Disabled) onDisabled();
        else if (this == Generated) onGenerated();
        else otherwise(Value);
    }
}
