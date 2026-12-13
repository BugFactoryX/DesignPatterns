# Cache-Aside

## Pattern Overview

A price catalog looks in its cache first. It loads a missing price from a store and invalidates the cached entry after a successful update.

**Category** [Application & Data](../README.md)

## Difficulty

🟡 **Intermediate**. Follow a cache miss, a hit, and invalidation.

## Prerequisites

Know how `Dictionary<TKey, TValue>`, `TryGetValue`, and nullable values represent a cached price or a missing entry. Trace a cache miss back to the price store, then follow how updating the store invalidates the cached price. [Composition and encapsulation](../../../../../docs/LEARNING_GUIDE.md#composition-and-encapsulation)

## Intent

Reduce repeated store reads while keeping the store as the source of truth.

## The Problem

Many customers can read the same product price. The catalog should avoid unnecessary reads and pick up a successful price change on the next lookup.

## Real-World Analogy

A shop assistant keeps recently checked prices on a note. When a price changes, the assistant removes that note and checks the price list on the next request.

## Without the Pattern

Read the price from the store every time. This is straightforward, but the repeated work can become costly for heavily read items.

## With the Pattern

PriceCatalog looks up each product code in its cache. A miss reads ProductPriceStore, and a known price is cached. An update first writes the store, then removes the cached price. Missing results are left uncached. Both maps use product codes as keys.

```csharp
var store = new ProductPriceStore();
store.SetPrice("BOOK", 12.50m);
var catalog = new PriceCatalog(store);
var original = catalog.Find("BOOK");
catalog.UpdatePrice("BOOK", 14m);
```

## UML Class Diagram

```mermaid
classDiagram
    PriceCatalog --> ProductPriceStore : reads and updates
    CacheAsideExample ..> PriceCatalog : uses
    CacheAsideExample ..> ProductPriceStore : seeds and measures
```

## File-by-File Explanation

| File | Responsibility |
| --- | --- |
| [CacheAsideExample.cs](CacheAsideExample.cs) | Runs a miss, a hit, and a read after invalidation and prints the actual store read count. |
| [PriceCatalog.cs](PriceCatalog.cs) | Owns the cache check, fill, and invalidation behavior. |
| [ProductPriceStore.cs](ProductPriceStore.cs) | Holds authoritative prices and counts reads to make the pattern observable. |

## Step-by-Step Execution

Start with [CacheAsideExample.cs](CacheAsideExample.cs). Read BOOK twice. The second read uses the cached price, and the store read count stays at one. Update it through the catalog and read again. The updated value comes from the store and the count rises to two.

```bash
dotnet run --project src/DesignPatterns.Console -c Release --no-build -- --run Cache-Aside
```

## Expected Output

```text
Scenario: Reading and updating a product price
First read: 12.50 EUR, store reads: 1
Second read: 12.50 EUR, store reads: 1
Read after update: 14.00 EUR, store reads: 2
```

## Unit Tests Explained

The tests check miss then hit, invalidation after update, a missing result becoming available, and a rejected write that preserves the cached and stored price. [CacheAsideTests.cs](../../../../../tests/DesignPatterns.Tests/Application/CacheAsideTests.cs)

## When to Use

Cache read-heavy data when a store lookup is expensive and the application can define when cached data is stale.

## When Not to Use

Keep direct reads for data that changes constantly or needs immediate agreement across several concurrent clients. This local simulation does not coordinate shared caches.

## Practical Exercise

Read a second product before updating BOOK. Verify that only BOOK is reloaded on the next reads.

## Related Patterns

[Proxy](../../Structural/Proxy/README.md) defers creation behind a stable component contract. [Repository](../Repository/README.md) gives business code an access boundary.

[Back to Application & Data](../README.md) · [Pattern index](../../../../../docs/PATTERN_INDEX.md) · [Learning guide](../../../../../docs/LEARNING_GUIDE.md)
