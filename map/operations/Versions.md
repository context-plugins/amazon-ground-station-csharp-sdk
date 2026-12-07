<!-- Generated file — do not edit; regenerated with the SDK. -->

# Versions — operations

Accessor: `client.Versions` · Source: `src/AmazonGroundStation/Api/Versions.cs` · 3 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### DescribeContactVersion

- **Auth**: `options.Sigv4`
- **Signature**: `DescribeContactVersion(DescribeContactVersionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ContactId`, `VersionId`
- **Returns**: `DescribeContactVersionResponse`
- **Error**: `ApiException<DescribeContactVersionError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidParameterException([NotNullWhen(true)] out InvalidParameterException? value)` [431] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [434] · `TryGetDependencyException([NotNullWhen(true)] out DependencyException? value)` [531] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeContactVersionRequest` | `src/AmazonGroundStation/Requests/Versions/DescribeContactVersionRequest.cs` |
| `DescribeContactVersionResponse` | `src/AmazonGroundStation/Models/DescribeContactVersionResponse.cs` |
| `DescribeContactVersionError` | `src/AmazonGroundStation/Errors/DescribeContactVersionError.cs` |
| `InvalidParameterException` | `src/AmazonGroundStation/Models/InvalidParameterException.cs` |
| `ResourceNotFoundException` | `src/AmazonGroundStation/Models/ResourceNotFoundException.cs` |
| `DependencyException` | `src/AmazonGroundStation/Models/DependencyException.cs` |

### ListContactVersions

- **Auth**: `options.Sigv4`
- **Signature**: `ListContactVersions(ListContactVersionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ContactId`
- **Query params (wire ← C#)**: `maxResults` ← `MaxResults`, `nextToken` ← `NextToken`
- **Returns**: `ListContactVersionsResponse`
- **Error**: `ApiException<ListContactVersionsError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidParameterException([NotNullWhen(true)] out InvalidParameterException? value)` [431] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [434] · `TryGetDependencyException([NotNullWhen(true)] out DependencyException? value)` [531] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListContactVersionsRequest` | `src/AmazonGroundStation/Requests/Versions/ListContactVersionsRequest.cs` |
| `ListContactVersionsResponse` | `src/AmazonGroundStation/Models/ListContactVersionsResponse.cs` |
| `ListContactVersionsError` | `src/AmazonGroundStation/Errors/ListContactVersionsError.cs` |
| `InvalidParameterException` | `src/AmazonGroundStation/Models/InvalidParameterException.cs` |
| `ResourceNotFoundException` | `src/AmazonGroundStation/Models/ResourceNotFoundException.cs` |
| `DependencyException` | `src/AmazonGroundStation/Models/DependencyException.cs` |

### UpdateContact

- **Auth**: `options.Sigv4`
- **Signature**: `UpdateContact(UpdateContactRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ContactId`
- **Returns**: `UpdateContactResponse`
- **Error**: `ApiException<UpdateContactError>` — **Case A (typed)**
- **Error accessors**: `TryGetResourceLimitExceededException([NotNullWhen(true)] out ResourceLimitExceededException? value)` [429] · `TryGetInvalidParameterException([NotNullWhen(true)] out InvalidParameterException? value)` [431] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [434] · `TryGetDependencyException([NotNullWhen(true)] out DependencyException? value)` [531] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateContactRequest` | `src/AmazonGroundStation/Requests/Versions/UpdateContactRequest.cs` |
| `ContactVersionsRequest` | `src/AmazonGroundStation/Models/ContactVersionsRequest.cs` |
| `UpdateContactResponse` | `src/AmazonGroundStation/Models/UpdateContactResponse.cs` |
| `UpdateContactError` | `src/AmazonGroundStation/Errors/UpdateContactError.cs` |
| `ResourceLimitExceededException` | `src/AmazonGroundStation/Models/ResourceLimitExceededException.cs` |
| `InvalidParameterException` | `src/AmazonGroundStation/Models/InvalidParameterException.cs` |
| `ResourceNotFoundException` | `src/AmazonGroundStation/Models/ResourceNotFoundException.cs` |
| `DependencyException` | `src/AmazonGroundStation/Models/DependencyException.cs` |

