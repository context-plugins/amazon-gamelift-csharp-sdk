using AmazonGamelift.Core.ErrorResponse;
using AmazonGamelift.Core.Response;

namespace AmazonGamelift.Core.Models;

internal sealed class ResponseMappers<TResponse, TError>
{
    public IResponse<TResponse> Success { get; }
    public IErrorResponse<TError> Error { get; }

    public ResponseMappers(IResponse<TResponse> success, IErrorResponse<TError> error)
    {
        Success = success;
        Error = error;
    }
}

internal static class ResponseMappers
{
    public static ResponseMappers<TResponse, TError> Create<TResponse, TError>(IResponse<TResponse> success,
        IErrorResponse<TError> error) =>
        new(success, error);
}
