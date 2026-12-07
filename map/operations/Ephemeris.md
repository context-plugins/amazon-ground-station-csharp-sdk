<!-- Generated file — do not edit; regenerated with the SDK. -->

# Ephemeris — operations

Accessor: `client.Ephemeris` · Source: `src/AmazonGroundStation/Api/Ephemeris.cs` · 4 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateEphemeris

- **Auth**: `options.Sigv4`
- **Signature**: `CreateEphemeris(CreateEphemerisRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `EphemerisIdResponse`
- **Error**: `ApiException<CreateEphemerisError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidParameterException([NotNullWhen(true)] out InvalidParameterException? value)` [431] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [434] · `TryGetDependencyException([NotNullWhen(true)] out DependencyException? value)` [531] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateEphemerisRequest` | `src/AmazonGroundStation/Requests/Ephemeris/CreateEphemerisRequest.cs` |
| `EphemerisRequest` | `src/AmazonGroundStation/Models/EphemerisRequest.cs` |
| `EphemerisIdResponse` | `src/AmazonGroundStation/Models/EphemerisIdResponse.cs` |
| `CreateEphemerisError` | `src/AmazonGroundStation/Errors/CreateEphemerisError.cs` |
| `InvalidParameterException` | `src/AmazonGroundStation/Models/InvalidParameterException.cs` |
| `ResourceNotFoundException` | `src/AmazonGroundStation/Models/ResourceNotFoundException.cs` |
| `DependencyException` | `src/AmazonGroundStation/Models/DependencyException.cs` |

### DeleteEphemeris

- **Auth**: `options.Sigv4`
- **Signature**: `DeleteEphemeris(DeleteEphemerisRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `EphemerisId`
- **Returns**: `EphemerisIdResponse`
- **Error**: `ApiException<DeleteEphemerisError>` — **Case A (typed)**
- **Error accessors**: `TryGetResourceInUseException([NotNullWhen(true)] out ResourceInUseException? value)` [409] · `TryGetInvalidParameterException([NotNullWhen(true)] out InvalidParameterException? value)` [431] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [434] · `TryGetDependencyException([NotNullWhen(true)] out DependencyException? value)` [531] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteEphemerisRequest` | `src/AmazonGroundStation/Requests/Ephemeris/DeleteEphemerisRequest.cs` |
| `EphemerisIdResponse` | `src/AmazonGroundStation/Models/EphemerisIdResponse.cs` |
| `DeleteEphemerisError` | `src/AmazonGroundStation/Errors/DeleteEphemerisError.cs` |
| `ResourceInUseException` | `src/AmazonGroundStation/Models/ResourceInUseException.cs` |
| `InvalidParameterException` | `src/AmazonGroundStation/Models/InvalidParameterException.cs` |
| `ResourceNotFoundException` | `src/AmazonGroundStation/Models/ResourceNotFoundException.cs` |
| `DependencyException` | `src/AmazonGroundStation/Models/DependencyException.cs` |

### DescribeEphemeris

- **Auth**: `options.Sigv4`
- **Signature**: `DescribeEphemeris(DescribeEphemerisRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `EphemerisId`
- **Returns**: `DescribeEphemerisResponse`
- **Error**: `ApiException<DescribeEphemerisError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidParameterException([NotNullWhen(true)] out InvalidParameterException? value)` [431] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [434] · `TryGetDependencyException([NotNullWhen(true)] out DependencyException? value)` [531] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeEphemerisRequest` | `src/AmazonGroundStation/Requests/Ephemeris/DescribeEphemerisRequest.cs` |
| `DescribeEphemerisResponse` | `src/AmazonGroundStation/Models/DescribeEphemerisResponse.cs` |
| `DescribeEphemerisError` | `src/AmazonGroundStation/Errors/DescribeEphemerisError.cs` |
| `InvalidParameterException` | `src/AmazonGroundStation/Models/InvalidParameterException.cs` |
| `ResourceNotFoundException` | `src/AmazonGroundStation/Models/ResourceNotFoundException.cs` |
| `DependencyException` | `src/AmazonGroundStation/Models/DependencyException.cs` |

### UpdateEphemeris

- **Auth**: `options.Sigv4`
- **Signature**: `UpdateEphemeris(UpdateEphemerisRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `EphemerisId`
- **Returns**: `EphemerisIdResponse`
- **Error**: `ApiException<UpdateEphemerisError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidParameterException([NotNullWhen(true)] out InvalidParameterException? value)` [431] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [434] · `TryGetDependencyException([NotNullWhen(true)] out DependencyException? value)` [531] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateEphemerisRequest` | `src/AmazonGroundStation/Requests/Ephemeris/UpdateEphemerisRequest.cs` |
| `EphemerisRequestUpdateEphemeris` | `src/AmazonGroundStation/Models/EphemerisRequestUpdateEphemeris.cs` |
| `EphemerisIdResponse` | `src/AmazonGroundStation/Models/EphemerisIdResponse.cs` |
| `UpdateEphemerisError` | `src/AmazonGroundStation/Errors/UpdateEphemerisError.cs` |
| `InvalidParameterException` | `src/AmazonGroundStation/Models/InvalidParameterException.cs` |
| `ResourceNotFoundException` | `src/AmazonGroundStation/Models/ResourceNotFoundException.cs` |
| `DependencyException` | `src/AmazonGroundStation/Models/DependencyException.cs` |

