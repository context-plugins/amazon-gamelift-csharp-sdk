using AmazonGamelift.Models.Enums;

namespace AmazonGamelift.Requests.Streamsessions;

/// <summary>
/// The inputs of the ListStreamSessionsByAccount operation.
/// </summary>
public sealed record ListStreamSessionsByAccountRequest
{
    /// <summary>
    /// Filter by the stream session status. You can specify one status in each request to retrieve only sessions that are currently in that status.
    /// </summary>
    public StatusActive? Status { get; init; }

    /// <summary>
    /// Filter by the exported files status. You can specify one status in each request to retrieve only sessions that currently have that exported files status.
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
