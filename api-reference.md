# Reference

Every operation below is shown in its throwing form. On an error status it throws `ApiException<TError>` — the status code, headers, content type and the operation's error type, `RawError` (the raw body) when the spec declares none — and every operation's `…AsResult` sibling returns `ApiResult<TResponse, TError>` instead. A request that produces no usable response surfaces as `SdkConnectionException` or `SdkTimeoutException`, a body that does not match the documented response type as `ResponseDeserializationException`, and a required credential that is not configured, or one that cannot be applied, as `AuthSchemeException`; all of them derive from `SdkException` and name the failed call. See [README → Error Handling](README.md#error-handling).

Every operation also takes an optional `RequestOptions`, after its request record when it has one. It changes the timeout, the number of retries, the headers, the log level or the hooks for that one call. See [README → Per-request options](README.md#per-request-options).

> Source: [CoinGeckoClient](src/CoinGecko/CoinGeckoClient.cs)

## Coins

> Source: [Coins](src/CoinGecko/Api/Coins.cs)

<details>
<summary><code>Task&lt;IReadOnlyList&lt;CategoryCoinsCategories&gt;&gt; CoinsCategories(CoinsCategoriesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

To query all the coins categories with market data (market cap, volume, etc.) on CoinGecko

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Coins.CoinsCategories(new CoinsCategoriesRequest());
    // TODO: Handle 'response' of type IReadOnlyList<CategoryCoinsCategories>
}
catch (ApiException<RawError> ex)
{
    // TODO: Handle 'ex.Error' of type RawError
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Coins.CoinsCategoriesAsResult(new CoinsCategoriesRequest());
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type IReadOnlyList<CategoryCoinsCategories>
}
else if (result.TryGetError(out var error))
{
    // TODO: Handle 'error' of type RawError
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CoinsCategoriesRequest](src/CoinGecko/Requests/Coins/CoinsCategoriesRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyList&lt;[CategoryCoinsCategories](src/CoinGecko/Models/CategoryCoinsCategories.cs)&gt;</code>

**OnError**: <code>[ApiException](src/CoinGecko/Core/Exceptions/ApiException.cs)&lt;[RawError](src/CoinGecko/Core/ErrorResponse/RawError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;IReadOnlyList&lt;CategoryCoinsCategories&gt;, RawError&gt;&gt; CoinsCategoriesAsResult(CoinsCategoriesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyList&lt;CategoriesList&gt;&gt; CoinsCategoriesList(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

To query all the supported coins categories on CoinGecko

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Coins.CoinsCategoriesList();
    // TODO: Handle 'response' of type IReadOnlyList<CategoriesList>
}
catch (ApiException<RawError> ex)
{
    // TODO: Handle 'ex.Error' of type RawError
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Coins.CoinsCategoriesListAsResult();
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type IReadOnlyList<CategoriesList>
}
else if (result.TryGetError(out var error))
{
    // TODO: Handle 'error' of type RawError
}
```

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyList&lt;[CategoriesList](src/CoinGecko/Models/CategoriesList.cs)&gt;</code>

**OnError**: <code>[ApiException](src/CoinGecko/Core/Exceptions/ApiException.cs)&lt;[RawError](src/CoinGecko/Core/ErrorResponse/RawError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;IReadOnlyList&lt;CategoriesList&gt;, RawError&gt;&gt; CoinsCategoriesListAsResult(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;CoinsContractAddress&gt; CoinsContractAddress(CoinsContractAddressRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

To query all the metadata (image, websites, socials, description, contract address, etc.) and market data (price, ATH, exchange tickers, etc.) of a coin based on an asset platform and a particular token contract address

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Coins.CoinsContractAddress(new CoinsContractAddressRequest
    {
        Id = "ethereum",
        ContractAddress = "0xc02aaa39b223fe8d0a0e5c4f27ead9083c756cc2",
    });
    // TODO: Handle 'response' of type CoinsContractAddress
}
catch (ApiException<RawError> ex)
{
    // TODO: Handle 'ex.Error' of type RawError
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Coins.CoinsContractAddressAsResult(new CoinsContractAddressRequest
{
    Id = "ethereum",
    ContractAddress = "0xc02aaa39b223fe8d0a0e5c4f27ead9083c756cc2",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type CoinsContractAddress
}
else if (result.TryGetError(out var error))
{
    // TODO: Handle 'error' of type RawError
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CoinsContractAddressRequest](src/CoinGecko/Requests/Coins/CoinsContractAddressRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[CoinsContractAddress](src/CoinGecko/Models/CoinsContractAddress.cs)</code>

**OnError**: <code>[ApiException](src/CoinGecko/Core/Exceptions/ApiException.cs)&lt;[RawError](src/CoinGecko/Core/ErrorResponse/RawError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;CoinsContractAddress, RawError&gt;&gt; CoinsContractAddressAsResult(CoinsContractAddressRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;CoinsId&gt; CoinsId(CoinsIdRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

To query all the metadata (image, websites, socials, description, contract address, etc.) and market data (price, ATH, exchange tickers, etc.) of a coin based on a particular coin ID

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Coins.CoinsId(new CoinsIdRequest { Id = "bitcoin" });
    // TODO: Handle 'response' of type CoinsId
}
catch (ApiException<RawError> ex)
{
    // TODO: Handle 'ex.Error' of type RawError
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Coins.CoinsIdAsResult(new CoinsIdRequest { Id = "bitcoin" });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type CoinsId
}
else if (result.TryGetError(out var error))
{
    // TODO: Handle 'error' of type RawError
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CoinsIdRequest](src/CoinGecko/Requests/Coins/CoinsIdRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[CoinsId](src/CoinGecko/Models/CoinsId.cs)</code>

**OnError**: <code>[ApiException](src/CoinGecko/Core/Exceptions/ApiException.cs)&lt;[RawError](src/CoinGecko/Core/ErrorResponse/RawError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;CoinsId, RawError&gt;&gt; CoinsIdAsResult(CoinsIdRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;CoinsIdHistory&gt; CoinsIdHistory(CoinsIdHistoryRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

To query the historical data (price, market cap, 24hrs volume, etc.) at a given date for a coin based on a particular coin ID

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Coins.CoinsIdHistory(new CoinsIdHistoryRequest { Id = "bitcoin", Date = "30-12-2025" });
    // TODO: Handle 'response' of type CoinsIdHistory
}
catch (ApiException<RawError> ex)
{
    // TODO: Handle 'ex.Error' of type RawError
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Coins.CoinsIdHistoryAsResult(new CoinsIdHistoryRequest
{
    Id = "bitcoin",
    Date = "30-12-2025",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type CoinsIdHistory
}
else if (result.TryGetError(out var error))
{
    // TODO: Handle 'error' of type RawError
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CoinsIdHistoryRequest](src/CoinGecko/Requests/Coins/CoinsIdHistoryRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[CoinsIdHistory](src/CoinGecko/Models/CoinsIdHistory.cs)</code>

**OnError**: <code>[ApiException](src/CoinGecko/Core/Exceptions/ApiException.cs)&lt;[RawError](src/CoinGecko/Core/ErrorResponse/RawError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;CoinsIdHistory, RawError&gt;&gt; CoinsIdHistoryAsResult(CoinsIdHistoryRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;CoinsMarketChart&gt; CoinsIdMarketChart(CoinsIdMarketChartRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

To get the historical chart data of a coin including time in UNIX, price, market cap and 24hrs volume based on particular coin ID

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Coins.CoinsIdMarketChart(new CoinsIdMarketChartRequest
    {
        Id = "bitcoin",
        VsCurrency = "usd",
        Days = "1",
    });
    // TODO: Handle 'response' of type CoinsMarketChart
}
catch (ApiException<RawError> ex)
{
    // TODO: Handle 'ex.Error' of type RawError
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Coins.CoinsIdMarketChartAsResult(new CoinsIdMarketChartRequest
{
    Id = "bitcoin",
    VsCurrency = "usd",
    Days = "1",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type CoinsMarketChart
}
else if (result.TryGetError(out var error))
{
    // TODO: Handle 'error' of type RawError
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CoinsIdMarketChartRequest](src/CoinGecko/Requests/Coins/CoinsIdMarketChartRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[CoinsMarketChart](src/CoinGecko/Models/CoinsMarketChart.cs)</code>

**OnError**: <code>[ApiException](src/CoinGecko/Core/Exceptions/ApiException.cs)&lt;[RawError](src/CoinGecko/Core/ErrorResponse/RawError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;CoinsMarketChart, RawError&gt;&gt; CoinsIdMarketChartAsResult(CoinsIdMarketChartRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;CoinsMarketChart&gt; CoinsIdMarketChartRange(CoinsIdMarketChartRangeRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

To get the historical chart data of a coin within certain time range in UNIX along with price, market cap and 24hrs volume based on particular coin ID

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Coins.CoinsIdMarketChartRange(new CoinsIdMarketChartRangeRequest
    {
        Id = "bitcoin",
        VsCurrency = "usd",
        From = 1767024000,
        To = 1777564800,
    });
    // TODO: Handle 'response' of type CoinsMarketChart
}
catch (ApiException<RawError> ex)
{
    // TODO: Handle 'ex.Error' of type RawError
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Coins.CoinsIdMarketChartRangeAsResult(new CoinsIdMarketChartRangeRequest
{
    Id = "bitcoin",
    VsCurrency = "usd",
    From = 1767024000,
    To = 1777564800,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type CoinsMarketChart
}
else if (result.TryGetError(out var error))
{
    // TODO: Handle 'error' of type RawError
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CoinsIdMarketChartRangeRequest](src/CoinGecko/Requests/Coins/CoinsIdMarketChartRangeRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[CoinsMarketChart](src/CoinGecko/Models/CoinsMarketChart.cs)</code>

**OnError**: <code>[ApiException](src/CoinGecko/Core/Exceptions/ApiException.cs)&lt;[RawError](src/CoinGecko/Core/ErrorResponse/RawError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;CoinsMarketChart, RawError&gt;&gt; CoinsIdMarketChartRangeAsResult(CoinsIdMarketChartRangeRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyList&lt;IReadOnlyList&lt;double&gt;&gt;&gt; CoinsIdOhlc(CoinsIdOhlcRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

To get the OHLC chart (Open, High, Low, Close) of a coin based on particular coin ID

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Coins.CoinsIdOhlc(new CoinsIdOhlcRequest
    {
        Id = "bitcoin",
        VsCurrency = "usd",
        Days = Days._1,
    });
    // TODO: Handle 'response' of type IReadOnlyList<IReadOnlyList<double>>
}
catch (ApiException<RawError> ex)
{
    // TODO: Handle 'ex.Error' of type RawError
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Coins.CoinsIdOhlcAsResult(new CoinsIdOhlcRequest
{
    Id = "bitcoin",
    VsCurrency = "usd",
    Days = Days._1,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type IReadOnlyList<IReadOnlyList<double>>
}
else if (result.TryGetError(out var error))
{
    // TODO: Handle 'error' of type RawError
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CoinsIdOhlcRequest](src/CoinGecko/Requests/Coins/CoinsIdOhlcRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyList&lt;IReadOnlyList&lt;double&gt;&gt;</code>

**OnError**: <code>[ApiException](src/CoinGecko/Core/Exceptions/ApiException.cs)&lt;[RawError](src/CoinGecko/Core/ErrorResponse/RawError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;IReadOnlyList&lt;IReadOnlyList&lt;double&gt;&gt;, RawError&gt;&gt; CoinsIdOhlcAsResult(CoinsIdOhlcRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;CoinsIdTickers&gt; CoinsIdTickers(CoinsIdTickersRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

To query the coin tickers on both centralized exchange (CEX) and decentralized exchange (DEX) based on a particular coin ID

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Coins.CoinsIdTickers(new CoinsIdTickersRequest { Id = "bitcoin" });
    // TODO: Handle 'response' of type CoinsIdTickers
}
catch (ApiException<RawError> ex)
{
    // TODO: Handle 'ex.Error' of type RawError
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Coins.CoinsIdTickersAsResult(new CoinsIdTickersRequest { Id = "bitcoin" });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type CoinsIdTickers
}
else if (result.TryGetError(out var error))
{
    // TODO: Handle 'error' of type RawError
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CoinsIdTickersRequest](src/CoinGecko/Requests/Coins/CoinsIdTickersRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[CoinsIdTickers](src/CoinGecko/Models/CoinsIdTickers.cs)</code>

**OnError**: <code>[ApiException](src/CoinGecko/Core/Exceptions/ApiException.cs)&lt;[RawError](src/CoinGecko/Core/ErrorResponse/RawError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;CoinsIdTickers, RawError&gt;&gt; CoinsIdTickersAsResult(CoinsIdTickersRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyList&lt;CoinsList&gt;&gt; CoinsList(CoinsListRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

To query all the supported coins on CoinGecko with coin ID, name and symbol

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Coins.CoinsList(new CoinsListRequest());
    // TODO: Handle 'response' of type IReadOnlyList<CoinsList>
}
catch (ApiException<RawError> ex)
{
    // TODO: Handle 'ex.Error' of type RawError
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Coins.CoinsListAsResult(new CoinsListRequest());
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type IReadOnlyList<CoinsList>
}
else if (result.TryGetError(out var error))
{
    // TODO: Handle 'error' of type RawError
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CoinsListRequest](src/CoinGecko/Requests/Coins/CoinsListRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyList&lt;[CoinsList](src/CoinGecko/Models/CoinsList.cs)&gt;</code>

**OnError**: <code>[ApiException](src/CoinGecko/Core/Exceptions/ApiException.cs)&lt;[RawError](src/CoinGecko/Core/ErrorResponse/RawError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;IReadOnlyList&lt;CoinsList&gt;, RawError&gt;&gt; CoinsListAsResult(CoinsListRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyList&lt;CoinsMarket&gt;&gt; CoinsMarkets(CoinsMarketsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

To query all the supported coins with price, market cap, volume and market related data

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Coins.CoinsMarkets(new CoinsMarketsRequest { VsCurrency = "usd" });
    // TODO: Handle 'response' of type IReadOnlyList<CoinsMarket>
}
catch (ApiException<RawError> ex)
{
    // TODO: Handle 'ex.Error' of type RawError
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Coins.CoinsMarketsAsResult(new CoinsMarketsRequest { VsCurrency = "usd" });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type IReadOnlyList<CoinsMarket>
}
else if (result.TryGetError(out var error))
{
    // TODO: Handle 'error' of type RawError
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CoinsMarketsRequest](src/CoinGecko/Requests/Coins/CoinsMarketsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyList&lt;[CoinsMarket](src/CoinGecko/Models/CoinsMarket.cs)&gt;</code>

**OnError**: <code>[ApiException](src/CoinGecko/Core/Exceptions/ApiException.cs)&lt;[RawError](src/CoinGecko/Core/ErrorResponse/RawError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;IReadOnlyList&lt;CoinsMarket&gt;, RawError&gt;&gt; CoinsMarketsAsResult(CoinsMarketsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;CoinsMarketChart&gt; ContractAddressMarketChart(ContractAddressMarketChartRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

To get the historical chart data including time in UNIX, price, market cap and 24hrs volume based on asset platform and particular token contract address

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Coins.ContractAddressMarketChart(new ContractAddressMarketChartRequest
    {
        Id = "ethereum",
        ContractAddress = "0xa0b86991c6218b36c1d19d4a2e9eb0ce3606eb48",
        VsCurrency = "usd",
        Days = "1",
    });
    // TODO: Handle 'response' of type CoinsMarketChart
}
catch (ApiException<RawError> ex)
{
    // TODO: Handle 'ex.Error' of type RawError
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Coins.ContractAddressMarketChartAsResult(new ContractAddressMarketChartRequest
{
    Id = "ethereum",
    ContractAddress = "0xa0b86991c6218b36c1d19d4a2e9eb0ce3606eb48",
    VsCurrency = "usd",
    Days = "1",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type CoinsMarketChart
}
else if (result.TryGetError(out var error))
{
    // TODO: Handle 'error' of type RawError
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ContractAddressMarketChartRequest](src/CoinGecko/Requests/Coins/ContractAddressMarketChartRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[CoinsMarketChart](src/CoinGecko/Models/CoinsMarketChart.cs)</code>

**OnError**: <code>[ApiException](src/CoinGecko/Core/Exceptions/ApiException.cs)&lt;[RawError](src/CoinGecko/Core/ErrorResponse/RawError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;CoinsMarketChart, RawError&gt;&gt; ContractAddressMarketChartAsResult(ContractAddressMarketChartRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;CoinsMarketChart&gt; ContractAddressMarketChartRange(ContractAddressMarketChartRangeRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

To get the historical chart data within certain time range in UNIX along with price, market cap and 24hrs volume based on asset platform and particular token contract address

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Coins.ContractAddressMarketChartRange(new ContractAddressMarketChartRangeRequest
    {
        Id = "ethereum",
        ContractAddress = "0xa0b86991c6218b36c1d19d4a2e9eb0ce3606eb48",
        VsCurrency = "usd",
        From = 1767024000,
        To = 1777564800,
    });
    // TODO: Handle 'response' of type CoinsMarketChart
}
catch (ApiException<RawError> ex)
{
    // TODO: Handle 'ex.Error' of type RawError
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Coins.ContractAddressMarketChartRangeAsResult(new ContractAddressMarketChartRangeRequest
{
    Id = "ethereum",
    ContractAddress = "0xa0b86991c6218b36c1d19d4a2e9eb0ce3606eb48",
    VsCurrency = "usd",
    From = 1767024000,
    To = 1777564800,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type CoinsMarketChart
}
else if (result.TryGetError(out var error))
{
    // TODO: Handle 'error' of type RawError
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ContractAddressMarketChartRangeRequest](src/CoinGecko/Requests/Coins/ContractAddressMarketChartRangeRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[CoinsMarketChart](src/CoinGecko/Models/CoinsMarketChart.cs)</code>

**OnError**: <code>[ApiException](src/CoinGecko/Core/Exceptions/ApiException.cs)&lt;[RawError](src/CoinGecko/Core/ErrorResponse/RawError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;CoinsMarketChart, RawError&gt;&gt; ContractAddressMarketChartRangeAsResult(ContractAddressMarketChartRangeRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Derivatives

> Source: [Derivatives](src/CoinGecko/Api/Derivatives.cs)

<details>
<summary><code>Task&lt;IReadOnlyList&lt;DerivativesExchange&gt;&gt; DerivativesExchanges(DerivativesExchangesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

To query all the derivatives exchanges with related data (ID, name, open interest, ...) on CoinGecko

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Derivatives.DerivativesExchanges(new DerivativesExchangesRequest());
    // TODO: Handle 'response' of type IReadOnlyList<DerivativesExchange>
}
catch (ApiException<RawError> ex)
{
    // TODO: Handle 'ex.Error' of type RawError
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Derivatives.DerivativesExchangesAsResult(new DerivativesExchangesRequest());
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type IReadOnlyList<DerivativesExchange>
}
else if (result.TryGetError(out var error))
{
    // TODO: Handle 'error' of type RawError
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DerivativesExchangesRequest](src/CoinGecko/Requests/Derivatives/DerivativesExchangesRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyList&lt;[DerivativesExchange](src/CoinGecko/Models/DerivativesExchange.cs)&gt;</code>

**OnError**: <code>[ApiException](src/CoinGecko/Core/Exceptions/ApiException.cs)&lt;[RawError](src/CoinGecko/Core/ErrorResponse/RawError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;IReadOnlyList&lt;DerivativesExchange&gt;, RawError&gt;&gt; DerivativesExchangesAsResult(DerivativesExchangesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;DerivativesExchangesId&gt; DerivativesExchangesId(DerivativesExchangesIdRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

To query the derivatives exchange's related data (name, open interest, trade volume, ...) based on the exchange's ID

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Derivatives.DerivativesExchangesId(new DerivativesExchangesIdRequest
    {
        Id = "binance_futures",
    });
    // TODO: Handle 'response' of type DerivativesExchangesId
}
catch (ApiException<RawError> ex)
{
    // TODO: Handle 'ex.Error' of type RawError
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Derivatives.DerivativesExchangesIdAsResult(new DerivativesExchangesIdRequest
{
    Id = "binance_futures",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type DerivativesExchangesId
}
else if (result.TryGetError(out var error))
{
    // TODO: Handle 'error' of type RawError
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DerivativesExchangesIdRequest](src/CoinGecko/Requests/Derivatives/DerivativesExchangesIdRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[DerivativesExchangesId](src/CoinGecko/Models/DerivativesExchangesId.cs)</code>

**OnError**: <code>[ApiException](src/CoinGecko/Core/Exceptions/ApiException.cs)&lt;[RawError](src/CoinGecko/Core/ErrorResponse/RawError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;DerivativesExchangesId, RawError&gt;&gt; DerivativesExchangesIdAsResult(DerivativesExchangesIdRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyList&lt;DerivativesExchangesList&gt;&gt; DerivativesExchangesList(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

To query all the supported derivatives exchanges with ID and name on CoinGecko

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Derivatives.DerivativesExchangesList();
    // TODO: Handle 'response' of type IReadOnlyList<DerivativesExchangesList>
}
catch (ApiException<RawError> ex)
{
    // TODO: Handle 'ex.Error' of type RawError
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Derivatives.DerivativesExchangesListAsResult();
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type IReadOnlyList<DerivativesExchangesList>
}
else if (result.TryGetError(out var error))
{
    // TODO: Handle 'error' of type RawError
}
```

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyList&lt;[DerivativesExchangesList](src/CoinGecko/Models/DerivativesExchangesList.cs)&gt;</code>

**OnError**: <code>[ApiException](src/CoinGecko/Core/Exceptions/ApiException.cs)&lt;[RawError](src/CoinGecko/Core/ErrorResponse/RawError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;IReadOnlyList&lt;DerivativesExchangesList&gt;, RawError&gt;&gt; DerivativesExchangesListAsResult(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyList&lt;DerivativesTicker&gt;&gt; DerivativesTickers(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

To query all the tickers from derivatives exchanges on CoinGecko

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Derivatives.DerivativesTickers();
    // TODO: Handle 'response' of type IReadOnlyList<DerivativesTicker>
}
catch (ApiException<RawError> ex)
{
    // TODO: Handle 'ex.Error' of type RawError
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Derivatives.DerivativesTickersAsResult();
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type IReadOnlyList<DerivativesTicker>
}
else if (result.TryGetError(out var error))
{
    // TODO: Handle 'error' of type RawError
}
```

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyList&lt;[DerivativesTicker](src/CoinGecko/Models/DerivativesTicker.cs)&gt;</code>

**OnError**: <code>[ApiException](src/CoinGecko/Core/Exceptions/ApiException.cs)&lt;[RawError](src/CoinGecko/Core/ErrorResponse/RawError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;IReadOnlyList&lt;DerivativesTicker&gt;, RawError&gt;&gt; DerivativesTickersAsResult(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Entities

> Source: [Entities](src/CoinGecko/Api/Entities.cs)

<details>
<summary><code>Task&lt;PublicTreasury&gt; CompaniesPublicTreasury(CompaniesPublicTreasuryRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

To query public companies' and governments' cryptocurrency holdings by coin ID

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Entities.CompaniesPublicTreasury(new CompaniesPublicTreasuryRequest
    {
        Entity = Entity.Companies,
        CoinId = "bitcoin",
    });
    // TODO: Handle 'response' of type PublicTreasury
}
catch (ApiException<RawError> ex)
{
    // TODO: Handle 'ex.Error' of type RawError
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Entities.CompaniesPublicTreasuryAsResult(new CompaniesPublicTreasuryRequest
{
    Entity = Entity.Companies,
    CoinId = "bitcoin",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type PublicTreasury
}
else if (result.TryGetError(out var error))
{
    // TODO: Handle 'error' of type RawError
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CompaniesPublicTreasuryRequest](src/CoinGecko/Requests/Entities/CompaniesPublicTreasuryRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[PublicTreasury](src/CoinGecko/Models/AnyOf/PublicTreasury.cs)</code>

**OnError**: <code>[ApiException](src/CoinGecko/Core/Exceptions/ApiException.cs)&lt;[RawError](src/CoinGecko/Core/ErrorResponse/RawError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;PublicTreasury, RawError&gt;&gt; CompaniesPublicTreasuryAsResult(CompaniesPublicTreasuryRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyList&lt;EntitiesList&gt;&gt; EntitiesList(EntitiesListRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

To query all the supported entities on CoinGecko with entity ID, name, symbol, and country

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Entities.EntitiesList(new EntitiesListRequest());
    // TODO: Handle 'response' of type IReadOnlyList<EntitiesList>
}
catch (ApiException<RawError> ex)
{
    // TODO: Handle 'ex.Error' of type RawError
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Entities.EntitiesListAsResult(new EntitiesListRequest());
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type IReadOnlyList<EntitiesList>
}
else if (result.TryGetError(out var error))
{
    // TODO: Handle 'error' of type RawError
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[EntitiesListRequest](src/CoinGecko/Requests/Entities/EntitiesListRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyList&lt;[EntitiesList](src/CoinGecko/Models/EntitiesList.cs)&gt;</code>

**OnError**: <code>[ApiException](src/CoinGecko/Core/Exceptions/ApiException.cs)&lt;[RawError](src/CoinGecko/Core/ErrorResponse/RawError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;IReadOnlyList&lt;EntitiesList&gt;, RawError&gt;&gt; EntitiesListAsResult(EntitiesListRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Exchanges

> Source: [Exchanges](src/CoinGecko/Api/Exchanges.cs)

<details>
<summary><code>Task&lt;ExchangeRates&gt; ExchangeRates(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

To query BTC exchange rates with other currencies

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Exchanges.ExchangeRates();
    // TODO: Handle 'response' of type ExchangeRates
}
catch (ApiException<RawError> ex)
{
    // TODO: Handle 'ex.Error' of type RawError
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Exchanges.ExchangeRatesAsResult();
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type ExchangeRates
}
else if (result.TryGetError(out var error))
{
    // TODO: Handle 'error' of type RawError
}
```

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ExchangeRates](src/CoinGecko/Models/ExchangeRates.cs)</code>

**OnError**: <code>[ApiException](src/CoinGecko/Core/Exceptions/ApiException.cs)&lt;[RawError](src/CoinGecko/Core/ErrorResponse/RawError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;ExchangeRates, RawError&gt;&gt; ExchangeRatesAsResult(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyList&lt;ExchangeExchanges&gt;&gt; ExchangesInvoke(ExchangesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

To query all the supported exchanges with exchanges' data (ID, name, country, etc.) that have active trading volumes on CoinGecko

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Exchanges.ExchangesInvoke(new ExchangesRequest());
    // TODO: Handle 'response' of type IReadOnlyList<ExchangeExchanges>
}
catch (ApiException<RawError> ex)
{
    // TODO: Handle 'ex.Error' of type RawError
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Exchanges.ExchangesInvokeAsResult(new ExchangesRequest());
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type IReadOnlyList<ExchangeExchanges>
}
else if (result.TryGetError(out var error))
{
    // TODO: Handle 'error' of type RawError
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ExchangesRequest](src/CoinGecko/Requests/Exchanges/ExchangesRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyList&lt;[ExchangeExchanges](src/CoinGecko/Models/ExchangeExchanges.cs)&gt;</code>

**OnError**: <code>[ApiException](src/CoinGecko/Core/Exceptions/ApiException.cs)&lt;[RawError](src/CoinGecko/Core/ErrorResponse/RawError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;IReadOnlyList&lt;ExchangeExchanges&gt;, RawError&gt;&gt; ExchangesInvokeAsResult(ExchangesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ExchangesId&gt; ExchangesId(ExchangesIdRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

To query exchange's data (name, year established, country, etc.), exchange volume in BTC and top 100 tickers based on exchange's ID

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Exchanges.ExchangesId(new ExchangesIdRequest { Id = "binance" });
    // TODO: Handle 'response' of type ExchangesId
}
catch (ApiException<RawError> ex)
{
    // TODO: Handle 'ex.Error' of type RawError
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Exchanges.ExchangesIdAsResult(new ExchangesIdRequest { Id = "binance" });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type ExchangesId
}
else if (result.TryGetError(out var error))
{
    // TODO: Handle 'error' of type RawError
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ExchangesIdRequest](src/CoinGecko/Requests/Exchanges/ExchangesIdRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ExchangesId](src/CoinGecko/Models/ExchangesId.cs)</code>

**OnError**: <code>[ApiException](src/CoinGecko/Core/Exceptions/ApiException.cs)&lt;[RawError](src/CoinGecko/Core/ErrorResponse/RawError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;ExchangesId, RawError&gt;&gt; ExchangesIdAsResult(ExchangesIdRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;CoinsIdTickers&gt; ExchangesIdTickers(ExchangesIdTickersRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

To query exchange's tickers based on exchange's ID

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Exchanges.ExchangesIdTickers(new ExchangesIdTickersRequest { Id = "binance" });
    // TODO: Handle 'response' of type CoinsIdTickers
}
catch (ApiException<RawError> ex)
{
    // TODO: Handle 'ex.Error' of type RawError
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Exchanges.ExchangesIdTickersAsResult(new ExchangesIdTickersRequest { Id = "binance" });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type CoinsIdTickers
}
else if (result.TryGetError(out var error))
{
    // TODO: Handle 'error' of type RawError
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ExchangesIdTickersRequest](src/CoinGecko/Requests/Exchanges/ExchangesIdTickersRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[CoinsIdTickers](src/CoinGecko/Models/CoinsIdTickers.cs)</code>

**OnError**: <code>[ApiException](src/CoinGecko/Core/Exceptions/ApiException.cs)&lt;[RawError](src/CoinGecko/Core/ErrorResponse/RawError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;CoinsIdTickers, RawError&gt;&gt; ExchangesIdTickersAsResult(ExchangesIdTickersRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyList&lt;IReadOnlyList&lt;ExchangeVolumeChart&gt;&gt;&gt; ExchangesIdVolumeChart(ExchangesIdVolumeChartRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

To query the historical volume chart data with time in UNIX and trading volume data in BTC based on exchange's ID

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Exchanges.ExchangesIdVolumeChart(new ExchangesIdVolumeChartRequest
    {
        Id = "binance",
        Days = Days._1,
    });
    // TODO: Handle 'response' of type IReadOnlyList<IReadOnlyList<ExchangeVolumeChart>>
}
catch (ApiException<RawError> ex)
{
    // TODO: Handle 'ex.Error' of type RawError
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Exchanges.ExchangesIdVolumeChartAsResult(new ExchangesIdVolumeChartRequest
{
    Id = "binance",
    Days = Days._1,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type IReadOnlyList<IReadOnlyList<ExchangeVolumeChart>>
}
else if (result.TryGetError(out var error))
{
    // TODO: Handle 'error' of type RawError
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ExchangesIdVolumeChartRequest](src/CoinGecko/Requests/Exchanges/ExchangesIdVolumeChartRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyList&lt;IReadOnlyList&lt;[ExchangeVolumeChart](src/CoinGecko/Models/AnyOf/ExchangeVolumeChart.cs)&gt;&gt;</code>

**OnError**: <code>[ApiException](src/CoinGecko/Core/Exceptions/ApiException.cs)&lt;[RawError](src/CoinGecko/Core/ErrorResponse/RawError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;IReadOnlyList&lt;IReadOnlyList&lt;ExchangeVolumeChart&gt;&gt;, RawError&gt;&gt; ExchangesIdVolumeChartAsResult(ExchangesIdVolumeChartRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyList&lt;ExchangesList&gt;&gt; ExchangesList(ExchangesListRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

To query all the supported exchanges with ID and name

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Exchanges.ExchangesList(new ExchangesListRequest());
    // TODO: Handle 'response' of type IReadOnlyList<ExchangesList>
}
catch (ApiException<RawError> ex)
{
    // TODO: Handle 'ex.Error' of type RawError
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Exchanges.ExchangesListAsResult(new ExchangesListRequest());
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type IReadOnlyList<ExchangesList>
}
else if (result.TryGetError(out var error))
{
    // TODO: Handle 'error' of type RawError
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ExchangesListRequest](src/CoinGecko/Requests/Exchanges/ExchangesListRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyList&lt;[ExchangesList](src/CoinGecko/Models/ExchangesList.cs)&gt;</code>

**OnError**: <code>[ApiException](src/CoinGecko/Core/Exceptions/ApiException.cs)&lt;[RawError](src/CoinGecko/Core/ErrorResponse/RawError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;IReadOnlyList&lt;ExchangesList&gt;, RawError&gt;&gt; ExchangesListAsResult(ExchangesListRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

## GlobalApi

> Source: [GlobalApi](src/CoinGecko/Api/GlobalApi.cs)

<details>
<summary><code>Task&lt;Global&gt; CryptoGlobal(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

To query cryptocurrency global data including active cryptocurrencies, markets, total crypto market cap and etc

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.GlobalApi.CryptoGlobal();
    // TODO: Handle 'response' of type Global
}
catch (ApiException<RawError> ex)
{
    // TODO: Handle 'ex.Error' of type RawError
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.GlobalApi.CryptoGlobalAsResult();
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type Global
}
else if (result.TryGetError(out var error))
{
    // TODO: Handle 'error' of type RawError
}
```

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[Global](src/CoinGecko/Models/Global.cs)</code>

**OnError**: <code>[ApiException](src/CoinGecko/Core/Exceptions/ApiException.cs)&lt;[RawError](src/CoinGecko/Core/ErrorResponse/RawError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;Global, RawError&gt;&gt; CryptoGlobalAsResult(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GlobalDeFi&gt; GlobalDefi(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

To query top 100 cryptocurrency global decentralized finance (DeFi) data including DeFi market cap, trading volume

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.GlobalApi.GlobalDefi();
    // TODO: Handle 'response' of type GlobalDeFi
}
catch (ApiException<RawError> ex)
{
    // TODO: Handle 'ex.Error' of type RawError
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.GlobalApi.GlobalDefiAsResult();
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type GlobalDeFi
}
else if (result.TryGetError(out var error))
{
    // TODO: Handle 'error' of type RawError
}
```

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GlobalDeFi](src/CoinGecko/Models/GlobalDeFi.cs)</code>

**OnError**: <code>[ApiException](src/CoinGecko/Core/Exceptions/ApiException.cs)&lt;[RawError](src/CoinGecko/Core/ErrorResponse/RawError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;GlobalDeFi, RawError&gt;&gt; GlobalDefiAsResult(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Misc

> Source: [Misc](src/CoinGecko/Api/Misc.cs)

<details>
<summary><code>Task&lt;IReadOnlyList&lt;AssetPlatform&gt;&gt; AssetPlatformsList(AssetPlatformsListRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

To query all the supported asset platforms (blockchain networks) on CoinGecko

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Misc.AssetPlatformsList(new AssetPlatformsListRequest());
    // TODO: Handle 'response' of type IReadOnlyList<AssetPlatform>
}
catch (ApiException<RawError> ex)
{
    // TODO: Handle 'ex.Error' of type RawError
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Misc.AssetPlatformsListAsResult(new AssetPlatformsListRequest());
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type IReadOnlyList<AssetPlatform>
}
else if (result.TryGetError(out var error))
{
    // TODO: Handle 'error' of type RawError
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[AssetPlatformsListRequest](src/CoinGecko/Requests/Misc/AssetPlatformsListRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyList&lt;[AssetPlatform](src/CoinGecko/Models/AssetPlatform.cs)&gt;</code>

**OnError**: <code>[ApiException](src/CoinGecko/Core/Exceptions/ApiException.cs)&lt;[RawError](src/CoinGecko/Core/ErrorResponse/RawError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;IReadOnlyList&lt;AssetPlatform&gt;, RawError&gt;&gt; AssetPlatformsListAsResult(AssetPlatformsListRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;PingServer&gt; PingServer(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

To check the API server status

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Misc.PingServer();
    // TODO: Handle 'response' of type PingServer
}
catch (ApiException<RawError> ex)
{
    // TODO: Handle 'ex.Error' of type RawError
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Misc.PingServerAsResult();
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type PingServer
}
else if (result.TryGetError(out var error))
{
    // TODO: Handle 'error' of type RawError
}
```

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[PingServer](src/CoinGecko/Models/PingServer.cs)</code>

**OnError**: <code>[ApiException](src/CoinGecko/Core/Exceptions/ApiException.cs)&lt;[RawError](src/CoinGecko/Core/ErrorResponse/RawError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;PingServer, RawError&gt;&gt; PingServerAsResult(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;TokenLists&gt; TokenLists(TokenListsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

To get full list of tokens of a blockchain network (asset platform) that is supported by [Ethereum token list standard](https://tokenlists.org/)

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Misc.TokenLists(new TokenListsRequest { AssetPlatformId = "ethereum" });
    // TODO: Handle 'response' of type TokenLists
}
catch (ApiException<RawError> ex)
{
    // TODO: Handle 'ex.Error' of type RawError
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Misc.TokenListsAsResult(new TokenListsRequest { AssetPlatformId = "ethereum" });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type TokenLists
}
else if (result.TryGetError(out var error))
{
    // TODO: Handle 'error' of type RawError
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[TokenListsRequest](src/CoinGecko/Requests/Misc/TokenListsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[TokenLists](src/CoinGecko/Models/TokenLists.cs)</code>

**OnError**: <code>[ApiException](src/CoinGecko/Core/Exceptions/ApiException.cs)&lt;[RawError](src/CoinGecko/Core/ErrorResponse/RawError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;TokenLists, RawError&gt;&gt; TokenListsAsResult(TokenListsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Nfts

> Source: [Nfts](src/CoinGecko/Api/Nfts.cs)

<details>
<summary><code>Task&lt;NftData&gt; NftsContractAddress(NftsContractAddressRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

To query all the NFT data (name, floor price, 24hr volume, ...) based on the NFT collection contract address and respective asset platform

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Nfts.NftsContractAddress(new NftsContractAddressRequest
    {
        AssetPlatformId = "ethereum",
        ContractAddress = "0xBd3531dA5CF5857e7CfAA92426877b022e612cf8",
    });
    // TODO: Handle 'response' of type NftData
}
catch (ApiException<RawError> ex)
{
    // TODO: Handle 'ex.Error' of type RawError
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Nfts.NftsContractAddressAsResult(new NftsContractAddressRequest
{
    AssetPlatformId = "ethereum",
    ContractAddress = "0xBd3531dA5CF5857e7CfAA92426877b022e612cf8",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type NftData
}
else if (result.TryGetError(out var error))
{
    // TODO: Handle 'error' of type RawError
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[NftsContractAddressRequest](src/CoinGecko/Requests/Nfts/NftsContractAddressRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[NftData](src/CoinGecko/Models/NftData.cs)</code>

**OnError**: <code>[ApiException](src/CoinGecko/Core/Exceptions/ApiException.cs)&lt;[RawError](src/CoinGecko/Core/ErrorResponse/RawError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;NftData, RawError&gt;&gt; NftsContractAddressAsResult(NftsContractAddressRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;NftData&gt; NftsId(NftsIdRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

To query all the NFT data (name, floor price, 24hr volume, ...) based on the NFT collection ID

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Nfts.NftsId(new NftsIdRequest { Id = "pudgy-penguins" });
    // TODO: Handle 'response' of type NftData
}
catch (ApiException<RawError> ex)
{
    // TODO: Handle 'ex.Error' of type RawError
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Nfts.NftsIdAsResult(new NftsIdRequest { Id = "pudgy-penguins" });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type NftData
}
else if (result.TryGetError(out var error))
{
    // TODO: Handle 'error' of type RawError
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[NftsIdRequest](src/CoinGecko/Requests/Nfts/NftsIdRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[NftData](src/CoinGecko/Models/NftData.cs)</code>

**OnError**: <code>[ApiException](src/CoinGecko/Core/Exceptions/ApiException.cs)&lt;[RawError](src/CoinGecko/Core/ErrorResponse/RawError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;NftData, RawError&gt;&gt; NftsIdAsResult(NftsIdRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyList&lt;NfTsList&gt;&gt; NftsList(NftsListRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

To query all supported NFTs with ID, contract address, name, asset platform ID and symbol on CoinGecko

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Nfts.NftsList(new NftsListRequest());
    // TODO: Handle 'response' of type IReadOnlyList<NfTsList>
}
catch (ApiException<RawError> ex)
{
    // TODO: Handle 'ex.Error' of type RawError
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Nfts.NftsListAsResult(new NftsListRequest());
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type IReadOnlyList<NfTsList>
}
else if (result.TryGetError(out var error))
{
    // TODO: Handle 'error' of type RawError
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[NftsListRequest](src/CoinGecko/Requests/Nfts/NftsListRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyList&lt;[NfTsList](src/CoinGecko/Models/NfTsList.cs)&gt;</code>

**OnError**: <code>[ApiException](src/CoinGecko/Core/Exceptions/ApiException.cs)&lt;[RawError](src/CoinGecko/Core/ErrorResponse/RawError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;IReadOnlyList&lt;NfTsList&gt;, RawError&gt;&gt; NftsListAsResult(NftsListRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Onchain

> Source: [Onchain](src/CoinGecko/Api/Onchain.cs)

<details>
<summary><code>Task&lt;DexesList&gt; DexesList(DexesListRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

To query all the supported decentralized exchanges (DEXs) based on the provided network on GeckoTerminal

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Onchain.DexesList(new DexesListRequest { Network = "eth" });
    // TODO: Handle 'response' of type DexesList
}
catch (ApiException<RawError> ex)
{
    // TODO: Handle 'ex.Error' of type RawError
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Onchain.DexesListAsResult(new DexesListRequest { Network = "eth" });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type DexesList
}
else if (result.TryGetError(out var error))
{
    // TODO: Handle 'error' of type RawError
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DexesListRequest](src/CoinGecko/Requests/Onchain/DexesListRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[DexesList](src/CoinGecko/Models/DexesList.cs)</code>

**OnError**: <code>[ApiException](src/CoinGecko/Core/Exceptions/ApiException.cs)&lt;[RawError](src/CoinGecko/Core/ErrorResponse/RawError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;DexesList, RawError&gt;&gt; DexesListAsResult(DexesListRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;Pool&gt; LatestPoolsList(LatestPoolsListRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

To query all the latest pools across all networks on GeckoTerminal

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Onchain.LatestPoolsList(new LatestPoolsListRequest());
    // TODO: Handle 'response' of type Pool
}
catch (ApiException<RawError> ex)
{
    // TODO: Handle 'ex.Error' of type RawError
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Onchain.LatestPoolsListAsResult(new LatestPoolsListRequest());
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type Pool
}
else if (result.TryGetError(out var error))
{
    // TODO: Handle 'error' of type RawError
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[LatestPoolsListRequest](src/CoinGecko/Requests/Onchain/LatestPoolsListRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[Pool](src/CoinGecko/Models/Pool.cs)</code>

**OnError**: <code>[ApiException](src/CoinGecko/Core/Exceptions/ApiException.cs)&lt;[RawError](src/CoinGecko/Core/ErrorResponse/RawError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;Pool, RawError&gt;&gt; LatestPoolsListAsResult(LatestPoolsListRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;Pool&gt; LatestPoolsNetwork(LatestPoolsNetworkRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

To query all the latest pools based on the provided network

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Onchain.LatestPoolsNetwork(new LatestPoolsNetworkRequest { Network = "eth" });
    // TODO: Handle 'response' of type Pool
}
catch (ApiException<RawError> ex)
{
    // TODO: Handle 'ex.Error' of type RawError
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Onchain.LatestPoolsNetworkAsResult(new LatestPoolsNetworkRequest { Network = "eth" });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type Pool
}
else if (result.TryGetError(out var error))
{
    // TODO: Handle 'error' of type RawError
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[LatestPoolsNetworkRequest](src/CoinGecko/Requests/Onchain/LatestPoolsNetworkRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[Pool](src/CoinGecko/Models/Pool.cs)</code>

**OnError**: <code>[ApiException](src/CoinGecko/Core/Exceptions/ApiException.cs)&lt;[RawError](src/CoinGecko/Core/ErrorResponse/RawError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;Pool, RawError&gt;&gt; LatestPoolsNetworkAsResult(LatestPoolsNetworkRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;NetworksList&gt; NetworksList(NetworksListRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

To retrieve a list of all supported networks on GeckoTerminal

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Onchain.NetworksList(new NetworksListRequest());
    // TODO: Handle 'response' of type NetworksList
}
catch (ApiException<RawError> ex)
{
    // TODO: Handle 'ex.Error' of type RawError
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Onchain.NetworksListAsResult(new NetworksListRequest());
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type NetworksList
}
else if (result.TryGetError(out var error))
{
    // TODO: Handle 'error' of type RawError
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[NetworksListRequest](src/CoinGecko/Requests/Onchain/NetworksListRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[NetworksList](src/CoinGecko/Models/NetworksList.cs)</code>

**OnError**: <code>[ApiException](src/CoinGecko/Core/Exceptions/ApiException.cs)&lt;[RawError](src/CoinGecko/Core/ErrorResponse/RawError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;NetworksList, RawError&gt;&gt; NetworksListAsResult(NetworksListRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;OnchainSimplePrice&gt; OnchainSimplePrice(OnchainSimplePriceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

To get token price based on the provided token contract address on a network

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Onchain.OnchainSimplePrice(new OnchainSimplePriceRequest
    {
        Network = "eth",
        Addresses = "0xc02aaa39b223fe8d0a0e5c4f27ead9083c756cc2",
    });
    // TODO: Handle 'response' of type OnchainSimplePrice
}
catch (ApiException<RawError> ex)
{
    // TODO: Handle 'ex.Error' of type RawError
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Onchain.OnchainSimplePriceAsResult(new OnchainSimplePriceRequest
{
    Network = "eth",
    Addresses = "0xc02aaa39b223fe8d0a0e5c4f27ead9083c756cc2",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type OnchainSimplePrice
}
else if (result.TryGetError(out var error))
{
    // TODO: Handle 'error' of type RawError
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[OnchainSimplePriceRequest](src/CoinGecko/Requests/Onchain/OnchainSimplePriceRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[OnchainSimplePrice](src/CoinGecko/Models/OnchainSimplePrice.cs)</code>

**OnError**: <code>[ApiException](src/CoinGecko/Core/Exceptions/ApiException.cs)&lt;[RawError](src/CoinGecko/Core/ErrorResponse/RawError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;OnchainSimplePrice, RawError&gt;&gt; OnchainSimplePriceAsResult(OnchainSimplePriceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;PoolAddressData&gt; PoolAddress(PoolAddressRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

To query the specific pool based on the provided network and pool address

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Onchain.PoolAddress(new PoolAddressRequest
    {
        Network = "eth",
        Address = "0x88e6a0c2ddd26feeb64f039a2c41296fcb3f5640",
    });
    // TODO: Handle 'response' of type PoolAddressData
}
catch (ApiException<RawError> ex)
{
    // TODO: Handle 'ex.Error' of type RawError
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Onchain.PoolAddressAsResult(new PoolAddressRequest
{
    Network = "eth",
    Address = "0x88e6a0c2ddd26feeb64f039a2c41296fcb3f5640",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type PoolAddressData
}
else if (result.TryGetError(out var error))
{
    // TODO: Handle 'error' of type RawError
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[PoolAddressRequest](src/CoinGecko/Requests/Onchain/PoolAddressRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[PoolAddressData](src/CoinGecko/Models/PoolAddressData.cs)</code>

**OnError**: <code>[ApiException](src/CoinGecko/Core/Exceptions/ApiException.cs)&lt;[RawError](src/CoinGecko/Core/ErrorResponse/RawError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;PoolAddressData, RawError&gt;&gt; PoolAddressAsResult(PoolAddressRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;Ohlcv&gt; PoolOhlcvContractAddress(PoolOhlcvContractAddressRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

To get the OHLCV chart (Open, High, Low, Close, Volume) of a pool based on the provided pool address on a network

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Onchain.PoolOhlcvContractAddress(new PoolOhlcvContractAddressRequest
    {
        Network = "eth",
        PoolAddress = "0x06da0fd433c1a5d7a4faa01111c044910a184553",
        Timeframe = Timeframe.Day,
    });
    // TODO: Handle 'response' of type Ohlcv
}
catch (ApiException<RawError> ex)
{
    // TODO: Handle 'ex.Error' of type RawError
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Onchain.PoolOhlcvContractAddressAsResult(new PoolOhlcvContractAddressRequest
{
    Network = "eth",
    PoolAddress = "0x06da0fd433c1a5d7a4faa01111c044910a184553",
    Timeframe = Timeframe.Day,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type Ohlcv
}
else if (result.TryGetError(out var error))
{
    // TODO: Handle 'error' of type RawError
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[PoolOhlcvContractAddressRequest](src/CoinGecko/Requests/Onchain/PoolOhlcvContractAddressRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[Ohlcv](src/CoinGecko/Models/Ohlcv.cs)</code>

**OnError**: <code>[ApiException](src/CoinGecko/Core/Exceptions/ApiException.cs)&lt;[RawError](src/CoinGecko/Core/ErrorResponse/RawError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;Ohlcv, RawError&gt;&gt; PoolOhlcvContractAddressAsResult(PoolOhlcvContractAddressRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;PoolTokensInfo&gt; PoolTokenInfoContractAddress(PoolTokenInfoContractAddressRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

To query pool metadata (base and quote token details, image, socials, websites, description, contract address, etc.) based on a provided pool contract address on a network

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Onchain.PoolTokenInfoContractAddress(new PoolTokenInfoContractAddressRequest
    {
        Network = "solana",
        PoolAddress = "8WwcNqdZjCY5Pt7AkhupAFknV2txca9sq6YBkGzLbvdt",
    });
    // TODO: Handle 'response' of type PoolTokensInfo
}
catch (ApiException<RawError> ex)
{
    // TODO: Handle 'ex.Error' of type RawError
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Onchain.PoolTokenInfoContractAddressAsResult(new PoolTokenInfoContractAddressRequest
{
    Network = "solana",
    PoolAddress = "8WwcNqdZjCY5Pt7AkhupAFknV2txca9sq6YBkGzLbvdt",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type PoolTokensInfo
}
else if (result.TryGetError(out var error))
{
    // TODO: Handle 'error' of type RawError
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[PoolTokenInfoContractAddressRequest](src/CoinGecko/Requests/Onchain/PoolTokenInfoContractAddressRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[PoolTokensInfo](src/CoinGecko/Models/PoolTokensInfo.cs)</code>

**OnError**: <code>[ApiException](src/CoinGecko/Core/Exceptions/ApiException.cs)&lt;[RawError](src/CoinGecko/Core/ErrorResponse/RawError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;PoolTokensInfo, RawError&gt;&gt; PoolTokenInfoContractAddressAsResult(PoolTokenInfoContractAddressRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;Trades&gt; PoolTradesContractAddress(PoolTradesContractAddressRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

To query the last 300 trades in the past 24 hours based on the provided pool address

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Onchain.PoolTradesContractAddress(new PoolTradesContractAddressRequest
    {
        Network = "eth",
        PoolAddress = "0x06da0fd433c1a5d7a4faa01111c044910a184553",
    });
    // TODO: Handle 'response' of type Trades
}
catch (ApiException<RawError> ex)
{
    // TODO: Handle 'ex.Error' of type RawError
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Onchain.PoolTradesContractAddressAsResult(new PoolTradesContractAddressRequest
{
    Network = "eth",
    PoolAddress = "0x06da0fd433c1a5d7a4faa01111c044910a184553",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type Trades
}
else if (result.TryGetError(out var error))
{
    // TODO: Handle 'error' of type RawError
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[PoolTradesContractAddressRequest](src/CoinGecko/Requests/Onchain/PoolTradesContractAddressRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[Trades](src/CoinGecko/Models/Trades.cs)</code>

**OnError**: <code>[ApiException](src/CoinGecko/Core/Exceptions/ApiException.cs)&lt;[RawError](src/CoinGecko/Core/ErrorResponse/RawError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;Trades, RawError&gt;&gt; PoolTradesContractAddressAsResult(PoolTradesContractAddressRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;MultiPoolAddressData&gt; PoolsAddresses(PoolsAddressesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

To query multiple pools based on the provided network and pool addresses

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Onchain.PoolsAddresses(new PoolsAddressesRequest
    {
        Network = "eth",
        Addresses = "0x88e6a0c2ddd26feeb64f039a2c41296fcb3f5640",
    });
    // TODO: Handle 'response' of type MultiPoolAddressData
}
catch (ApiException<RawError> ex)
{
    // TODO: Handle 'ex.Error' of type RawError
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Onchain.PoolsAddressesAsResult(new PoolsAddressesRequest
{
    Network = "eth",
    Addresses = "0x88e6a0c2ddd26feeb64f039a2c41296fcb3f5640",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type MultiPoolAddressData
}
else if (result.TryGetError(out var error))
{
    // TODO: Handle 'error' of type RawError
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[PoolsAddressesRequest](src/CoinGecko/Requests/Onchain/PoolsAddressesRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[MultiPoolAddressData](src/CoinGecko/Models/MultiPoolAddressData.cs)</code>

**OnError**: <code>[ApiException](src/CoinGecko/Core/Exceptions/ApiException.cs)&lt;[RawError](src/CoinGecko/Core/ErrorResponse/RawError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;MultiPoolAddressData, RawError&gt;&gt; PoolsAddressesAsResult(PoolsAddressesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;PoolSearch&gt; SearchPools(SearchPoolsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

To search for pools across all networks by pool address, token name, token symbol, or token contract address

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Onchain.SearchPools(new SearchPoolsRequest());
    // TODO: Handle 'response' of type PoolSearch
}
catch (ApiException<RawError> ex)
{
    // TODO: Handle 'ex.Error' of type RawError
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Onchain.SearchPoolsAsResult(new SearchPoolsRequest());
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type PoolSearch
}
else if (result.TryGetError(out var error))
{
    // TODO: Handle 'error' of type RawError
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[SearchPoolsRequest](src/CoinGecko/Requests/Onchain/SearchPoolsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[PoolSearch](src/CoinGecko/Models/PoolSearch.cs)</code>

**OnError**: <code>[ApiException](src/CoinGecko/Core/Exceptions/ApiException.cs)&lt;[RawError](src/CoinGecko/Core/ErrorResponse/RawError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;PoolSearch, RawError&gt;&gt; SearchPoolsAsResult(SearchPoolsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;TokenData&gt; TokenDataContractAddress(TokenDataContractAddressRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

To query specific token data based on the provided token contract address on a network

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Onchain.TokenDataContractAddress(new TokenDataContractAddressRequest
    {
        Network = "eth",
        Address = "0xdac17f958d2ee523a2206206994597c13d831ec7",
    });
    // TODO: Handle 'response' of type TokenData
}
catch (ApiException<RawError> ex)
{
    // TODO: Handle 'ex.Error' of type RawError
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Onchain.TokenDataContractAddressAsResult(new TokenDataContractAddressRequest
{
    Network = "eth",
    Address = "0xdac17f958d2ee523a2206206994597c13d831ec7",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type TokenData
}
else if (result.TryGetError(out var error))
{
    // TODO: Handle 'error' of type RawError
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[TokenDataContractAddressRequest](src/CoinGecko/Requests/Onchain/TokenDataContractAddressRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[TokenData](src/CoinGecko/Models/TokenData.cs)</code>

**OnError**: <code>[ApiException](src/CoinGecko/Core/Exceptions/ApiException.cs)&lt;[RawError](src/CoinGecko/Core/ErrorResponse/RawError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;TokenData, RawError&gt;&gt; TokenDataContractAddressAsResult(TokenDataContractAddressRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;TokenInfo&gt; TokenInfoContractAddress(TokenInfoContractAddressRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

To query token metadata (name, symbol, CoinGecko ID, image, socials, websites, description, etc.) based on a provided token contract address on a network

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Onchain.TokenInfoContractAddress(new TokenInfoContractAddressRequest
    {
        Network = "solana",
        Address = "Dfh5DzRgSvvCFDoYc2ciTkMrbDfRKybA4SoFbPmApump",
    });
    // TODO: Handle 'response' of type TokenInfo
}
catch (ApiException<RawError> ex)
{
    // TODO: Handle 'ex.Error' of type RawError
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Onchain.TokenInfoContractAddressAsResult(new TokenInfoContractAddressRequest
{
    Network = "solana",
    Address = "Dfh5DzRgSvvCFDoYc2ciTkMrbDfRKybA4SoFbPmApump",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type TokenInfo
}
else if (result.TryGetError(out var error))
{
    // TODO: Handle 'error' of type RawError
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[TokenInfoContractAddressRequest](src/CoinGecko/Requests/Onchain/TokenInfoContractAddressRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[TokenInfo](src/CoinGecko/Models/TokenInfo.cs)</code>

**OnError**: <code>[ApiException](src/CoinGecko/Core/Exceptions/ApiException.cs)&lt;[RawError](src/CoinGecko/Core/ErrorResponse/RawError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;TokenInfo, RawError&gt;&gt; TokenInfoContractAddressAsResult(TokenInfoContractAddressRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;MultiTokenData&gt; TokensDataContractAddresses(TokensDataContractAddressesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

To query multiple tokens data based on the provided token contract addresses on a network

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Onchain.TokensDataContractAddresses(new TokensDataContractAddressesRequest
    {
        Network = "solana",
        Addresses = "6p6xgHyF7AeE6TZkSmFsko444wqoP15icUSqi2jfGiPN,2g4LS3y2myPe6vj9wTvoBE1wKqxvhnZPoZA9QU9upump",
    });
    // TODO: Handle 'response' of type MultiTokenData
}
catch (ApiException<RawError> ex)
{
    // TODO: Handle 'ex.Error' of type RawError
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Onchain.TokensDataContractAddressesAsResult(new TokensDataContractAddressesRequest
{
    Network = "solana",
    Addresses = "6p6xgHyF7AeE6TZkSmFsko444wqoP15icUSqi2jfGiPN,2g4LS3y2myPe6vj9wTvoBE1wKqxvhnZPoZA9QU9upump",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type MultiTokenData
}
else if (result.TryGetError(out var error))
{
    // TODO: Handle 'error' of type RawError
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[TokensDataContractAddressesRequest](src/CoinGecko/Requests/Onchain/TokensDataContractAddressesRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[MultiTokenData](src/CoinGecko/Models/MultiTokenData.cs)</code>

**OnError**: <code>[ApiException](src/CoinGecko/Core/Exceptions/ApiException.cs)&lt;[RawError](src/CoinGecko/Core/ErrorResponse/RawError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;MultiTokenData, RawError&gt;&gt; TokensDataContractAddressesAsResult(TokensDataContractAddressesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;TokenInfoRecentlyUpdated&gt; TokensInfoRecentUpdated(TokensInfoRecentUpdatedRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

To query 100 most recently updated tokens info of a specific network or across all networks on GeckoTerminal

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Onchain.TokensInfoRecentUpdated(new TokensInfoRecentUpdatedRequest());
    // TODO: Handle 'response' of type TokenInfoRecentlyUpdated
}
catch (ApiException<RawError> ex)
{
    // TODO: Handle 'ex.Error' of type RawError
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Onchain.TokensInfoRecentUpdatedAsResult(new TokensInfoRecentUpdatedRequest());
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type TokenInfoRecentlyUpdated
}
else if (result.TryGetError(out var error))
{
    // TODO: Handle 'error' of type RawError
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[TokensInfoRecentUpdatedRequest](src/CoinGecko/Requests/Onchain/TokensInfoRecentUpdatedRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[TokenInfoRecentlyUpdated](src/CoinGecko/Models/TokenInfoRecentlyUpdated.cs)</code>

**OnError**: <code>[ApiException](src/CoinGecko/Core/Exceptions/ApiException.cs)&lt;[RawError](src/CoinGecko/Core/ErrorResponse/RawError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;TokenInfoRecentlyUpdated, RawError&gt;&gt; TokensInfoRecentUpdatedAsResult(TokensInfoRecentUpdatedRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;Pool&gt; TopPoolsContractAddress(TopPoolsContractAddressRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

To query top pools based on the provided token contract address on a network

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Onchain.TopPoolsContractAddress(new TopPoolsContractAddressRequest
    {
        Network = "eth",
        TokenAddress = "0xdac17f958d2ee523a2206206994597c13d831ec7",
    });
    // TODO: Handle 'response' of type Pool
}
catch (ApiException<RawError> ex)
{
    // TODO: Handle 'ex.Error' of type RawError
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Onchain.TopPoolsContractAddressAsResult(new TopPoolsContractAddressRequest
{
    Network = "eth",
    TokenAddress = "0xdac17f958d2ee523a2206206994597c13d831ec7",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type Pool
}
else if (result.TryGetError(out var error))
{
    // TODO: Handle 'error' of type RawError
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[TopPoolsContractAddressRequest](src/CoinGecko/Requests/Onchain/TopPoolsContractAddressRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[Pool](src/CoinGecko/Models/Pool.cs)</code>

**OnError**: <code>[ApiException](src/CoinGecko/Core/Exceptions/ApiException.cs)&lt;[RawError](src/CoinGecko/Core/ErrorResponse/RawError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;Pool, RawError&gt;&gt; TopPoolsContractAddressAsResult(TopPoolsContractAddressRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;Pool&gt; TopPoolsDex(TopPoolsDexRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

To query all the top pools based on the provided network and decentralized exchange (DEX)

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Onchain.TopPoolsDex(new TopPoolsDexRequest { Network = "eth", Dex = "sushiswap" });
    // TODO: Handle 'response' of type Pool
}
catch (ApiException<RawError> ex)
{
    // TODO: Handle 'ex.Error' of type RawError
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Onchain.TopPoolsDexAsResult(new TopPoolsDexRequest { Network = "eth", Dex = "sushiswap" });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type Pool
}
else if (result.TryGetError(out var error))
{
    // TODO: Handle 'error' of type RawError
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[TopPoolsDexRequest](src/CoinGecko/Requests/Onchain/TopPoolsDexRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[Pool](src/CoinGecko/Models/Pool.cs)</code>

**OnError**: <code>[ApiException](src/CoinGecko/Core/Exceptions/ApiException.cs)&lt;[RawError](src/CoinGecko/Core/ErrorResponse/RawError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;Pool, RawError&gt;&gt; TopPoolsDexAsResult(TopPoolsDexRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;Pool&gt; TopPoolsNetwork(TopPoolsNetworkRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

To query all the top pools based on the provided network

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Onchain.TopPoolsNetwork(new TopPoolsNetworkRequest { Network = "eth" });
    // TODO: Handle 'response' of type Pool
}
catch (ApiException<RawError> ex)
{
    // TODO: Handle 'ex.Error' of type RawError
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Onchain.TopPoolsNetworkAsResult(new TopPoolsNetworkRequest { Network = "eth" });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type Pool
}
else if (result.TryGetError(out var error))
{
    // TODO: Handle 'error' of type RawError
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[TopPoolsNetworkRequest](src/CoinGecko/Requests/Onchain/TopPoolsNetworkRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[Pool](src/CoinGecko/Models/Pool.cs)</code>

**OnError**: <code>[ApiException](src/CoinGecko/Core/Exceptions/ApiException.cs)&lt;[RawError](src/CoinGecko/Core/ErrorResponse/RawError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;Pool, RawError&gt;&gt; TopPoolsNetworkAsResult(TopPoolsNetworkRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;Pool&gt; TrendingPoolsList(TrendingPoolsListRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

To query all the trending pools across all networks on GeckoTerminal

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Onchain.TrendingPoolsList(new TrendingPoolsListRequest());
    // TODO: Handle 'response' of type Pool
}
catch (ApiException<RawError> ex)
{
    // TODO: Handle 'ex.Error' of type RawError
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Onchain.TrendingPoolsListAsResult(new TrendingPoolsListRequest());
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type Pool
}
else if (result.TryGetError(out var error))
{
    // TODO: Handle 'error' of type RawError
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[TrendingPoolsListRequest](src/CoinGecko/Requests/Onchain/TrendingPoolsListRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[Pool](src/CoinGecko/Models/Pool.cs)</code>

**OnError**: <code>[ApiException](src/CoinGecko/Core/Exceptions/ApiException.cs)&lt;[RawError](src/CoinGecko/Core/ErrorResponse/RawError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;Pool, RawError&gt;&gt; TrendingPoolsListAsResult(TrendingPoolsListRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;Pool&gt; TrendingPoolsNetwork(TrendingPoolsNetworkRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

To query the trending pools based on the provided network

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Onchain.TrendingPoolsNetwork(new TrendingPoolsNetworkRequest { Network = "eth" });
    // TODO: Handle 'response' of type Pool
}
catch (ApiException<RawError> ex)
{
    // TODO: Handle 'ex.Error' of type RawError
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Onchain.TrendingPoolsNetworkAsResult(new TrendingPoolsNetworkRequest { Network = "eth" });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type Pool
}
else if (result.TryGetError(out var error))
{
    // TODO: Handle 'error' of type RawError
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[TrendingPoolsNetworkRequest](src/CoinGecko/Requests/Onchain/TrendingPoolsNetworkRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[Pool](src/CoinGecko/Models/Pool.cs)</code>

**OnError**: <code>[ApiException](src/CoinGecko/Core/Exceptions/ApiException.cs)&lt;[RawError](src/CoinGecko/Core/ErrorResponse/RawError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;Pool, RawError&gt;&gt; TrendingPoolsNetworkAsResult(TrendingPoolsNetworkRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

## PublicTreasuryApi

> Source: [PublicTreasuryApi](src/CoinGecko/Api/PublicTreasuryApi.cs)

<details>
<summary><code>Task&lt;PublicTreasuryEntity&gt; PublicTreasuryEntity(PublicTreasuryEntityRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

To query public companies' and governments' cryptocurrency holdings by entity ID

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.PublicTreasuryApi.PublicTreasuryEntity(new PublicTreasuryEntityRequest
    {
        EntityId = "strategy",
    });
    // TODO: Handle 'response' of type PublicTreasuryEntity
}
catch (ApiException<RawError> ex)
{
    // TODO: Handle 'ex.Error' of type RawError
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.PublicTreasuryApi.PublicTreasuryEntityAsResult(new PublicTreasuryEntityRequest
{
    EntityId = "strategy",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type PublicTreasuryEntity
}
else if (result.TryGetError(out var error))
{
    // TODO: Handle 'error' of type RawError
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[PublicTreasuryEntityRequest](src/CoinGecko/Requests/PublicTreasuryApi/PublicTreasuryEntityRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[PublicTreasuryEntity](src/CoinGecko/Models/PublicTreasuryEntity.cs)</code>

**OnError**: <code>[ApiException](src/CoinGecko/Core/Exceptions/ApiException.cs)&lt;[RawError](src/CoinGecko/Core/ErrorResponse/RawError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;PublicTreasuryEntity, RawError&gt;&gt; PublicTreasuryEntityAsResult(PublicTreasuryEntityRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;PublicTreasuryEntityChart&gt; PublicTreasuryEntityChart(PublicTreasuryEntityChartRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

To query historical cryptocurrency holdings chart of public companies and governments by entity ID and coin ID

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.PublicTreasuryApi.PublicTreasuryEntityChart(new PublicTreasuryEntityChartRequest
    {
        EntityId = "strategy",
        CoinId = "bitcoin",
        Days = "365",
    });
    // TODO: Handle 'response' of type PublicTreasuryEntityChart
}
catch (ApiException<RawError> ex)
{
    // TODO: Handle 'ex.Error' of type RawError
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.PublicTreasuryApi.PublicTreasuryEntityChartAsResult(new PublicTreasuryEntityChartRequest
{
    EntityId = "strategy",
    CoinId = "bitcoin",
    Days = "365",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type PublicTreasuryEntityChart
}
else if (result.TryGetError(out var error))
{
    // TODO: Handle 'error' of type RawError
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[PublicTreasuryEntityChartRequest](src/CoinGecko/Requests/PublicTreasuryApi/PublicTreasuryEntityChartRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[PublicTreasuryEntityChart](src/CoinGecko/Models/PublicTreasuryEntityChart.cs)</code>

**OnError**: <code>[ApiException](src/CoinGecko/Core/Exceptions/ApiException.cs)&lt;[RawError](src/CoinGecko/Core/ErrorResponse/RawError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;PublicTreasuryEntityChart, RawError&gt;&gt; PublicTreasuryEntityChartAsResult(PublicTreasuryEntityChartRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;PublicTreasuryTransactionHistory&gt; PublicTreasuryTransactionHistory(PublicTreasuryTransactionHistoryRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

To query public companies' and governments' cryptocurrency transaction history by entity ID

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.PublicTreasuryApi.PublicTreasuryTransactionHistory(
        new PublicTreasuryTransactionHistoryRequest { EntityId = "strategy" });
    // TODO: Handle 'response' of type PublicTreasuryTransactionHistory
}
catch (ApiException<RawError> ex)
{
    // TODO: Handle 'ex.Error' of type RawError
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.PublicTreasuryApi.PublicTreasuryTransactionHistoryAsResult(
    new PublicTreasuryTransactionHistoryRequest { EntityId = "strategy" });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type PublicTreasuryTransactionHistory
}
else if (result.TryGetError(out var error))
{
    // TODO: Handle 'error' of type RawError
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[PublicTreasuryTransactionHistoryRequest](src/CoinGecko/Requests/PublicTreasuryApi/PublicTreasuryTransactionHistoryRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[PublicTreasuryTransactionHistory](src/CoinGecko/Models/PublicTreasuryTransactionHistory.cs)</code>

**OnError**: <code>[ApiException](src/CoinGecko/Core/Exceptions/ApiException.cs)&lt;[RawError](src/CoinGecko/Core/ErrorResponse/RawError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;PublicTreasuryTransactionHistory, RawError&gt;&gt; PublicTreasuryTransactionHistoryAsResult(PublicTreasuryTransactionHistoryRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

## SearchApi

> Source: [SearchApi](src/CoinGecko/Api/SearchApi.cs)

<details>
<summary><code>Task&lt;Search&gt; SearchData(SearchDataRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

To search for coins, categories and markets listed on CoinGecko

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.SearchApi.SearchData(new SearchDataRequest { Query = "some example string" });
    // TODO: Handle 'response' of type Search
}
catch (ApiException<RawError> ex)
{
    // TODO: Handle 'ex.Error' of type RawError
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.SearchApi.SearchDataAsResult(new SearchDataRequest { Query = "some example string" });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type Search
}
else if (result.TryGetError(out var error))
{
    // TODO: Handle 'error' of type RawError
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[SearchDataRequest](src/CoinGecko/Requests/SearchApi/SearchDataRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[Search](src/CoinGecko/Models/Search.cs)</code>

**OnError**: <code>[ApiException](src/CoinGecko/Core/Exceptions/ApiException.cs)&lt;[RawError](src/CoinGecko/Core/ErrorResponse/RawError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;Search, RawError&gt;&gt; SearchDataAsResult(SearchDataRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;TrendingSearch&gt; TrendingSearch(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

To query trending search coins, NFTs and categories on CoinGecko in the last 24 hours

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.SearchApi.TrendingSearch();
    // TODO: Handle 'response' of type TrendingSearch
}
catch (ApiException<RawError> ex)
{
    // TODO: Handle 'ex.Error' of type RawError
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.SearchApi.TrendingSearchAsResult();
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type TrendingSearch
}
else if (result.TryGetError(out var error))
{
    // TODO: Handle 'error' of type RawError
}
```

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[TrendingSearch](src/CoinGecko/Models/TrendingSearch.cs)</code>

**OnError**: <code>[ApiException](src/CoinGecko/Core/Exceptions/ApiException.cs)&lt;[RawError](src/CoinGecko/Core/ErrorResponse/RawError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;TrendingSearch, RawError&gt;&gt; TrendingSearchAsResult(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Simple

> Source: [Simple](src/CoinGecko/Api/Simple.cs)

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, SimplePrice&gt;&gt; SimplePrice(SimplePriceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

To query the prices of one or more coins by using their unique Coin API IDs, symbols, or names

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Simple.SimplePrice(new SimplePriceRequest { VsCurrencies = "usd" });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, SimplePrice>
}
catch (ApiException<RawError> ex)
{
    // TODO: Handle 'ex.Error' of type RawError
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Simple.SimplePriceAsResult(new SimplePriceRequest { VsCurrencies = "usd" });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, SimplePrice>
}
else if (result.TryGetError(out var error))
{
    // TODO: Handle 'error' of type RawError
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[SimplePriceRequest](src/CoinGecko/Requests/Simple/SimplePriceRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, [SimplePrice](src/CoinGecko/Models/SimplePrice.cs)&gt;</code>

**OnError**: <code>[ApiException](src/CoinGecko/Core/Exceptions/ApiException.cs)&lt;[RawError](src/CoinGecko/Core/ErrorResponse/RawError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;IReadOnlyDictionary&lt;string, SimplePrice&gt;, RawError&gt;&gt; SimplePriceAsResult(SimplePriceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyList&lt;string&gt;&gt; SimpleSupportedCurrencies(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

To query all the supported currencies on CoinGecko

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Simple.SimpleSupportedCurrencies();
    // TODO: Handle 'response' of type IReadOnlyList<string>
}
catch (ApiException<RawError> ex)
{
    // TODO: Handle 'ex.Error' of type RawError
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Simple.SimpleSupportedCurrenciesAsResult();
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type IReadOnlyList<string>
}
else if (result.TryGetError(out var error))
{
    // TODO: Handle 'error' of type RawError
}
```

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyList&lt;string&gt;</code>

**OnError**: <code>[ApiException](src/CoinGecko/Core/Exceptions/ApiException.cs)&lt;[RawError](src/CoinGecko/Core/ErrorResponse/RawError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;IReadOnlyList&lt;string&gt;, RawError&gt;&gt; SimpleSupportedCurrenciesAsResult(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, SimplePrice&gt;&gt; SimpleTokenPrice(SimpleTokenPriceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

To query one or more token prices by using their token contract addresses

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Simple.SimpleTokenPrice(new SimpleTokenPriceRequest
    {
        Id = "ethereum",
        ContractAddresses = "0x2260fac5e5542a773aa44fbcfedf7c193bc2c599",
        VsCurrencies = "usd",
    });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, SimplePrice>
}
catch (ApiException<RawError> ex)
{
    // TODO: Handle 'ex.Error' of type RawError
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Simple.SimpleTokenPriceAsResult(new SimpleTokenPriceRequest
{
    Id = "ethereum",
    ContractAddresses = "0x2260fac5e5542a773aa44fbcfedf7c193bc2c599",
    VsCurrencies = "usd",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, SimplePrice>
}
else if (result.TryGetError(out var error))
{
    // TODO: Handle 'error' of type RawError
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[SimpleTokenPriceRequest](src/CoinGecko/Requests/Simple/SimpleTokenPriceRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, [SimplePrice](src/CoinGecko/Models/SimplePrice.cs)&gt;</code>

**OnError**: <code>[ApiException](src/CoinGecko/Core/Exceptions/ApiException.cs)&lt;[RawError](src/CoinGecko/Core/ErrorResponse/RawError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;IReadOnlyDictionary&lt;string, SimplePrice&gt;, RawError&gt;&gt; SimpleTokenPriceAsResult(SimpleTokenPriceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

