# Test Data

This document lists realistic test data for the main business entities in eShopOnWeb.

## Products

### Valid data

| Field | Valid example | Notes |
| --- | --- | --- |
| CatalogItemId | 1 | Seeded product identifier used by the catalog UI |
| Name | SQL Server | Matches seeded catalog product content |
| Description | Microsoft SQL Server database software | Descriptive product content |
| Price | 49.99m | Positive decimal amount |
| CatalogTypeId | 1 | Existing catalog type reference |
| CatalogBrandId | 1 | Existing catalog brand reference |
| PictureUri | images\\products\\1.png | Standard product image path |

### Invalid data

| Field | Invalid example | Reason |
| --- | --- | --- |
| Name | empty string | `CatalogItem.UpdateDetails` rejects empty names |
| Description | empty string | `CatalogItem.UpdateDetails` rejects empty descriptions |
| Price | 0m | Price must be greater than zero |
| Price | -10.00m | Negative price is invalid |

### Boundary values

| Scenario | Example |
| --- | --- |
| Lowest valid price | 0.01m |
| Large valid price | 9999.99m |
| Empty picture path | empty string |
| Missing product name | null or empty |

### Negative scenarios

- Attempt to update a catalog item with a null or empty name.
- Attempt to update a catalog item with a zero or negative price.
- Attempt to assign an invalid catalog brand or type identifier.

## Basket

### Valid data

| Field | Valid example | Notes |
| --- | --- | --- |
| BuyerId | buyer@test.com | Standard buyer identifier |
| CatalogItemId | 1 | Existing product id |
| UnitPrice | 49.99m | Price for the basket item |
| Quantity | 1 | Standard quantity |
| Quantity | 3 | Multiple-item scenario |

### Invalid data

| Field | Invalid example | Reason |
| --- | --- | --- |
| Quantity | -1 | `BasketItem.SetQuantity` rejects negative values |
| Quantity | -3 | Negative quantity is invalid |
| BuyerId | empty string | Basket requires a non-empty buyer identifier |

### Boundary values

| Scenario | Example |
| --- | --- |
| Empty basket | no items added |
| Single item basket | one item with quantity 1 |
| Larger basket | 10 items of the same product |
| Zero quantity item | item created with quantity 0 |

### Negative scenarios

- Add the same product twice and verify quantity increases rather than creating duplicates.
- Try to set a basket item quantity to a negative number.
- Remove empty items after a zero-quantity update.

## Orders

### Valid data

| Field | Valid example | Notes |
| --- | --- | --- |
| BuyerId | buyer@test.com | Order owner |
| Street | 123 Main St. | Shipping address line |
| City | Kent | Standard city value |
| State | OH | US state |
| Country | USA | Country |
| ZipCode | 44240 | US ZIP code |
| UnitPrice | 49.99m | Item unit price |
| Units | 1 | Standard order quantity |
| Units | 3 | Multi-unit order |

### Invalid data

| Field | Invalid example | Reason |
| --- | --- | --- |
| BuyerId | empty string | `Order` requires a non-empty buyer id |
| Street | empty string | Shipping address should not be empty |
| City | empty string | Shipping address should not be empty |
| State | empty string | Shipping address should not be empty |
| Country | empty string | Shipping address should not be empty |
| ZipCode | empty string | Shipping address should not be empty |

### Boundary values

| Scenario | Example |
| --- | --- |
| Empty order | zero items |
| Single-item order | one order line |
| Multi-item order | several lines with differing quantities |
| High-value order | 9999.99m total |

### Negative scenarios

- Create an order with no order items and verify the total is zero.
- Create an order with an empty buyer identifier and verify the object creation fails.
- Create an order with multiple items and verify the total calculation is correct.
