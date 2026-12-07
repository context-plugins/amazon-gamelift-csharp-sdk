using System.Net.Http;

namespace AmazonGamelift.Core.Request;

internal interface IRequest
{
    HttpContent? Get();

    bool CanRetry { get; }
}
