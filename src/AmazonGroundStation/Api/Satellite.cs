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
using AmazonGroundStation.Requests.Satellite;

namespace AmazonGroundStation.Api;

public sealed class Satellite
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal Satellite(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Get Satellite
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="GetSatelliteResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetSatelliteError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns a satellite.
    /// </remarks>
    public Task<GetSatelliteResponse> GetSatellite(GetSatelliteRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/satellite/{satelliteId}"),
            [new TemplateParam("satelliteId", request.SatelliteId)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GetSatelliteResponse>(),
            GetSatelliteError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Satellites
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ListSatellitesResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListSatellitesError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns a list of satellites.
    /// </remarks>
    public Task<ListSatellitesResponse> ListSatellites(ListSatellitesRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/satellite"),
            [],
            [new Param("maxResults", request.MaxResults), new Param("nextToken", request.NextToken)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListSatellitesResponse>(),
            ListSatellitesError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);
}
