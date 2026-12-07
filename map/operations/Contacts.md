<!-- Generated file — do not edit; regenerated with the SDK. -->

# Contacts — operations

Accessor: `client.Contacts` · Source: `src/AmazonGroundStation/Api/Contacts.cs` · 1 operation

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### ListContacts2

- **Auth**: `options.Sigv4`
- **Signature**: `ListContacts2(ListContacts2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `ListContactsResponse`
- **Error**: `ApiException<ListContacts2Error>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidParameterException([NotNullWhen(true)] out InvalidParameterException? value)` [431] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [434] · `TryGetDependencyException([NotNullWhen(true)] out DependencyException? value)` [531] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListContacts2Request` | `src/AmazonGroundStation/Requests/Contacts/ListContacts2Request.cs` |
| `ContactsRequest` | `src/AmazonGroundStation/Models/ContactsRequest.cs` |
| `ListContactsResponse` | `src/AmazonGroundStation/Models/ListContactsResponse.cs` |
| `ListContacts2Error` | `src/AmazonGroundStation/Errors/ListContacts2Error.cs` |
| `InvalidParameterException` | `src/AmazonGroundStation/Models/InvalidParameterException.cs` |
| `ResourceNotFoundException` | `src/AmazonGroundStation/Models/ResourceNotFoundException.cs` |
| `DependencyException` | `src/AmazonGroundStation/Models/DependencyException.cs` |

