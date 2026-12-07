using AmazonGamelift.Core;
using AmazonGamelift.Core.Authentication;
using AmazonGamelift.Core.Authentication.ApiKey;

namespace AmazonGamelift;

internal sealed class AuthSchemes
{
    public IAuthScheme Sigv4 { get; }
    public IAuthScheme Sigv4Gameliftstreams { get; }

    public AuthSchemes(AmazonGameliftClientOptions options)
    {
        Sigv4 =
            ApiKeyHeaderScheme.Create(
                "Sigv4",
                "Authorization",
                options.Sigv4Provider,
                options.Sigv4 ?? EnvironmentVariables.Get("AMAZON_GAMELIFT_SIGV4"));
        Sigv4Gameliftstreams =
            ApiKeyHeaderScheme.Create(
                "Sigv4Gameliftstreams",
                "Authorization",
                options.Sigv4GameliftstreamsProvider,
                options.Sigv4Gameliftstreams ?? EnvironmentVariables.Get("AMAZON_GAMELIFT_SIGV4_GAMELIFTSTREAMS"));
    }
}
