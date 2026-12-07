# Reference

Every operation below is shown in its throwing form. On an error status it throws `ApiException<TError>` — the status code, headers, content type and the operation's error type, `RawError` (the raw body) when the spec declares none — and where an operation offers an `…AsResult` sibling, that sibling returns `ApiResult<TResponse, TError>` instead. A request that produces no usable response surfaces as `SdkConnectionException` or `SdkTimeoutException`, a body that does not match the documented response type as `ResponseDeserializationException`, and a required credential that is not configured, or one that cannot be applied, as `AuthSchemeException`; all of them derive from `SdkException` and name the failed call. See [README → Error Handling](README.md#error-handling).

Every operation also takes an optional `RequestOptions`, after its request record when it has one. It changes the timeout, the number of retries, the headers, the log level or the hooks for that one call. See [README → Per-request options](README.md#per-request-options).

> Source: [AmazonGroundStationClient](src/AmazonGroundStation/AmazonGroundStationClient.cs)

## Agent

> Source: [Agent](src/AmazonGroundStation/Api/Agent.cs)

<details>
<summary><code>Task&lt;GetAgentConfigurationResponse&gt; GetAgentConfiguration(GetAgentConfigurationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

For use by AWS Ground Station Agent and shouldn't be called directly. Gets the latest configuration information for a registered agent.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Agent.GetAgentConfiguration(new GetAgentConfigurationRequest
    {
        AgentId = "some example string",
    });
    // TODO: Handle 'response' of type GetAgentConfigurationResponse
}
catch (ApiException<GetAgentConfigurationError> ex)
{
    if (ex.Error.TryGetInvalidParameterException(out var error))
    {
        // TODO: Handle 'error' of type InvalidParameterException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetAgentConfigurationRequest](src/AmazonGroundStation/Requests/Agent/GetAgentConfigurationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetAgentConfigurationResponse](src/AmazonGroundStation/Models/GetAgentConfigurationResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonGroundStation/Core/Exceptions/ApiException.cs)&lt;[GetAgentConfigurationError](src/AmazonGroundStation/Errors/GetAgentConfigurationError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;RegisterAgentResponse&gt; RegisterAgent(RegisterAgentRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

For use by AWS Ground Station Agent and shouldn't be called directly. Registers a new agent with AWS Ground Station.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Agent.RegisterAgent(new RegisterAgentRequest());
    // TODO: Handle 'response' of type RegisterAgentResponse
}
catch (ApiException<RegisterAgentError> ex)
{
    if (ex.Error.TryGetInvalidParameterException(out var error))
    {
        // TODO: Handle 'error' of type InvalidParameterException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[RegisterAgentRequest](src/AmazonGroundStation/Requests/Agent/RegisterAgentRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[RegisterAgentResponse](src/AmazonGroundStation/Models/RegisterAgentResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonGroundStation/Core/Exceptions/ApiException.cs)&lt;[RegisterAgentError](src/AmazonGroundStation/Errors/RegisterAgentError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;UpdateAgentStatusResponse&gt; UpdateAgentStatus(UpdateAgentStatusRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

For use by AWS Ground Station Agent and shouldn't be called directly. Update the status of the agent.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Agent.UpdateAgentStatus(new UpdateAgentStatusRequest
    {
        AgentId = "some example string",
    });
    // TODO: Handle 'response' of type UpdateAgentStatusResponse
}
catch (ApiException<UpdateAgentStatusError> ex)
{
    if (ex.Error.TryGetInvalidParameterException(out var error))
    {
        // TODO: Handle 'error' of type InvalidParameterException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateAgentStatusRequest](src/AmazonGroundStation/Requests/Agent/UpdateAgentStatusRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[UpdateAgentStatusResponse](src/AmazonGroundStation/Models/UpdateAgentStatusResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonGroundStation/Core/Exceptions/ApiException.cs)&lt;[UpdateAgentStatusError](src/AmazonGroundStation/Errors/UpdateAgentStatusError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Config

> Source: [Config](src/AmazonGroundStation/Api/Config.cs)

<details>
<summary><code>Task&lt;ConfigIdResponse&gt; CreateConfig(CreateConfigRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates a Config with the specified configData parameters. Only one type of configData can be specified.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Config.CreateConfig(new CreateConfigRequest());
    // TODO: Handle 'response' of type ConfigIdResponse
}
catch (ApiException<CreateConfigError> ex)
{
    if (ex.Error.TryGetResourceLimitExceededException(out var error))
    {
        // TODO: Handle 'error' of type ResourceLimitExceededException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateConfigRequest](src/AmazonGroundStation/Requests/Config/CreateConfigRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ConfigIdResponse](src/AmazonGroundStation/Models/ConfigIdResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonGroundStation/Core/Exceptions/ApiException.cs)&lt;[CreateConfigError](src/AmazonGroundStation/Errors/CreateConfigError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ConfigIdResponse&gt; DeleteConfig(DeleteConfigRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes a Config.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Config.DeleteConfig(new DeleteConfigRequest
    {
        ConfigId = "some example string",
        ConfigType = ConfigTypeVariantFzpmzj.AntennaDownlink,
    });
    // TODO: Handle 'response' of type ConfigIdResponse
}
catch (ApiException<DeleteConfigError> ex)
{
    if (ex.Error.TryGetInvalidParameterException(out var error))
    {
        // TODO: Handle 'error' of type InvalidParameterException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteConfigRequest](src/AmazonGroundStation/Requests/Config/DeleteConfigRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ConfigIdResponse](src/AmazonGroundStation/Models/ConfigIdResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonGroundStation/Core/Exceptions/ApiException.cs)&lt;[DeleteConfigError](src/AmazonGroundStation/Errors/DeleteConfigError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetConfigResponse&gt; GetConfig(GetConfigRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns Config information. Only one Config response can be returned.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Config.GetConfig(new GetConfigRequest
    {
        ConfigId = "some example string",
        ConfigType = ConfigTypeVariantFzpmzj.AntennaDownlink,
    });
    // TODO: Handle 'response' of type GetConfigResponse
}
catch (ApiException<GetConfigError> ex)
{
    if (ex.Error.TryGetInvalidParameterException(out var error))
    {
        // TODO: Handle 'error' of type InvalidParameterException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetConfigRequest](src/AmazonGroundStation/Requests/Config/GetConfigRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetConfigResponse](src/AmazonGroundStation/Models/GetConfigResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonGroundStation/Core/Exceptions/ApiException.cs)&lt;[GetConfigError](src/AmazonGroundStation/Errors/GetConfigError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListConfigsResponse&gt; ListConfigs(ListConfigsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns a list of Config objects.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Config.ListConfigs(new ListConfigsRequest());
    // TODO: Handle 'response' of type ListConfigsResponse
}
catch (ApiException<ListConfigsError> ex)
{
    if (ex.Error.TryGetInvalidParameterException(out var error))
    {
        // TODO: Handle 'error' of type InvalidParameterException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListConfigsRequest](src/AmazonGroundStation/Requests/Config/ListConfigsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListConfigsResponse](src/AmazonGroundStation/Models/ListConfigsResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonGroundStation/Core/Exceptions/ApiException.cs)&lt;[ListConfigsError](src/AmazonGroundStation/Errors/ListConfigsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ConfigIdResponse&gt; UpdateConfig(UpdateConfigRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Updates the Config used when scheduling contacts. Updating a Config will not update the execution parameters for existing future contacts scheduled with this Config.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Config.UpdateConfig(new UpdateConfigRequest
    {
        ConfigId = "some example string",
        ConfigType = ConfigTypeVariantFzpmzj.AntennaDownlink,
    });
    // TODO: Handle 'response' of type ConfigIdResponse
}
catch (ApiException<UpdateConfigError> ex)
{
    if (ex.Error.TryGetInvalidParameterException(out var error))
    {
        // TODO: Handle 'error' of type InvalidParameterException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateConfigRequest](src/AmazonGroundStation/Requests/Config/UpdateConfigRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ConfigIdResponse](src/AmazonGroundStation/Models/ConfigIdResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonGroundStation/Core/Exceptions/ApiException.cs)&lt;[UpdateConfigError](src/AmazonGroundStation/Errors/UpdateConfigError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Contact

> Source: [Contact](src/AmazonGroundStation/Api/Contact.cs)

<details>
<summary><code>Task&lt;ContactIdResponse&gt; CancelContact(CancelContactRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Cancels or stops a contact with a specified contact ID based on its position in the contact lifecycle. For contacts that: Have yet to start, the contact will be cancelled. Have started but have yet to finish, the contact will be stopped.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Contact.CancelContact(new CancelContactRequest { ContactId = "some example string" });
    // TODO: Handle 'response' of type ContactIdResponse
}
catch (ApiException<CancelContactError> ex)
{
    if (ex.Error.TryGetInvalidParameterException(out var error))
    {
        // TODO: Handle 'error' of type InvalidParameterException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CancelContactRequest](src/AmazonGroundStation/Requests/Contact/CancelContactRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ContactIdResponse](src/AmazonGroundStation/Models/ContactIdResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonGroundStation/Core/Exceptions/ApiException.cs)&lt;[CancelContactError](src/AmazonGroundStation/Errors/CancelContactError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;DescribeContactResponse&gt; DescribeContact(DescribeContactRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Describes an existing contact.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Contact.DescribeContact(new DescribeContactRequest
    {
        ContactId = "some example string",
    });
    // TODO: Handle 'response' of type DescribeContactResponse
}
catch (ApiException<DescribeContactError> ex)
{
    if (ex.Error.TryGetInvalidParameterException(out var error))
    {
        // TODO: Handle 'error' of type InvalidParameterException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DescribeContactRequest](src/AmazonGroundStation/Requests/Contact/DescribeContactRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[DescribeContactResponse](src/AmazonGroundStation/Models/DescribeContactResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonGroundStation/Core/Exceptions/ApiException.cs)&lt;[DescribeContactError](src/AmazonGroundStation/Errors/DescribeContactError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListContactsResponse&gt; ListContacts(ListContactsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns a list of contacts. If statusList contains AVAILABLE, the request must include groundStation, missionprofileArn, and satelliteArn.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Contact.ListContacts(new ListContactsRequest());
    // TODO: Handle 'response' of type ListContactsResponse
}
catch (ApiException<ListContactsError> ex)
{
    if (ex.Error.TryGetInvalidParameterException(out var error))
    {
        // TODO: Handle 'error' of type InvalidParameterException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListContactsRequest](src/AmazonGroundStation/Requests/Contact/ListContactsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListContactsResponse](src/AmazonGroundStation/Models/ListContactsResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonGroundStation/Core/Exceptions/ApiException.cs)&lt;[ListContactsError](src/AmazonGroundStation/Errors/ListContactsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ContactIdResponse&gt; ReserveContact(ReserveContactRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Reserves a contact using specified parameters.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Contact.ReserveContact(new ReserveContactRequest());
    // TODO: Handle 'response' of type ContactIdResponse
}
catch (ApiException<ReserveContactError> ex)
{
    if (ex.Error.TryGetResourceLimitExceededException(out var error))
    {
        // TODO: Handle 'error' of type ResourceLimitExceededException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ReserveContactRequest](src/AmazonGroundStation/Requests/Contact/ReserveContactRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ContactIdResponse](src/AmazonGroundStation/Models/ContactIdResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonGroundStation/Core/Exceptions/ApiException.cs)&lt;[ReserveContactError](src/AmazonGroundStation/Errors/ReserveContactError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Contacts

> Source: [Contacts](src/AmazonGroundStation/Api/Contacts.cs)

<details>
<summary><code>Task&lt;ListContactsResponse&gt; ListContacts2(ListContacts2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns a list of contacts. If statusList contains AVAILABLE, the request must include groundStation, missionprofileArn, and satelliteArn.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Contacts.ListContacts2(new ListContacts2Request());
    // TODO: Handle 'response' of type ListContactsResponse
}
catch (ApiException<ListContacts2Error> ex)
{
    if (ex.Error.TryGetInvalidParameterException(out var error))
    {
        // TODO: Handle 'error' of type InvalidParameterException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListContacts2Request](src/AmazonGroundStation/Requests/Contacts/ListContacts2Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListContactsResponse](src/AmazonGroundStation/Models/ListContactsResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonGroundStation/Core/Exceptions/ApiException.cs)&lt;[ListContacts2Error](src/AmazonGroundStation/Errors/ListContacts2Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## DataflowEndpointGroup

> Source: [DataflowEndpointGroup](src/AmazonGroundStation/Api/DataflowEndpointGroup.cs)

<details>
<summary><code>Task&lt;DataflowEndpointGroupIdResponse&gt; CreateDataflowEndpointGroup(CreateDataflowEndpointGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates a DataflowEndpoint group containing the specified list of DataflowEndpoint objects. The name field in each endpoint is used in your mission profile DataflowEndpointConfig to specify which endpoints to use during a contact. When a contact uses multiple DataflowEndpointConfig objects, each Config must match a DataflowEndpoint in the same group.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.DataflowEndpointGroup.CreateDataflowEndpointGroup(
        new CreateDataflowEndpointGroupRequest());
    // TODO: Handle 'response' of type DataflowEndpointGroupIdResponse
}
catch (ApiException<CreateDataflowEndpointGroupError> ex)
{
    if (ex.Error.TryGetInvalidParameterException(out var error))
    {
        // TODO: Handle 'error' of type InvalidParameterException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateDataflowEndpointGroupRequest](src/AmazonGroundStation/Requests/DataflowEndpointGroup/CreateDataflowEndpointGroupRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[DataflowEndpointGroupIdResponse](src/AmazonGroundStation/Models/DataflowEndpointGroupIdResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonGroundStation/Core/Exceptions/ApiException.cs)&lt;[CreateDataflowEndpointGroupError](src/AmazonGroundStation/Errors/CreateDataflowEndpointGroupError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;DataflowEndpointGroupIdResponse&gt; DeleteDataflowEndpointGroup(DeleteDataflowEndpointGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes a dataflow endpoint group.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.DataflowEndpointGroup.DeleteDataflowEndpointGroup(new DeleteDataflowEndpointGroupRequest
    {
        DataflowEndpointGroupId = "some example string",
    });
    // TODO: Handle 'response' of type DataflowEndpointGroupIdResponse
}
catch (ApiException<DeleteDataflowEndpointGroupError> ex)
{
    if (ex.Error.TryGetInvalidParameterException(out var error))
    {
        // TODO: Handle 'error' of type InvalidParameterException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteDataflowEndpointGroupRequest](src/AmazonGroundStation/Requests/DataflowEndpointGroup/DeleteDataflowEndpointGroupRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[DataflowEndpointGroupIdResponse](src/AmazonGroundStation/Models/DataflowEndpointGroupIdResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonGroundStation/Core/Exceptions/ApiException.cs)&lt;[DeleteDataflowEndpointGroupError](src/AmazonGroundStation/Errors/DeleteDataflowEndpointGroupError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetDataflowEndpointGroupResponse&gt; GetDataflowEndpointGroup(GetDataflowEndpointGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns the dataflow endpoint group.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.DataflowEndpointGroup.GetDataflowEndpointGroup(new GetDataflowEndpointGroupRequest
    {
        DataflowEndpointGroupId = "some example string",
    });
    // TODO: Handle 'response' of type GetDataflowEndpointGroupResponse
}
catch (ApiException<GetDataflowEndpointGroupError> ex)
{
    if (ex.Error.TryGetInvalidParameterException(out var error))
    {
        // TODO: Handle 'error' of type InvalidParameterException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetDataflowEndpointGroupRequest](src/AmazonGroundStation/Requests/DataflowEndpointGroup/GetDataflowEndpointGroupRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetDataflowEndpointGroupResponse](src/AmazonGroundStation/Models/GetDataflowEndpointGroupResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonGroundStation/Core/Exceptions/ApiException.cs)&lt;[GetDataflowEndpointGroupError](src/AmazonGroundStation/Errors/GetDataflowEndpointGroupError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListDataflowEndpointGroupsResponse&gt; ListDataflowEndpointGroups(ListDataflowEndpointGroupsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns a list of DataflowEndpoint groups.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.DataflowEndpointGroup.ListDataflowEndpointGroups(
        new ListDataflowEndpointGroupsRequest());
    // TODO: Handle 'response' of type ListDataflowEndpointGroupsResponse
}
catch (ApiException<ListDataflowEndpointGroupsError> ex)
{
    if (ex.Error.TryGetInvalidParameterException(out var error))
    {
        // TODO: Handle 'error' of type InvalidParameterException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListDataflowEndpointGroupsRequest](src/AmazonGroundStation/Requests/DataflowEndpointGroup/ListDataflowEndpointGroupsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListDataflowEndpointGroupsResponse](src/AmazonGroundStation/Models/ListDataflowEndpointGroupsResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonGroundStation/Core/Exceptions/ApiException.cs)&lt;[ListDataflowEndpointGroupsError](src/AmazonGroundStation/Errors/ListDataflowEndpointGroupsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Ephemerides

> Source: [Ephemerides](src/AmazonGroundStation/Api/Ephemerides.cs)

<details>
<summary><code>Task&lt;ListEphemeridesResponse&gt; ListEphemerides(ListEphemeridesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

List your existing ephemerides.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Ephemerides.ListEphemerides(new ListEphemeridesRequest());
    // TODO: Handle 'response' of type ListEphemeridesResponse
}
catch (ApiException<ListEphemeridesError> ex)
{
    if (ex.Error.TryGetInvalidParameterException(out var error))
    {
        // TODO: Handle 'error' of type InvalidParameterException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListEphemeridesRequest](src/AmazonGroundStation/Requests/Ephemerides/ListEphemeridesRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListEphemeridesResponse](src/AmazonGroundStation/Models/ListEphemeridesResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonGroundStation/Core/Exceptions/ApiException.cs)&lt;[ListEphemeridesError](src/AmazonGroundStation/Errors/ListEphemeridesError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Ephemeris

> Source: [Ephemeris](src/AmazonGroundStation/Api/Ephemeris.cs)

<details>
<summary><code>Task&lt;EphemerisIdResponse&gt; CreateEphemeris(CreateEphemerisRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Create an ephemeris with your specified EphemerisData.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Ephemeris.CreateEphemeris(new CreateEphemerisRequest());
    // TODO: Handle 'response' of type EphemerisIdResponse
}
catch (ApiException<CreateEphemerisError> ex)
{
    if (ex.Error.TryGetInvalidParameterException(out var error))
    {
        // TODO: Handle 'error' of type InvalidParameterException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateEphemerisRequest](src/AmazonGroundStation/Requests/Ephemeris/CreateEphemerisRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[EphemerisIdResponse](src/AmazonGroundStation/Models/EphemerisIdResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonGroundStation/Core/Exceptions/ApiException.cs)&lt;[CreateEphemerisError](src/AmazonGroundStation/Errors/CreateEphemerisError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;EphemerisIdResponse&gt; DeleteEphemeris(DeleteEphemerisRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Delete an ephemeris.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Ephemeris.DeleteEphemeris(new DeleteEphemerisRequest
    {
        EphemerisId = "some example string",
    });
    // TODO: Handle 'response' of type EphemerisIdResponse
}
catch (ApiException<DeleteEphemerisError> ex)
{
    if (ex.Error.TryGetResourceInUseException(out var error))
    {
        // TODO: Handle 'error' of type ResourceInUseException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteEphemerisRequest](src/AmazonGroundStation/Requests/Ephemeris/DeleteEphemerisRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[EphemerisIdResponse](src/AmazonGroundStation/Models/EphemerisIdResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonGroundStation/Core/Exceptions/ApiException.cs)&lt;[DeleteEphemerisError](src/AmazonGroundStation/Errors/DeleteEphemerisError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;DescribeEphemerisResponse&gt; DescribeEphemeris(DescribeEphemerisRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieve information about an existing ephemeris.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Ephemeris.DescribeEphemeris(new DescribeEphemerisRequest
    {
        EphemerisId = "some example string",
    });
    // TODO: Handle 'response' of type DescribeEphemerisResponse
}
catch (ApiException<DescribeEphemerisError> ex)
{
    if (ex.Error.TryGetInvalidParameterException(out var error))
    {
        // TODO: Handle 'error' of type InvalidParameterException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DescribeEphemerisRequest](src/AmazonGroundStation/Requests/Ephemeris/DescribeEphemerisRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[DescribeEphemerisResponse](src/AmazonGroundStation/Models/DescribeEphemerisResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonGroundStation/Core/Exceptions/ApiException.cs)&lt;[DescribeEphemerisError](src/AmazonGroundStation/Errors/DescribeEphemerisError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;EphemerisIdResponse&gt; UpdateEphemeris(UpdateEphemerisRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Update an existing ephemeris.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Ephemeris.UpdateEphemeris(new UpdateEphemerisRequest
    {
        EphemerisId = "some example string",
    });
    // TODO: Handle 'response' of type EphemerisIdResponse
}
catch (ApiException<UpdateEphemerisError> ex)
{
    if (ex.Error.TryGetInvalidParameterException(out var error))
    {
        // TODO: Handle 'error' of type InvalidParameterException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateEphemerisRequest](src/AmazonGroundStation/Requests/Ephemeris/UpdateEphemerisRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[EphemerisIdResponse](src/AmazonGroundStation/Models/EphemerisIdResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonGroundStation/Core/Exceptions/ApiException.cs)&lt;[UpdateEphemerisError](src/AmazonGroundStation/Errors/UpdateEphemerisError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Groundstation

> Source: [Groundstation](src/AmazonGroundStation/Api/Groundstation.cs)

<details>
<summary><code>Task&lt;ListGroundStationsResponse&gt; ListGroundStations(ListGroundStationsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns a list of ground stations.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Groundstation.ListGroundStations(new ListGroundStationsRequest());
    // TODO: Handle 'response' of type ListGroundStationsResponse
}
catch (ApiException<ListGroundStationsError> ex)
{
    if (ex.Error.TryGetInvalidParameterException(out var error))
    {
        // TODO: Handle 'error' of type InvalidParameterException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListGroundStationsRequest](src/AmazonGroundStation/Requests/Groundstation/ListGroundStationsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListGroundStationsResponse](src/AmazonGroundStation/Models/ListGroundStationsResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonGroundStation/Core/Exceptions/ApiException.cs)&lt;[ListGroundStationsError](src/AmazonGroundStation/Errors/ListGroundStationsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## MinuteUsage

> Source: [MinuteUsage](src/AmazonGroundStation/Api/MinuteUsage.cs)

<details>
<summary><code>Task&lt;GetMinuteUsageResponse&gt; GetMinuteUsage(GetMinuteUsageRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns the number of reserved minutes used by account.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.MinuteUsage.GetMinuteUsage(new GetMinuteUsageRequest());
    // TODO: Handle 'response' of type GetMinuteUsageResponse
}
catch (ApiException<GetMinuteUsageError> ex)
{
    if (ex.Error.TryGetInvalidParameterException(out var error))
    {
        // TODO: Handle 'error' of type InvalidParameterException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetMinuteUsageRequest](src/AmazonGroundStation/Requests/MinuteUsage/GetMinuteUsageRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetMinuteUsageResponse](src/AmazonGroundStation/Models/GetMinuteUsageResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonGroundStation/Core/Exceptions/ApiException.cs)&lt;[GetMinuteUsageError](src/AmazonGroundStation/Errors/GetMinuteUsageError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Missionprofile

> Source: [Missionprofile](src/AmazonGroundStation/Api/Missionprofile.cs)

<details>
<summary><code>Task&lt;MissionProfileIdResponse&gt; CreateMissionProfile(CreateMissionProfileRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates a mission profile. dataflowEdges is a list of lists of strings. Each lower level list of strings has two elements: a from ARN and a to ARN.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Missionprofile.CreateMissionProfile(new CreateMissionProfileRequest());
    // TODO: Handle 'response' of type MissionProfileIdResponse
}
catch (ApiException<CreateMissionProfileError> ex)
{
    if (ex.Error.TryGetInvalidParameterException(out var error))
    {
        // TODO: Handle 'error' of type InvalidParameterException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateMissionProfileRequest](src/AmazonGroundStation/Requests/Missionprofile/CreateMissionProfileRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[MissionProfileIdResponse](src/AmazonGroundStation/Models/MissionProfileIdResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonGroundStation/Core/Exceptions/ApiException.cs)&lt;[CreateMissionProfileError](src/AmazonGroundStation/Errors/CreateMissionProfileError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;MissionProfileIdResponse&gt; DeleteMissionProfile(DeleteMissionProfileRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes a mission profile.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Missionprofile.DeleteMissionProfile(new DeleteMissionProfileRequest
    {
        MissionProfileId = "some example string",
    });
    // TODO: Handle 'response' of type MissionProfileIdResponse
}
catch (ApiException<DeleteMissionProfileError> ex)
{
    if (ex.Error.TryGetInvalidParameterException(out var error))
    {
        // TODO: Handle 'error' of type InvalidParameterException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteMissionProfileRequest](src/AmazonGroundStation/Requests/Missionprofile/DeleteMissionProfileRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[MissionProfileIdResponse](src/AmazonGroundStation/Models/MissionProfileIdResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonGroundStation/Core/Exceptions/ApiException.cs)&lt;[DeleteMissionProfileError](src/AmazonGroundStation/Errors/DeleteMissionProfileError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetMissionProfileResponse&gt; GetMissionProfile(GetMissionProfileRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns a mission profile.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Missionprofile.GetMissionProfile(new GetMissionProfileRequest
    {
        MissionProfileId = "some example string",
    });
    // TODO: Handle 'response' of type GetMissionProfileResponse
}
catch (ApiException<GetMissionProfileError> ex)
{
    if (ex.Error.TryGetInvalidParameterException(out var error))
    {
        // TODO: Handle 'error' of type InvalidParameterException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetMissionProfileRequest](src/AmazonGroundStation/Requests/Missionprofile/GetMissionProfileRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetMissionProfileResponse](src/AmazonGroundStation/Models/GetMissionProfileResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonGroundStation/Core/Exceptions/ApiException.cs)&lt;[GetMissionProfileError](src/AmazonGroundStation/Errors/GetMissionProfileError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListMissionProfilesResponse&gt; ListMissionProfiles(ListMissionProfilesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns a list of mission profiles.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Missionprofile.ListMissionProfiles(new ListMissionProfilesRequest());
    // TODO: Handle 'response' of type ListMissionProfilesResponse
}
catch (ApiException<ListMissionProfilesError> ex)
{
    if (ex.Error.TryGetInvalidParameterException(out var error))
    {
        // TODO: Handle 'error' of type InvalidParameterException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListMissionProfilesRequest](src/AmazonGroundStation/Requests/Missionprofile/ListMissionProfilesRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListMissionProfilesResponse](src/AmazonGroundStation/Models/ListMissionProfilesResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonGroundStation/Core/Exceptions/ApiException.cs)&lt;[ListMissionProfilesError](src/AmazonGroundStation/Errors/ListMissionProfilesError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;MissionProfileIdResponse&gt; UpdateMissionProfile(UpdateMissionProfileRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Updates a mission profile. Updating a mission profile will not update the execution parameters for existing future contacts.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Missionprofile.UpdateMissionProfile(new UpdateMissionProfileRequest
    {
        MissionProfileId = "some example string",
    });
    // TODO: Handle 'response' of type MissionProfileIdResponse
}
catch (ApiException<UpdateMissionProfileError> ex)
{
    if (ex.Error.TryGetInvalidParameterException(out var error))
    {
        // TODO: Handle 'error' of type InvalidParameterException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateMissionProfileRequest](src/AmazonGroundStation/Requests/Missionprofile/UpdateMissionProfileRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[MissionProfileIdResponse](src/AmazonGroundStation/Models/MissionProfileIdResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonGroundStation/Core/Exceptions/ApiException.cs)&lt;[UpdateMissionProfileError](src/AmazonGroundStation/Errors/UpdateMissionProfileError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Operations

> Source: [Operations](src/AmazonGroundStation/Api/Operations.cs)

<details>
<summary><code>Task&lt;CreateDataflowEndpointGroupV2Response&gt; CreateDataflowEndpointGroupV2(CreateDataflowEndpointGroupV2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates a DataflowEndpoint group containing the specified list of Ground Station Agent based endpoints. The name field in each endpoint is used in your mission profile DataflowEndpointConfig to specify which endpoints to use during a contact. When a contact uses multiple DataflowEndpointConfig objects, each Config must match a DataflowEndpoint in the same group.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.CreateDataflowEndpointGroupV2(new CreateDataflowEndpointGroupV2Request());
    // TODO: Handle 'response' of type CreateDataflowEndpointGroupV2Response
}
catch (ApiException<CreateDataflowEndpointGroupV2Error> ex)
{
    if (ex.Error.TryGetServiceQuotaExceededException(out var error))
    {
        // TODO: Handle 'error' of type ServiceQuotaExceededException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateDataflowEndpointGroupV2Request](src/AmazonGroundStation/Requests/Operations/CreateDataflowEndpointGroupV2Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[CreateDataflowEndpointGroupV2Response](src/AmazonGroundStation/Models/CreateDataflowEndpointGroupV2Response.cs)</code>

**OnError**: <code>[ApiException](src/AmazonGroundStation/Core/Exceptions/ApiException.cs)&lt;[CreateDataflowEndpointGroupV2Error](src/AmazonGroundStation/Errors/CreateDataflowEndpointGroupV2Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetAgentTaskResponseUrlResponse&gt; GetAgentTaskResponseUrl(GetAgentTaskResponseUrlRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

For use by AWS Ground Station Agent and shouldn't be called directly. Gets a presigned URL for uploading agent task response logs.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.GetAgentTaskResponseUrl(new GetAgentTaskResponseUrlRequest
    {
        AgentId = "some example string",
        TaskId = "some example string",
    });
    // TODO: Handle 'response' of type GetAgentTaskResponseUrlResponse
}
catch (ApiException<GetAgentTaskResponseUrlError> ex)
{
    if (ex.Error.TryGetInvalidParameterException(out var error))
    {
        // TODO: Handle 'error' of type InvalidParameterException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetAgentTaskResponseUrlRequest](src/AmazonGroundStation/Requests/Operations/GetAgentTaskResponseUrlRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetAgentTaskResponseUrlResponse](src/AmazonGroundStation/Models/GetAgentTaskResponseUrlResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonGroundStation/Core/Exceptions/ApiException.cs)&lt;[GetAgentTaskResponseUrlError](src/AmazonGroundStation/Errors/GetAgentTaskResponseUrlError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListAntennasResponse&gt; ListAntennas(ListAntennasRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns a list of antennas at a specified ground station.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.ListAntennas(new ListAntennasRequest
    {
        GroundStationId = "some example string",
    });
    // TODO: Handle 'response' of type ListAntennasResponse
}
catch (ApiException<ListAntennasError> ex)
{
    if (ex.Error.TryGetInvalidParameterException(out var error))
    {
        // TODO: Handle 'error' of type InvalidParameterException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListAntennasRequest](src/AmazonGroundStation/Requests/Operations/ListAntennasRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListAntennasResponse](src/AmazonGroundStation/Models/ListAntennasResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonGroundStation/Core/Exceptions/ApiException.cs)&lt;[ListAntennasError](src/AmazonGroundStation/Errors/ListAntennasError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListGroundStationReservationsResponse&gt; ListGroundStationReservations(ListGroundStationReservationsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns a list of reservations for a specified ground station.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.ListGroundStationReservations(new ListGroundStationReservationsRequest
    {
        GroundStationId = "some example string",
        StartTime = "some example string",
        EndTime = "some example string",
    });
    // TODO: Handle 'response' of type ListGroundStationReservationsResponse
}
catch (ApiException<ListGroundStationReservationsError> ex)
{
    if (ex.Error.TryGetInvalidParameterException(out var error))
    {
        // TODO: Handle 'error' of type InvalidParameterException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListGroundStationReservationsRequest](src/AmazonGroundStation/Requests/Operations/ListGroundStationReservationsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListGroundStationReservationsResponse](src/AmazonGroundStation/Models/ListGroundStationReservationsResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonGroundStation/Core/Exceptions/ApiException.cs)&lt;[ListGroundStationReservationsError](src/AmazonGroundStation/Errors/ListGroundStationReservationsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Satellite

> Source: [Satellite](src/AmazonGroundStation/Api/Satellite.cs)

<details>
<summary><code>Task&lt;GetSatelliteResponse&gt; GetSatellite(GetSatelliteRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns a satellite.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Satellite.GetSatellite(new GetSatelliteRequest { SatelliteId = "some example string" });
    // TODO: Handle 'response' of type GetSatelliteResponse
}
catch (ApiException<GetSatelliteError> ex)
{
    if (ex.Error.TryGetInvalidParameterException(out var error))
    {
        // TODO: Handle 'error' of type InvalidParameterException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetSatelliteRequest](src/AmazonGroundStation/Requests/Satellite/GetSatelliteRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetSatelliteResponse](src/AmazonGroundStation/Models/GetSatelliteResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonGroundStation/Core/Exceptions/ApiException.cs)&lt;[GetSatelliteError](src/AmazonGroundStation/Errors/GetSatelliteError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListSatellitesResponse&gt; ListSatellites(ListSatellitesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns a list of satellites.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Satellite.ListSatellites(new ListSatellitesRequest());
    // TODO: Handle 'response' of type ListSatellitesResponse
}
catch (ApiException<ListSatellitesError> ex)
{
    if (ex.Error.TryGetInvalidParameterException(out var error))
    {
        // TODO: Handle 'error' of type InvalidParameterException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListSatellitesRequest](src/AmazonGroundStation/Requests/Satellite/ListSatellitesRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListSatellitesResponse](src/AmazonGroundStation/Models/ListSatellitesResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonGroundStation/Core/Exceptions/ApiException.cs)&lt;[ListSatellitesError](src/AmazonGroundStation/Errors/ListSatellitesError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Tags

> Source: [Tags](src/AmazonGroundStation/Api/Tags.cs)

<details>
<summary><code>Task&lt;ListTagsForResourceResponse&gt; ListTagsForResource(ListTagsForResourceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns a list of tags for a specified resource.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Tags.ListTagsForResource(new ListTagsForResourceRequest
    {
        ResourceArn = "some example string",
    });
    // TODO: Handle 'response' of type ListTagsForResourceResponse
}
catch (ApiException<ListTagsForResourceError> ex)
{
    if (ex.Error.TryGetInvalidParameterException(out var error))
    {
        // TODO: Handle 'error' of type InvalidParameterException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListTagsForResourceRequest](src/AmazonGroundStation/Requests/Tags/ListTagsForResourceRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListTagsForResourceResponse](src/AmazonGroundStation/Models/ListTagsForResourceResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonGroundStation/Core/Exceptions/ApiException.cs)&lt;[ListTagsForResourceError](src/AmazonGroundStation/Errors/ListTagsForResourceError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; TagResource(TagResourceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Assigns a tag to a resource.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Tags.TagResource(new TagResourceRequest { ResourceArn = "some example string" });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<TagResourceError> ex)
{
    if (ex.Error.TryGetInvalidParameterException(out var error))
    {
        // TODO: Handle 'error' of type InvalidParameterException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[TagResourceRequest](src/AmazonGroundStation/Requests/Tags/TagResourceRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/AmazonGroundStation/Core/Exceptions/ApiException.cs)&lt;[TagResourceError](src/AmazonGroundStation/Errors/TagResourceError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; UntagResource(UntagResourceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deassigns a resource tag.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Tags.UntagResource(new UntagResourceRequest
    {
        ResourceArn = "some example string",
        TagKeys = ["some example string"],
    });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<UntagResourceError> ex)
{
    if (ex.Error.TryGetInvalidParameterException(out var error))
    {
        // TODO: Handle 'error' of type InvalidParameterException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UntagResourceRequest](src/AmazonGroundStation/Requests/Tags/UntagResourceRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/AmazonGroundStation/Core/Exceptions/ApiException.cs)&lt;[UntagResourceError](src/AmazonGroundStation/Errors/UntagResourceError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Versions

> Source: [Versions](src/AmazonGroundStation/Api/Versions.cs)

<details>
<summary><code>Task&lt;DescribeContactVersionResponse&gt; DescribeContactVersion(DescribeContactVersionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Describes a specific version of a contact.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Versions.DescribeContactVersion(new DescribeContactVersionRequest
    {
        ContactId = "some example string",
        VersionId = 1,
    });
    // TODO: Handle 'response' of type DescribeContactVersionResponse
}
catch (ApiException<DescribeContactVersionError> ex)
{
    if (ex.Error.TryGetInvalidParameterException(out var error))
    {
        // TODO: Handle 'error' of type InvalidParameterException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DescribeContactVersionRequest](src/AmazonGroundStation/Requests/Versions/DescribeContactVersionRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[DescribeContactVersionResponse](src/AmazonGroundStation/Models/DescribeContactVersionResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonGroundStation/Core/Exceptions/ApiException.cs)&lt;[DescribeContactVersionError](src/AmazonGroundStation/Errors/DescribeContactVersionError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListContactVersionsResponse&gt; ListContactVersions(ListContactVersionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns a list of versions for a specified contact.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Versions.ListContactVersions(new ListContactVersionsRequest
    {
        ContactId = "some example string",
    });
    // TODO: Handle 'response' of type ListContactVersionsResponse
}
catch (ApiException<ListContactVersionsError> ex)
{
    if (ex.Error.TryGetInvalidParameterException(out var error))
    {
        // TODO: Handle 'error' of type InvalidParameterException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListContactVersionsRequest](src/AmazonGroundStation/Requests/Versions/ListContactVersionsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListContactVersionsResponse](src/AmazonGroundStation/Models/ListContactVersionsResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonGroundStation/Core/Exceptions/ApiException.cs)&lt;[ListContactVersionsError](src/AmazonGroundStation/Errors/ListContactVersionsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;UpdateContactResponse&gt; UpdateContact(UpdateContactRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Updates a specific contact.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Versions.UpdateContact(new UpdateContactRequest { ContactId = "some example string" });
    // TODO: Handle 'response' of type UpdateContactResponse
}
catch (ApiException<UpdateContactError> ex)
{
    if (ex.Error.TryGetResourceLimitExceededException(out var error))
    {
        // TODO: Handle 'error' of type ResourceLimitExceededException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateContactRequest](src/AmazonGroundStation/Requests/Versions/UpdateContactRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[UpdateContactResponse](src/AmazonGroundStation/Models/UpdateContactResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonGroundStation/Core/Exceptions/ApiException.cs)&lt;[UpdateContactError](src/AmazonGroundStation/Errors/UpdateContactError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

