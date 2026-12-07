using System;
using System.Text.Json.Serialization;
using AmazonGamelift.Core.Enum;

namespace AmazonGamelift.Models.Enums;

/// <summary>
/// Indicates that fleet instances maintain a shared credentials file for the IAM role defined in InstanceRoleArn. Shared credentials allow applications that are deployed with the game server executable to communicate with other Amazon Web Services resources. This property is used only when the game server is integrated with the server SDK version 5.x. For more information about using shared credentials, see Communicate with other Amazon Web Services resources from your fleets. This attribute is used with fleets where ComputeType is EC2.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<InstanceRoleCredentialsProviderFleetAttributes>))]
public sealed class InstanceRoleCredentialsProviderFleetAttributes : OpenStringEnum<InstanceRoleCredentialsProviderFleetAttributes>
{
    private InstanceRoleCredentialsProviderFleetAttributes(string value) : base(value)
    {
    }

    public static readonly InstanceRoleCredentialsProviderFleetAttributes SharedCredentialFile = new(
        "SHARED_CREDENTIAL_FILE");

    public TResult Match<TResult>(Func<TResult> onSharedCredentialFile, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == SharedCredentialFile => onSharedCredentialFile(),
            _ => otherwise(Value)
        };

    public void Match(Action onSharedCredentialFile, Action<string> otherwise)
    {
        if (this == SharedCredentialFile) onSharedCredentialFile();
        else otherwise(Value);
    }
}
