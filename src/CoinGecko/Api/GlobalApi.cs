using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using CoinGecko.Core;
using CoinGecko.Core.Authentication;
using CoinGecko.Core.ErrorResponse;
using CoinGecko.Core.Exceptions;
using CoinGecko.Core.Models;
using CoinGecko.Core.Request;
using CoinGecko.Core.Response;
using CoinGecko.Models;

namespace CoinGecko.Api;

/// <summary>
/// Global crypto market data and DeFi stats
/// </summary>
public sealed class GlobalApi
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal GlobalApi(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Crypto Global Market Data
    /// </summary>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="Global"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="RawError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// To query cryptocurrency global data including active cryptocurrencies, markets, total crypto market cap and etc
    /// </remarks>
    public Task<Global> CryptoGlobal(RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/global"),
            [],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<Global>(),
            RawErrorResponse.Instance,
            AuthScheme.Any(_auth.HeaderAuth, _auth.QueryAuth),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Crypto Global Market Data
    /// </summary>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="Global"/> of <see cref="RawError"/> instance.</returns>
    /// <remarks>
    /// To query cryptocurrency global data including active cryptocurrencies, markets, total crypto market cap and etc
    /// </remarks>
    public Task<ApiResult<Global, RawError>> CryptoGlobalAsResult(RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/global"),
            [],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<Global>(),
            RawErrorResponse.Instance,
            AuthScheme.Any(_auth.HeaderAuth, _auth.QueryAuth),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Global DeFi Market Data
    /// </summary>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="GlobalDeFi"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="RawError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// To query top 100 cryptocurrency global decentralized finance (DeFi) data including DeFi market cap, trading volume
    /// </remarks>
    public Task<GlobalDeFi> GlobalDefi(RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/global/decentralized_finance_defi"),
            [],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GlobalDeFi>(),
            RawErrorResponse.Instance,
            AuthScheme.Any(_auth.HeaderAuth, _auth.QueryAuth),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Global DeFi Market Data
    /// </summary>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="GlobalDeFi"/> of <see cref="RawError"/> instance.</returns>
    /// <remarks>
    /// To query top 100 cryptocurrency global decentralized finance (DeFi) data including DeFi market cap, trading volume
    /// </remarks>
    public Task<ApiResult<GlobalDeFi, RawError>> GlobalDefiAsResult(RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/global/decentralized_finance_defi"),
            [],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GlobalDeFi>(),
            RawErrorResponse.Instance,
            AuthScheme.Any(_auth.HeaderAuth, _auth.QueryAuth),
            requestOptions,
            cancellationToken);
}
