using AmazonGroundStation.Core;
using AmazonGroundStation.Core.Authentication;
using AmazonGroundStation.Core.Authentication.ApiKey;

namespace AmazonGroundStation;

internal sealed class AuthSchemes
{
    public IAuthScheme Sigv4 { get; }

    public AuthSchemes(AmazonGroundStationClientOptions options)
    {
        Sigv4 =
            ApiKeyHeaderScheme.Create(
                "Sigv4",
                "Authorization",
                options.Sigv4Provider,
                options.Sigv4 ?? EnvironmentVariables.Get("AMAZON_GROUND_STATION_SIGV4"));
    }
}
