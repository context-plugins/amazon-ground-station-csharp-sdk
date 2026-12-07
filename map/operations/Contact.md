<!-- Generated file — do not edit; regenerated with the SDK. -->

# Contact — operations

Accessor: `client.Contact` · Source: `src/AmazonGroundStation/Api/Contact.cs` · 4 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CancelContact

- **Auth**: `options.Sigv4`
- **Signature**: `CancelContact(CancelContactRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ContactId`
- **Returns**: `ContactIdResponse`
- **Error**: `ApiException<CancelContactError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidParameterException([NotNullWhen(true)] out InvalidParameterException? value)` [431] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [434] · `TryGetDependencyException([NotNullWhen(true)] out DependencyException? value)` [531] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CancelContactRequest` | `src/AmazonGroundStation/Requests/Contact/CancelContactRequest.cs` |
| `ContactIdResponse` | `src/AmazonGroundStation/Models/ContactIdResponse.cs` |
| `CancelContactError` | `src/AmazonGroundStation/Errors/CancelContactError.cs` |
| `InvalidParameterException` | `src/AmazonGroundStation/Models/InvalidParameterException.cs` |
| `ResourceNotFoundException` | `src/AmazonGroundStation/Models/ResourceNotFoundException.cs` |
| `DependencyException` | `src/AmazonGroundStation/Models/DependencyException.cs` |

### DescribeContact

- **Auth**: `options.Sigv4`
- **Signature**: `DescribeContact(DescribeContactRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ContactId`
- **Returns**: `DescribeContactResponse`
- **Error**: `ApiException<DescribeContactError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidParameterException([NotNullWhen(true)] out InvalidParameterException? value)` [431] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [434] · `TryGetDependencyException([NotNullWhen(true)] out DependencyException? value)` [531] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeContactRequest` | `src/AmazonGroundStation/Requests/Contact/DescribeContactRequest.cs` |
| `DescribeContactResponse` | `src/AmazonGroundStation/Models/DescribeContactResponse.cs` |
| `DescribeContactError` | `src/AmazonGroundStation/Errors/DescribeContactError.cs` |
| `InvalidParameterException` | `src/AmazonGroundStation/Models/InvalidParameterException.cs` |
| `ResourceNotFoundException` | `src/AmazonGroundStation/Models/ResourceNotFoundException.cs` |
| `DependencyException` | `src/AmazonGroundStation/Models/DependencyException.cs` |

### ListContacts

- **Auth**: `options.Sigv4`
- **Signature**: `ListContacts(ListContactsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `ListContactsResponse`
- **Error**: `ApiException<ListContactsError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidParameterException([NotNullWhen(true)] out InvalidParameterException? value)` [431] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [434] · `TryGetDependencyException([NotNullWhen(true)] out DependencyException? value)` [531] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListContactsRequest` | `src/AmazonGroundStation/Requests/Contact/ListContactsRequest.cs` |
| `ContactsRequest` | `src/AmazonGroundStation/Models/ContactsRequest.cs` |
| `ListContactsResponse` | `src/AmazonGroundStation/Models/ListContactsResponse.cs` |
| `ListContactsError` | `src/AmazonGroundStation/Errors/ListContactsError.cs` |
| `InvalidParameterException` | `src/AmazonGroundStation/Models/InvalidParameterException.cs` |
| `ResourceNotFoundException` | `src/AmazonGroundStation/Models/ResourceNotFoundException.cs` |
| `DependencyException` | `src/AmazonGroundStation/Models/DependencyException.cs` |

### ReserveContact

- **Auth**: `options.Sigv4`
- **Signature**: `ReserveContact(ReserveContactRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `ContactIdResponse`
- **Error**: `ApiException<ReserveContactError>` — **Case A (typed)**
- **Error accessors**: `TryGetResourceLimitExceededException([NotNullWhen(true)] out ResourceLimitExceededException? value)` [429] · `TryGetInvalidParameterException([NotNullWhen(true)] out InvalidParameterException? value)` [431] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [434] · `TryGetDependencyException([NotNullWhen(true)] out DependencyException? value)` [531] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ReserveContactRequest` | `src/AmazonGroundStation/Requests/Contact/ReserveContactRequest.cs` |
| `ContactRequest` | `src/AmazonGroundStation/Models/ContactRequest.cs` |
| `ContactIdResponse` | `src/AmazonGroundStation/Models/ContactIdResponse.cs` |
| `ReserveContactError` | `src/AmazonGroundStation/Errors/ReserveContactError.cs` |
| `ResourceLimitExceededException` | `src/AmazonGroundStation/Models/ResourceLimitExceededException.cs` |
| `InvalidParameterException` | `src/AmazonGroundStation/Models/InvalidParameterException.cs` |
| `ResourceNotFoundException` | `src/AmazonGroundStation/Models/ResourceNotFoundException.cs` |
| `DependencyException` | `src/AmazonGroundStation/Models/DependencyException.cs` |

