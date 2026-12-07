using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonGamelift.Core.Extensions;
using AmazonGamelift.Core.Models;

namespace AmazonGamelift.Models;

public record ApplicationsRequest
{
    /// <summary>
    /// A human-readable label for the application. You can update this value later.
    /// </summary>
    [JsonPropertyName("Description")]
    public required string Description
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("RuntimeEnvironment")]
    public required RuntimeEnvironmentModel RuntimeEnvironment
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The relative path and file name of the executable file that Amazon GameLift Streams will stream. Specify a path relative to the location set in ApplicationSourceUri. The file must be contained within the application's root folder. For Windows applications, the file must be a valid Windows executable or batch file with a filename ending in .exe, .cmd, or .bat. For Linux applications, the file must be a valid Linux binary executable or a script that contains an initial interpreter line starting with a shebang ('#!').
    /// </summary>
    [JsonPropertyName("ExecutablePath")]
    public required string ExecutablePath
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The location of the content that you want to stream. Enter an Amazon S3 URI to a bucket that contains your game or other application. The location can have a multi-level prefix structure, but it must include all the files needed to run the content. Amazon GameLift Streams copies everything under the specified location. This value is immutable. To designate a different content location, create a new application. The Amazon S3 bucket and the Amazon GameLift Streams application must be in the same Amazon Web Services Region.
    /// </summary>
    [JsonPropertyName("ApplicationSourceUri")]
    public required string ApplicationSourceUri
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Locations of log files that your content generates during a stream session. Enter path values that are relative to the ApplicationSourceUri location, or relative to the user's home directory when using a supported path variable. You can specify up to 10 log paths. Each individual log file cannot exceed 50 MB in size. Each path can be a directory or an exact file path. When you specify a directory, Amazon GameLift Streams collects only files with the following extensions: .txt, .log, and .utrace. To collect files with other extensions, specify the exact file path. The copy operation is not perf
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ApplicationLogPaths")]
    public IReadOnlyList<string>? ApplicationLogPaths { get; init; }

    /// <summary>
    /// An Amazon S3 URI to a bucket where you would like Amazon GameLift Streams to save application logs. Required if you specify one or more ApplicationLogPaths. The log bucket must have permissions that give Amazon GameLift Streams access to write the log files. For more information, see Application log bucket permission policy in the Amazon GameLift Streams Developer Guide.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ApplicationLogOutputUri")]
    public string? ApplicationLogOutputUri { get; init; }

    /// <summary>
    /// A list of labels to assign to the new application resource. Tags are developer-defined key-value pairs. Tagging Amazon Web Services resources is useful for resource management, access management and cost allocation. See Tagging Amazon Web Services Resources in the Amazon Web Services General Reference. You can use TagResource to add tags, UntagResource to remove tags, and ListTagsForResource to view tags on existing resources.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Tags")]
    public IReadOnlyDictionary<string, string>? Tags
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    /// <summary>
    /// A unique identifier that represents a client request. The request is idempotent, which ensures that an API request completes only once. When users send a request, Amazon GameLift Streams automatically populates this field.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ClientToken")]
    public string? ClientToken { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ApplicationsRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Description.ValueEquals(other.Description)
            && RuntimeEnvironment.ValueEquals(other.RuntimeEnvironment)
            && ExecutablePath.ValueEquals(other.ExecutablePath)
            && ApplicationSourceUri.ValueEquals(other.ApplicationSourceUri)
            && ApplicationLogPaths.ValueEquals(other.ApplicationLogPaths)
            && ApplicationLogOutputUri.ValueEquals(other.ApplicationLogOutputUri)
            && Tags.ValueEquals(other.Tags)
            && ClientToken.ValueEquals(other.ClientToken)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Description);
        hash.AddValue(RuntimeEnvironment);
        hash.AddValue(ExecutablePath);
        hash.AddValue(ApplicationSourceUri);
        hash.AddValue(ApplicationLogPaths);
        hash.AddValue(ApplicationLogOutputUri);
        hash.AddValue(Tags);
        hash.AddValue(ClientToken);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
