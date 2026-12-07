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
using AmazonGroundStation.Requests.Groundstation;

namespace AmazonGroundStation.Api;

public sealed class Groundstation
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal Groundstation(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// List Ground Stations
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ListGroundStationsResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListGroundStationsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns a list of ground stations.
    /// </remarks>
    public Task<ListGroundStationsResponse> ListGroundStations(ListGroundStationsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/groundstation"),
            [],
            [
                new Param("satelliteId", request.SatelliteId),
                new Param("maxResults", request.MaxResults),
                new Param("nextToken", request.NextToken),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListGroundStationsResponse>(),
            ListGroundStationsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);
}
