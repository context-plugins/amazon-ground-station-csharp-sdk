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
using AmazonGroundStation.Requests.Contact;

namespace AmazonGroundStation.Api;

public sealed class Contact
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal Contact(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Cancel Contact
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ContactIdResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="CancelContactError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Cancels or stops a contact with a specified contact ID based on its position in the contact lifecycle. For contacts that: Have yet to start, the contact will be cancelled. Have started but have yet to finish, the contact will be stopped.
    /// </remarks>
    public Task<ContactIdResponse> CancelContact(CancelContactRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/contact/{contactId}"),
            [new TemplateParam("contactId", request.ContactId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<ContactIdResponse>(),
            CancelContactError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Describe Contact
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="DescribeContactResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DescribeContactError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Describes an existing contact.
    /// </remarks>
    public Task<DescribeContactResponse> DescribeContact(DescribeContactRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/contact/{contactId}"),
            [new TemplateParam("contactId", request.ContactId)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<DescribeContactResponse>(),
            DescribeContactError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Contacts
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ListContactsResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListContactsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns a list of contacts. If statusList contains AVAILABLE, the request must include groundStation, missionprofileArn, and satelliteArn.
    /// </remarks>
    public Task<ListContactsResponse> ListContacts(ListContactsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/contacts"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<ListContactsResponse>(),
            ListContactsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Reserve Contact
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ContactIdResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ReserveContactError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Reserves a contact using specified parameters.
    /// </remarks>
    public Task<ContactIdResponse> ReserveContact(ReserveContactRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/contact"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<ContactIdResponse>(),
            ReserveContactError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);
}
