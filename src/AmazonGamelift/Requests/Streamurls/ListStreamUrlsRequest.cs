using AmazonGamelift.Models.Enums;

namespace AmazonGamelift.Requests.Streamurls;

/// <summary>
/// The inputs of the ListStreamUrls operation.
/// </summary>
public sealed record ListStreamUrlsRequest
{
    /// <summary>
    /// Filters the list to stream URLs with the specified status. ACTIVE: The stream URL is valid and can start stream sessions. EXPIRED: The stream URL has passed its expiration time and can no longer start stream sessions. REVOKED: The stream URL was revoked and can no longer start stream sessions. LIMIT_REACHED: The stream URL has been used the maximum number of times and can no longer start stream sessions.
    /// </summary>
    public StatusListStreamUrls? Status { get; init; }

    /// <summary>
    /// Filters the list to stream URLs that belong to the specified stream group. This value is an Amazon Resource Name (ARN) or ID that uniquely identifies the stream group resource. Example ARN: arn:aws:gameliftstreams:us-west-2:111122223333:streamgroup/sg-1AB2C3De4. Example ID: sg-1AB2C3De4.
    /// </summary>
    public string? StreamGroupIdentifier { get; init; }

    /// <summary>
    /// The token that marks the start of the next set of results. Use this token when you retrieve results as sequential pages. To get the first page of results, omit a token value. To get the remaining pages, provide the token returned with the previous result set.
    /// </summary>
    public string? NextToken { get; init; }

    /// <summary>
    /// The maximum number of results to return per page. Valid values are 1-100. The default is 25.
    /// </summary>
    public int? MaxResults { get; init; }
}
