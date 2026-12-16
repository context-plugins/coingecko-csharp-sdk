using System.Collections.Generic;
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
using CoinGecko.Models.AnyOf;
using CoinGecko.Requests.Exchanges;

namespace CoinGecko.Api;

/// <summary>
/// Exchange lists, details, tickers, volume charts and BTC exchange rates
/// </summary>
public sealed class Exchanges
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal Exchanges(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// BTC-to-Currency Exchange Rates
    /// </summary>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ExchangeRates"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="RawError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// To query BTC exchange rates with other currencies
    /// </remarks>
    public Task<ExchangeRates> ExchangeRates(RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/exchange_rates"),
            [],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ExchangeRates>(),
            RawErrorResponse.Instance,
            AuthScheme.Any(_auth.HeaderAuth, _auth.QueryAuth),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// BTC-to-Currency Exchange Rates
    /// </summary>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="ExchangeRates"/> of <see cref="RawError"/> instance.</returns>
    /// <remarks>
    /// To query BTC exchange rates with other currencies
    /// </remarks>
    public Task<ApiResult<ExchangeRates, RawError>> ExchangeRatesAsResult(RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/exchange_rates"),
            [],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ExchangeRates>(),
            RawErrorResponse.Instance,
            AuthScheme.Any(_auth.HeaderAuth, _auth.QueryAuth),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Exchanges List with Data
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="ExchangeExchanges"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="RawError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// To query all the supported exchanges with exchanges' data (ID, name, country, etc.) that have active trading volumes on CoinGecko
    /// </remarks>
    public Task<IReadOnlyList<ExchangeExchanges>> ExchangesInvoke(ExchangesRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/exchanges"),
            [],
            [new Param("per_page", request.PerPage), new Param("page", request.Page)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<ExchangeExchanges>>(),
            RawErrorResponse.Instance,
            AuthScheme.Any(_auth.HeaderAuth, _auth.QueryAuth),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Exchanges List with Data
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="ExchangeExchanges"/> of <see cref="RawError"/> instance.</returns>
    /// <remarks>
    /// To query all the supported exchanges with exchanges' data (ID, name, country, etc.) that have active trading volumes on CoinGecko
    /// </remarks>
    public Task<ApiResult<IReadOnlyList<ExchangeExchanges>, RawError>> ExchangesInvokeAsResult(ExchangesRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/exchanges"),
            [],
            [new Param("per_page", request.PerPage), new Param("page", request.Page)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<ExchangeExchanges>>(),
            RawErrorResponse.Instance,
            AuthScheme.Any(_auth.HeaderAuth, _auth.QueryAuth),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Exchange Data by ID
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ExchangesId"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="RawError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// To query exchange's data (name, year established, country, etc.), exchange volume in BTC and top 100 tickers based on exchange's ID
    /// </remarks>
    public Task<ExchangesId> ExchangesId(ExchangesIdRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/exchanges/{id}"),
            [new TemplateParam("id", request.Id)],
            [new Param("dex_pair_format", request.DexPairFormat)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ExchangesId>(),
            RawErrorResponse.Instance,
            AuthScheme.Any(_auth.HeaderAuth, _auth.QueryAuth),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Exchange Data by ID
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="ExchangesId"/> of <see cref="RawError"/> instance.</returns>
    /// <remarks>
    /// To query exchange's data (name, year established, country, etc.), exchange volume in BTC and top 100 tickers based on exchange's ID
    /// </remarks>
    public Task<ApiResult<ExchangesId, RawError>> ExchangesIdAsResult(ExchangesIdRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/exchanges/{id}"),
            [new TemplateParam("id", request.Id)],
            [new Param("dex_pair_format", request.DexPairFormat)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ExchangesId>(),
            RawErrorResponse.Instance,
            AuthScheme.Any(_auth.HeaderAuth, _auth.QueryAuth),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Exchange Tickers by ID
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="CoinsIdTickers"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="RawError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// To query exchange's tickers based on exchange's ID
    /// </remarks>
    public Task<CoinsIdTickers> ExchangesIdTickers(ExchangesIdTickersRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/exchanges/{id}/tickers"),
            [new TemplateParam("id", request.Id)],
            [
                new Param("coin_ids", request.CoinIds),
                new Param("include_exchange_logo", request.IncludeExchangeLogo),
                new Param("page", request.Page),
                new Param("depth", request.Depth),
                new Param("order", request.Order),
                new Param("dex_pair_format", request.DexPairFormat),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<CoinsIdTickers>(),
            RawErrorResponse.Instance,
            AuthScheme.Any(_auth.HeaderAuth, _auth.QueryAuth),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Exchange Tickers by ID
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="CoinsIdTickers"/> of <see cref="RawError"/> instance.</returns>
    /// <remarks>
    /// To query exchange's tickers based on exchange's ID
    /// </remarks>
    public Task<ApiResult<CoinsIdTickers, RawError>> ExchangesIdTickersAsResult(ExchangesIdTickersRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/exchanges/{id}/tickers"),
            [new TemplateParam("id", request.Id)],
            [
                new Param("coin_ids", request.CoinIds),
                new Param("include_exchange_logo", request.IncludeExchangeLogo),
                new Param("page", request.Page),
                new Param("depth", request.Depth),
                new Param("order", request.Order),
                new Param("dex_pair_format", request.DexPairFormat),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<CoinsIdTickers>(),
            RawErrorResponse.Instance,
            AuthScheme.Any(_auth.HeaderAuth, _auth.QueryAuth),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Exchange Volume Chart by ID
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="ExchangeVolumeChart"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="RawError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// To query the historical volume chart data with time in UNIX and trading volume data in BTC based on exchange's ID
    /// </remarks>
    public Task<IReadOnlyList<IReadOnlyList<ExchangeVolumeChart>>> ExchangesIdVolumeChart(ExchangesIdVolumeChartRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/exchanges/{id}/volume_chart"),
            [new TemplateParam("id", request.Id)],
            [new Param("days", request.Days)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<IReadOnlyList<ExchangeVolumeChart>>>(),
            RawErrorResponse.Instance,
            AuthScheme.Any(_auth.HeaderAuth, _auth.QueryAuth),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Exchange Volume Chart by ID
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="ExchangeVolumeChart"/> of <see cref="RawError"/> instance.</returns>
    /// <remarks>
    /// To query the historical volume chart data with time in UNIX and trading volume data in BTC based on exchange's ID
    /// </remarks>
    public Task<ApiResult<IReadOnlyList<IReadOnlyList<ExchangeVolumeChart>>, RawError>> ExchangesIdVolumeChartAsResult(ExchangesIdVolumeChartRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/exchanges/{id}/volume_chart"),
            [new TemplateParam("id", request.Id)],
            [new Param("days", request.Days)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<IReadOnlyList<ExchangeVolumeChart>>>(),
            RawErrorResponse.Instance,
            AuthScheme.Any(_auth.HeaderAuth, _auth.QueryAuth),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Exchanges List
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="ExchangesList"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="RawError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// To query all the supported exchanges with ID and name
    /// </remarks>
    public Task<IReadOnlyList<ExchangesList>> ExchangesList(ExchangesListRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/exchanges/list"),
            [],
            [new Param("status", request.Status)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<ExchangesList>>(),
            RawErrorResponse.Instance,
            AuthScheme.Any(_auth.HeaderAuth, _auth.QueryAuth),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Exchanges List
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="ExchangesList"/> of <see cref="RawError"/> instance.</returns>
    /// <remarks>
    /// To query all the supported exchanges with ID and name
    /// </remarks>
    public Task<ApiResult<IReadOnlyList<ExchangesList>, RawError>> ExchangesListAsResult(ExchangesListRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/exchanges/list"),
            [],
            [new Param("status", request.Status)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<ExchangesList>>(),
            RawErrorResponse.Instance,
            AuthScheme.Any(_auth.HeaderAuth, _auth.QueryAuth),
            requestOptions,
            cancellationToken);
}
