<!-- Generated file — do not edit; regenerated with the SDK. -->

# Groundstation — operations

Accessor: `client.Groundstation` · Source: `src/AmazonGroundStation/Api/Groundstation.cs` · 1 operation

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### ListGroundStations

- **Auth**: `options.Sigv4`
- **Signature**: `ListGroundStations(ListGroundStationsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `satelliteId` ← `SatelliteId`, `maxResults` ← `MaxResults`, `nextToken` ← `NextToken`
- **Returns**: `ListGroundStationsResponse`
- **Error**: `ApiException<ListGroundStationsError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidParameterException([NotNullWhen(true)] out InvalidParameterException? value)` [431] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [434] · `TryGetDependencyException([NotNullWhen(true)] out DependencyException? value)` [531] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListGroundStationsRequest` | `src/AmazonGroundStation/Requests/Groundstation/ListGroundStationsRequest.cs` |
| `ListGroundStationsResponse` | `src/AmazonGroundStation/Models/ListGroundStationsResponse.cs` |
| `ListGroundStationsError` | `src/AmazonGroundStation/Errors/ListGroundStationsError.cs` |
| `InvalidParameterException` | `src/AmazonGroundStation/Models/InvalidParameterException.cs` |
| `ResourceNotFoundException` | `src/AmazonGroundStation/Models/ResourceNotFoundException.cs` |
| `DependencyException` | `src/AmazonGroundStation/Models/DependencyException.cs` |

