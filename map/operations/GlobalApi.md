<!-- Generated file — do not edit; regenerated with the SDK. -->

# GlobalApi — operations

Accessor: `client.GlobalApi` · Source: `src/CoinGecko/Api/GlobalApi.cs` · 2 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CryptoGlobal

- **Auth**: `options.HeaderAuth` OR `options.QueryAuth`
- **Signature**: `CryptoGlobal(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `Global`
- **Result**: `Task<ApiResult<Global, RawError>> CryptoGlobalAsResult(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `Global` | `src/CoinGecko/Models/Global.cs` |

### GlobalDefi

- **Auth**: `options.HeaderAuth` OR `options.QueryAuth`
- **Signature**: `GlobalDefi(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `GlobalDeFi`
- **Result**: `Task<ApiResult<GlobalDeFi, RawError>> GlobalDefiAsResult(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `GlobalDeFi` | `src/CoinGecko/Models/GlobalDeFi.cs` |

