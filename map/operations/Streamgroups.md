<!-- Generated file — do not edit; regenerated with the SDK. -->

# Streamgroups — operations

Accessor: `client.Streamgroups` · Source: `src/AmazonGamelift/Api/Streamgroups.cs` · 5 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateStreamGroup

- **Server group**: `Secondary`
- **Auth**: `options.Sigv4`
- **Signature**: `CreateStreamGroup(CreateStreamGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `CreateStreamGroupOutput`
- **Error**: `ApiException<CreateStreamGroupError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetServiceQuotaExceededException([NotNullWhen(true)] out ServiceQuotaExceededException? value)` [402] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetGameliftstreamsConflictException([NotNullWhen(true)] out GameliftstreamsConflictException? value)` [409] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateStreamGroupRequest` | `src/AmazonGamelift/Requests/Streamgroups/CreateStreamGroupRequest.cs` |
| `StreamgroupsRequest` | `src/AmazonGamelift/Models/StreamgroupsRequest.cs` |
| `CreateStreamGroupOutput` | `src/AmazonGamelift/Models/CreateStreamGroupOutput.cs` |
| `CreateStreamGroupError` | `src/AmazonGamelift/Errors/CreateStreamGroupError.cs` |
| `ValidationExceptionModel` | `src/AmazonGamelift/Models/ValidationExceptionModel.cs` |
| `ServiceQuotaExceededException` | `src/AmazonGamelift/Models/ServiceQuotaExceededException.cs` |
| `AccessDeniedException` | `src/AmazonGamelift/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonGamelift/Models/ResourceNotFoundException.cs` |
| `GameliftstreamsConflictException` | `src/AmazonGamelift/Models/GameliftstreamsConflictException.cs` |
| `ThrottlingException` | `src/AmazonGamelift/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonGamelift/Models/InternalServerException.cs` |

### DeleteStreamGroup

- **Server group**: `Secondary`
- **Auth**: `options.Sigv4`
- **Signature**: `DeleteStreamGroup(DeleteStreamGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Identifier`
- **Returns**: `string`
- **Error**: `ApiException<DeleteStreamGroupError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetGameliftstreamsConflictException([NotNullWhen(true)] out GameliftstreamsConflictException? value)` [409] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteStreamGroupRequest` | `src/AmazonGamelift/Requests/Streamgroups/DeleteStreamGroupRequest.cs` |
| `DeleteStreamGroupError` | `src/AmazonGamelift/Errors/DeleteStreamGroupError.cs` |
| `ValidationExceptionModel` | `src/AmazonGamelift/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonGamelift/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonGamelift/Models/ResourceNotFoundException.cs` |
| `GameliftstreamsConflictException` | `src/AmazonGamelift/Models/GameliftstreamsConflictException.cs` |
| `ThrottlingException` | `src/AmazonGamelift/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonGamelift/Models/InternalServerException.cs` |

### GetStreamGroup

- **Server group**: `Secondary`
- **Auth**: `options.Sigv4`
- **Signature**: `GetStreamGroup(GetStreamGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Identifier`
- **Returns**: `GetStreamGroupOutput`
- **Error**: `ApiException<GetStreamGroupError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetStreamGroupRequest` | `src/AmazonGamelift/Requests/Streamgroups/GetStreamGroupRequest.cs` |
| `GetStreamGroupOutput` | `src/AmazonGamelift/Models/GetStreamGroupOutput.cs` |
| `GetStreamGroupError` | `src/AmazonGamelift/Errors/GetStreamGroupError.cs` |
| `ValidationExceptionModel` | `src/AmazonGamelift/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonGamelift/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonGamelift/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonGamelift/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonGamelift/Models/InternalServerException.cs` |

### ListStreamGroups

- **Server group**: `Secondary`
- **Auth**: `options.Sigv4`
- **Signature**: `ListStreamGroups(ListStreamGroupsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `NextToken` ← `NextToken`, `MaxResults` ← `MaxResults`
- **Returns**: `ListStreamGroupsOutput`
- **Error**: `ApiException<ListStreamGroupsError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListStreamGroupsRequest` | `src/AmazonGamelift/Requests/Streamgroups/ListStreamGroupsRequest.cs` |
| `ListStreamGroupsOutput` | `src/AmazonGamelift/Models/ListStreamGroupsOutput.cs` |
| `ListStreamGroupsError` | `src/AmazonGamelift/Errors/ListStreamGroupsError.cs` |
| `ValidationExceptionModel` | `src/AmazonGamelift/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonGamelift/Models/AccessDeniedException.cs` |
| `ThrottlingException` | `src/AmazonGamelift/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonGamelift/Models/InternalServerException.cs` |

### UpdateStreamGroup

- **Server group**: `Secondary`
- **Auth**: `options.Sigv4`
- **Signature**: `UpdateStreamGroup(UpdateStreamGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Identifier`
- **Returns**: `UpdateStreamGroupOutput`
- **Error**: `ApiException<UpdateStreamGroupError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetServiceQuotaExceededException([NotNullWhen(true)] out ServiceQuotaExceededException? value)` [402] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetGameliftstreamsConflictException([NotNullWhen(true)] out GameliftstreamsConflictException? value)` [409] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateStreamGroupRequest` | `src/AmazonGamelift/Requests/Streamgroups/UpdateStreamGroupRequest.cs` |
| `StreamgroupsRequestUpdateStreamGroup` | `src/AmazonGamelift/Models/StreamgroupsRequestUpdateStreamGroup.cs` |
| `UpdateStreamGroupOutput` | `src/AmazonGamelift/Models/UpdateStreamGroupOutput.cs` |
| `UpdateStreamGroupError` | `src/AmazonGamelift/Errors/UpdateStreamGroupError.cs` |
| `ValidationExceptionModel` | `src/AmazonGamelift/Models/ValidationExceptionModel.cs` |
| `ServiceQuotaExceededException` | `src/AmazonGamelift/Models/ServiceQuotaExceededException.cs` |
| `AccessDeniedException` | `src/AmazonGamelift/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonGamelift/Models/ResourceNotFoundException.cs` |
| `GameliftstreamsConflictException` | `src/AmazonGamelift/Models/GameliftstreamsConflictException.cs` |
| `ThrottlingException` | `src/AmazonGamelift/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonGamelift/Models/InternalServerException.cs` |

