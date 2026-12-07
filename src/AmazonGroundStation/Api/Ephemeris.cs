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
using AmazonGroundStation.Requests.Ephemeris;

namespace AmazonGroundStation.Api;

public sealed class Ephemeris
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal Ephemeris(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Create Ephemeris
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="EphemerisIdResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="CreateEphemerisError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Create an ephemeris with your specified EphemerisData.
    /// </remarks>
    public Task<EphemerisIdResponse> CreateEphemeris(CreateEphemerisRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/ephemeris"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<EphemerisIdResponse>(),
            CreateEphemerisError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Delete Ephemeris
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="EphemerisIdResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DeleteEphemerisError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Delete an ephemeris.
    /// </remarks>
    public Task<EphemerisIdResponse> DeleteEphemeris(DeleteEphemerisRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/ephemeris/{ephemerisId}"),
            [new TemplateParam("ephemerisId", request.EphemerisId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<EphemerisIdResponse>(),
            DeleteEphemerisError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Describe Ephemeris
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="DescribeEphemerisResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DescribeEphemerisError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Retrieve information about an existing ephemeris.
    /// </remarks>
    public Task<DescribeEphemerisResponse> DescribeEphemeris(DescribeEphemerisRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/ephemeris/{ephemerisId}"),
            [new TemplateParam("ephemerisId", request.EphemerisId)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<DescribeEphemerisResponse>(),
            DescribeEphemerisError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update Ephemeris
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="EphemerisIdResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="UpdateEphemerisError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Update an existing ephemeris.
    /// </remarks>
    public Task<EphemerisIdResponse> UpdateEphemeris(UpdateEphemerisRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/ephemeris/{ephemerisId}"),
            [new TemplateParam("ephemerisId", request.EphemerisId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<EphemerisIdResponse>(),
            UpdateEphemerisError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);
}
