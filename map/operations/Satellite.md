<!-- Generated file — do not edit; regenerated with the SDK. -->

# Satellite — operations

Accessor: `client.Satellite` · Source: `src/AmazonGroundStation/Api/Satellite.cs` · 2 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### GetSatellite

- **Auth**: `options.Sigv4`
- **Signature**: `GetSatellite(GetSatelliteRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `SatelliteId`
- **Returns**: `GetSatelliteResponse`
- **Error**: `ApiException<GetSatelliteError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidParameterException([NotNullWhen(true)] out InvalidParameterException? value)` [431] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [434] · `TryGetDependencyException([NotNullWhen(true)] out DependencyException? value)` [531] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetSatelliteRequest` | `src/AmazonGroundStation/Requests/Satellite/GetSatelliteRequest.cs` |
| `GetSatelliteResponse` | `src/AmazonGroundStation/Models/GetSatelliteResponse.cs` |
| `GetSatelliteError` | `src/AmazonGroundStation/Errors/GetSatelliteError.cs` |
| `InvalidParameterException` | `src/AmazonGroundStation/Models/InvalidParameterException.cs` |
| `ResourceNotFoundException` | `src/AmazonGroundStation/Models/ResourceNotFoundException.cs` |
| `DependencyException` | `src/AmazonGroundStation/Models/DependencyException.cs` |

### ListSatellites

- **Auth**: `options.Sigv4`
- **Signature**: `ListSatellites(ListSatellitesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `maxResults` ← `MaxResults`, `nextToken` ← `NextToken`
- **Returns**: `ListSatellitesResponse`
- **Error**: `ApiException<ListSatellitesError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidParameterException([NotNullWhen(true)] out InvalidParameterException? value)` [431] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [434] · `TryGetDependencyException([NotNullWhen(true)] out DependencyException? value)` [531] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListSatellitesRequest` | `src/AmazonGroundStation/Requests/Satellite/ListSatellitesRequest.cs` |
| `ListSatellitesResponse` | `src/AmazonGroundStation/Models/ListSatellitesResponse.cs` |
| `ListSatellitesError` | `src/AmazonGroundStation/Errors/ListSatellitesError.cs` |
| `InvalidParameterException` | `src/AmazonGroundStation/Models/InvalidParameterException.cs` |
| `ResourceNotFoundException` | `src/AmazonGroundStation/Models/ResourceNotFoundException.cs` |
| `DependencyException` | `src/AmazonGroundStation/Models/DependencyException.cs` |

