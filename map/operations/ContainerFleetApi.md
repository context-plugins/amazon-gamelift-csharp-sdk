<!-- Generated file — do not edit; regenerated with the SDK. -->

# ContainerFleetApi — operations

Accessor: `client.ContainerFleetApi` · Source: `src/AmazonGamelift/Api/ContainerFleetApi.cs` · 5 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateContainerFleet

- **Auth**: `options.Sigv4`
- **Signature**: `CreateContainerFleet(CreateContainerFleetRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<CreateContainerFleetError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateContainerFleetRequest` | `src/AmazonGamelift/Requests/ContainerFleetApi/CreateContainerFleetRequest.cs` |
| `XAmzTargetAmazonGameLiftContainerFleetApi` | `src/AmazonGamelift/Models/Enums/XAmzTargetAmazonGameLiftContainerFleetApi.cs` |
| `CreateContainerFleetError` | `src/AmazonGamelift/Errors/CreateContainerFleetError.cs` |

### DeleteContainerFleet

- **Auth**: `options.Sigv4`
- **Signature**: `DeleteContainerFleet(DeleteContainerFleetRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<DeleteContainerFleetError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteContainerFleetRequest` | `src/AmazonGamelift/Requests/ContainerFleetApi/DeleteContainerFleetRequest.cs` |
| `XAmzTargetDeleteContainerFleet` | `src/AmazonGamelift/Models/Enums/XAmzTargetDeleteContainerFleet.cs` |
| `DeleteContainerFleetError` | `src/AmazonGamelift/Errors/DeleteContainerFleetError.cs` |

### DescribeContainerFleet

- **Auth**: `options.Sigv4`
- **Signature**: `DescribeContainerFleet(DescribeContainerFleetRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<DescribeContainerFleetError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeContainerFleetRequest` | `src/AmazonGamelift/Requests/ContainerFleetApi/DescribeContainerFleetRequest.cs` |
| `XAmzTargetDescribeContainerFleet` | `src/AmazonGamelift/Models/Enums/XAmzTargetDescribeContainerFleet.cs` |
| `DescribeContainerFleetError` | `src/AmazonGamelift/Errors/DescribeContainerFleetError.cs` |

### ListContainerFleets

- **Auth**: `options.Sigv4`
- **Signature**: `ListContainerFleets(ListContainerFleetsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<ListContainerFleetsError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListContainerFleetsRequest` | `src/AmazonGamelift/Requests/ContainerFleetApi/ListContainerFleetsRequest.cs` |
| `XAmzTargetListContainerFleets` | `src/AmazonGamelift/Models/Enums/XAmzTargetListContainerFleets.cs` |
| `ListContainerFleetsError` | `src/AmazonGamelift/Errors/ListContainerFleetsError.cs` |

### UpdateContainerFleet

- **Auth**: `options.Sigv4`
- **Signature**: `UpdateContainerFleet(UpdateContainerFleetRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<UpdateContainerFleetError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateContainerFleetRequest` | `src/AmazonGamelift/Requests/ContainerFleetApi/UpdateContainerFleetRequest.cs` |
| `XAmzTargetUpdateContainerFleet` | `src/AmazonGamelift/Models/Enums/XAmzTargetUpdateContainerFleet.cs` |
| `UpdateContainerFleetError` | `src/AmazonGamelift/Errors/UpdateContainerFleetError.cs` |

