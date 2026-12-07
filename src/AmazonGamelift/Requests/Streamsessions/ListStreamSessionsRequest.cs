using AmazonGamelift.Models.Enums;

namespace AmazonGamelift.Requests.Streamsessions;

/// <summary>
/// The inputs of the ListStreamSessions operation.
/// </summary>
public sealed record ListStreamSessionsRequest
{
    /// <summary>
    /// The unique identifier of a Amazon GameLift Streams stream group to retrieve the stream session for. You can use either the stream group ID or the Amazon Resource Name (ARN).
    /// </summary>
    public required string Identifier { get; init; }

    /// <summary>
    /// Filter by the stream session status. You can specify one status in each request to retrieve only sessions that are currently in that status.
    /// </summary>
    public StatusActive? Status { get; init; }

    /// <summary>
    /// Filter by the exported files status. You can specify one status in each request to retrieve only sessions that currently have that exported files status. Exported files can be in one of the following states: SUCCEEDED: The exported files are successfully stored in an S3 bucket. FAILED: The session ended but Amazon GameLift Streams couldn't collect and upload the files to S3. PENDING: Either the stream session is still in progress, or uploading the exported files to the S3 bucket is in progress.
    /// </summary>
    public ExportFilesStatus? ExportFilesStatus { get; init; }

    /// <summary>
    /// The token that marks the start of the next set of results. Use this token when you retrieve results as sequential pages. To get the first page of results, omit a token value. To get the remaining pages, provide the token returned with the previous result set.
    /// </summary>
    public string? NextToken { get; init; }

    /// <summary>
    /// The number of results to return. Use this parameter with NextToken to return results in sequential pages. Default value is 25.
    /// </summary>
    public int? MaxResults { get; init; }
}
