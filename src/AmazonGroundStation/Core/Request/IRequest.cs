using System.Net.Http;

namespace AmazonGroundStation.Core.Request;

internal interface IRequest
{
    HttpContent? Get();

    bool CanRetry { get; }
}
