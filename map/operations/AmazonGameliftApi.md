<!-- Generated file — do not edit; regenerated with the SDK. -->

# AmazonGameliftApi — operations

Accessor: `client.AmazonGameliftApi` · Source: `src/AmazonGamelift/Api/AmazonGameliftApi.cs` · 107 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### AcceptMatch

- **Auth**: `options.Sigv4`
- **Signature**: `AcceptMatch(AcceptMatchRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<AcceptMatchError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `AcceptMatchRequest` | `src/AmazonGamelift/Requests/AmazonGameliftApi/AcceptMatchRequest.cs` |
| `XAmzTarget` | `src/AmazonGamelift/Models/Enums/XAmzTarget.cs` |
| `AcceptMatchError` | `src/AmazonGamelift/Errors/AcceptMatchError.cs` |

### ClaimGameServer

- **Auth**: `options.Sigv4`
- **Signature**: `ClaimGameServer(ClaimGameServerRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<ClaimGameServerError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ClaimGameServerRequest` | `src/AmazonGamelift/Requests/AmazonGameliftApi/ClaimGameServerRequest.cs` |
| `XAmzTargetClaimGameServer` | `src/AmazonGamelift/Models/Enums/XAmzTargetClaimGameServer.cs` |
| `ClaimGameServerError` | `src/AmazonGamelift/Errors/ClaimGameServerError.cs` |

### CreateAlias

- **Auth**: `options.Sigv4`
- **Signature**: `CreateAlias(CreateAliasRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<CreateAliasError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateAliasRequest` | `src/AmazonGamelift/Requests/AmazonGameliftApi/CreateAliasRequest.cs` |
| `XAmzTargetCreateAlias` | `src/AmazonGamelift/Models/Enums/XAmzTargetCreateAlias.cs` |
| `CreateAliasError` | `src/AmazonGamelift/Errors/CreateAliasError.cs` |

### CreateBuild

- **Auth**: `options.Sigv4`
- **Signature**: `CreateBuild(CreateBuildRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<CreateBuildError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateBuildRequest` | `src/AmazonGamelift/Requests/AmazonGameliftApi/CreateBuildRequest.cs` |
| `XAmzTargetCreateBuild` | `src/AmazonGamelift/Models/Enums/XAmzTargetCreateBuild.cs` |
| `CreateBuildError` | `src/AmazonGamelift/Errors/CreateBuildError.cs` |

### CreateFleet

- **Auth**: `options.Sigv4`
- **Signature**: `CreateFleet(CreateFleetRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<CreateFleetError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateFleetRequest` | `src/AmazonGamelift/Requests/AmazonGameliftApi/CreateFleetRequest.cs` |
| `XAmzTargetCreateFleet` | `src/AmazonGamelift/Models/Enums/XAmzTargetCreateFleet.cs` |
| `CreateFleetError` | `src/AmazonGamelift/Errors/CreateFleetError.cs` |

### CreateFleetLocations

- **Auth**: `options.Sigv4`
- **Signature**: `CreateFleetLocations(CreateFleetLocationsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<CreateFleetLocationsError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateFleetLocationsRequest` | `src/AmazonGamelift/Requests/AmazonGameliftApi/CreateFleetLocationsRequest.cs` |
| `XAmzTargetCreateFleetLocations` | `src/AmazonGamelift/Models/Enums/XAmzTargetCreateFleetLocations.cs` |
| `CreateFleetLocationsError` | `src/AmazonGamelift/Errors/CreateFleetLocationsError.cs` |

### CreateGameServerGroup

- **Auth**: `options.Sigv4`
- **Signature**: `CreateGameServerGroup(CreateGameServerGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<CreateGameServerGroupError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateGameServerGroupRequest` | `src/AmazonGamelift/Requests/AmazonGameliftApi/CreateGameServerGroupRequest.cs` |
| `XAmzTargetCreateGameServerGroup` | `src/AmazonGamelift/Models/Enums/XAmzTargetCreateGameServerGroup.cs` |
| `CreateGameServerGroupError` | `src/AmazonGamelift/Errors/CreateGameServerGroupError.cs` |

### CreateGameSession

- **Auth**: `options.Sigv4`
- **Signature**: `CreateGameSession(CreateGameSessionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<CreateGameSessionError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateGameSessionRequest` | `src/AmazonGamelift/Requests/AmazonGameliftApi/CreateGameSessionRequest.cs` |
| `XAmzTargetCreateGameSession` | `src/AmazonGamelift/Models/Enums/XAmzTargetCreateGameSession.cs` |
| `CreateGameSessionError` | `src/AmazonGamelift/Errors/CreateGameSessionError.cs` |

### CreateGameSessionQueue

- **Auth**: `options.Sigv4`
- **Signature**: `CreateGameSessionQueue(CreateGameSessionQueueRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<CreateGameSessionQueueError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateGameSessionQueueRequest` | `src/AmazonGamelift/Requests/AmazonGameliftApi/CreateGameSessionQueueRequest.cs` |
| `XAmzTargetCreateGameSessionQueue` | `src/AmazonGamelift/Models/Enums/XAmzTargetCreateGameSessionQueue.cs` |
| `CreateGameSessionQueueError` | `src/AmazonGamelift/Errors/CreateGameSessionQueueError.cs` |

### CreateLocation

- **Auth**: `options.Sigv4`
- **Signature**: `CreateLocation(CreateLocationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<CreateLocationError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateLocationRequest` | `src/AmazonGamelift/Requests/AmazonGameliftApi/CreateLocationRequest.cs` |
| `XAmzTargetCreateLocation` | `src/AmazonGamelift/Models/Enums/XAmzTargetCreateLocation.cs` |
| `CreateLocationError` | `src/AmazonGamelift/Errors/CreateLocationError.cs` |

### CreateMatchmakingConfiguration

- **Auth**: `options.Sigv4`
- **Signature**: `CreateMatchmakingConfiguration(CreateMatchmakingConfigurationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<CreateMatchmakingConfigurationError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateMatchmakingConfigurationRequest` | `src/AmazonGamelift/Requests/AmazonGameliftApi/CreateMatchmakingConfigurationRequest.cs` |
| `XAmzTargetCreateMatchmakingConfiguration` | `src/AmazonGamelift/Models/Enums/XAmzTargetCreateMatchmakingConfiguration.cs` |
| `CreateMatchmakingConfigurationError` | `src/AmazonGamelift/Errors/CreateMatchmakingConfigurationError.cs` |

### CreateMatchmakingRuleSet

- **Auth**: `options.Sigv4`
- **Signature**: `CreateMatchmakingRuleSet(CreateMatchmakingRuleSetRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<CreateMatchmakingRuleSetError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateMatchmakingRuleSetRequest` | `src/AmazonGamelift/Requests/AmazonGameliftApi/CreateMatchmakingRuleSetRequest.cs` |
| `XAmzTargetCreateMatchmakingRuleSet` | `src/AmazonGamelift/Models/Enums/XAmzTargetCreateMatchmakingRuleSet.cs` |
| `CreateMatchmakingRuleSetError` | `src/AmazonGamelift/Errors/CreateMatchmakingRuleSetError.cs` |

### CreatePlayerSession

- **Auth**: `options.Sigv4`
- **Signature**: `CreatePlayerSession(CreatePlayerSessionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<CreatePlayerSessionError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreatePlayerSessionRequest` | `src/AmazonGamelift/Requests/AmazonGameliftApi/CreatePlayerSessionRequest.cs` |
| `XAmzTargetCreatePlayerSession` | `src/AmazonGamelift/Models/Enums/XAmzTargetCreatePlayerSession.cs` |
| `CreatePlayerSessionError` | `src/AmazonGamelift/Errors/CreatePlayerSessionError.cs` |

### CreatePlayerSessions

- **Auth**: `options.Sigv4`
- **Signature**: `CreatePlayerSessions(CreatePlayerSessionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<CreatePlayerSessionsError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreatePlayerSessionsRequest` | `src/AmazonGamelift/Requests/AmazonGameliftApi/CreatePlayerSessionsRequest.cs` |
| `XAmzTargetCreatePlayerSessions` | `src/AmazonGamelift/Models/Enums/XAmzTargetCreatePlayerSessions.cs` |
| `CreatePlayerSessionsError` | `src/AmazonGamelift/Errors/CreatePlayerSessionsError.cs` |

### CreateScript

- **Auth**: `options.Sigv4`
- **Signature**: `CreateScript(CreateScriptRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<CreateScriptError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateScriptRequest` | `src/AmazonGamelift/Requests/AmazonGameliftApi/CreateScriptRequest.cs` |
| `XAmzTargetCreateScript` | `src/AmazonGamelift/Models/Enums/XAmzTargetCreateScript.cs` |
| `CreateScriptError` | `src/AmazonGamelift/Errors/CreateScriptError.cs` |

### CreateVpcPeeringAuthorization

- **Auth**: `options.Sigv4`
- **Signature**: `CreateVpcPeeringAuthorization(CreateVpcPeeringAuthorizationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<CreateVpcPeeringAuthorizationError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateVpcPeeringAuthorizationRequest` | `src/AmazonGamelift/Requests/AmazonGameliftApi/CreateVpcPeeringAuthorizationRequest.cs` |
| `XAmzTargetCreateVpcPeeringAuthorization` | `src/AmazonGamelift/Models/Enums/XAmzTargetCreateVpcPeeringAuthorization.cs` |
| `CreateVpcPeeringAuthorizationError` | `src/AmazonGamelift/Errors/CreateVpcPeeringAuthorizationError.cs` |

### CreateVpcPeeringConnection

- **Auth**: `options.Sigv4`
- **Signature**: `CreateVpcPeeringConnection(CreateVpcPeeringConnectionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<CreateVpcPeeringConnectionError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateVpcPeeringConnectionRequest` | `src/AmazonGamelift/Requests/AmazonGameliftApi/CreateVpcPeeringConnectionRequest.cs` |
| `XAmzTargetCreateVpcPeeringConnection` | `src/AmazonGamelift/Models/Enums/XAmzTargetCreateVpcPeeringConnection.cs` |
| `CreateVpcPeeringConnectionError` | `src/AmazonGamelift/Errors/CreateVpcPeeringConnectionError.cs` |

### DeleteAlias

- **Auth**: `options.Sigv4`
- **Signature**: `DeleteAlias(DeleteAliasRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<DeleteAliasError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteAliasRequest` | `src/AmazonGamelift/Requests/AmazonGameliftApi/DeleteAliasRequest.cs` |
| `XAmzTargetDeleteAlias` | `src/AmazonGamelift/Models/Enums/XAmzTargetDeleteAlias.cs` |
| `DeleteAliasError` | `src/AmazonGamelift/Errors/DeleteAliasError.cs` |

### DeleteBuild

- **Auth**: `options.Sigv4`
- **Signature**: `DeleteBuild(DeleteBuildRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<DeleteBuildError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteBuildRequest` | `src/AmazonGamelift/Requests/AmazonGameliftApi/DeleteBuildRequest.cs` |
| `XAmzTargetDeleteBuild` | `src/AmazonGamelift/Models/Enums/XAmzTargetDeleteBuild.cs` |
| `DeleteBuildError` | `src/AmazonGamelift/Errors/DeleteBuildError.cs` |

### DeleteFleet

- **Auth**: `options.Sigv4`
- **Signature**: `DeleteFleet(DeleteFleetRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<DeleteFleetError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteFleetRequest` | `src/AmazonGamelift/Requests/AmazonGameliftApi/DeleteFleetRequest.cs` |
| `XAmzTargetDeleteFleet` | `src/AmazonGamelift/Models/Enums/XAmzTargetDeleteFleet.cs` |
| `DeleteFleetError` | `src/AmazonGamelift/Errors/DeleteFleetError.cs` |

### DeleteFleetLocations

- **Auth**: `options.Sigv4`
- **Signature**: `DeleteFleetLocations(DeleteFleetLocationsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<DeleteFleetLocationsError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteFleetLocationsRequest` | `src/AmazonGamelift/Requests/AmazonGameliftApi/DeleteFleetLocationsRequest.cs` |
| `XAmzTargetDeleteFleetLocations` | `src/AmazonGamelift/Models/Enums/XAmzTargetDeleteFleetLocations.cs` |
| `DeleteFleetLocationsError` | `src/AmazonGamelift/Errors/DeleteFleetLocationsError.cs` |

### DeleteGameServerGroup

- **Auth**: `options.Sigv4`
- **Signature**: `DeleteGameServerGroup(DeleteGameServerGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<DeleteGameServerGroupError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteGameServerGroupRequest` | `src/AmazonGamelift/Requests/AmazonGameliftApi/DeleteGameServerGroupRequest.cs` |
| `XAmzTargetDeleteGameServerGroup` | `src/AmazonGamelift/Models/Enums/XAmzTargetDeleteGameServerGroup.cs` |
| `DeleteGameServerGroupError` | `src/AmazonGamelift/Errors/DeleteGameServerGroupError.cs` |

### DeleteGameSessionQueue

- **Auth**: `options.Sigv4`
- **Signature**: `DeleteGameSessionQueue(DeleteGameSessionQueueRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<DeleteGameSessionQueueError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteGameSessionQueueRequest` | `src/AmazonGamelift/Requests/AmazonGameliftApi/DeleteGameSessionQueueRequest.cs` |
| `XAmzTargetDeleteGameSessionQueue` | `src/AmazonGamelift/Models/Enums/XAmzTargetDeleteGameSessionQueue.cs` |
| `DeleteGameSessionQueueError` | `src/AmazonGamelift/Errors/DeleteGameSessionQueueError.cs` |

### DeleteLocation

- **Auth**: `options.Sigv4`
- **Signature**: `DeleteLocation(DeleteLocationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<DeleteLocationError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteLocationRequest` | `src/AmazonGamelift/Requests/AmazonGameliftApi/DeleteLocationRequest.cs` |
| `XAmzTargetDeleteLocation` | `src/AmazonGamelift/Models/Enums/XAmzTargetDeleteLocation.cs` |
| `DeleteLocationError` | `src/AmazonGamelift/Errors/DeleteLocationError.cs` |

### DeleteMatchmakingConfiguration

- **Auth**: `options.Sigv4`
- **Signature**: `DeleteMatchmakingConfiguration(DeleteMatchmakingConfigurationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<DeleteMatchmakingConfigurationError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteMatchmakingConfigurationRequest` | `src/AmazonGamelift/Requests/AmazonGameliftApi/DeleteMatchmakingConfigurationRequest.cs` |
| `XAmzTargetDeleteMatchmakingConfiguration` | `src/AmazonGamelift/Models/Enums/XAmzTargetDeleteMatchmakingConfiguration.cs` |
| `DeleteMatchmakingConfigurationError` | `src/AmazonGamelift/Errors/DeleteMatchmakingConfigurationError.cs` |

### DeleteMatchmakingRuleSet

- **Auth**: `options.Sigv4`
- **Signature**: `DeleteMatchmakingRuleSet(DeleteMatchmakingRuleSetRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<DeleteMatchmakingRuleSetError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteMatchmakingRuleSetRequest` | `src/AmazonGamelift/Requests/AmazonGameliftApi/DeleteMatchmakingRuleSetRequest.cs` |
| `XAmzTargetDeleteMatchmakingRuleSet` | `src/AmazonGamelift/Models/Enums/XAmzTargetDeleteMatchmakingRuleSet.cs` |
| `DeleteMatchmakingRuleSetError` | `src/AmazonGamelift/Errors/DeleteMatchmakingRuleSetError.cs` |

### DeleteScalingPolicy

- **Auth**: `options.Sigv4`
- **Signature**: `DeleteScalingPolicy(DeleteScalingPolicyRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<DeleteScalingPolicyError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteScalingPolicyRequest` | `src/AmazonGamelift/Requests/AmazonGameliftApi/DeleteScalingPolicyRequest.cs` |
| `XAmzTargetDeleteScalingPolicy` | `src/AmazonGamelift/Models/Enums/XAmzTargetDeleteScalingPolicy.cs` |
| `DeleteScalingPolicyError` | `src/AmazonGamelift/Errors/DeleteScalingPolicyError.cs` |

### DeleteScript

- **Auth**: `options.Sigv4`
- **Signature**: `DeleteScript(DeleteScriptRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<DeleteScriptError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteScriptRequest` | `src/AmazonGamelift/Requests/AmazonGameliftApi/DeleteScriptRequest.cs` |
| `XAmzTargetDeleteScript` | `src/AmazonGamelift/Models/Enums/XAmzTargetDeleteScript.cs` |
| `DeleteScriptError` | `src/AmazonGamelift/Errors/DeleteScriptError.cs` |

### DeleteVpcPeeringAuthorization

- **Auth**: `options.Sigv4`
- **Signature**: `DeleteVpcPeeringAuthorization(DeleteVpcPeeringAuthorizationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<DeleteVpcPeeringAuthorizationError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteVpcPeeringAuthorizationRequest` | `src/AmazonGamelift/Requests/AmazonGameliftApi/DeleteVpcPeeringAuthorizationRequest.cs` |
| `XAmzTargetDeleteVpcPeeringAuthorization` | `src/AmazonGamelift/Models/Enums/XAmzTargetDeleteVpcPeeringAuthorization.cs` |
| `DeleteVpcPeeringAuthorizationError` | `src/AmazonGamelift/Errors/DeleteVpcPeeringAuthorizationError.cs` |

### DeleteVpcPeeringConnection

- **Auth**: `options.Sigv4`
- **Signature**: `DeleteVpcPeeringConnection(DeleteVpcPeeringConnectionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<DeleteVpcPeeringConnectionError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteVpcPeeringConnectionRequest` | `src/AmazonGamelift/Requests/AmazonGameliftApi/DeleteVpcPeeringConnectionRequest.cs` |
| `XAmzTargetDeleteVpcPeeringConnection` | `src/AmazonGamelift/Models/Enums/XAmzTargetDeleteVpcPeeringConnection.cs` |
| `DeleteVpcPeeringConnectionError` | `src/AmazonGamelift/Errors/DeleteVpcPeeringConnectionError.cs` |

### DeregisterCompute

- **Auth**: `options.Sigv4`
- **Signature**: `DeregisterCompute(DeregisterComputeRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<DeregisterComputeError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeregisterComputeRequest` | `src/AmazonGamelift/Requests/AmazonGameliftApi/DeregisterComputeRequest.cs` |
| `XAmzTargetDeregisterCompute` | `src/AmazonGamelift/Models/Enums/XAmzTargetDeregisterCompute.cs` |
| `DeregisterComputeError` | `src/AmazonGamelift/Errors/DeregisterComputeError.cs` |

### DeregisterGameServer

- **Auth**: `options.Sigv4`
- **Signature**: `DeregisterGameServer(DeregisterGameServerRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<DeregisterGameServerError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeregisterGameServerRequest` | `src/AmazonGamelift/Requests/AmazonGameliftApi/DeregisterGameServerRequest.cs` |
| `XAmzTargetDeregisterGameServer` | `src/AmazonGamelift/Models/Enums/XAmzTargetDeregisterGameServer.cs` |
| `DeregisterGameServerError` | `src/AmazonGamelift/Errors/DeregisterGameServerError.cs` |

### DescribeAlias

- **Auth**: `options.Sigv4`
- **Signature**: `DescribeAlias(DescribeAliasRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<DescribeAliasError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeAliasRequest` | `src/AmazonGamelift/Requests/AmazonGameliftApi/DescribeAliasRequest.cs` |
| `XAmzTargetDescribeAlias` | `src/AmazonGamelift/Models/Enums/XAmzTargetDescribeAlias.cs` |
| `DescribeAliasError` | `src/AmazonGamelift/Errors/DescribeAliasError.cs` |

### DescribeBuild

- **Auth**: `options.Sigv4`
- **Signature**: `DescribeBuild(DescribeBuildRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<DescribeBuildError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeBuildRequest` | `src/AmazonGamelift/Requests/AmazonGameliftApi/DescribeBuildRequest.cs` |
| `XAmzTargetDescribeBuild` | `src/AmazonGamelift/Models/Enums/XAmzTargetDescribeBuild.cs` |
| `DescribeBuildError` | `src/AmazonGamelift/Errors/DescribeBuildError.cs` |

### DescribeCompute

- **Auth**: `options.Sigv4`
- **Signature**: `DescribeCompute(DescribeComputeRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<DescribeComputeError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeComputeRequest` | `src/AmazonGamelift/Requests/AmazonGameliftApi/DescribeComputeRequest.cs` |
| `XAmzTargetDescribeCompute` | `src/AmazonGamelift/Models/Enums/XAmzTargetDescribeCompute.cs` |
| `DescribeComputeError` | `src/AmazonGamelift/Errors/DescribeComputeError.cs` |

### DescribeEc2InstanceLimits

- **Auth**: `options.Sigv4`
- **Signature**: `DescribeEc2InstanceLimits(DescribeEc2InstanceLimitsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<DescribeEc2InstanceLimitsError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeEc2InstanceLimitsRequest` | `src/AmazonGamelift/Requests/AmazonGameliftApi/DescribeEc2InstanceLimitsRequest.cs` |
| `XAmzTargetDescribeEc2InstanceLimits` | `src/AmazonGamelift/Models/Enums/XAmzTargetDescribeEc2InstanceLimits.cs` |
| `DescribeEc2InstanceLimitsError` | `src/AmazonGamelift/Errors/DescribeEc2InstanceLimitsError.cs` |

### DescribeFleetAttributes

- **Auth**: `options.Sigv4`
- **Signature**: `DescribeFleetAttributes(DescribeFleetAttributesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<DescribeFleetAttributesError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeFleetAttributesRequest` | `src/AmazonGamelift/Requests/AmazonGameliftApi/DescribeFleetAttributesRequest.cs` |
| `XAmzTargetDescribeFleetAttributes` | `src/AmazonGamelift/Models/Enums/XAmzTargetDescribeFleetAttributes.cs` |
| `DescribeFleetAttributesError` | `src/AmazonGamelift/Errors/DescribeFleetAttributesError.cs` |

### DescribeFleetCapacity

- **Auth**: `options.Sigv4`
- **Signature**: `DescribeFleetCapacity(DescribeFleetCapacityRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<DescribeFleetCapacityError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeFleetCapacityRequest` | `src/AmazonGamelift/Requests/AmazonGameliftApi/DescribeFleetCapacityRequest.cs` |
| `XAmzTargetDescribeFleetCapacity` | `src/AmazonGamelift/Models/Enums/XAmzTargetDescribeFleetCapacity.cs` |
| `DescribeFleetCapacityError` | `src/AmazonGamelift/Errors/DescribeFleetCapacityError.cs` |

### DescribeFleetEvents

- **Auth**: `options.Sigv4`
- **Signature**: `DescribeFleetEvents(DescribeFleetEventsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<DescribeFleetEventsError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeFleetEventsRequest` | `src/AmazonGamelift/Requests/AmazonGameliftApi/DescribeFleetEventsRequest.cs` |
| `XAmzTargetDescribeFleetEvents` | `src/AmazonGamelift/Models/Enums/XAmzTargetDescribeFleetEvents.cs` |
| `DescribeFleetEventsError` | `src/AmazonGamelift/Errors/DescribeFleetEventsError.cs` |

### DescribeFleetLocationAttributes

- **Auth**: `options.Sigv4`
- **Signature**: `DescribeFleetLocationAttributes(DescribeFleetLocationAttributesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<DescribeFleetLocationAttributesError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeFleetLocationAttributesRequest` | `src/AmazonGamelift/Requests/AmazonGameliftApi/DescribeFleetLocationAttributesRequest.cs` |
| `XAmzTargetDescribeFleetLocationAttributes` | `src/AmazonGamelift/Models/Enums/XAmzTargetDescribeFleetLocationAttributes.cs` |
| `DescribeFleetLocationAttributesError` | `src/AmazonGamelift/Errors/DescribeFleetLocationAttributesError.cs` |

### DescribeFleetLocationCapacity

- **Auth**: `options.Sigv4`
- **Signature**: `DescribeFleetLocationCapacity(DescribeFleetLocationCapacityRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<DescribeFleetLocationCapacityError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeFleetLocationCapacityRequest` | `src/AmazonGamelift/Requests/AmazonGameliftApi/DescribeFleetLocationCapacityRequest.cs` |
| `XAmzTargetDescribeFleetLocationCapacity` | `src/AmazonGamelift/Models/Enums/XAmzTargetDescribeFleetLocationCapacity.cs` |
| `DescribeFleetLocationCapacityError` | `src/AmazonGamelift/Errors/DescribeFleetLocationCapacityError.cs` |

### DescribeFleetLocationUtilization

- **Auth**: `options.Sigv4`
- **Signature**: `DescribeFleetLocationUtilization(DescribeFleetLocationUtilizationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<DescribeFleetLocationUtilizationError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeFleetLocationUtilizationRequest` | `src/AmazonGamelift/Requests/AmazonGameliftApi/DescribeFleetLocationUtilizationRequest.cs` |
| `XAmzTargetDescribeFleetLocationUtilization` | `src/AmazonGamelift/Models/Enums/XAmzTargetDescribeFleetLocationUtilization.cs` |
| `DescribeFleetLocationUtilizationError` | `src/AmazonGamelift/Errors/DescribeFleetLocationUtilizationError.cs` |

### DescribeFleetPortSettings

- **Auth**: `options.Sigv4`
- **Signature**: `DescribeFleetPortSettings(DescribeFleetPortSettingsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<DescribeFleetPortSettingsError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeFleetPortSettingsRequest` | `src/AmazonGamelift/Requests/AmazonGameliftApi/DescribeFleetPortSettingsRequest.cs` |
| `XAmzTargetDescribeFleetPortSettings` | `src/AmazonGamelift/Models/Enums/XAmzTargetDescribeFleetPortSettings.cs` |
| `DescribeFleetPortSettingsError` | `src/AmazonGamelift/Errors/DescribeFleetPortSettingsError.cs` |

### DescribeFleetUtilization

- **Auth**: `options.Sigv4`
- **Signature**: `DescribeFleetUtilization(DescribeFleetUtilizationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<DescribeFleetUtilizationError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeFleetUtilizationRequest` | `src/AmazonGamelift/Requests/AmazonGameliftApi/DescribeFleetUtilizationRequest.cs` |
| `XAmzTargetDescribeFleetUtilization` | `src/AmazonGamelift/Models/Enums/XAmzTargetDescribeFleetUtilization.cs` |
| `DescribeFleetUtilizationError` | `src/AmazonGamelift/Errors/DescribeFleetUtilizationError.cs` |

### DescribeGameServer

- **Auth**: `options.Sigv4`
- **Signature**: `DescribeGameServer(DescribeGameServerRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<DescribeGameServerError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeGameServerRequest` | `src/AmazonGamelift/Requests/AmazonGameliftApi/DescribeGameServerRequest.cs` |
| `XAmzTargetDescribeGameServer` | `src/AmazonGamelift/Models/Enums/XAmzTargetDescribeGameServer.cs` |
| `DescribeGameServerError` | `src/AmazonGamelift/Errors/DescribeGameServerError.cs` |

### DescribeGameServerGroup

- **Auth**: `options.Sigv4`
- **Signature**: `DescribeGameServerGroup(DescribeGameServerGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<DescribeGameServerGroupError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeGameServerGroupRequest` | `src/AmazonGamelift/Requests/AmazonGameliftApi/DescribeGameServerGroupRequest.cs` |
| `XAmzTargetDescribeGameServerGroup` | `src/AmazonGamelift/Models/Enums/XAmzTargetDescribeGameServerGroup.cs` |
| `DescribeGameServerGroupError` | `src/AmazonGamelift/Errors/DescribeGameServerGroupError.cs` |

### DescribeGameServerInstances

- **Auth**: `options.Sigv4`
- **Signature**: `DescribeGameServerInstances(DescribeGameServerInstancesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<DescribeGameServerInstancesError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeGameServerInstancesRequest` | `src/AmazonGamelift/Requests/AmazonGameliftApi/DescribeGameServerInstancesRequest.cs` |
| `XAmzTargetDescribeGameServerInstances` | `src/AmazonGamelift/Models/Enums/XAmzTargetDescribeGameServerInstances.cs` |
| `DescribeGameServerInstancesError` | `src/AmazonGamelift/Errors/DescribeGameServerInstancesError.cs` |

### DescribeGameSessionDetails

- **Auth**: `options.Sigv4`
- **Signature**: `DescribeGameSessionDetails(DescribeGameSessionDetailsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<DescribeGameSessionDetailsError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeGameSessionDetailsRequest` | `src/AmazonGamelift/Requests/AmazonGameliftApi/DescribeGameSessionDetailsRequest.cs` |
| `XAmzTargetDescribeGameSessionDetails` | `src/AmazonGamelift/Models/Enums/XAmzTargetDescribeGameSessionDetails.cs` |
| `DescribeGameSessionDetailsError` | `src/AmazonGamelift/Errors/DescribeGameSessionDetailsError.cs` |

### DescribeGameSessionPlacement

- **Auth**: `options.Sigv4`
- **Signature**: `DescribeGameSessionPlacement(DescribeGameSessionPlacementRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<DescribeGameSessionPlacementError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeGameSessionPlacementRequest` | `src/AmazonGamelift/Requests/AmazonGameliftApi/DescribeGameSessionPlacementRequest.cs` |
| `XAmzTargetDescribeGameSessionPlacement` | `src/AmazonGamelift/Models/Enums/XAmzTargetDescribeGameSessionPlacement.cs` |
| `DescribeGameSessionPlacementError` | `src/AmazonGamelift/Errors/DescribeGameSessionPlacementError.cs` |

### DescribeGameSessionQueues

- **Auth**: `options.Sigv4`
- **Signature**: `DescribeGameSessionQueues(DescribeGameSessionQueuesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<DescribeGameSessionQueuesError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeGameSessionQueuesRequest` | `src/AmazonGamelift/Requests/AmazonGameliftApi/DescribeGameSessionQueuesRequest.cs` |
| `XAmzTargetDescribeGameSessionQueues` | `src/AmazonGamelift/Models/Enums/XAmzTargetDescribeGameSessionQueues.cs` |
| `DescribeGameSessionQueuesError` | `src/AmazonGamelift/Errors/DescribeGameSessionQueuesError.cs` |

### DescribeGameSessions

- **Auth**: `options.Sigv4`
- **Signature**: `DescribeGameSessions(DescribeGameSessionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<DescribeGameSessionsError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeGameSessionsRequest` | `src/AmazonGamelift/Requests/AmazonGameliftApi/DescribeGameSessionsRequest.cs` |
| `XAmzTargetDescribeGameSessions` | `src/AmazonGamelift/Models/Enums/XAmzTargetDescribeGameSessions.cs` |
| `DescribeGameSessionsError` | `src/AmazonGamelift/Errors/DescribeGameSessionsError.cs` |

### DescribeInstances

- **Auth**: `options.Sigv4`
- **Signature**: `DescribeInstances(DescribeInstancesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<DescribeInstancesError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeInstancesRequest` | `src/AmazonGamelift/Requests/AmazonGameliftApi/DescribeInstancesRequest.cs` |
| `XAmzTargetDescribeInstances` | `src/AmazonGamelift/Models/Enums/XAmzTargetDescribeInstances.cs` |
| `DescribeInstancesError` | `src/AmazonGamelift/Errors/DescribeInstancesError.cs` |

### DescribeMatchmaking

- **Auth**: `options.Sigv4`
- **Signature**: `DescribeMatchmaking(DescribeMatchmakingRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<DescribeMatchmakingError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeMatchmakingRequest` | `src/AmazonGamelift/Requests/AmazonGameliftApi/DescribeMatchmakingRequest.cs` |
| `XAmzTargetDescribeMatchmaking` | `src/AmazonGamelift/Models/Enums/XAmzTargetDescribeMatchmaking.cs` |
| `DescribeMatchmakingError` | `src/AmazonGamelift/Errors/DescribeMatchmakingError.cs` |

### DescribeMatchmakingConfigurations

- **Auth**: `options.Sigv4`
- **Signature**: `DescribeMatchmakingConfigurations(DescribeMatchmakingConfigurationsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<DescribeMatchmakingConfigurationsError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeMatchmakingConfigurationsRequest` | `src/AmazonGamelift/Requests/AmazonGameliftApi/DescribeMatchmakingConfigurationsRequest.cs` |
| `XAmzTargetDescribeMatchmakingConfigurations` | `src/AmazonGamelift/Models/Enums/XAmzTargetDescribeMatchmakingConfigurations.cs` |
| `DescribeMatchmakingConfigurationsError` | `src/AmazonGamelift/Errors/DescribeMatchmakingConfigurationsError.cs` |

### DescribeMatchmakingRuleSets

- **Auth**: `options.Sigv4`
- **Signature**: `DescribeMatchmakingRuleSets(DescribeMatchmakingRuleSetsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<DescribeMatchmakingRuleSetsError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeMatchmakingRuleSetsRequest` | `src/AmazonGamelift/Requests/AmazonGameliftApi/DescribeMatchmakingRuleSetsRequest.cs` |
| `XAmzTargetDescribeMatchmakingRuleSets` | `src/AmazonGamelift/Models/Enums/XAmzTargetDescribeMatchmakingRuleSets.cs` |
| `DescribeMatchmakingRuleSetsError` | `src/AmazonGamelift/Errors/DescribeMatchmakingRuleSetsError.cs` |

### DescribePlayerSessions

- **Auth**: `options.Sigv4`
- **Signature**: `DescribePlayerSessions(DescribePlayerSessionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<DescribePlayerSessionsError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribePlayerSessionsRequest` | `src/AmazonGamelift/Requests/AmazonGameliftApi/DescribePlayerSessionsRequest.cs` |
| `XAmzTargetDescribePlayerSessions` | `src/AmazonGamelift/Models/Enums/XAmzTargetDescribePlayerSessions.cs` |
| `DescribePlayerSessionsError` | `src/AmazonGamelift/Errors/DescribePlayerSessionsError.cs` |

### DescribeRuntimeConfiguration

- **Auth**: `options.Sigv4`
- **Signature**: `DescribeRuntimeConfiguration(DescribeRuntimeConfigurationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<DescribeRuntimeConfigurationError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeRuntimeConfigurationRequest` | `src/AmazonGamelift/Requests/AmazonGameliftApi/DescribeRuntimeConfigurationRequest.cs` |
| `XAmzTargetDescribeRuntimeConfiguration` | `src/AmazonGamelift/Models/Enums/XAmzTargetDescribeRuntimeConfiguration.cs` |
| `DescribeRuntimeConfigurationError` | `src/AmazonGamelift/Errors/DescribeRuntimeConfigurationError.cs` |

### DescribeScalingPolicies

- **Auth**: `options.Sigv4`
- **Signature**: `DescribeScalingPolicies(DescribeScalingPoliciesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<DescribeScalingPoliciesError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeScalingPoliciesRequest` | `src/AmazonGamelift/Requests/AmazonGameliftApi/DescribeScalingPoliciesRequest.cs` |
| `XAmzTargetDescribeScalingPolicies` | `src/AmazonGamelift/Models/Enums/XAmzTargetDescribeScalingPolicies.cs` |
| `DescribeScalingPoliciesError` | `src/AmazonGamelift/Errors/DescribeScalingPoliciesError.cs` |

### DescribeScript

- **Auth**: `options.Sigv4`
- **Signature**: `DescribeScript(DescribeScriptRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<DescribeScriptError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeScriptRequest` | `src/AmazonGamelift/Requests/AmazonGameliftApi/DescribeScriptRequest.cs` |
| `XAmzTargetDescribeScript` | `src/AmazonGamelift/Models/Enums/XAmzTargetDescribeScript.cs` |
| `DescribeScriptError` | `src/AmazonGamelift/Errors/DescribeScriptError.cs` |

### DescribeVpcPeeringAuthorizations

- **Auth**: `options.Sigv4`
- **Signature**: `DescribeVpcPeeringAuthorizations(DescribeVpcPeeringAuthorizationsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<DescribeVpcPeeringAuthorizationsError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeVpcPeeringAuthorizationsRequest` | `src/AmazonGamelift/Requests/AmazonGameliftApi/DescribeVpcPeeringAuthorizationsRequest.cs` |
| `XAmzTargetDescribeVpcPeeringAuthorizations` | `src/AmazonGamelift/Models/Enums/XAmzTargetDescribeVpcPeeringAuthorizations.cs` |
| `DescribeVpcPeeringAuthorizationsError` | `src/AmazonGamelift/Errors/DescribeVpcPeeringAuthorizationsError.cs` |

### DescribeVpcPeeringConnections

- **Auth**: `options.Sigv4`
- **Signature**: `DescribeVpcPeeringConnections(DescribeVpcPeeringConnectionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<DescribeVpcPeeringConnectionsError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeVpcPeeringConnectionsRequest` | `src/AmazonGamelift/Requests/AmazonGameliftApi/DescribeVpcPeeringConnectionsRequest.cs` |
| `XAmzTargetDescribeVpcPeeringConnections` | `src/AmazonGamelift/Models/Enums/XAmzTargetDescribeVpcPeeringConnections.cs` |
| `DescribeVpcPeeringConnectionsError` | `src/AmazonGamelift/Errors/DescribeVpcPeeringConnectionsError.cs` |

### GetComputeAccess

- **Auth**: `options.Sigv4`
- **Signature**: `GetComputeAccess(GetComputeAccessRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<GetComputeAccessError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetComputeAccessRequest` | `src/AmazonGamelift/Requests/AmazonGameliftApi/GetComputeAccessRequest.cs` |
| `XAmzTargetGetComputeAccess` | `src/AmazonGamelift/Models/Enums/XAmzTargetGetComputeAccess.cs` |
| `GetComputeAccessError` | `src/AmazonGamelift/Errors/GetComputeAccessError.cs` |

### GetComputeAuthToken

- **Auth**: `options.Sigv4`
- **Signature**: `GetComputeAuthToken(GetComputeAuthTokenRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<GetComputeAuthTokenError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetComputeAuthTokenRequest` | `src/AmazonGamelift/Requests/AmazonGameliftApi/GetComputeAuthTokenRequest.cs` |
| `XAmzTargetGetComputeAuthToken` | `src/AmazonGamelift/Models/Enums/XAmzTargetGetComputeAuthToken.cs` |
| `GetComputeAuthTokenError` | `src/AmazonGamelift/Errors/GetComputeAuthTokenError.cs` |

### GetGameSessionLogUrl

- **Auth**: `options.Sigv4`
- **Signature**: `GetGameSessionLogUrl(GetGameSessionLogUrlRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<GetGameSessionLogUrlError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetGameSessionLogUrlRequest` | `src/AmazonGamelift/Requests/AmazonGameliftApi/GetGameSessionLogUrlRequest.cs` |
| `XAmzTargetGetGameSessionLogUrl` | `src/AmazonGamelift/Models/Enums/XAmzTargetGetGameSessionLogUrl.cs` |
| `GetGameSessionLogUrlError` | `src/AmazonGamelift/Errors/GetGameSessionLogUrlError.cs` |

### GetInstanceAccess

- **Auth**: `options.Sigv4`
- **Signature**: `GetInstanceAccess(GetInstanceAccessRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<GetInstanceAccessError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetInstanceAccessRequest` | `src/AmazonGamelift/Requests/AmazonGameliftApi/GetInstanceAccessRequest.cs` |
| `XAmzTargetGetInstanceAccess` | `src/AmazonGamelift/Models/Enums/XAmzTargetGetInstanceAccess.cs` |
| `GetInstanceAccessError` | `src/AmazonGamelift/Errors/GetInstanceAccessError.cs` |

### ListAliases

- **Auth**: `options.Sigv4`
- **Signature**: `ListAliases(ListAliasesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<ListAliasesError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListAliasesRequest` | `src/AmazonGamelift/Requests/AmazonGameliftApi/ListAliasesRequest.cs` |
| `XAmzTargetListAliases` | `src/AmazonGamelift/Models/Enums/XAmzTargetListAliases.cs` |
| `ListAliasesError` | `src/AmazonGamelift/Errors/ListAliasesError.cs` |

### ListBuilds

- **Auth**: `options.Sigv4`
- **Signature**: `ListBuilds(ListBuildsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<ListBuildsError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListBuildsRequest` | `src/AmazonGamelift/Requests/AmazonGameliftApi/ListBuildsRequest.cs` |
| `XAmzTargetListBuilds` | `src/AmazonGamelift/Models/Enums/XAmzTargetListBuilds.cs` |
| `ListBuildsError` | `src/AmazonGamelift/Errors/ListBuildsError.cs` |

### ListCompute

- **Auth**: `options.Sigv4`
- **Signature**: `ListCompute(ListComputeRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<ListComputeError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListComputeRequest` | `src/AmazonGamelift/Requests/AmazonGameliftApi/ListComputeRequest.cs` |
| `XAmzTargetListCompute` | `src/AmazonGamelift/Models/Enums/XAmzTargetListCompute.cs` |
| `ListComputeError` | `src/AmazonGamelift/Errors/ListComputeError.cs` |

### ListFleets

- **Auth**: `options.Sigv4`
- **Signature**: `ListFleets(ListFleetsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<ListFleetsError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListFleetsRequest` | `src/AmazonGamelift/Requests/AmazonGameliftApi/ListFleetsRequest.cs` |
| `XAmzTargetListFleets` | `src/AmazonGamelift/Models/Enums/XAmzTargetListFleets.cs` |
| `ListFleetsError` | `src/AmazonGamelift/Errors/ListFleetsError.cs` |

### ListGameServerGroups

- **Auth**: `options.Sigv4`
- **Signature**: `ListGameServerGroups(ListGameServerGroupsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<ListGameServerGroupsError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListGameServerGroupsRequest` | `src/AmazonGamelift/Requests/AmazonGameliftApi/ListGameServerGroupsRequest.cs` |
| `XAmzTargetListGameServerGroups` | `src/AmazonGamelift/Models/Enums/XAmzTargetListGameServerGroups.cs` |
| `ListGameServerGroupsError` | `src/AmazonGamelift/Errors/ListGameServerGroupsError.cs` |

### ListGameServers

- **Auth**: `options.Sigv4`
- **Signature**: `ListGameServers(ListGameServersRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<ListGameServersError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListGameServersRequest` | `src/AmazonGamelift/Requests/AmazonGameliftApi/ListGameServersRequest.cs` |
| `XAmzTargetListGameServers` | `src/AmazonGamelift/Models/Enums/XAmzTargetListGameServers.cs` |
| `ListGameServersError` | `src/AmazonGamelift/Errors/ListGameServersError.cs` |

### ListLocations

- **Auth**: `options.Sigv4`
- **Signature**: `ListLocations(ListLocationsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<ListLocationsError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListLocationsRequest` | `src/AmazonGamelift/Requests/AmazonGameliftApi/ListLocationsRequest.cs` |
| `XAmzTargetListLocations` | `src/AmazonGamelift/Models/Enums/XAmzTargetListLocations.cs` |
| `ListLocationsError` | `src/AmazonGamelift/Errors/ListLocationsError.cs` |

### ListScripts

- **Auth**: `options.Sigv4`
- **Signature**: `ListScripts(ListScriptsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<ListScriptsError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListScriptsRequest` | `src/AmazonGamelift/Requests/AmazonGameliftApi/ListScriptsRequest.cs` |
| `XAmzTargetListScripts` | `src/AmazonGamelift/Models/Enums/XAmzTargetListScripts.cs` |
| `ListScriptsError` | `src/AmazonGamelift/Errors/ListScriptsError.cs` |

### ListTagsForResource

- **Auth**: `options.Sigv4`
- **Signature**: `ListTagsForResource(ListTagsForResourceOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<ListTagsForResourceError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListTagsForResourceOperationRequest` | `src/AmazonGamelift/Requests/AmazonGameliftApi/ListTagsForResourceOperationRequest.cs` |
| `XAmzTargetListTagsForResource` | `src/AmazonGamelift/Models/Enums/XAmzTargetListTagsForResource.cs` |
| `ListTagsForResourceError` | `src/AmazonGamelift/Errors/ListTagsForResourceError.cs` |

### ListTagsForResource2

- **Server group**: `Secondary`
- **Auth**: `options.Sigv4Gameliftstreams`
- **Signature**: `ListTagsForResource2(ListTagsForResource2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ResourceArn`
- **Returns**: `GameliftstreamsListTagsForResourceResponse`
- **Error**: `ApiException<ListTagsForResource2Error>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListTagsForResource2Request` | `src/AmazonGamelift/Requests/AmazonGameliftApi/ListTagsForResource2Request.cs` |
| `GameliftstreamsListTagsForResourceResponse` | `src/AmazonGamelift/Models/GameliftstreamsListTagsForResourceResponse.cs` |
| `ListTagsForResource2Error` | `src/AmazonGamelift/Errors/ListTagsForResource2Error.cs` |
| `ValidationExceptionModel` | `src/AmazonGamelift/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonGamelift/Models/AccessDeniedException.cs` |
| `ThrottlingException` | `src/AmazonGamelift/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonGamelift/Models/InternalServerException.cs` |

### PutScalingPolicy

- **Auth**: `options.Sigv4`
- **Signature**: `PutScalingPolicy(PutScalingPolicyRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<PutScalingPolicyError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `PutScalingPolicyRequest` | `src/AmazonGamelift/Requests/AmazonGameliftApi/PutScalingPolicyRequest.cs` |
| `XAmzTargetPutScalingPolicy` | `src/AmazonGamelift/Models/Enums/XAmzTargetPutScalingPolicy.cs` |
| `PutScalingPolicyError` | `src/AmazonGamelift/Errors/PutScalingPolicyError.cs` |

### RegisterCompute

- **Auth**: `options.Sigv4`
- **Signature**: `RegisterCompute(RegisterComputeRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<RegisterComputeError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `RegisterComputeRequest` | `src/AmazonGamelift/Requests/AmazonGameliftApi/RegisterComputeRequest.cs` |
| `XAmzTargetRegisterCompute` | `src/AmazonGamelift/Models/Enums/XAmzTargetRegisterCompute.cs` |
| `RegisterComputeError` | `src/AmazonGamelift/Errors/RegisterComputeError.cs` |

### RegisterGameServer

- **Auth**: `options.Sigv4`
- **Signature**: `RegisterGameServer(RegisterGameServerRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<RegisterGameServerError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `RegisterGameServerRequest` | `src/AmazonGamelift/Requests/AmazonGameliftApi/RegisterGameServerRequest.cs` |
| `XAmzTargetRegisterGameServer` | `src/AmazonGamelift/Models/Enums/XAmzTargetRegisterGameServer.cs` |
| `RegisterGameServerError` | `src/AmazonGamelift/Errors/RegisterGameServerError.cs` |

### RequestUploadCredentials

- **Auth**: `options.Sigv4`
- **Signature**: `RequestUploadCredentials(RequestUploadCredentialsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<RequestUploadCredentialsError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `RequestUploadCredentialsRequest` | `src/AmazonGamelift/Requests/AmazonGameliftApi/RequestUploadCredentialsRequest.cs` |
| `XAmzTargetRequestUploadCredentials` | `src/AmazonGamelift/Models/Enums/XAmzTargetRequestUploadCredentials.cs` |
| `RequestUploadCredentialsError` | `src/AmazonGamelift/Errors/RequestUploadCredentialsError.cs` |

### ResolveAlias

- **Auth**: `options.Sigv4`
- **Signature**: `ResolveAlias(ResolveAliasRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<ResolveAliasError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ResolveAliasRequest` | `src/AmazonGamelift/Requests/AmazonGameliftApi/ResolveAliasRequest.cs` |
| `XAmzTargetResolveAlias` | `src/AmazonGamelift/Models/Enums/XAmzTargetResolveAlias.cs` |
| `ResolveAliasError` | `src/AmazonGamelift/Errors/ResolveAliasError.cs` |

### ResumeGameServerGroup

- **Auth**: `options.Sigv4`
- **Signature**: `ResumeGameServerGroup(ResumeGameServerGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<ResumeGameServerGroupError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ResumeGameServerGroupRequest` | `src/AmazonGamelift/Requests/AmazonGameliftApi/ResumeGameServerGroupRequest.cs` |
| `XAmzTargetResumeGameServerGroup` | `src/AmazonGamelift/Models/Enums/XAmzTargetResumeGameServerGroup.cs` |
| `ResumeGameServerGroupError` | `src/AmazonGamelift/Errors/ResumeGameServerGroupError.cs` |

### SearchGameSessions

- **Auth**: `options.Sigv4`
- **Signature**: `SearchGameSessions(SearchGameSessionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<SearchGameSessionsError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `SearchGameSessionsRequest` | `src/AmazonGamelift/Requests/AmazonGameliftApi/SearchGameSessionsRequest.cs` |
| `XAmzTargetSearchGameSessions` | `src/AmazonGamelift/Models/Enums/XAmzTargetSearchGameSessions.cs` |
| `SearchGameSessionsError` | `src/AmazonGamelift/Errors/SearchGameSessionsError.cs` |

### StartFleetActions

- **Auth**: `options.Sigv4`
- **Signature**: `StartFleetActions(StartFleetActionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<StartFleetActionsError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `StartFleetActionsRequest` | `src/AmazonGamelift/Requests/AmazonGameliftApi/StartFleetActionsRequest.cs` |
| `XAmzTargetStartFleetActions` | `src/AmazonGamelift/Models/Enums/XAmzTargetStartFleetActions.cs` |
| `StartFleetActionsError` | `src/AmazonGamelift/Errors/StartFleetActionsError.cs` |

### StartGameSessionPlacement

- **Auth**: `options.Sigv4`
- **Signature**: `StartGameSessionPlacement(StartGameSessionPlacementRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<StartGameSessionPlacementError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `StartGameSessionPlacementRequest` | `src/AmazonGamelift/Requests/AmazonGameliftApi/StartGameSessionPlacementRequest.cs` |
| `XAmzTargetStartGameSessionPlacement` | `src/AmazonGamelift/Models/Enums/XAmzTargetStartGameSessionPlacement.cs` |
| `StartGameSessionPlacementError` | `src/AmazonGamelift/Errors/StartGameSessionPlacementError.cs` |

### StartMatchBackfill

- **Auth**: `options.Sigv4`
- **Signature**: `StartMatchBackfill(StartMatchBackfillRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<StartMatchBackfillError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `StartMatchBackfillRequest` | `src/AmazonGamelift/Requests/AmazonGameliftApi/StartMatchBackfillRequest.cs` |
| `XAmzTargetStartMatchBackfill` | `src/AmazonGamelift/Models/Enums/XAmzTargetStartMatchBackfill.cs` |
| `StartMatchBackfillError` | `src/AmazonGamelift/Errors/StartMatchBackfillError.cs` |

### StartMatchmaking

- **Auth**: `options.Sigv4`
- **Signature**: `StartMatchmaking(StartMatchmakingRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<StartMatchmakingError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `StartMatchmakingRequest` | `src/AmazonGamelift/Requests/AmazonGameliftApi/StartMatchmakingRequest.cs` |
| `XAmzTargetStartMatchmaking` | `src/AmazonGamelift/Models/Enums/XAmzTargetStartMatchmaking.cs` |
| `StartMatchmakingError` | `src/AmazonGamelift/Errors/StartMatchmakingError.cs` |

### StopFleetActions

- **Auth**: `options.Sigv4`
- **Signature**: `StopFleetActions(StopFleetActionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<StopFleetActionsError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `StopFleetActionsRequest` | `src/AmazonGamelift/Requests/AmazonGameliftApi/StopFleetActionsRequest.cs` |
| `XAmzTargetStopFleetActions` | `src/AmazonGamelift/Models/Enums/XAmzTargetStopFleetActions.cs` |
| `StopFleetActionsError` | `src/AmazonGamelift/Errors/StopFleetActionsError.cs` |

### StopGameSessionPlacement

- **Auth**: `options.Sigv4`
- **Signature**: `StopGameSessionPlacement(StopGameSessionPlacementRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<StopGameSessionPlacementError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `StopGameSessionPlacementRequest` | `src/AmazonGamelift/Requests/AmazonGameliftApi/StopGameSessionPlacementRequest.cs` |
| `XAmzTargetStopGameSessionPlacement` | `src/AmazonGamelift/Models/Enums/XAmzTargetStopGameSessionPlacement.cs` |
| `StopGameSessionPlacementError` | `src/AmazonGamelift/Errors/StopGameSessionPlacementError.cs` |

### StopMatchmaking

- **Auth**: `options.Sigv4`
- **Signature**: `StopMatchmaking(StopMatchmakingRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<StopMatchmakingError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `StopMatchmakingRequest` | `src/AmazonGamelift/Requests/AmazonGameliftApi/StopMatchmakingRequest.cs` |
| `XAmzTargetStopMatchmaking` | `src/AmazonGamelift/Models/Enums/XAmzTargetStopMatchmaking.cs` |
| `StopMatchmakingError` | `src/AmazonGamelift/Errors/StopMatchmakingError.cs` |

### SuspendGameServerGroup

- **Auth**: `options.Sigv4`
- **Signature**: `SuspendGameServerGroup(SuspendGameServerGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<SuspendGameServerGroupError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `SuspendGameServerGroupRequest` | `src/AmazonGamelift/Requests/AmazonGameliftApi/SuspendGameServerGroupRequest.cs` |
| `XAmzTargetSuspendGameServerGroup` | `src/AmazonGamelift/Models/Enums/XAmzTargetSuspendGameServerGroup.cs` |
| `SuspendGameServerGroupError` | `src/AmazonGamelift/Errors/SuspendGameServerGroupError.cs` |

### TagResource

- **Auth**: `options.Sigv4`
- **Signature**: `TagResource(TagResourceOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<TagResourceError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `TagResourceOperationRequest` | `src/AmazonGamelift/Requests/AmazonGameliftApi/TagResourceOperationRequest.cs` |
| `XAmzTargetTagResource` | `src/AmazonGamelift/Models/Enums/XAmzTargetTagResource.cs` |
| `TagResourceError` | `src/AmazonGamelift/Errors/TagResourceError.cs` |

### TagResource2

- **Server group**: `Secondary`
- **Auth**: `options.Sigv4Gameliftstreams`
- **Signature**: `TagResource2(TagResource2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ResourceArn`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Error**: `ApiException<TagResource2Error>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `TagResource2Request` | `src/AmazonGamelift/Requests/AmazonGameliftApi/TagResource2Request.cs` |
| `TagsRequest` | `src/AmazonGamelift/Models/TagsRequest.cs` |
| `TagResource2Error` | `src/AmazonGamelift/Errors/TagResource2Error.cs` |
| `ValidationExceptionModel` | `src/AmazonGamelift/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonGamelift/Models/AccessDeniedException.cs` |
| `ThrottlingException` | `src/AmazonGamelift/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonGamelift/Models/InternalServerException.cs` |

### UntagResource

- **Auth**: `options.Sigv4`
- **Signature**: `UntagResource(UntagResourceOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<UntagResourceError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UntagResourceOperationRequest` | `src/AmazonGamelift/Requests/AmazonGameliftApi/UntagResourceOperationRequest.cs` |
| `XAmzTargetUntagResource` | `src/AmazonGamelift/Models/Enums/XAmzTargetUntagResource.cs` |
| `UntagResourceError` | `src/AmazonGamelift/Errors/UntagResourceError.cs` |

### UntagResource2

- **Server group**: `Secondary`
- **Auth**: `options.Sigv4Gameliftstreams`
- **Signature**: `UntagResource2(UntagResource2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ResourceArn`, `TagKeys`
- **Query params (wire ← C#)**: `tagKeys` ← `TagKeys`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Error**: `ApiException<UntagResource2Error>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UntagResource2Request` | `src/AmazonGamelift/Requests/AmazonGameliftApi/UntagResource2Request.cs` |
| `UntagResource2Error` | `src/AmazonGamelift/Errors/UntagResource2Error.cs` |
| `ValidationExceptionModel` | `src/AmazonGamelift/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonGamelift/Models/AccessDeniedException.cs` |
| `ThrottlingException` | `src/AmazonGamelift/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonGamelift/Models/InternalServerException.cs` |

### UpdateAlias

- **Auth**: `options.Sigv4`
- **Signature**: `UpdateAlias(UpdateAliasRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<UpdateAliasError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateAliasRequest` | `src/AmazonGamelift/Requests/AmazonGameliftApi/UpdateAliasRequest.cs` |
| `XAmzTargetUpdateAlias` | `src/AmazonGamelift/Models/Enums/XAmzTargetUpdateAlias.cs` |
| `UpdateAliasError` | `src/AmazonGamelift/Errors/UpdateAliasError.cs` |

### UpdateBuild

- **Auth**: `options.Sigv4`
- **Signature**: `UpdateBuild(UpdateBuildRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<UpdateBuildError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateBuildRequest` | `src/AmazonGamelift/Requests/AmazonGameliftApi/UpdateBuildRequest.cs` |
| `XAmzTargetUpdateBuild` | `src/AmazonGamelift/Models/Enums/XAmzTargetUpdateBuild.cs` |
| `UpdateBuildError` | `src/AmazonGamelift/Errors/UpdateBuildError.cs` |

### UpdateFleetAttributes

- **Auth**: `options.Sigv4`
- **Signature**: `UpdateFleetAttributes(UpdateFleetAttributesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<UpdateFleetAttributesError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateFleetAttributesRequest` | `src/AmazonGamelift/Requests/AmazonGameliftApi/UpdateFleetAttributesRequest.cs` |
| `XAmzTargetUpdateFleetAttributes` | `src/AmazonGamelift/Models/Enums/XAmzTargetUpdateFleetAttributes.cs` |
| `UpdateFleetAttributesError` | `src/AmazonGamelift/Errors/UpdateFleetAttributesError.cs` |

### UpdateFleetCapacity

- **Auth**: `options.Sigv4`
- **Signature**: `UpdateFleetCapacity(UpdateFleetCapacityRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<UpdateFleetCapacityError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateFleetCapacityRequest` | `src/AmazonGamelift/Requests/AmazonGameliftApi/UpdateFleetCapacityRequest.cs` |
| `XAmzTargetUpdateFleetCapacity` | `src/AmazonGamelift/Models/Enums/XAmzTargetUpdateFleetCapacity.cs` |
| `UpdateFleetCapacityError` | `src/AmazonGamelift/Errors/UpdateFleetCapacityError.cs` |

### UpdateFleetPortSettings

- **Auth**: `options.Sigv4`
- **Signature**: `UpdateFleetPortSettings(UpdateFleetPortSettingsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<UpdateFleetPortSettingsError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateFleetPortSettingsRequest` | `src/AmazonGamelift/Requests/AmazonGameliftApi/UpdateFleetPortSettingsRequest.cs` |
| `XAmzTargetUpdateFleetPortSettings` | `src/AmazonGamelift/Models/Enums/XAmzTargetUpdateFleetPortSettings.cs` |
| `UpdateFleetPortSettingsError` | `src/AmazonGamelift/Errors/UpdateFleetPortSettingsError.cs` |

### UpdateGameServer

- **Auth**: `options.Sigv4`
- **Signature**: `UpdateGameServer(UpdateGameServerRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<UpdateGameServerError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateGameServerRequest` | `src/AmazonGamelift/Requests/AmazonGameliftApi/UpdateGameServerRequest.cs` |
| `XAmzTargetUpdateGameServer` | `src/AmazonGamelift/Models/Enums/XAmzTargetUpdateGameServer.cs` |
| `UpdateGameServerError` | `src/AmazonGamelift/Errors/UpdateGameServerError.cs` |

### UpdateGameServerGroup

- **Auth**: `options.Sigv4`
- **Signature**: `UpdateGameServerGroup(UpdateGameServerGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<UpdateGameServerGroupError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateGameServerGroupRequest` | `src/AmazonGamelift/Requests/AmazonGameliftApi/UpdateGameServerGroupRequest.cs` |
| `XAmzTargetUpdateGameServerGroup` | `src/AmazonGamelift/Models/Enums/XAmzTargetUpdateGameServerGroup.cs` |
| `UpdateGameServerGroupError` | `src/AmazonGamelift/Errors/UpdateGameServerGroupError.cs` |

### UpdateGameSession

- **Auth**: `options.Sigv4`
- **Signature**: `UpdateGameSession(UpdateGameSessionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<UpdateGameSessionError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateGameSessionRequest` | `src/AmazonGamelift/Requests/AmazonGameliftApi/UpdateGameSessionRequest.cs` |
| `XAmzTargetUpdateGameSession` | `src/AmazonGamelift/Models/Enums/XAmzTargetUpdateGameSession.cs` |
| `UpdateGameSessionError` | `src/AmazonGamelift/Errors/UpdateGameSessionError.cs` |

### UpdateGameSessionQueue

- **Auth**: `options.Sigv4`
- **Signature**: `UpdateGameSessionQueue(UpdateGameSessionQueueRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<UpdateGameSessionQueueError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateGameSessionQueueRequest` | `src/AmazonGamelift/Requests/AmazonGameliftApi/UpdateGameSessionQueueRequest.cs` |
| `XAmzTargetUpdateGameSessionQueue` | `src/AmazonGamelift/Models/Enums/XAmzTargetUpdateGameSessionQueue.cs` |
| `UpdateGameSessionQueueError` | `src/AmazonGamelift/Errors/UpdateGameSessionQueueError.cs` |

### UpdateMatchmakingConfiguration

- **Auth**: `options.Sigv4`
- **Signature**: `UpdateMatchmakingConfiguration(UpdateMatchmakingConfigurationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<UpdateMatchmakingConfigurationError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateMatchmakingConfigurationRequest` | `src/AmazonGamelift/Requests/AmazonGameliftApi/UpdateMatchmakingConfigurationRequest.cs` |
| `XAmzTargetUpdateMatchmakingConfiguration` | `src/AmazonGamelift/Models/Enums/XAmzTargetUpdateMatchmakingConfiguration.cs` |
| `UpdateMatchmakingConfigurationError` | `src/AmazonGamelift/Errors/UpdateMatchmakingConfigurationError.cs` |

### UpdateRuntimeConfiguration

- **Auth**: `options.Sigv4`
- **Signature**: `UpdateRuntimeConfiguration(UpdateRuntimeConfigurationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<UpdateRuntimeConfigurationError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateRuntimeConfigurationRequest` | `src/AmazonGamelift/Requests/AmazonGameliftApi/UpdateRuntimeConfigurationRequest.cs` |
| `XAmzTargetUpdateRuntimeConfiguration` | `src/AmazonGamelift/Models/Enums/XAmzTargetUpdateRuntimeConfiguration.cs` |
| `UpdateRuntimeConfigurationError` | `src/AmazonGamelift/Errors/UpdateRuntimeConfigurationError.cs` |

### UpdateScript

- **Auth**: `options.Sigv4`
- **Signature**: `UpdateScript(UpdateScriptRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<UpdateScriptError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateScriptRequest` | `src/AmazonGamelift/Requests/AmazonGameliftApi/UpdateScriptRequest.cs` |
| `XAmzTargetUpdateScript` | `src/AmazonGamelift/Models/Enums/XAmzTargetUpdateScript.cs` |
| `UpdateScriptError` | `src/AmazonGamelift/Errors/UpdateScriptError.cs` |

### ValidateMatchmakingRuleSet

- **Auth**: `options.Sigv4`
- **Signature**: `ValidateMatchmakingRuleSet(ValidateMatchmakingRuleSetRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<ValidateMatchmakingRuleSetError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ValidateMatchmakingRuleSetRequest` | `src/AmazonGamelift/Requests/AmazonGameliftApi/ValidateMatchmakingRuleSetRequest.cs` |
| `XAmzTargetValidateMatchmakingRuleSet` | `src/AmazonGamelift/Models/Enums/XAmzTargetValidateMatchmakingRuleSet.cs` |
| `ValidateMatchmakingRuleSetError` | `src/AmazonGamelift/Errors/ValidateMatchmakingRuleSetError.cs` |

