<!-- Generated file — do not edit; regenerated with the SDK. -->

# Ephemerides — operations

Accessor: `client.Ephemerides` · Source: `src/AmazonGroundStation/Api/Ephemerides.cs` · 1 operation

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### ListEphemerides

- **Auth**: `options.Sigv4`
- **Signature**: `ListEphemerides(ListEphemeridesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `maxResults` ← `MaxResults`, `nextToken` ← `NextToken`
- **Returns**: `ListEphemeridesResponse`
- **Error**: `ApiException<ListEphemeridesError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidParameterException([NotNullWhen(true)] out InvalidParameterException? value)` [431] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [434] · `TryGetDependencyException([NotNullWhen(true)] out DependencyException? value)` [531] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListEphemeridesRequest` | `src/AmazonGroundStation/Requests/Ephemerides/ListEphemeridesRequest.cs` |
| `EphemeridesRequest` | `src/AmazonGroundStation/Models/EphemeridesRequest.cs` |
| `ListEphemeridesResponse` | `src/AmazonGroundStation/Models/ListEphemeridesResponse.cs` |
| `ListEphemeridesError` | `src/AmazonGroundStation/Errors/ListEphemeridesError.cs` |
| `InvalidParameterException` | `src/AmazonGroundStation/Models/InvalidParameterException.cs` |
| `ResourceNotFoundException` | `src/AmazonGroundStation/Models/ResourceNotFoundException.cs` |
| `DependencyException` | `src/AmazonGroundStation/Models/DependencyException.cs` |

