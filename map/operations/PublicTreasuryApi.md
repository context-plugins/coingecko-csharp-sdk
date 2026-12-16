<!-- Generated file — do not edit; regenerated with the SDK. -->

# PublicTreasuryApi — operations

Accessor: `client.PublicTreasuryApi` · Source: `src/CoinGecko/Api/PublicTreasuryApi.cs` · 3 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### PublicTreasuryEntity

- **Auth**: `options.HeaderAuth` OR `options.QueryAuth`
- **Signature**: `PublicTreasuryEntity(PublicTreasuryEntityRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `holding_amount_change` ← `HoldingAmountChange`, `holding_change_percentage` ← `HoldingChangePercentage`
- **Returns**: `PublicTreasuryEntity`
- **Result**: `Task<ApiResult<PublicTreasuryEntity, RawError>> PublicTreasuryEntityAsResult(PublicTreasuryEntityRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `PublicTreasuryEntityRequest` | `src/CoinGecko/Requests/PublicTreasuryApi/PublicTreasuryEntityRequest.cs` |
| `PublicTreasuryEntity` | `src/CoinGecko/Models/PublicTreasuryEntity.cs` |

### PublicTreasuryEntityChart

- **Auth**: `options.HeaderAuth` OR `options.QueryAuth`
- **Signature**: `PublicTreasuryEntityChart(PublicTreasuryEntityChartRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `days` ← `Days`, `include_empty_intervals` ← `IncludeEmptyIntervals`
- **Returns**: `PublicTreasuryEntityChart`
- **Result**: `Task<ApiResult<PublicTreasuryEntityChart, RawError>> PublicTreasuryEntityChartAsResult(PublicTreasuryEntityChartRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `PublicTreasuryEntityChartRequest` | `src/CoinGecko/Requests/PublicTreasuryApi/PublicTreasuryEntityChartRequest.cs` |
| `PublicTreasuryEntityChart` | `src/CoinGecko/Models/PublicTreasuryEntityChart.cs` |

### PublicTreasuryTransactionHistory

- **Auth**: `options.HeaderAuth` OR `options.QueryAuth`
- **Signature**: `PublicTreasuryTransactionHistory(PublicTreasuryTransactionHistoryRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `per_page` ← `PerPage`, `page` ← `Page`, `order` ← `Order`, `coin_ids` ← `CoinIds`
- **Returns**: `PublicTreasuryTransactionHistory`
- **Result**: `Task<ApiResult<PublicTreasuryTransactionHistory, RawError>> PublicTreasuryTransactionHistoryAsResult(PublicTreasuryTransactionHistoryRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `PublicTreasuryTransactionHistoryRequest` | `src/CoinGecko/Requests/PublicTreasuryApi/PublicTreasuryTransactionHistoryRequest.cs` |
| `OrderPublicTreasuryTransactionHistory` | `src/CoinGecko/Models/Enums/OrderPublicTreasuryTransactionHistory.cs` |
| `PublicTreasuryTransactionHistory` | `src/CoinGecko/Models/PublicTreasuryTransactionHistory.cs` |

