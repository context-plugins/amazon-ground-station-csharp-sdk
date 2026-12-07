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
using AmazonGroundStation.Requests.Missionprofile;

namespace AmazonGroundStation.Api;

public sealed class Missionprofile
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal Missionprofile(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Create Mission Profile
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="MissionProfileIdResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="CreateMissionProfileError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Creates a mission profile. dataflowEdges is a list of lists of strings. Each lower level list of strings has two elements: a from ARN and a to ARN.
    /// </remarks>
    public Task<MissionProfileIdResponse> CreateMissionProfile(CreateMissionProfileRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/missionprofile"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<MissionProfileIdResponse>(),
            CreateMissionProfileError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Delete Mission Profile
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="MissionProfileIdResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DeleteMissionProfileError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Deletes a mission profile.
    /// </remarks>
    public Task<MissionProfileIdResponse> DeleteMissionProfile(DeleteMissionProfileRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/missionprofile/{missionProfileId}"),
            [new TemplateParam("missionProfileId", request.MissionProfileId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<MissionProfileIdResponse>(),
            DeleteMissionProfileError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Mission Profile
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="GetMissionProfileResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetMissionProfileError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns a mission profile.
    /// </remarks>
    public Task<GetMissionProfileResponse> GetMissionProfile(GetMissionProfileRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/missionprofile/{missionProfileId}"),
            [new TemplateParam("missionProfileId", request.MissionProfileId)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GetMissionProfileResponse>(),
            GetMissionProfileError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Mission Profiles
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ListMissionProfilesResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListMissionProfilesError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns a list of mission profiles.
    /// </remarks>
    public Task<ListMissionProfilesResponse> ListMissionProfiles(ListMissionProfilesRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/missionprofile"),
            [],
            [new Param("maxResults", request.MaxResults), new Param("nextToken", request.NextToken)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListMissionProfilesResponse>(),
            ListMissionProfilesError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update Mission Profile
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="MissionProfileIdResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="UpdateMissionProfileError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Updates a mission profile. Updating a mission profile will not update the execution parameters for existing future contacts.
    /// </remarks>
    public Task<MissionProfileIdResponse> UpdateMissionProfile(UpdateMissionProfileRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/missionprofile/{missionProfileId}"),
            [new TemplateParam("missionProfileId", request.MissionProfileId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<MissionProfileIdResponse>(),
            UpdateMissionProfileError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);
}
