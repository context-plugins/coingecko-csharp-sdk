using CoinGecko.Core;
using CoinGecko.Core.Authentication;
using CoinGecko.Core.Authentication.ApiKey;

namespace CoinGecko;

internal sealed class AuthSchemes
{
    public IAuthScheme HeaderAuth { get; }
    public IAuthScheme QueryAuth { get; }

    public AuthSchemes(CoinGeckoClientOptions options)
    {
        HeaderAuth =
            ApiKeyHeaderScheme.Create(
                "HeaderAuth",
                "x-cg-demo-api-key",
                options.HeaderAuthProvider,
                options.HeaderAuth ?? EnvironmentVariables.Get("COIN_GECKO_HEADER_AUTH"));
        QueryAuth =
            ApiKeyQueryScheme.Create(
                "QueryAuth",
                "x_cg_demo_api_key",
                options.QueryAuthProvider,
                options.QueryAuth ?? EnvironmentVariables.Get("COIN_GECKO_QUERY_AUTH"));
    }
}
