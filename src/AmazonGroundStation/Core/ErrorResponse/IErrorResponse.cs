using System.Threading;
using System.Threading.Tasks;
using AmazonGroundStation.Core.Models;

namespace AmazonGroundStation.Core.ErrorResponse;

internal interface IErrorResponse<TError>
{
    Task<TError> Map(ResponseContext context, CancellationToken cancellationToken);
}
