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
using AmazonGroundStation.Requests.MinuteUsage;

namespace AmazonGroundStation.Api;

public sealed class MinuteUsage
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal MinuteUsage(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Get Minute Usage
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="GetMinuteUsageResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetMinuteUsageError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns the number of reserved minutes used by account.
    /// </remarks>
    public Task<GetMinuteUsageResponse> GetMinuteUsage(GetMinuteUsageRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/minute-usage"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<GetMinuteUsageResponse>(),
            GetMinuteUsageError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);
}
