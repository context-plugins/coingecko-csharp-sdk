<!-- Generated file — do not edit; regenerated with the SDK. -->

# Derivatives — operations

Accessor: `client.Derivatives` · Source: `src/CoinGecko/Api/Derivatives.cs` · 4 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### DerivativesExchanges

- **Auth**: `options.HeaderAuth` OR `options.QueryAuth`
- **Signature**: `DerivativesExchanges(DerivativesExchangesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `order` ← `Order`, `per_page` ← `PerPage`, `page` ← `Page`
- **Returns**: `IReadOnlyList<DerivativesExchange>`
- **Result**: `Task<ApiResult<IReadOnlyList<DerivativesExchange>, RawError>> DerivativesExchangesAsResult(DerivativesExchangesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `DerivativesExchangesRequest` | `src/CoinGecko/Requests/Derivatives/DerivativesExchangesRequest.cs` |
| `OrderDerivativesExchanges` | `src/CoinGecko/Models/Enums/OrderDerivativesExchanges.cs` |
| `DerivativesExchange` | `src/CoinGecko/Models/DerivativesExchange.cs` |

### DerivativesExchangesId

- **Auth**: `options.HeaderAuth` OR `options.QueryAuth`
- **Signature**: `DerivativesExchangesId(DerivativesExchangesIdRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `include_tickers` ← `IncludeTickers`
- **Returns**: `DerivativesExchangesId`
- **Result**: `Task<ApiResult<DerivativesExchangesId, RawError>> DerivativesExchangesIdAsResult(DerivativesExchangesIdRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `DerivativesExchangesIdRequest` | `src/CoinGecko/Requests/Derivatives/DerivativesExchangesIdRequest.cs` |
| `IncludeTickers` | `src/CoinGecko/Models/Enums/IncludeTickers.cs` |
| `DerivativesExchangesId` | `src/CoinGecko/Models/DerivativesExchangesId.cs` |

### DerivativesExchangesList

- **Auth**: `options.HeaderAuth` OR `options.QueryAuth`
- **Signature**: `DerivativesExchangesList(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `IReadOnlyList<DerivativesExchangesList>`
- **Result**: `Task<ApiResult<IReadOnlyList<DerivativesExchangesList>, RawError>> DerivativesExchangesListAsResult(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `DerivativesExchangesList` | `src/CoinGecko/Models/DerivativesExchangesList.cs` |

### DerivativesTickers

- **Auth**: `options.HeaderAuth` OR `options.QueryAuth`
- **Signature**: `DerivativesTickers(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `IReadOnlyList<DerivativesTicker>`
- **Result**: `Task<ApiResult<IReadOnlyList<DerivativesTicker>, RawError>> DerivativesTickersAsResult(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `DerivativesTicker` | `src/CoinGecko/Models/DerivativesTicker.cs` |

