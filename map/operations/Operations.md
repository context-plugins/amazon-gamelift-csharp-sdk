<!-- Generated file — do not edit; regenerated with the SDK. -->

# Operations — operations

Accessor: `client.Operations` · Source: `src/AmazonGamelift/Api/Operations.cs` · 20 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### AddStreamGroupLocations

- **Server group**: `Secondary`
- **Auth**: `options.Sigv4Gameliftstreams`
- **Signature**: `AddStreamGroupLocations(AddStreamGroupLocationsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Identifier`
- **Returns**: `AddStreamGroupLocationsOutput`
- **Error**: `ApiException<AddStreamGroupLocationsError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetServiceQuotaExceededException([NotNullWhen(true)] out ServiceQuotaExceededException? value)` [402] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `AddStreamGroupLocationsRequest` | `src/AmazonGamelift/Requests/Operations/AddStreamGroupLocationsRequest.cs` |
| `StreamgroupsLocationsRequest` | `src/AmazonGamelift/Models/StreamgroupsLocationsRequest.cs` |
| `AddStreamGroupLocationsOutput` | `src/AmazonGamelift/Models/AddStreamGroupLocationsOutput.cs` |
| `AddStreamGroupLocationsError` | `src/AmazonGamelift/Errors/AddStreamGroupLocationsError.cs` |
| `ValidationExceptionModel` | `src/AmazonGamelift/Models/ValidationExceptionModel.cs` |
| `ServiceQuotaExceededException` | `src/AmazonGamelift/Models/ServiceQuotaExceededException.cs` |
| `AccessDeniedException` | `src/AmazonGamelift/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonGamelift/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonGamelift/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonGamelift/Models/InternalServerException.cs` |

### AssociateApplications

- **Server group**: `Secondary`
- **Auth**: `options.Sigv4Gameliftstreams`
- **Signature**: `AssociateApplications(AssociateApplicationsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Identifier`
- **Returns**: `AssociateApplicationsOutput`
- **Error**: `ApiException<AssociateApplicationsError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetServiceQuotaExceededException([NotNullWhen(true)] out ServiceQuotaExceededException? value)` [402] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `AssociateApplicationsRequest` | `src/AmazonGamelift/Requests/Operations/AssociateApplicationsRequest.cs` |
| `StreamgroupsAssociationsRequest` | `src/AmazonGamelift/Models/StreamgroupsAssociationsRequest.cs` |
| `AssociateApplicationsOutput` | `src/AmazonGamelift/Models/AssociateApplicationsOutput.cs` |
| `AssociateApplicationsError` | `src/AmazonGamelift/Errors/AssociateApplicationsError.cs` |
| `ValidationExceptionModel` | `src/AmazonGamelift/Models/ValidationExceptionModel.cs` |
| `ServiceQuotaExceededException` | `src/AmazonGamelift/Models/ServiceQuotaExceededException.cs` |
| `AccessDeniedException` | `src/AmazonGamelift/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonGamelift/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonGamelift/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonGamelift/Models/InternalServerException.cs` |

### ClaimGameServer2

- **Auth**: `options.Sigv4`
- **Signature**: `ClaimGameServer2(ClaimGameServer2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<ClaimGameServer2Error>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ClaimGameServer2Request` | `src/AmazonGamelift/Requests/Operations/ClaimGameServer2Request.cs` |
| `XAmzTargetClaimGameServer` | `src/AmazonGamelift/Models/Enums/XAmzTargetClaimGameServer.cs` |
| `ClaimGameServer2Error` | `src/AmazonGamelift/Errors/ClaimGameServer2Error.cs` |

### CreateStreamSessionAdminShell

- **Server group**: `Secondary`
- **Auth**: `options.Sigv4Gameliftstreams`
- **Signature**: `CreateStreamSessionAdminShell(CreateStreamSessionAdminShellRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Identifier`, `StreamSessionIdentifier`
- **Returns**: `CreateStreamSessionAdminShellOutput`
- **Error**: `ApiException<CreateStreamSessionAdminShellError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetStreamSessionAccessNotReadyException([NotNullWhen(true)] out StreamSessionAccessNotReadyException? value)` [409] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateStreamSessionAdminShellRequest` | `src/AmazonGamelift/Requests/Operations/CreateStreamSessionAdminShellRequest.cs` |
| `CreateStreamSessionAdminShellOutput` | `src/AmazonGamelift/Models/CreateStreamSessionAdminShellOutput.cs` |
| `CreateStreamSessionAdminShellError` | `src/AmazonGamelift/Errors/CreateStreamSessionAdminShellError.cs` |
| `ValidationExceptionModel` | `src/AmazonGamelift/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonGamelift/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonGamelift/Models/ResourceNotFoundException.cs` |
| `StreamSessionAccessNotReadyException` | `src/AmazonGamelift/Models/StreamSessionAccessNotReadyException.cs` |
| `ThrottlingException` | `src/AmazonGamelift/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonGamelift/Models/InternalServerException.cs` |

### CreateStreamSessionConnection

- **Server group**: `Secondary`
- **Auth**: `options.Sigv4Gameliftstreams`
- **Signature**: `CreateStreamSessionConnection(CreateStreamSessionConnectionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Identifier`, `StreamSessionIdentifier`
- **Returns**: `CreateStreamSessionConnectionOutput`
- **Error**: `ApiException<CreateStreamSessionConnectionError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetGameliftstreamsConflictException([NotNullWhen(true)] out GameliftstreamsConflictException? value)` [409] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateStreamSessionConnectionRequest` | `src/AmazonGamelift/Requests/Operations/CreateStreamSessionConnectionRequest.cs` |
| `StreamgroupsStreamsessionsConnectionsRequest` | `src/AmazonGamelift/Models/StreamgroupsStreamsessionsConnectionsRequest.cs` |
| `CreateStreamSessionConnectionOutput` | `src/AmazonGamelift/Models/CreateStreamSessionConnectionOutput.cs` |
| `CreateStreamSessionConnectionError` | `src/AmazonGamelift/Errors/CreateStreamSessionConnectionError.cs` |
| `ValidationExceptionModel` | `src/AmazonGamelift/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonGamelift/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonGamelift/Models/ResourceNotFoundException.cs` |
| `GameliftstreamsConflictException` | `src/AmazonGamelift/Models/GameliftstreamsConflictException.cs` |
| `ThrottlingException` | `src/AmazonGamelift/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonGamelift/Models/InternalServerException.cs` |

### DescribeContainerGroupPortMappings

- **Auth**: `options.Sigv4`
- **Signature**: `DescribeContainerGroupPortMappings(DescribeContainerGroupPortMappingsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<DescribeContainerGroupPortMappingsError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeContainerGroupPortMappingsRequest` | `src/AmazonGamelift/Requests/Operations/DescribeContainerGroupPortMappingsRequest.cs` |
| `XAmzTargetDescribeContainerGroupPortMappings` | `src/AmazonGamelift/Models/Enums/XAmzTargetDescribeContainerGroupPortMappings.cs` |
| `DescribeContainerGroupPortMappingsError` | `src/AmazonGamelift/Errors/DescribeContainerGroupPortMappingsError.cs` |

### DescribeFleetDeployment

- **Auth**: `options.Sigv4`
- **Signature**: `DescribeFleetDeployment(DescribeFleetDeploymentRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<DescribeFleetDeploymentError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeFleetDeploymentRequest` | `src/AmazonGamelift/Requests/Operations/DescribeFleetDeploymentRequest.cs` |
| `XAmzTargetDescribeFleetDeployment` | `src/AmazonGamelift/Models/Enums/XAmzTargetDescribeFleetDeployment.cs` |
| `DescribeFleetDeploymentError` | `src/AmazonGamelift/Errors/DescribeFleetDeploymentError.cs` |

### DisassociateApplications

- **Server group**: `Secondary`
- **Auth**: `options.Sigv4Gameliftstreams`
- **Signature**: `DisassociateApplications(DisassociateApplicationsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Identifier`
- **Returns**: `DisassociateApplicationsOutput`
- **Error**: `ApiException<DisassociateApplicationsError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DisassociateApplicationsRequest` | `src/AmazonGamelift/Requests/Operations/DisassociateApplicationsRequest.cs` |
| `StreamgroupsDisassociationsRequest` | `src/AmazonGamelift/Models/StreamgroupsDisassociationsRequest.cs` |
| `DisassociateApplicationsOutput` | `src/AmazonGamelift/Models/DisassociateApplicationsOutput.cs` |
| `DisassociateApplicationsError` | `src/AmazonGamelift/Errors/DisassociateApplicationsError.cs` |
| `ValidationExceptionModel` | `src/AmazonGamelift/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonGamelift/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonGamelift/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonGamelift/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonGamelift/Models/InternalServerException.cs` |

### ExportStreamSessionFiles

- **Server group**: `Secondary`
- **Auth**: `options.Sigv4Gameliftstreams`
- **Signature**: `ExportStreamSessionFiles(ExportStreamSessionFilesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Identifier`, `StreamSessionIdentifier`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Error**: `ApiException<ExportStreamSessionFilesError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ExportStreamSessionFilesRequest` | `src/AmazonGamelift/Requests/Operations/ExportStreamSessionFilesRequest.cs` |
| `StreamgroupsStreamsessionsExportfilesRequest` | `src/AmazonGamelift/Models/StreamgroupsStreamsessionsExportfilesRequest.cs` |
| `ExportStreamSessionFilesError` | `src/AmazonGamelift/Errors/ExportStreamSessionFilesError.cs` |
| `ValidationExceptionModel` | `src/AmazonGamelift/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonGamelift/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonGamelift/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonGamelift/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonGamelift/Models/InternalServerException.cs` |

### GetPlayerConnectionDetails

- **Auth**: `options.Sigv4`
- **Signature**: `GetPlayerConnectionDetails(GetPlayerConnectionDetailsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<GetPlayerConnectionDetailsError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetPlayerConnectionDetailsRequest` | `src/AmazonGamelift/Requests/Operations/GetPlayerConnectionDetailsRequest.cs` |
| `XAmzTargetGetPlayerConnectionDetails` | `src/AmazonGamelift/Models/Enums/XAmzTargetGetPlayerConnectionDetails.cs` |
| `GetPlayerConnectionDetailsError` | `src/AmazonGamelift/Errors/GetPlayerConnectionDetailsError.cs` |

### ListApplicationShaderCaches

- **Server group**: `Secondary`
- **Auth**: `options.Sigv4Gameliftstreams`
- **Signature**: `ListApplicationShaderCaches(ListApplicationShaderCachesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Identifier`
- **Returns**: `ListApplicationShaderCachesOutput`
- **Error**: `ApiException<ListApplicationShaderCachesError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListApplicationShaderCachesRequest` | `src/AmazonGamelift/Requests/Operations/ListApplicationShaderCachesRequest.cs` |
| `ListApplicationShaderCachesOutput` | `src/AmazonGamelift/Models/ListApplicationShaderCachesOutput.cs` |
| `ListApplicationShaderCachesError` | `src/AmazonGamelift/Errors/ListApplicationShaderCachesError.cs` |
| `ValidationExceptionModel` | `src/AmazonGamelift/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonGamelift/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonGamelift/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonGamelift/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonGamelift/Models/InternalServerException.cs` |

### ListContainerGroupDefinitionVersions

- **Auth**: `options.Sigv4`
- **Signature**: `ListContainerGroupDefinitionVersions(ListContainerGroupDefinitionVersionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<ListContainerGroupDefinitionVersionsError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListContainerGroupDefinitionVersionsRequest` | `src/AmazonGamelift/Requests/Operations/ListContainerGroupDefinitionVersionsRequest.cs` |
| `XAmzTargetListContainerGroupDefinitionVersions` | `src/AmazonGamelift/Models/Enums/XAmzTargetListContainerGroupDefinitionVersions.cs` |
| `ListContainerGroupDefinitionVersionsError` | `src/AmazonGamelift/Errors/ListContainerGroupDefinitionVersionsError.cs` |

### ListFleetDeployments

- **Auth**: `options.Sigv4`
- **Signature**: `ListFleetDeployments(ListFleetDeploymentsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<ListFleetDeploymentsError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListFleetDeploymentsRequest` | `src/AmazonGamelift/Requests/Operations/ListFleetDeploymentsRequest.cs` |
| `XAmzTargetListFleetDeployments` | `src/AmazonGamelift/Models/Enums/XAmzTargetListFleetDeployments.cs` |
| `ListFleetDeploymentsError` | `src/AmazonGamelift/Errors/ListFleetDeploymentsError.cs` |

### RemoveStreamGroupLocations

- **Server group**: `Secondary`
- **Auth**: `options.Sigv4Gameliftstreams`
- **Signature**: `RemoveStreamGroupLocations(RemoveStreamGroupLocationsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Identifier`, `Locations`
- **Query params (wire ← C#)**: `locations` ← `Locations`
- **Returns**: `string`
- **Error**: `ApiException<RemoveStreamGroupLocationsError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `RemoveStreamGroupLocationsRequest` | `src/AmazonGamelift/Requests/Operations/RemoveStreamGroupLocationsRequest.cs` |
| `RemoveStreamGroupLocationsError` | `src/AmazonGamelift/Errors/RemoveStreamGroupLocationsError.cs` |
| `ValidationExceptionModel` | `src/AmazonGamelift/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonGamelift/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonGamelift/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonGamelift/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonGamelift/Models/InternalServerException.cs` |

### RequestUploadCredentials2

- **Auth**: `options.Sigv4`
- **Signature**: `RequestUploadCredentials2(RequestUploadCredentials2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<RequestUploadCredentials2Error>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `RequestUploadCredentials2Request` | `src/AmazonGamelift/Requests/Operations/RequestUploadCredentials2Request.cs` |
| `XAmzTargetRequestUploadCredentials` | `src/AmazonGamelift/Models/Enums/XAmzTargetRequestUploadCredentials.cs` |
| `RequestUploadCredentials2Error` | `src/AmazonGamelift/Errors/RequestUploadCredentials2Error.cs` |

### ResolveAlias2

- **Auth**: `options.Sigv4`
- **Signature**: `ResolveAlias2(ResolveAlias2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<ResolveAlias2Error>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ResolveAlias2Request` | `src/AmazonGamelift/Requests/Operations/ResolveAlias2Request.cs` |
| `XAmzTargetResolveAlias` | `src/AmazonGamelift/Models/Enums/XAmzTargetResolveAlias.cs` |
| `ResolveAlias2Error` | `src/AmazonGamelift/Errors/ResolveAlias2Error.cs` |

### ResumeGameServerGroup2

- **Auth**: `options.Sigv4`
- **Signature**: `ResumeGameServerGroup2(ResumeGameServerGroup2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<ResumeGameServerGroup2Error>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ResumeGameServerGroup2Request` | `src/AmazonGamelift/Requests/Operations/ResumeGameServerGroup2Request.cs` |
| `XAmzTargetResumeGameServerGroup` | `src/AmazonGamelift/Models/Enums/XAmzTargetResumeGameServerGroup.cs` |
| `ResumeGameServerGroup2Error` | `src/AmazonGamelift/Errors/ResumeGameServerGroup2Error.cs` |

### RevokeStreamUrl

- **Server group**: `Secondary`
- **Auth**: `options.Sigv4Gameliftstreams`
- **Signature**: `RevokeStreamUrl(RevokeStreamUrlRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Identifier`, `StreamUrlIdentifier`
- **Returns**: `string`
- **Error**: `ApiException<RevokeStreamUrlError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `RevokeStreamUrlRequest` | `src/AmazonGamelift/Requests/Operations/RevokeStreamUrlRequest.cs` |
| `StreamgroupsStreamurlsRevokeRequest` | `src/AmazonGamelift/Models/StreamgroupsStreamurlsRevokeRequest.cs` |
| `RevokeStreamUrlError` | `src/AmazonGamelift/Errors/RevokeStreamUrlError.cs` |
| `ValidationExceptionModel` | `src/AmazonGamelift/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonGamelift/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonGamelift/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonGamelift/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonGamelift/Models/InternalServerException.cs` |

### SuspendGameServerGroup2

- **Auth**: `options.Sigv4`
- **Signature**: `SuspendGameServerGroup2(SuspendGameServerGroup2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<SuspendGameServerGroup2Error>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `SuspendGameServerGroup2Request` | `src/AmazonGamelift/Requests/Operations/SuspendGameServerGroup2Request.cs` |
| `XAmzTargetSuspendGameServerGroup` | `src/AmazonGamelift/Models/Enums/XAmzTargetSuspendGameServerGroup.cs` |
| `SuspendGameServerGroup2Error` | `src/AmazonGamelift/Errors/SuspendGameServerGroup2Error.cs` |

### TerminateGameSession

- **Auth**: `options.Sigv4`
- **Signature**: `TerminateGameSession(TerminateGameSessionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<TerminateGameSessionError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `TerminateGameSessionRequest` | `src/AmazonGamelift/Requests/Operations/TerminateGameSessionRequest.cs` |
| `XAmzTargetTerminateGameSession` | `src/AmazonGamelift/Models/Enums/XAmzTargetTerminateGameSession.cs` |
| `TerminateGameSessionError` | `src/AmazonGamelift/Errors/TerminateGameSessionError.cs` |

