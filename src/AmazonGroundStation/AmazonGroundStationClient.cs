using System.Net.Http;
using AmazonGroundStation.Api;
using AmazonGroundStation.Core;
using AmazonGroundStation.Core.Configuration;
using AmazonGroundStation.Core.Logging;
using AmazonGroundStation.Core.Models;

namespace AmazonGroundStation;

/// <summary>
/// Generated from AWS's published Smithy model for AWS Ground Station. 3 operation(s).
/// </summary>
public sealed class AmazonGroundStationClient
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    public AmazonGroundStationClient(HttpClient httpClient, AmazonGroundStationClientOptions options)
    {
        _server = new Server(options.Environment, options.Server);
        var queryParameterFactory = new QueryParameterFactory([]);
        var templateParamsFactory = new TemplateParamsFactory([]);
        var urlFactory = new UriFactory(queryParameterFactory, templateParamsFactory);
        var headersFactory = new HeadersFactory([
            new HeaderParam("User-Agent", "AmazonGroundStationClient/2019-05-23 CSharp"),
            new HeaderParam("X-APIMatic-Lang", "CSharp"),
            new HeaderParam("X-APIMatic-Package-Version", "2019-05-23"),
            new HeaderParam("X-APIMatic-Gen-Version", "4.0.0"),
            new HeaderParam("X-APIMatic-OS", RuntimeEnvironment.Os),
            new HeaderParam("X-APIMatic-Runtime", RuntimeEnvironment.Runtime),
        ]);
        var retryPolicy = new RetryPolicy(options.Retry, options.TimeProvider);
        var sendTimeout = SendTimeout.Create(options.Timeout, options.TimeProvider);
        var httpLogger = new HttpLogger(
            options.Logging.WithEnvironmentDefaults("AMAZON_GROUND_STATION_LOG"),
            "AmazonGroundStationClient",
            options.TimeProvider);
        var responseContexts = new ResponseContextFactory(options.TimeProvider, options.StreamReadTimeout);
        _rawClient =
            new RawClient(
                httpClient,
                urlFactory,
                headersFactory,
                retryPolicy,
                sendTimeout,
                httpLogger,
                options.Hooks,
                responseContexts);
        _auth = new AuthSchemes(options);
    }

    public Agent Agent => field ??= new Agent(_rawClient, _server, _auth);

    public Config Config => field ??= new Config(_rawClient, _server, _auth);

    public Contact Contact => field ??= new Contact(_rawClient, _server, _auth);

    public Contacts Contacts => field ??= new Contacts(_rawClient, _server, _auth);

    public DataflowEndpointGroup DataflowEndpointGroup =>
        field ??= new DataflowEndpointGroup(_rawClient, _server, _auth);

    public Ephemerides Ephemerides => field ??= new Ephemerides(_rawClient, _server, _auth);

    public Ephemeris Ephemeris => field ??= new Ephemeris(_rawClient, _server, _auth);

    public Groundstation Groundstation => field ??= new Groundstation(_rawClient, _server, _auth);

    public MinuteUsage MinuteUsage => field ??= new MinuteUsage(_rawClient, _server, _auth);

    public Missionprofile Missionprofile => field ??= new Missionprofile(_rawClient, _server, _auth);

    public Operations Operations => field ??= new Operations(_rawClient, _server, _auth);

    public Satellite Satellite => field ??= new Satellite(_rawClient, _server, _auth);

    public Tags Tags => field ??= new Tags(_rawClient, _server, _auth);

    public Versions Versions => field ??= new Versions(_rawClient, _server, _auth);
}
