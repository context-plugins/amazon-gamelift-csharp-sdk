<!-- Generated file — do not edit; regenerated with the SDK. -->

# ContainerGroupDefinitionApi — operations

Accessor: `client.ContainerGroupDefinitionApi` · Source: `src/AmazonGamelift/Api/ContainerGroupDefinitionApi.cs` · 5 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateContainerGroupDefinition

- **Auth**: `options.Sigv4`
- **Signature**: `CreateContainerGroupDefinition(CreateContainerGroupDefinitionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<CreateContainerGroupDefinitionError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateContainerGroupDefinitionRequest` | `src/AmazonGamelift/Requests/ContainerGroupDefinitionApi/CreateContainerGroupDefinitionRequest.cs` |
| `XAmzTargetAmazonGameLiftContainerGroupDefinitionApi` | `src/AmazonGamelift/Models/Enums/XAmzTargetAmazonGameLiftContainerGroupDefinitionApi.cs` |
| `CreateContainerGroupDefinitionError` | `src/AmazonGamelift/Errors/CreateContainerGroupDefinitionError.cs` |

### DeleteContainerGroupDefinition

- **Auth**: `options.Sigv4`
- **Signature**: `DeleteContainerGroupDefinition(DeleteContainerGroupDefinitionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<DeleteContainerGroupDefinitionError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteContainerGroupDefinitionRequest` | `src/AmazonGamelift/Requests/ContainerGroupDefinitionApi/DeleteContainerGroupDefinitionRequest.cs` |
| `XAmzTargetDeleteContainerGroupDefinition` | `src/AmazonGamelift/Models/Enums/XAmzTargetDeleteContainerGroupDefinition.cs` |
| `DeleteContainerGroupDefinitionError` | `src/AmazonGamelift/Errors/DeleteContainerGroupDefinitionError.cs` |

### DescribeContainerGroupDefinition

- **Auth**: `options.Sigv4`
- **Signature**: `DescribeContainerGroupDefinition(DescribeContainerGroupDefinitionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<DescribeContainerGroupDefinitionError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeContainerGroupDefinitionRequest` | `src/AmazonGamelift/Requests/ContainerGroupDefinitionApi/DescribeContainerGroupDefinitionRequest.cs` |
| `XAmzTargetDescribeContainerGroupDefinition` | `src/AmazonGamelift/Models/Enums/XAmzTargetDescribeContainerGroupDefinition.cs` |
| `DescribeContainerGroupDefinitionError` | `src/AmazonGamelift/Errors/DescribeContainerGroupDefinitionError.cs` |

### ListContainerGroupDefinitions

- **Auth**: `options.Sigv4`
- **Signature**: `ListContainerGroupDefinitions(ListContainerGroupDefinitionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<ListContainerGroupDefinitionsError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListContainerGroupDefinitionsRequest` | `src/AmazonGamelift/Requests/ContainerGroupDefinitionApi/ListContainerGroupDefinitionsRequest.cs` |
| `XAmzTargetListContainerGroupDefinitions` | `src/AmazonGamelift/Models/Enums/XAmzTargetListContainerGroupDefinitions.cs` |
| `ListContainerGroupDefinitionsError` | `src/AmazonGamelift/Errors/ListContainerGroupDefinitionsError.cs` |

### UpdateContainerGroupDefinition

- **Auth**: `options.Sigv4`
- **Signature**: `UpdateContainerGroupDefinition(UpdateContainerGroupDefinitionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<UpdateContainerGroupDefinitionError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateContainerGroupDefinitionRequest` | `src/AmazonGamelift/Requests/ContainerGroupDefinitionApi/UpdateContainerGroupDefinitionRequest.cs` |
| `XAmzTargetUpdateContainerGroupDefinition` | `src/AmazonGamelift/Models/Enums/XAmzTargetUpdateContainerGroupDefinition.cs` |
| `UpdateContainerGroupDefinitionError` | `src/AmazonGamelift/Errors/UpdateContainerGroupDefinitionError.cs` |

