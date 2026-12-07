using System;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using AmazonGamelift.Core;
using AmazonGamelift.Core.Exceptions;
using AmazonGamelift.Core.Models;
using AmazonGamelift.Core.Request;
using AmazonGamelift.Core.Response;
using AmazonGamelift.Errors;
using AmazonGamelift.Models;
using AmazonGamelift.Requests.Streamurls;

namespace AmazonGamelift.Api;

public sealed class Streamurls
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal Streamurls(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Create Stream Url
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="CreateStreamUrlOutput"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="CreateStreamUrlError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Creates a stream URL that grants temporary access to a stream session in a web browser without requiring an Amazon Web Services account or client integration. You can use the stream URL to start a stream session up to the number of times set by UsageLimit, until it expires after UrlExpiresAfterMinutes. Each successful use starts a new stream session. To make the request idempotent, provide a ClientToken.
    /// </remarks>
    public Task<CreateStreamUrlOutput> CreateStreamUrl(CreateStreamUrlRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Secondary("/streamgroups/{Identifier}/streamurls"),
            [new TemplateParam("Identifier", request.Identifier)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<CreateStreamUrlOutput>(),
            CreateStreamUrlError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Stream Url
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="GetStreamUrlOutput"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetStreamUrlError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Retrieves properties for a stream URL, including its current status, usage, and the stream sessions started through it. If you delete the stream group or application that backs the stream URL, this operation updates the status of the stream URL to REVOKED.
    /// </remarks>
    public Task<GetStreamUrlOutput> GetStreamUrl(GetStreamUrlRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Secondary("/streamgroups/{Identifier}/streamurls/{StreamUrlIdentifier}"),
            [
                new TemplateParam("Identifier", request.Identifier),
                new TemplateParam("StreamUrlIdentifier", request.StreamUrlIdentifier),
            ],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GetStreamUrlOutput>(),
            GetStreamUrlError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Stream Urls
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ListStreamUrlsOutput"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListStreamUrlsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Retrieves a list of the stream URLs in the current Amazon Web Services Region for your Amazon Web Services account. You can filter the results by status or by stream group. Use the pagination parameters to retrieve results as a set of sequential pages. If you delete the stream group or application that backs a stream URL, this operation updates that stream URL's status to REVOKED.
    /// </remarks>
    public Task<ListStreamUrlsOutput> ListStreamUrls(ListStreamUrlsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Secondary("/streamurls"),
            [],
            [
                new Param("Status", request.Status),
                new Param("StreamGroupIdentifier", request.StreamGroupIdentifier),
                new Param("NextToken", request.NextToken),
                new Param("MaxResults", request.MaxResults),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListStreamUrlsOutput>(),
            ListStreamUrlsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);
}
