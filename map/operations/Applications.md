<!-- Generated file — do not edit; regenerated with the SDK. -->

# Applications — operations

Accessor: `client.Applications` · Source: `src/AmazonGamelift/Api/Applications.cs` · 5 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateApplication

- **Server group**: `Secondary`
- **Auth**: `options.Sigv4`
- **Signature**: `CreateApplication(CreateApplicationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `CreateApplicationOutput`
- **Error**: `ApiException<CreateApplicationError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetServiceQuotaExceededException([NotNullWhen(true)] out ServiceQuotaExceededException? value)` [402] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetGameliftstreamsConflictException([NotNullWhen(true)] out GameliftstreamsConflictException? value)` [409] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateApplicationRequest` | `src/AmazonGamelift/Requests/Applications/CreateApplicationRequest.cs` |
| `ApplicationsRequest` | `src/AmazonGamelift/Models/ApplicationsRequest.cs` |
| `CreateApplicationOutput` | `src/AmazonGamelift/Models/CreateApplicationOutput.cs` |
| `CreateApplicationError` | `src/AmazonGamelift/Errors/CreateApplicationError.cs` |
| `ValidationExceptionModel` | `src/AmazonGamelift/Models/ValidationExceptionModel.cs` |
| `ServiceQuotaExceededException` | `src/AmazonGamelift/Models/ServiceQuotaExceededException.cs` |
| `AccessDeniedException` | `src/AmazonGamelift/Models/AccessDeniedException.cs` |
| `GameliftstreamsConflictException` | `src/AmazonGamelift/Models/GameliftstreamsConflictException.cs` |
| `ThrottlingException` | `src/AmazonGamelift/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonGamelift/Models/InternalServerException.cs` |

### DeleteApplication

- **Server group**: `Secondary`
- **Auth**: `options.Sigv4`
- **Signature**: `DeleteApplication(DeleteApplicationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Identifier`
- **Returns**: `string`
- **Error**: `ApiException<DeleteApplicationError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetGameliftstreamsConflictException([NotNullWhen(true)] out GameliftstreamsConflictException? value)` [409] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteApplicationRequest` | `src/AmazonGamelift/Requests/Applications/DeleteApplicationRequest.cs` |
| `DeleteApplicationError` | `src/AmazonGamelift/Errors/DeleteApplicationError.cs` |
| `ValidationExceptionModel` | `src/AmazonGamelift/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonGamelift/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonGamelift/Models/ResourceNotFoundException.cs` |
| `GameliftstreamsConflictException` | `src/AmazonGamelift/Models/GameliftstreamsConflictException.cs` |
| `ThrottlingException` | `src/AmazonGamelift/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonGamelift/Models/InternalServerException.cs` |

### GetApplication

- **Server group**: `Secondary`
- **Auth**: `options.Sigv4`
- **Signature**: `GetApplication(GetApplicationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Identifier`
- **Returns**: `GetApplicationOutput`
- **Error**: `ApiException<GetApplicationError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetApplicationRequest` | `src/AmazonGamelift/Requests/Applications/GetApplicationRequest.cs` |
| `GetApplicationOutput` | `src/AmazonGamelift/Models/GetApplicationOutput.cs` |
| `GetApplicationError` | `src/AmazonGamelift/Errors/GetApplicationError.cs` |
| `ValidationExceptionModel` | `src/AmazonGamelift/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonGamelift/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonGamelift/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonGamelift/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonGamelift/Models/InternalServerException.cs` |

### ListApplications

- **Server group**: `Secondary`
- **Auth**: `options.Sigv4`
- **Signature**: `ListApplications(ListApplicationsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `NextToken` ← `NextToken`, `MaxResults` ← `MaxResults`
- **Returns**: `ListApplicationsOutput`
- **Error**: `ApiException<ListApplicationsError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListApplicationsRequest` | `src/AmazonGamelift/Requests/Applications/ListApplicationsRequest.cs` |
| `ListApplicationsOutput` | `src/AmazonGamelift/Models/ListApplicationsOutput.cs` |
| `ListApplicationsError` | `src/AmazonGamelift/Errors/ListApplicationsError.cs` |
| `ValidationExceptionModel` | `src/AmazonGamelift/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonGamelift/Models/AccessDeniedException.cs` |
| `ThrottlingException` | `src/AmazonGamelift/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonGamelift/Models/InternalServerException.cs` |

### UpdateApplication

- **Server group**: `Secondary`
- **Auth**: `options.Sigv4`
- **Signature**: `UpdateApplication(UpdateApplicationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Identifier`
- **Returns**: `UpdateApplicationOutput`
- **Error**: `ApiException<UpdateApplicationError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateApplicationRequest` | `src/AmazonGamelift/Requests/Applications/UpdateApplicationRequest.cs` |
| `ApplicationsRequestUpdateApplication` | `src/AmazonGamelift/Models/ApplicationsRequestUpdateApplication.cs` |
| `UpdateApplicationOutput` | `src/AmazonGamelift/Models/UpdateApplicationOutput.cs` |
| `UpdateApplicationError` | `src/AmazonGamelift/Errors/UpdateApplicationError.cs` |
| `ValidationExceptionModel` | `src/AmazonGamelift/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonGamelift/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonGamelift/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonGamelift/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonGamelift/Models/InternalServerException.cs` |

