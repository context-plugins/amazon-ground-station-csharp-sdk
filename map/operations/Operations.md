<!-- Generated file — do not edit; regenerated with the SDK. -->

# Operations — operations

Accessor: `client.Operations` · Source: `src/AmazonGroundStation/Api/Operations.cs` · 4 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateDataflowEndpointGroupV2

- **Auth**: `options.Sigv4`
- **Signature**: `CreateDataflowEndpointGroupV2(CreateDataflowEndpointGroupV2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `CreateDataflowEndpointGroupV2Response`
- **Error**: `ApiException<CreateDataflowEndpointGroupV2Error>` — **Case A (typed)**
- **Error accessors**: `TryGetServiceQuotaExceededException([NotNullWhen(true)] out ServiceQuotaExceededException? value)` [402] · `TryGetInvalidParameterException([NotNullWhen(true)] out InvalidParameterException? value)` [431] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [434] · `TryGetDependencyException([NotNullWhen(true)] out DependencyException? value)` [531] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateDataflowEndpointGroupV2Request` | `src/AmazonGroundStation/Requests/Operations/CreateDataflowEndpointGroupV2Request.cs` |
| `DataflowEndpointGroupV2Request` | `src/AmazonGroundStation/Models/DataflowEndpointGroupV2Request.cs` |
| `CreateDataflowEndpointGroupV2Response` | `src/AmazonGroundStation/Models/CreateDataflowEndpointGroupV2Response.cs` |
| `CreateDataflowEndpointGroupV2Error` | `src/AmazonGroundStation/Errors/CreateDataflowEndpointGroupV2Error.cs` |
| `ServiceQuotaExceededException` | `src/AmazonGroundStation/Models/ServiceQuotaExceededException.cs` |
| `InvalidParameterException` | `src/AmazonGroundStation/Models/InvalidParameterException.cs` |
| `ResourceNotFoundException` | `src/AmazonGroundStation/Models/ResourceNotFoundException.cs` |
| `DependencyException` | `src/AmazonGroundStation/Models/DependencyException.cs` |

### GetAgentTaskResponseUrl

- **Auth**: `options.Sigv4`
- **Signature**: `GetAgentTaskResponseUrl(GetAgentTaskResponseUrlRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `AgentId`, `TaskId`
- **Returns**: `GetAgentTaskResponseUrlResponse`
- **Error**: `ApiException<GetAgentTaskResponseUrlError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidParameterException([NotNullWhen(true)] out InvalidParameterException? value)` [431] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [434] · `TryGetDependencyException([NotNullWhen(true)] out DependencyException? value)` [531] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetAgentTaskResponseUrlRequest` | `src/AmazonGroundStation/Requests/Operations/GetAgentTaskResponseUrlRequest.cs` |
| `GetAgentTaskResponseUrlResponse` | `src/AmazonGroundStation/Models/GetAgentTaskResponseUrlResponse.cs` |
| `GetAgentTaskResponseUrlError` | `src/AmazonGroundStation/Errors/GetAgentTaskResponseUrlError.cs` |
| `InvalidParameterException` | `src/AmazonGroundStation/Models/InvalidParameterException.cs` |
| `ResourceNotFoundException` | `src/AmazonGroundStation/Models/ResourceNotFoundException.cs` |
| `DependencyException` | `src/AmazonGroundStation/Models/DependencyException.cs` |

### ListAntennas

- **Auth**: `options.Sigv4`
- **Signature**: `ListAntennas(ListAntennasRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `GroundStationId`
- **Query params (wire ← C#)**: `maxResults` ← `MaxResults`, `nextToken` ← `NextToken`
- **Returns**: `ListAntennasResponse`
- **Error**: `ApiException<ListAntennasError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidParameterException([NotNullWhen(true)] out InvalidParameterException? value)` [431] · `TryGetDependencyException([NotNullWhen(true)] out DependencyException? value)` [531] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListAntennasRequest` | `src/AmazonGroundStation/Requests/Operations/ListAntennasRequest.cs` |
| `ListAntennasResponse` | `src/AmazonGroundStation/Models/ListAntennasResponse.cs` |
| `ListAntennasError` | `src/AmazonGroundStation/Errors/ListAntennasError.cs` |
| `InvalidParameterException` | `src/AmazonGroundStation/Models/InvalidParameterException.cs` |
| `DependencyException` | `src/AmazonGroundStation/Models/DependencyException.cs` |

### ListGroundStationReservations

- **Auth**: `options.Sigv4`
- **Signature**: `ListGroundStationReservations(ListGroundStationReservationsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `GroundStationId`, `StartTime`, `EndTime`
- **Query params (wire ← C#)**: `startTime` ← `StartTime`, `endTime` ← `EndTime`, `reservationTypes` ← `ReservationTypes`, `maxResults` ← `MaxResults`, `nextToken` ← `NextToken`
- **Returns**: `ListGroundStationReservationsResponse`
- **Error**: `ApiException<ListGroundStationReservationsError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidParameterException([NotNullWhen(true)] out InvalidParameterException? value)` [431] · `TryGetDependencyException([NotNullWhen(true)] out DependencyException? value)` [531] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListGroundStationReservationsRequest` | `src/AmazonGroundStation/Requests/Operations/ListGroundStationReservationsRequest.cs` |
| `ReservationTypeListGroundStationReservations` | `src/AmazonGroundStation/Models/Enums/ReservationTypeListGroundStationReservations.cs` |
| `ListGroundStationReservationsResponse` | `src/AmazonGroundStation/Models/ListGroundStationReservationsResponse.cs` |
| `ListGroundStationReservationsError` | `src/AmazonGroundStation/Errors/ListGroundStationReservationsError.cs` |
| `InvalidParameterException` | `src/AmazonGroundStation/Models/InvalidParameterException.cs` |
| `DependencyException` | `src/AmazonGroundStation/Models/DependencyException.cs` |

