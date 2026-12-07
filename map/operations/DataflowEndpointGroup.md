<!-- Generated file — do not edit; regenerated with the SDK. -->

# DataflowEndpointGroup — operations

Accessor: `client.DataflowEndpointGroup` · Source: `src/AmazonGroundStation/Api/DataflowEndpointGroup.cs` · 4 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateDataflowEndpointGroup

- **Auth**: `options.Sigv4`
- **Signature**: `CreateDataflowEndpointGroup(CreateDataflowEndpointGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `DataflowEndpointGroupIdResponse`
- **Error**: `ApiException<CreateDataflowEndpointGroupError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidParameterException([NotNullWhen(true)] out InvalidParameterException? value)` [431] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [434] · `TryGetDependencyException([NotNullWhen(true)] out DependencyException? value)` [531] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateDataflowEndpointGroupRequest` | `src/AmazonGroundStation/Requests/DataflowEndpointGroup/CreateDataflowEndpointGroupRequest.cs` |
| `DataflowEndpointGroupRequest` | `src/AmazonGroundStation/Models/DataflowEndpointGroupRequest.cs` |
| `DataflowEndpointGroupIdResponse` | `src/AmazonGroundStation/Models/DataflowEndpointGroupIdResponse.cs` |
| `CreateDataflowEndpointGroupError` | `src/AmazonGroundStation/Errors/CreateDataflowEndpointGroupError.cs` |
| `InvalidParameterException` | `src/AmazonGroundStation/Models/InvalidParameterException.cs` |
| `ResourceNotFoundException` | `src/AmazonGroundStation/Models/ResourceNotFoundException.cs` |
| `DependencyException` | `src/AmazonGroundStation/Models/DependencyException.cs` |

### DeleteDataflowEndpointGroup

- **Auth**: `options.Sigv4`
- **Signature**: `DeleteDataflowEndpointGroup(DeleteDataflowEndpointGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `DataflowEndpointGroupId`
- **Returns**: `DataflowEndpointGroupIdResponse`
- **Error**: `ApiException<DeleteDataflowEndpointGroupError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidParameterException([NotNullWhen(true)] out InvalidParameterException? value)` [431] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [434] · `TryGetDependencyException([NotNullWhen(true)] out DependencyException? value)` [531] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteDataflowEndpointGroupRequest` | `src/AmazonGroundStation/Requests/DataflowEndpointGroup/DeleteDataflowEndpointGroupRequest.cs` |
| `DataflowEndpointGroupIdResponse` | `src/AmazonGroundStation/Models/DataflowEndpointGroupIdResponse.cs` |
| `DeleteDataflowEndpointGroupError` | `src/AmazonGroundStation/Errors/DeleteDataflowEndpointGroupError.cs` |
| `InvalidParameterException` | `src/AmazonGroundStation/Models/InvalidParameterException.cs` |
| `ResourceNotFoundException` | `src/AmazonGroundStation/Models/ResourceNotFoundException.cs` |
| `DependencyException` | `src/AmazonGroundStation/Models/DependencyException.cs` |

### GetDataflowEndpointGroup

- **Auth**: `options.Sigv4`
- **Signature**: `GetDataflowEndpointGroup(GetDataflowEndpointGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `DataflowEndpointGroupId`
- **Returns**: `GetDataflowEndpointGroupResponse`
- **Error**: `ApiException<GetDataflowEndpointGroupError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidParameterException([NotNullWhen(true)] out InvalidParameterException? value)` [431] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [434] · `TryGetDependencyException([NotNullWhen(true)] out DependencyException? value)` [531] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetDataflowEndpointGroupRequest` | `src/AmazonGroundStation/Requests/DataflowEndpointGroup/GetDataflowEndpointGroupRequest.cs` |
| `GetDataflowEndpointGroupResponse` | `src/AmazonGroundStation/Models/GetDataflowEndpointGroupResponse.cs` |
| `GetDataflowEndpointGroupError` | `src/AmazonGroundStation/Errors/GetDataflowEndpointGroupError.cs` |
| `InvalidParameterException` | `src/AmazonGroundStation/Models/InvalidParameterException.cs` |
| `ResourceNotFoundException` | `src/AmazonGroundStation/Models/ResourceNotFoundException.cs` |
| `DependencyException` | `src/AmazonGroundStation/Models/DependencyException.cs` |

### ListDataflowEndpointGroups

- **Auth**: `options.Sigv4`
- **Signature**: `ListDataflowEndpointGroups(ListDataflowEndpointGroupsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `maxResults` ← `MaxResults`, `nextToken` ← `NextToken`
- **Returns**: `ListDataflowEndpointGroupsResponse`
- **Error**: `ApiException<ListDataflowEndpointGroupsError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidParameterException([NotNullWhen(true)] out InvalidParameterException? value)` [431] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [434] · `TryGetDependencyException([NotNullWhen(true)] out DependencyException? value)` [531] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListDataflowEndpointGroupsRequest` | `src/AmazonGroundStation/Requests/DataflowEndpointGroup/ListDataflowEndpointGroupsRequest.cs` |
| `ListDataflowEndpointGroupsResponse` | `src/AmazonGroundStation/Models/ListDataflowEndpointGroupsResponse.cs` |
| `ListDataflowEndpointGroupsError` | `src/AmazonGroundStation/Errors/ListDataflowEndpointGroupsError.cs` |
| `InvalidParameterException` | `src/AmazonGroundStation/Models/InvalidParameterException.cs` |
| `ResourceNotFoundException` | `src/AmazonGroundStation/Models/ResourceNotFoundException.cs` |
| `DependencyException` | `src/AmazonGroundStation/Models/DependencyException.cs` |

