using System;
using System.Text.Json.Serialization;
using AmazonGamelift.Core.Enum;

namespace AmazonGamelift.Models.Enums;

/// <summary>
/// Prompts Amazon GameLift Servers to generate a shared credentials file for the IAM role that's defined in InstanceRoleArn. The shared credentials file is stored on each fleet instance and refreshed as needed. Use shared credentials for applications that are deployed along with the game server executable, if the game server is integrated with server SDK version 5.x. For more information about using shared credentials, see Communicate with other Amazon Web Services resources from your fleets.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<InstanceRoleCredentialsProvider>))]
public sealed class InstanceRoleCredentialsProvider : OpenStringEnum<InstanceRoleCredentialsProvider>
{
    private InstanceRoleCredentialsProvider(string value) : base(value)
    {
    }

    public static readonly InstanceRoleCredentialsProvider SharedCredentialFile = new("SHARED_CREDENTIAL_FILE");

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
