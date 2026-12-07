<!-- Generated file — do not edit; regenerated with the SDK. -->

# Agent — operations

Accessor: `client.Agent` · Source: `src/AmazonGroundStation/Api/Agent.cs` · 3 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### GetAgentConfiguration

- **Auth**: `options.Sigv4`
- **Signature**: `GetAgentConfiguration(GetAgentConfigurationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `AgentId`
- **Returns**: `GetAgentConfigurationResponse`
- **Error**: `ApiException<GetAgentConfigurationError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidParameterException([NotNullWhen(true)] out InvalidParameterException? value)` [431] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [434] · `TryGetDependencyException([NotNullWhen(true)] out DependencyException? value)` [531] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetAgentConfigurationRequest` | `src/AmazonGroundStation/Requests/Agent/GetAgentConfigurationRequest.cs` |
| `GetAgentConfigurationResponse` | `src/AmazonGroundStation/Models/GetAgentConfigurationResponse.cs` |
| `GetAgentConfigurationError` | `src/AmazonGroundStation/Errors/GetAgentConfigurationError.cs` |
| `InvalidParameterException` | `src/AmazonGroundStation/Models/InvalidParameterException.cs` |
| `ResourceNotFoundException` | `src/AmazonGroundStation/Models/ResourceNotFoundException.cs` |
| `DependencyException` | `src/AmazonGroundStation/Models/DependencyException.cs` |

### RegisterAgent

- **Auth**: `options.Sigv4`
- **Signature**: `RegisterAgent(RegisterAgentRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `RegisterAgentResponse`
- **Error**: `ApiException<RegisterAgentError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidParameterException([NotNullWhen(true)] out InvalidParameterException? value)` [431] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [434] · `TryGetDependencyException([NotNullWhen(true)] out DependencyException? value)` [531] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `RegisterAgentRequest` | `src/AmazonGroundStation/Requests/Agent/RegisterAgentRequest.cs` |
| `AgentRequest` | `src/AmazonGroundStation/Models/AgentRequest.cs` |
| `RegisterAgentResponse` | `src/AmazonGroundStation/Models/RegisterAgentResponse.cs` |
| `RegisterAgentError` | `src/AmazonGroundStation/Errors/RegisterAgentError.cs` |
| `InvalidParameterException` | `src/AmazonGroundStation/Models/InvalidParameterException.cs` |
| `ResourceNotFoundException` | `src/AmazonGroundStation/Models/ResourceNotFoundException.cs` |
| `DependencyException` | `src/AmazonGroundStation/Models/DependencyException.cs` |

### UpdateAgentStatus

- **Auth**: `options.Sigv4`
- **Signature**: `UpdateAgentStatus(UpdateAgentStatusRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `AgentId`
- **Returns**: `UpdateAgentStatusResponse`
- **Error**: `ApiException<UpdateAgentStatusError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidParameterException([NotNullWhen(true)] out InvalidParameterException? value)` [431] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [434] · `TryGetDependencyException([NotNullWhen(true)] out DependencyException? value)` [531] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateAgentStatusRequest` | `src/AmazonGroundStation/Requests/Agent/UpdateAgentStatusRequest.cs` |
| `AgentRequestUpdateAgentStatus` | `src/AmazonGroundStation/Models/AgentRequestUpdateAgentStatus.cs` |
| `UpdateAgentStatusResponse` | `src/AmazonGroundStation/Models/UpdateAgentStatusResponse.cs` |
| `UpdateAgentStatusError` | `src/AmazonGroundStation/Errors/UpdateAgentStatusError.cs` |
| `InvalidParameterException` | `src/AmazonGroundStation/Models/InvalidParameterException.cs` |
| `ResourceNotFoundException` | `src/AmazonGroundStation/Models/ResourceNotFoundException.cs` |
| `DependencyException` | `src/AmazonGroundStation/Models/DependencyException.cs` |

