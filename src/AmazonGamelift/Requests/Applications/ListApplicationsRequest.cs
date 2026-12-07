namespace AmazonGamelift.Requests.Applications;

/// <summary>
/// The inputs of the ListApplications operation.
/// </summary>
public sealed record ListApplicationsRequest
{
    /// <summary>
    /// The token that marks the start of the next set of results. Use this token when you retrieve results as sequential pages. To get the first page of results, omit a token value. To get the remaining pages, provide the token returned with the previous result set.
    /// </summary>
    public string? NextToken { get; init; }

    /// <summary>
    /// The number of results to return. Use this parameter with NextToken to return results in sequential pages. Default value is 25.
    /// </summary>
    public int? MaxResults { get; init; }
}
