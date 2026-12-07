<!-- Generated file — do not edit; regenerated with the SDK. -->

# Streamurls — operations

Accessor: `client.Streamurls` · Source: `src/AmazonGamelift/Api/Streamurls.cs` · 3 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateStreamUrl

- **Server group**: `Secondary`
- **Auth**: `options.Sigv4`
- **Signature**: `CreateStreamUrl(CreateStreamUrlRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Identifier`
- **Returns**: `CreateStreamUrlOutput`
- **Error**: `ApiException<CreateStreamUrlError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetServiceQuotaExceededException([NotNullWhen(true)] out ServiceQuotaExceededException? value)` [402] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetGameliftstreamsConflictException([NotNullWhen(true)] out GameliftstreamsConflictException? value)` [409] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateStreamUrlRequest` | `src/AmazonGamelift/Requests/Streamurls/CreateStreamUrlRequest.cs` |
| `StreamgroupsStreamurlsRequest` | `src/AmazonGamelift/Models/StreamgroupsStreamurlsRequest.cs` |
| `CreateStreamUrlOutput` | `src/AmazonGamelift/Models/CreateStreamUrlOutput.cs` |
| `CreateStreamUrlError` | `src/AmazonGamelift/Errors/CreateStreamUrlError.cs` |
| `ValidationExceptionModel` | `src/AmazonGamelift/Models/ValidationExceptionModel.cs` |
| `ServiceQuotaExceededException` | `src/AmazonGamelift/Models/ServiceQuotaExceededException.cs` |
| `AccessDeniedException` | `src/AmazonGamelift/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonGamelift/Models/ResourceNotFoundException.cs` |
| `GameliftstreamsConflictException` | `src/AmazonGamelift/Models/GameliftstreamsConflictException.cs` |
| `ThrottlingException` | `src/AmazonGamelift/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonGamelift/Models/InternalServerException.cs` |

### GetStreamUrl

- **Server group**: `Secondary`
- **Auth**: `options.Sigv4`
- **Signature**: `GetStreamUrl(GetStreamUrlRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Identifier`, `StreamUrlIdentifier`
- **Returns**: `GetStreamUrlOutput`
- **Error**: `ApiException<GetStreamUrlError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetStreamUrlRequest` | `src/AmazonGamelift/Requests/Streamurls/GetStreamUrlRequest.cs` |
| `GetStreamUrlOutput` | `src/AmazonGamelift/Models/GetStreamUrlOutput.cs` |
| `GetStreamUrlError` | `src/AmazonGamelift/Errors/GetStreamUrlError.cs` |
| `ValidationExceptionModel` | `src/AmazonGamelift/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonGamelift/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonGamelift/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonGamelift/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonGamelift/Models/InternalServerException.cs` |

### ListStreamUrls

- **Server group**: `Secondary`
- **Auth**: `options.Sigv4`
- **Signature**: `ListStreamUrls(ListStreamUrlsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `Status` ← `Status`, `StreamGroupIdentifier` ← `StreamGroupIdentifier`, `NextToken` ← `NextToken`, `MaxResults` ← `MaxResults`
- **Returns**: `ListStreamUrlsOutput`
- **Error**: `ApiException<ListStreamUrlsError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListStreamUrlsRequest` | `src/AmazonGamelift/Requests/Streamurls/ListStreamUrlsRequest.cs` |
| `StatusListStreamUrls` | `src/AmazonGamelift/Models/Enums/StatusListStreamUrls.cs` |
| `ListStreamUrlsOutput` | `src/AmazonGamelift/Models/ListStreamUrlsOutput.cs` |
| `ListStreamUrlsError` | `src/AmazonGamelift/Errors/ListStreamUrlsError.cs` |
| `ValidationExceptionModel` | `src/AmazonGamelift/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonGamelift/Models/AccessDeniedException.cs` |
| `ThrottlingException` | `src/AmazonGamelift/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonGamelift/Models/InternalServerException.cs` |

