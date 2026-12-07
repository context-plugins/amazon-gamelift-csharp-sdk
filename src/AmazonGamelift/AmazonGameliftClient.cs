using System.Net.Http;
using AmazonGamelift.Api;
using AmazonGamelift.Core;
using AmazonGamelift.Core.Configuration;
using AmazonGamelift.Core.Logging;
using AmazonGamelift.Core.Models;

namespace AmazonGamelift;

/// <summary>
/// Generated from AWS's published Smithy model for Amazon GameLift. 107 operation(s).
/// </summary>
public sealed class AmazonGameliftClient
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    public AmazonGameliftClient(HttpClient httpClient, AmazonGameliftClientOptions options)
    {
        _server = new Server(options.Environment, options.Server);
        var queryParameterFactory = new QueryParameterFactory([]);
        var templateParamsFactory = new TemplateParamsFactory([]);
        var urlFactory = new UriFactory(queryParameterFactory, templateParamsFactory);
        var headersFactory = new HeadersFactory([
            new HeaderParam("User-Agent", "AmazonGameliftClient/2015-10-01 CSharp"),
            new HeaderParam("X-APIMatic-Lang", "CSharp"),
            new HeaderParam("X-APIMatic-Package-Version", "2015-10-01"),
            new HeaderParam("X-APIMatic-Gen-Version", "4.0.0"),
            new HeaderParam("X-APIMatic-OS", RuntimeEnvironment.Os),
            new HeaderParam("X-APIMatic-Runtime", RuntimeEnvironment.Runtime),
        ]);
        var retryPolicy = new RetryPolicy(options.Retry, options.TimeProvider);
        var sendTimeout = SendTimeout.Create(options.Timeout, options.TimeProvider);
        var httpLogger = new HttpLogger(
            options.Logging.WithEnvironmentDefaults("AMAZON_GAMELIFT_LOG"),
            "AmazonGameliftClient",
            options.TimeProvider);
        var responseContexts = new ResponseContextFactory(options.TimeProvider, options.StreamReadTimeout);
        _rawClient =
            new RawClient(
                httpClient,
                urlFactory,
                headersFactory,
                retryPolicy,
                sendTimeout,
                httpLogger,
                options.Hooks,
                responseContexts);
        _auth = new AuthSchemes(options);
    }

    public AmazonGameliftApi AmazonGameliftApi => field ??= new AmazonGameliftApi(_rawClient, _server, _auth);

    public Applications Applications => field ??= new Applications(_rawClient, _server, _auth);

    public ContainerFleetApi ContainerFleetApi => field ??= new ContainerFleetApi(_rawClient, _server, _auth);

    public ContainerGroupDefinitionApi ContainerGroupDefinitionApi =>
        field ??= new ContainerGroupDefinitionApi(_rawClient, _server, _auth);

    public Operations Operations => field ??= new Operations(_rawClient, _server, _auth);

    public Streamgroups Streamgroups => field ??= new Streamgroups(_rawClient, _server, _auth);

    public Streamsessions Streamsessions => field ??= new Streamsessions(_rawClient, _server, _auth);

    public Streamurls Streamurls => field ??= new Streamurls(_rawClient, _server, _auth);
}
