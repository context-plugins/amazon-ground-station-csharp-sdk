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
using AmazonGroundStation.Requests.Config;

namespace AmazonGroundStation.Api;

public sealed class Config
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal Config(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Create Config
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ConfigIdResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="CreateConfigError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Creates a Config with the specified configData parameters. Only one type of configData can be specified.
    /// </remarks>
    public Task<ConfigIdResponse> CreateConfig(CreateConfigRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/config"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<ConfigIdResponse>(),
            CreateConfigError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Delete Config
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ConfigIdResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DeleteConfigError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Deletes a Config.
    /// </remarks>
    public Task<ConfigIdResponse> DeleteConfig(DeleteConfigRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/config/{configType}/{configId}"),
            [new TemplateParam("configId", request.ConfigId), new TemplateParam("configType", request.ConfigType)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<ConfigIdResponse>(),
            DeleteConfigError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Config
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="GetConfigResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetConfigError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns Config information. Only one Config response can be returned.
    /// </remarks>
    public Task<GetConfigResponse> GetConfig(GetConfigRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/config/{configType}/{configId}"),
            [new TemplateParam("configId", request.ConfigId), new TemplateParam("configType", request.ConfigType)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GetConfigResponse>(),
            GetConfigError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Configs
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ListConfigsResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListConfigsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns a list of Config objects.
    /// </remarks>
    public Task<ListConfigsResponse> ListConfigs(ListConfigsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/config"),
            [],
            [new Param("maxResults", request.MaxResults), new Param("nextToken", request.NextToken)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListConfigsResponse>(),
            ListConfigsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update Config
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ConfigIdResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="UpdateConfigError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Updates the Config used when scheduling contacts. Updating a Config will not update the execution parameters for existing future contacts scheduled with this Config.
    /// </remarks>
    public Task<ConfigIdResponse> UpdateConfig(UpdateConfigRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/config/{configType}/{configId}"),
            [new TemplateParam("configId", request.ConfigId), new TemplateParam("configType", request.ConfigType)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<ConfigIdResponse>(),
            UpdateConfigError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);
}
