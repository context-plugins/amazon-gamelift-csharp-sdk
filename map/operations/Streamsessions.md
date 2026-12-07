<!-- Generated file — do not edit; regenerated with the SDK. -->

# Streamsessions — operations

Accessor: `client.Streamsessions` · Source: `src/AmazonGamelift/Api/Streamsessions.cs` · 5 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### GetStreamSession

- **Server group**: `Secondary`
- **Auth**: `options.Sigv4`
- **Signature**: `GetStreamSession(GetStreamSessionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Identifier`, `StreamSessionIdentifier`
- **Returns**: `GetStreamSessionOutput`
- **Error**: `ApiException<GetStreamSessionError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetStreamSessionRequest` | `src/AmazonGamelift/Requests/Streamsessions/GetStreamSessionRequest.cs` |
| `GetStreamSessionOutput` | `src/AmazonGamelift/Models/GetStreamSessionOutput.cs` |
| `GetStreamSessionError` | `src/AmazonGamelift/Errors/GetStreamSessionError.cs` |
| `ValidationExceptionModel` | `src/AmazonGamelift/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonGamelift/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonGamelift/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonGamelift/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonGamelift/Models/InternalServerException.cs` |

### ListStreamSessions

- **Server group**: `Secondary`
- **Auth**: `options.Sigv4`
- **Signature**: `ListStreamSessions(ListStreamSessionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Identifier`
- **Query params (wire ← C#)**: `Status` ← `Status`, `ExportFilesStatus` ← `ExportFilesStatus`, `NextToken` ← `NextToken`, `MaxResults` ← `MaxResults`
- **Returns**: `ListStreamSessionsOutput`
- **Error**: `ApiException<ListStreamSessionsError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListStreamSessionsRequest` | `src/AmazonGamelift/Requests/Streamsessions/ListStreamSessionsRequest.cs` |
| `StatusActive` | `src/AmazonGamelift/Models/Enums/StatusActive.cs` |
| `ExportFilesStatus` | `src/AmazonGamelift/Models/Enums/ExportFilesStatus.cs` |
| `ListStreamSessionsOutput` | `src/AmazonGamelift/Models/ListStreamSessionsOutput.cs` |
| `ListStreamSessionsError` | `src/AmazonGamelift/Errors/ListStreamSessionsError.cs` |
| `ValidationExceptionModel` | `src/AmazonGamelift/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonGamelift/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonGamelift/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonGamelift/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonGamelift/Models/InternalServerException.cs` |

### ListStreamSessionsByAccount

- **Server group**: `Secondary`
- **Auth**: `options.Sigv4`
- **Signature**: `ListStreamSessionsByAccount(ListStreamSessionsByAccountRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `Status` ← `Status`, `ExportFilesStatus` ← `ExportFilesStatus`, `NextToken` ← `NextToken`, `MaxResults` ← `MaxResults`
- **Returns**: `ListStreamSessionsByAccountOutput`
- **Error**: `ApiException<ListStreamSessionsByAccountError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListStreamSessionsByAccountRequest` | `src/AmazonGamelift/Requests/Streamsessions/ListStreamSessionsByAccountRequest.cs` |
| `StatusActive` | `src/AmazonGamelift/Models/Enums/StatusActive.cs` |
| `ExportFilesStatus` | `src/AmazonGamelift/Models/Enums/ExportFilesStatus.cs` |
| `ListStreamSessionsByAccountOutput` | `src/AmazonGamelift/Models/ListStreamSessionsByAccountOutput.cs` |
| `ListStreamSessionsByAccountError` | `src/AmazonGamelift/Errors/ListStreamSessionsByAccountError.cs` |
| `ValidationExceptionModel` | `src/AmazonGamelift/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonGamelift/Models/AccessDeniedException.cs` |
| `ThrottlingException` | `src/AmazonGamelift/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonGamelift/Models/InternalServerException.cs` |

### StartStreamSession

- **Server group**: `Secondary`
- **Auth**: `options.Sigv4`
- **Signature**: `StartStreamSession(StartStreamSessionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Identifier`
- **Returns**: `StartStreamSessionOutput`
- **Error**: `ApiException<StartStreamSessionError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetGameliftstreamsConflictException([NotNullWhen(true)] out GameliftstreamsConflictException? value)` [409] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `StartStreamSessionRequest` | `src/AmazonGamelift/Requests/Streamsessions/StartStreamSessionRequest.cs` |
| `StreamgroupsStreamsessionsRequest` | `src/AmazonGamelift/Models/StreamgroupsStreamsessionsRequest.cs` |
| `StartStreamSessionOutput` | `src/AmazonGamelift/Models/StartStreamSessionOutput.cs` |
| `StartStreamSessionError` | `src/AmazonGamelift/Errors/StartStreamSessionError.cs` |
| `ValidationExceptionModel` | `src/AmazonGamelift/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonGamelift/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonGamelift/Models/ResourceNotFoundException.cs` |
| `GameliftstreamsConflictException` | `src/AmazonGamelift/Models/GameliftstreamsConflictException.cs` |
| `ThrottlingException` | `src/AmazonGamelift/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonGamelift/Models/InternalServerException.cs` |

### TerminateStreamSession

- **Server group**: `Secondary`
- **Auth**: `options.Sigv4`
- **Signature**: `TerminateStreamSession(TerminateStreamSessionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Identifier`, `StreamSessionIdentifier`
- **Returns**: `string`
- **Error**: `ApiException<TerminateStreamSessionError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `TerminateStreamSessionRequest` | `src/AmazonGamelift/Requests/Streamsessions/TerminateStreamSessionRequest.cs` |
| `TerminateStreamSessionError` | `src/AmazonGamelift/Errors/TerminateStreamSessionError.cs` |
| `ValidationExceptionModel` | `src/AmazonGamelift/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonGamelift/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonGamelift/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonGamelift/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonGamelift/Models/InternalServerException.cs` |

