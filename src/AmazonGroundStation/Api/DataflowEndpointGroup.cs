using System;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using AmazonGroundStation.Core;
using AmazonGroundStation.Core.Exceptions;
using AmazonGroundStation.Core.Models;
using AmazonGroundStation.Core.Request;
using AmazonGroundStation.Core.Response;
using AmazonGroundStation.Errors;
using AmazonGroundStation.Models;
using AmazonGroundStation.Requests.DataflowEndpointGroup;

namespace AmazonGroundStation.Api;

public sealed class DataflowEndpointGroup
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal DataflowEndpointGroup(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Create Dataflow Endpoint Group
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="DataflowEndpointGroupIdResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="CreateDataflowEndpointGroupError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Creates a DataflowEndpoint group containing the specified list of DataflowEndpoint objects. The name field in each endpoint is used in your mission profile DataflowEndpointConfig to specify which endpoints to use during a contact. When a contact uses multiple DataflowEndpointConfig objects, each Config must match a DataflowEndpoint in the same group.
    /// </remarks>
    public Task<DataflowEndpointGroupIdResponse> CreateDataflowEndpointGroup(CreateDataflowEndpointGroupRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/dataflowEndpointGroup"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<DataflowEndpointGroupIdResponse>(),
            CreateDataflowEndpointGroupError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Delete Dataflow Endpoint Group
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="DataflowEndpointGroupIdResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DeleteDataflowEndpointGroupError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Deletes a dataflow endpoint group.
    /// </remarks>
    public Task<DataflowEndpointGroupIdResponse> DeleteDataflowEndpointGroup(DeleteDataflowEndpointGroupRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/dataflowEndpointGroup/{dataflowEndpointGroupId}"),
            [new TemplateParam("dataflowEndpointGroupId", request.DataflowEndpointGroupId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<DataflowEndpointGroupIdResponse>(),
            DeleteDataflowEndpointGroupError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Dataflow Endpoint Group
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="GetDataflowEndpointGroupResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetDataflowEndpointGroupError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns the dataflow endpoint group.
    /// </remarks>
    public Task<GetDataflowEndpointGroupResponse> GetDataflowEndpointGroup(GetDataflowEndpointGroupRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/dataflowEndpointGroup/{dataflowEndpointGroupId}"),
            [new TemplateParam("dataflowEndpointGroupId", request.DataflowEndpointGroupId)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GetDataflowEndpointGroupResponse>(),
            GetDataflowEndpointGroupError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Dataflow Endpoint Groups
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ListDataflowEndpointGroupsResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListDataflowEndpointGroupsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns a list of DataflowEndpoint groups.
    /// </remarks>
    public Task<ListDataflowEndpointGroupsResponse> ListDataflowEndpointGroups(ListDataflowEndpointGroupsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/dataflowEndpointGroup"),
            [],
            [new Param("maxResults", request.MaxResults), new Param("nextToken", request.NextToken)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListDataflowEndpointGroupsResponse>(),
            ListDataflowEndpointGroupsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);
}
