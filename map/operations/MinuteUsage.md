<!-- Generated file — do not edit; regenerated with the SDK. -->

# MinuteUsage — operations

Accessor: `client.MinuteUsage` · Source: `src/AmazonGroundStation/Api/MinuteUsage.cs` · 1 operation

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### GetMinuteUsage

- **Auth**: `options.Sigv4`
- **Signature**: `GetMinuteUsage(GetMinuteUsageRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `GetMinuteUsageResponse`
- **Error**: `ApiException<GetMinuteUsageError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidParameterException([NotNullWhen(true)] out InvalidParameterException? value)` [431] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [434] · `TryGetDependencyException([NotNullWhen(true)] out DependencyException? value)` [531] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetMinuteUsageRequest` | `src/AmazonGroundStation/Requests/MinuteUsage/GetMinuteUsageRequest.cs` |
| `MinuteUsageRequest` | `src/AmazonGroundStation/Models/MinuteUsageRequest.cs` |
| `GetMinuteUsageResponse` | `src/AmazonGroundStation/Models/GetMinuteUsageResponse.cs` |
| `GetMinuteUsageError` | `src/AmazonGroundStation/Errors/GetMinuteUsageError.cs` |
| `InvalidParameterException` | `src/AmazonGroundStation/Models/InvalidParameterException.cs` |
| `ResourceNotFoundException` | `src/AmazonGroundStation/Models/ResourceNotFoundException.cs` |
| `DependencyException` | `src/AmazonGroundStation/Models/DependencyException.cs` |

