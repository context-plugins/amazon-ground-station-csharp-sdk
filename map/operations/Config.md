<!-- Generated file — do not edit; regenerated with the SDK. -->

# Config — operations

Accessor: `client.Config` · Source: `src/AmazonGroundStation/Api/Config.cs` · 5 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateConfig

- **Auth**: `options.Sigv4`
- **Signature**: `CreateConfig(CreateConfigRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `ConfigIdResponse`
- **Error**: `ApiException<CreateConfigError>` — **Case A (typed)**
- **Error accessors**: `TryGetResourceLimitExceededException([NotNullWhen(true)] out ResourceLimitExceededException? value)` [429] · `TryGetInvalidParameterException([NotNullWhen(true)] out InvalidParameterException? value)` [431] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [434] · `TryGetDependencyException([NotNullWhen(true)] out DependencyException? value)` [531] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateConfigRequest` | `src/AmazonGroundStation/Requests/Config/CreateConfigRequest.cs` |
| `ConfigRequest` | `src/AmazonGroundStation/Models/ConfigRequest.cs` |
| `ConfigIdResponse` | `src/AmazonGroundStation/Models/ConfigIdResponse.cs` |
| `CreateConfigError` | `src/AmazonGroundStation/Errors/CreateConfigError.cs` |
| `ResourceLimitExceededException` | `src/AmazonGroundStation/Models/ResourceLimitExceededException.cs` |
| `InvalidParameterException` | `src/AmazonGroundStation/Models/InvalidParameterException.cs` |
| `ResourceNotFoundException` | `src/AmazonGroundStation/Models/ResourceNotFoundException.cs` |
| `DependencyException` | `src/AmazonGroundStation/Models/DependencyException.cs` |

### DeleteConfig

- **Auth**: `options.Sigv4`
- **Signature**: `DeleteConfig(DeleteConfigRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ConfigId`, `ConfigType`
- **Returns**: `ConfigIdResponse`
- **Error**: `ApiException<DeleteConfigError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidParameterException([NotNullWhen(true)] out InvalidParameterException? value)` [431] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [434] · `TryGetDependencyException([NotNullWhen(true)] out DependencyException? value)` [531] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteConfigRequest` | `src/AmazonGroundStation/Requests/Config/DeleteConfigRequest.cs` |
| `ConfigTypeVariantFzpmzj` | `src/AmazonGroundStation/Models/Enums/ConfigTypeVariantFzpmzj.cs` |
| `ConfigIdResponse` | `src/AmazonGroundStation/Models/ConfigIdResponse.cs` |
| `DeleteConfigError` | `src/AmazonGroundStation/Errors/DeleteConfigError.cs` |
| `InvalidParameterException` | `src/AmazonGroundStation/Models/InvalidParameterException.cs` |
| `ResourceNotFoundException` | `src/AmazonGroundStation/Models/ResourceNotFoundException.cs` |
| `DependencyException` | `src/AmazonGroundStation/Models/DependencyException.cs` |

### GetConfig

- **Auth**: `options.Sigv4`
- **Signature**: `GetConfig(GetConfigRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ConfigId`, `ConfigType`
- **Returns**: `GetConfigResponse`
- **Error**: `ApiException<GetConfigError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidParameterException([NotNullWhen(true)] out InvalidParameterException? value)` [431] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [434] · `TryGetDependencyException([NotNullWhen(true)] out DependencyException? value)` [531] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetConfigRequest` | `src/AmazonGroundStation/Requests/Config/GetConfigRequest.cs` |
| `ConfigTypeVariantFzpmzj` | `src/AmazonGroundStation/Models/Enums/ConfigTypeVariantFzpmzj.cs` |
| `GetConfigResponse` | `src/AmazonGroundStation/Models/GetConfigResponse.cs` |
| `GetConfigError` | `src/AmazonGroundStation/Errors/GetConfigError.cs` |
| `InvalidParameterException` | `src/AmazonGroundStation/Models/InvalidParameterException.cs` |
| `ResourceNotFoundException` | `src/AmazonGroundStation/Models/ResourceNotFoundException.cs` |
| `DependencyException` | `src/AmazonGroundStation/Models/DependencyException.cs` |

### ListConfigs

- **Auth**: `options.Sigv4`
- **Signature**: `ListConfigs(ListConfigsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `maxResults` ← `MaxResults`, `nextToken` ← `NextToken`
- **Returns**: `ListConfigsResponse`
- **Error**: `ApiException<ListConfigsError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidParameterException([NotNullWhen(true)] out InvalidParameterException? value)` [431] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [434] · `TryGetDependencyException([NotNullWhen(true)] out DependencyException? value)` [531] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListConfigsRequest` | `src/AmazonGroundStation/Requests/Config/ListConfigsRequest.cs` |
| `ListConfigsResponse` | `src/AmazonGroundStation/Models/ListConfigsResponse.cs` |
| `ListConfigsError` | `src/AmazonGroundStation/Errors/ListConfigsError.cs` |
| `InvalidParameterException` | `src/AmazonGroundStation/Models/InvalidParameterException.cs` |
| `ResourceNotFoundException` | `src/AmazonGroundStation/Models/ResourceNotFoundException.cs` |
| `DependencyException` | `src/AmazonGroundStation/Models/DependencyException.cs` |

### UpdateConfig

- **Auth**: `options.Sigv4`
- **Signature**: `UpdateConfig(UpdateConfigRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ConfigId`, `ConfigType`
- **Returns**: `ConfigIdResponse`
- **Error**: `ApiException<UpdateConfigError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidParameterException([NotNullWhen(true)] out InvalidParameterException? value)` [431] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [434] · `TryGetDependencyException([NotNullWhen(true)] out DependencyException? value)` [531] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateConfigRequest` | `src/AmazonGroundStation/Requests/Config/UpdateConfigRequest.cs` |
| `ConfigTypeVariantFzpmzj` | `src/AmazonGroundStation/Models/Enums/ConfigTypeVariantFzpmzj.cs` |
| `ConfigRequestUpdateConfig` | `src/AmazonGroundStation/Models/ConfigRequestUpdateConfig.cs` |
| `ConfigIdResponse` | `src/AmazonGroundStation/Models/ConfigIdResponse.cs` |
| `UpdateConfigError` | `src/AmazonGroundStation/Errors/UpdateConfigError.cs` |
| `InvalidParameterException` | `src/AmazonGroundStation/Models/InvalidParameterException.cs` |
| `ResourceNotFoundException` | `src/AmazonGroundStation/Models/ResourceNotFoundException.cs` |
| `DependencyException` | `src/AmazonGroundStation/Models/DependencyException.cs` |

