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
using AmazonGroundStation.Requests.Versions;

namespace AmazonGroundStation.Api;

public sealed class Versions
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal Versions(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Describe Contact Version
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="DescribeContactVersionResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DescribeContactVersionError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Describes a specific version of a contact.
    /// </remarks>
    public Task<DescribeContactVersionResponse> DescribeContactVersion(DescribeContactVersionRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/contact/{contactId}/versions/{versionId}"),
            [new TemplateParam("contactId", request.ContactId), new TemplateParam("versionId", request.VersionId)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<DescribeContactVersionResponse>(),
            DescribeContactVersionError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Contact Versions
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ListContactVersionsResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListContactVersionsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns a list of versions for a specified contact.
    /// </remarks>
    public Task<ListContactVersionsResponse> ListContactVersions(ListContactVersionsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/contact/{contactId}/versions"),
            [new TemplateParam("contactId", request.ContactId)],
            [new Param("maxResults", request.MaxResults), new Param("nextToken", request.NextToken)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListContactVersionsResponse>(),
            ListContactVersionsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update Contact
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="UpdateContactResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="UpdateContactError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Updates a specific contact.
    /// </remarks>
    public Task<UpdateContactResponse> UpdateContact(UpdateContactRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/contact/{contactId}/versions"),
            [new TemplateParam("contactId", request.ContactId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<UpdateContactResponse>(),
            UpdateContactError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);
}
