namespace DesignPatterns.Tests.Application;

public sealed class CacheAsideTests
{
    [Fact]
    public void ACacheHitAvoidsASecondStoreReadAndAnUpdateInvalidatesIt()
    {
        var store = new ProductPriceStore();
        store.SetPrice("BOOK", 12.50m);
        var catalog = new PriceCatalog(store);

        var missed = catalog.Find("BOOK");
        var hit = catalog.Find("BOOK");
        var readsBeforeUpdate = store.Reads;
        catalog.UpdatePrice("BOOK", 14m);
        var afterUpdate = catalog.Find("BOOK");

        Assert.Equal(12.50m, missed);
        Assert.Equal(missed, hit);
        Assert.Equal(1, readsBeforeUpdate);
        Assert.Equal(14m, afterUpdate);
        Assert.Equal(2, store.Reads);
    }

    [Fact]
    public void MissingValuesAreLeftOutOfTheCache()
    {
        var store = new ProductPriceStore();
        var catalog = new PriceCatalog(store);

        var missing = catalog.Find("BOOK");
        store.SetPrice("BOOK", 0m);
        var found = catalog.Find("BOOK");

        Assert.Null(missing);
        Assert.Equal(0m, found);
        Assert.Equal(2, store.Reads);
    }

    [Fact]
    public void FailedWritesKeepTheCachedPriceAndStoreValueIntact()
    {
        var store = new ProductPriceStore();
        store.SetPrice("BOOK", 12.50m);
        var catalog = new PriceCatalog(store);
        Assert.Equal(12.50m, catalog.Find("BOOK"));

        Assert.Throws<ArgumentOutOfRangeException>(() => catalog.UpdatePrice("BOOK", -1m));
        var cached = catalog.Find("BOOK");
        var reads = store.Reads;

        Assert.Equal(12.50m, cached);
        Assert.Equal(1, reads);
        Assert.Equal(12.50m, store.Find("BOOK"));
    }
}
