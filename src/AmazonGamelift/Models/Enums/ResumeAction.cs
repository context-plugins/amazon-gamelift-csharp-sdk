using System;
using System.Text.Json.Serialization;
using AmazonGamelift.Core.Enum;

namespace AmazonGamelift.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<ResumeAction>))]
public sealed class ResumeAction : OpenStringEnum<ResumeAction>
{
    private ResumeAction(string value) : base(value)
    {
    }

    public static readonly ResumeAction ReplaceInstanceTypes = new("REPLACE_INSTANCE_TYPES");

    public TResult Match<TResult>(Func<TResult> onReplaceInstanceTypes, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == ReplaceInstanceTypes => onReplaceInstanceTypes(),
            _ => otherwise(Value)
        };

    public void Match(Action onReplaceInstanceTypes, Action<string> otherwise)
    {
        if (this == ReplaceInstanceTypes) onReplaceInstanceTypes();
        else otherwise(Value);
    }
}
