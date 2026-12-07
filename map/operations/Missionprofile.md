<!-- Generated file — do not edit; regenerated with the SDK. -->

# Missionprofile — operations

Accessor: `client.Missionprofile` · Source: `src/AmazonGroundStation/Api/Missionprofile.cs` · 5 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateMissionProfile

- **Auth**: `options.Sigv4`
- **Signature**: `CreateMissionProfile(CreateMissionProfileRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `MissionProfileIdResponse`
- **Error**: `ApiException<CreateMissionProfileError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidParameterException([NotNullWhen(true)] out InvalidParameterException? value)` [431] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [434] · `TryGetDependencyException([NotNullWhen(true)] out DependencyException? value)` [531] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateMissionProfileRequest` | `src/AmazonGroundStation/Requests/Missionprofile/CreateMissionProfileRequest.cs` |
| `MissionprofileRequest` | `src/AmazonGroundStation/Models/MissionprofileRequest.cs` |
| `MissionProfileIdResponse` | `src/AmazonGroundStation/Models/MissionProfileIdResponse.cs` |
| `CreateMissionProfileError` | `src/AmazonGroundStation/Errors/CreateMissionProfileError.cs` |
| `InvalidParameterException` | `src/AmazonGroundStation/Models/InvalidParameterException.cs` |
| `ResourceNotFoundException` | `src/AmazonGroundStation/Models/ResourceNotFoundException.cs` |
| `DependencyException` | `src/AmazonGroundStation/Models/DependencyException.cs` |

### DeleteMissionProfile

- **Auth**: `options.Sigv4`
- **Signature**: `DeleteMissionProfile(DeleteMissionProfileRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `MissionProfileId`
- **Returns**: `MissionProfileIdResponse`
- **Error**: `ApiException<DeleteMissionProfileError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidParameterException([NotNullWhen(true)] out InvalidParameterException? value)` [431] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [434] · `TryGetDependencyException([NotNullWhen(true)] out DependencyException? value)` [531] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteMissionProfileRequest` | `src/AmazonGroundStation/Requests/Missionprofile/DeleteMissionProfileRequest.cs` |
| `MissionProfileIdResponse` | `src/AmazonGroundStation/Models/MissionProfileIdResponse.cs` |
| `DeleteMissionProfileError` | `src/AmazonGroundStation/Errors/DeleteMissionProfileError.cs` |
| `InvalidParameterException` | `src/AmazonGroundStation/Models/InvalidParameterException.cs` |
| `ResourceNotFoundException` | `src/AmazonGroundStation/Models/ResourceNotFoundException.cs` |
| `DependencyException` | `src/AmazonGroundStation/Models/DependencyException.cs` |

### GetMissionProfile

- **Auth**: `options.Sigv4`
- **Signature**: `GetMissionProfile(GetMissionProfileRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `MissionProfileId`
- **Returns**: `GetMissionProfileResponse`
- **Error**: `ApiException<GetMissionProfileError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidParameterException([NotNullWhen(true)] out InvalidParameterException? value)` [431] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [434] · `TryGetDependencyException([NotNullWhen(true)] out DependencyException? value)` [531] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetMissionProfileRequest` | `src/AmazonGroundStation/Requests/Missionprofile/GetMissionProfileRequest.cs` |
| `GetMissionProfileResponse` | `src/AmazonGroundStation/Models/GetMissionProfileResponse.cs` |
| `GetMissionProfileError` | `src/AmazonGroundStation/Errors/GetMissionProfileError.cs` |
| `InvalidParameterException` | `src/AmazonGroundStation/Models/InvalidParameterException.cs` |
| `ResourceNotFoundException` | `src/AmazonGroundStation/Models/ResourceNotFoundException.cs` |
| `DependencyException` | `src/AmazonGroundStation/Models/DependencyException.cs` |

### ListMissionProfiles

- **Auth**: `options.Sigv4`
- **Signature**: `ListMissionProfiles(ListMissionProfilesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `maxResults` ← `MaxResults`, `nextToken` ← `NextToken`
- **Returns**: `ListMissionProfilesResponse`
- **Error**: `ApiException<ListMissionProfilesError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidParameterException([NotNullWhen(true)] out InvalidParameterException? value)` [431] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [434] · `TryGetDependencyException([NotNullWhen(true)] out DependencyException? value)` [531] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListMissionProfilesRequest` | `src/AmazonGroundStation/Requests/Missionprofile/ListMissionProfilesRequest.cs` |
| `ListMissionProfilesResponse` | `src/AmazonGroundStation/Models/ListMissionProfilesResponse.cs` |
| `ListMissionProfilesError` | `src/AmazonGroundStation/Errors/ListMissionProfilesError.cs` |
| `InvalidParameterException` | `src/AmazonGroundStation/Models/InvalidParameterException.cs` |
| `ResourceNotFoundException` | `src/AmazonGroundStation/Models/ResourceNotFoundException.cs` |
| `DependencyException` | `src/AmazonGroundStation/Models/DependencyException.cs` |

### UpdateMissionProfile

- **Auth**: `options.Sigv4`
- **Signature**: `UpdateMissionProfile(UpdateMissionProfileRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `MissionProfileId`
- **Returns**: `MissionProfileIdResponse`
- **Error**: `ApiException<UpdateMissionProfileError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidParameterException([NotNullWhen(true)] out InvalidParameterException? value)` [431] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [434] · `TryGetDependencyException([NotNullWhen(true)] out DependencyException? value)` [531] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateMissionProfileRequest` | `src/AmazonGroundStation/Requests/Missionprofile/UpdateMissionProfileRequest.cs` |
| `MissionprofileRequestUpdateMissionProfile` | `src/AmazonGroundStation/Models/MissionprofileRequestUpdateMissionProfile.cs` |
| `MissionProfileIdResponse` | `src/AmazonGroundStation/Models/MissionProfileIdResponse.cs` |
| `UpdateMissionProfileError` | `src/AmazonGroundStation/Errors/UpdateMissionProfileError.cs` |
| `InvalidParameterException` | `src/AmazonGroundStation/Models/InvalidParameterException.cs` |
| `ResourceNotFoundException` | `src/AmazonGroundStation/Models/ResourceNotFoundException.cs` |
| `DependencyException` | `src/AmazonGroundStation/Models/DependencyException.cs` |

