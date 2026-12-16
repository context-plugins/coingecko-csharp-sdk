<!-- Generated file — do not edit; regenerated with the SDK. -->

# Entities — operations

Accessor: `client.Entities` · Source: `src/CoinGecko/Api/Entities.cs` · 2 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CompaniesPublicTreasury

- **Auth**: `options.HeaderAuth` OR `options.QueryAuth`
- **Signature**: `CompaniesPublicTreasury(CompaniesPublicTreasuryRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `per_page` ← `PerPage`, `page` ← `Page`, `order` ← `Order`
- **Returns**: `PublicTreasury`
- **Result**: `Task<ApiResult<PublicTreasury, RawError>> CompaniesPublicTreasuryAsResult(CompaniesPublicTreasuryRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `CompaniesPublicTreasuryRequest` | `src/CoinGecko/Requests/Entities/CompaniesPublicTreasuryRequest.cs` |
| `Entity` | `src/CoinGecko/Models/Enums/Entity.cs` |
| `OrderCompaniesPublicTreasury` | `src/CoinGecko/Models/Enums/OrderCompaniesPublicTreasury.cs` |
| `PublicTreasury` | `src/CoinGecko/Models/AnyOf/PublicTreasury.cs` |

### EntitiesList

- **Auth**: `options.HeaderAuth` OR `options.QueryAuth`
- **Signature**: `EntitiesList(EntitiesListRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `entity_type` ← `EntityType`, `per_page` ← `PerPage`, `page` ← `Page`
- **Returns**: `IReadOnlyList<EntitiesList>`
- **Result**: `Task<ApiResult<IReadOnlyList<EntitiesList>, RawError>> EntitiesListAsResult(EntitiesListRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `EntitiesListRequest` | `src/CoinGecko/Requests/Entities/EntitiesListRequest.cs` |
| `EntityType` | `src/CoinGecko/Models/Enums/EntityType.cs` |
| `EntitiesList` | `src/CoinGecko/Models/EntitiesList.cs` |

