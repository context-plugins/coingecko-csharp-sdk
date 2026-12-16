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
using CoinGecko.Requests.Derivatives;

namespace CoinGecko.Api;

/// <summary>
/// Derivatives exchanges and tickers
/// </summary>
public sealed class Derivatives
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal Derivatives(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Derivatives Exchanges List with Data
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="DerivativesExchange"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="RawError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// To query all the derivatives exchanges with related data (ID, name, open interest, ...) on CoinGecko
    /// </remarks>
    public Task<IReadOnlyList<DerivativesExchange>> DerivativesExchanges(DerivativesExchangesRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/derivatives/exchanges"),
            [],
            [
                new Param("order", request.Order),
                new Param("per_page", request.PerPage),
                new Param("page", request.Page),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<DerivativesExchange>>(),
            RawErrorResponse.Instance,
            AuthScheme.Any(_auth.HeaderAuth, _auth.QueryAuth),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Derivatives Exchanges List with Data
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="DerivativesExchange"/> of <see cref="RawError"/> instance.</returns>
    /// <remarks>
    /// To query all the derivatives exchanges with related data (ID, name, open interest, ...) on CoinGecko
    /// </remarks>
    public Task<ApiResult<IReadOnlyList<DerivativesExchange>, RawError>> DerivativesExchangesAsResult(DerivativesExchangesRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/derivatives/exchanges"),
            [],
            [
                new Param("order", request.Order),
                new Param("per_page", request.PerPage),
                new Param("page", request.Page),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<DerivativesExchange>>(),
            RawErrorResponse.Instance,
            AuthScheme.Any(_auth.HeaderAuth, _auth.QueryAuth),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Derivatives Exchange Data by ID
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="DerivativesExchangesId"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="RawError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// To query the derivatives exchange's related data (name, open interest, trade volume, ...) based on the exchange's ID
    /// </remarks>
    public Task<DerivativesExchangesId> DerivativesExchangesId(DerivativesExchangesIdRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/derivatives/exchanges/{id}"),
            [new TemplateParam("id", request.Id)],
            [new Param("include_tickers", request.IncludeTickers)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<DerivativesExchangesId>(),
            RawErrorResponse.Instance,
            AuthScheme.Any(_auth.HeaderAuth, _auth.QueryAuth),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Derivatives Exchange Data by ID
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="DerivativesExchangesId"/> of <see cref="RawError"/> instance.</returns>
    /// <remarks>
    /// To query the derivatives exchange's related data (name, open interest, trade volume, ...) based on the exchange's ID
    /// </remarks>
    public Task<ApiResult<DerivativesExchangesId, RawError>> DerivativesExchangesIdAsResult(DerivativesExchangesIdRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/derivatives/exchanges/{id}"),
            [new TemplateParam("id", request.Id)],
            [new Param("include_tickers", request.IncludeTickers)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<DerivativesExchangesId>(),
            RawErrorResponse.Instance,
            AuthScheme.Any(_auth.HeaderAuth, _auth.QueryAuth),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Derivatives Exchanges List
    /// </summary>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="DerivativesExchangesList"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="RawError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// To query all the supported derivatives exchanges with ID and name on CoinGecko
    /// </remarks>
    public Task<IReadOnlyList<DerivativesExchangesList>> DerivativesExchangesList(RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/derivatives/exchanges/list"),
            [],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<DerivativesExchangesList>>(),
            RawErrorResponse.Instance,
            AuthScheme.Any(_auth.HeaderAuth, _auth.QueryAuth),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Derivatives Exchanges List
    /// </summary>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="DerivativesExchangesList"/> of <see cref="RawError"/> instance.</returns>
    /// <remarks>
    /// To query all the supported derivatives exchanges with ID and name on CoinGecko
    /// </remarks>
    public Task<ApiResult<IReadOnlyList<DerivativesExchangesList>, RawError>> DerivativesExchangesListAsResult(RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/derivatives/exchanges/list"),
            [],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<DerivativesExchangesList>>(),
            RawErrorResponse.Instance,
            AuthScheme.Any(_auth.HeaderAuth, _auth.QueryAuth),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Derivatives Tickers List
    /// </summary>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="DerivativesTicker"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="RawError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// To query all the tickers from derivatives exchanges on CoinGecko
    /// </remarks>
    public Task<IReadOnlyList<DerivativesTicker>> DerivativesTickers(RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/derivatives"),
            [],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<DerivativesTicker>>(),
            RawErrorResponse.Instance,
            AuthScheme.Any(_auth.HeaderAuth, _auth.QueryAuth),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Derivatives Tickers List
    /// </summary>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="DerivativesTicker"/> of <see cref="RawError"/> instance.</returns>
    /// <remarks>
    /// To query all the tickers from derivatives exchanges on CoinGecko
    /// </remarks>
    public Task<ApiResult<IReadOnlyList<DerivativesTicker>, RawError>> DerivativesTickersAsResult(RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/derivatives"),
            [],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<DerivativesTicker>>(),
            RawErrorResponse.Instance,
            AuthScheme.Any(_auth.HeaderAuth, _auth.QueryAuth),
            requestOptions,
            cancellationToken);
}
