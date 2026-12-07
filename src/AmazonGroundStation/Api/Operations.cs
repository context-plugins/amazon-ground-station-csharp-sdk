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
using AmazonGroundStation.Requests.Operations;

namespace AmazonGroundStation.Api;

public sealed class Operations
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal Operations(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Create Dataflow Endpoint Group V2
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="CreateDataflowEndpointGroupV2Response"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="CreateDataflowEndpointGroupV2Error"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Creates a DataflowEndpoint group containing the specified list of Ground Station Agent based endpoints. The name field in each endpoint is used in your mission profile DataflowEndpointConfig to specify which endpoints to use during a contact. When a contact uses multiple DataflowEndpointConfig objects, each Config must match a DataflowEndpoint in the same group.
    /// </remarks>
    public Task<CreateDataflowEndpointGroupV2Response> CreateDataflowEndpointGroupV2(CreateDataflowEndpointGroupV2Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/dataflowEndpointGroupV2"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<CreateDataflowEndpointGroupV2Response>(),
            CreateDataflowEndpointGroupV2Error.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Agent Task Response Url
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="GetAgentTaskResponseUrlResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetAgentTaskResponseUrlError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// For use by AWS Ground Station Agent and shouldn't be called directly. Gets a presigned URL for uploading agent task response logs.
    /// </remarks>
    public Task<GetAgentTaskResponseUrlResponse> GetAgentTaskResponseUrl(GetAgentTaskResponseUrlRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/agentResponseUrl/{agentId}/{taskId}"),
            [new TemplateParam("agentId", request.AgentId), new TemplateParam("taskId", request.TaskId)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GetAgentTaskResponseUrlResponse>(),
            GetAgentTaskResponseUrlError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Antennas
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ListAntennasResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListAntennasError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns a list of antennas at a specified ground station.
    /// </remarks>
    public Task<ListAntennasResponse> ListAntennas(ListAntennasRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/groundstation/{groundStationId}/antenna"),
            [new TemplateParam("groundStationId", request.GroundStationId)],
            [new Param("maxResults", request.MaxResults), new Param("nextToken", request.NextToken)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListAntennasResponse>(),
            ListAntennasError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Ground Station Reservations
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ListGroundStationReservationsResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListGroundStationReservationsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns a list of reservations for a specified ground station.
    /// </remarks>
    public Task<ListGroundStationReservationsResponse> ListGroundStationReservations(ListGroundStationReservationsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/groundstation/{groundStationId}/reservation"),
            [new TemplateParam("groundStationId", request.GroundStationId)],
            [
                new Param("startTime", request.StartTime),
                new Param("endTime", request.EndTime),
                new Param("reservationTypes", request.ReservationTypes),
                new Param("maxResults", request.MaxResults),
                new Param("nextToken", request.NextToken),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListGroundStationReservationsResponse>(),
            ListGroundStationReservationsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);
}
