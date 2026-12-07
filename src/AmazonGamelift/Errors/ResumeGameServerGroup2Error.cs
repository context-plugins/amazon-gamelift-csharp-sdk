using System;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using AmazonGamelift.Core.ErrorResponse;
using AmazonGamelift.Core.Models;

namespace AmazonGamelift.Errors;

public sealed class ResumeGameServerGroup2Error : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private ResumeGameServerGroup2Error(Optional<RawError> noContentValue, Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static ResumeGameServerGroup2Error AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static ResumeGameServerGroup2Error AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent([NotNullWhen(true)] out RawError? value) => _noContentValue.TryGetValue(out value);

    public TResult Match<TResult>(Func<RawError, TResult> onNoContent, Func<RawError, TResult> otherwise) =>
        this switch
        {
            _ when TryGetNoContent(out var noContentValue) => onNoContent(noContentValue),
            _ when TryGetRawError(out var fallback) => otherwise(fallback),
            _ => throw new InvalidOperationException($"{nameof(ResumeGameServerGroup2Error)} holds no value.")
        };

    public void Match(Action<RawError> onNoContent, Action<RawError> otherwise)
    {
        if (TryGetNoContent(out var noContentValue)) onNoContent(noContentValue);
        else if (TryGetRawError(out var fallback)) otherwise(fallback);
        else throw new InvalidOperationException($"{nameof(ResumeGameServerGroup2Error)} holds no value.");
    }

    private static Task<ResumeGameServerGroup2Error> Create(FailedResponse response) =>
        response.StatusCode switch
        {
            400 or 500 => response.RawBody().As(AsNoContent),
            _ => response.RawBody().As(AsFallback)
        };

    internal static ApiErrorResponse<ResumeGameServerGroup2Error> Response { get; } = new(Create);
}
