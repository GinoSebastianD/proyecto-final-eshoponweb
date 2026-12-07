using Microsoft.eShopWeb.ApplicationCore.Entities;
using Microsoft.eShopWeb.ApplicationCore.Interfaces;
using Microsoft.eShopWeb.ApplicationCore.Specifications;
using Microsoft.eShopWeb.Web.Services;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Logging.Abstractions;
using NSubstitute;
using Xunit;

namespace Microsoft.eShopWeb.UnitTests.Web.Services;

public class CatalogQueryTests
{
    private static readonly string[] ExpectedBrands = ["All", "Alpha", "Zeta"];
    private static readonly string[] ExpectedTypes = ["All", "Mug", "Shirt"];
    private readonly IRepository<CatalogItem> _items = Substitute.For<IRepository<CatalogItem>>();
    private readonly IRepository<CatalogBrand> _brands = Substitute.For<IRepository<CatalogBrand>>();
    private readonly IRepository<CatalogType> _types = Substitute.For<IRepository<CatalogType>>();
    private readonly IUriComposer _uris = Substitute.For<IUriComposer>();

    private CatalogViewModelService CreateService()
    {
        _brands.ListAsync(Arg.Any<CancellationToken>()).Returns([new CatalogBrand("Zeta"), new CatalogBrand("Alpha")]);
        _types.ListAsync(Arg.Any<CancellationToken>()).Returns([new CatalogType("Shirt"), new CatalogType("Mug")]);
        return new CatalogViewModelService(NullLoggerFactory.Instance, _items, _brands, _types, _uris);
    }

    [Fact]
    public async Task UsesFilteredCountAndMapsRequestedPage()
    {
        var service = CreateService();
        var product = new CatalogItem(1, 2, "Description", "Mug", 12.5m, "mug.png");
        _items.ListAsync(Arg.Is<CatalogFilterPaginatedSpecification>(spec => spec != null && spec.Skip == 4 && spec.Take == 4),
            Arg.Any<CancellationToken>()).Returns([product]);
        _items.CountAsync(Arg.Any<CatalogFilterSpecification>(), Arg.Any<CancellationToken>()).Returns(5);
        _uris.ComposePicUri("mug.png").Returns("/images/mug.png");

        var result = await service.GetCatalogItems(1, 4, brandId: 2, typeId: 1);

        var item = Assert.Single(result.CatalogItems);
        Assert.Equal("Mug", item.Name);
        Assert.Equal(12.5m, item.Price);
        Assert.Equal("/images/mug.png", item.PictureUri);
        Assert.Equal(2, result.BrandFilterApplied);
        Assert.Equal(1, result.TypesFilterApplied);
        Assert.NotNull(result.PaginationInfo);
        Assert.Contains("is-disabled", result.PaginationInfo.Next);
        Assert.Equal(5, result.PaginationInfo.TotalItems);
        Assert.Equal(2, result.PaginationInfo.TotalPages);
    }

    [Fact]
    public async Task ShowsAllFirstAndSortsTheAvailableFilters()
    {
        var service = CreateService();

        var brands = (await service.GetBrands()).ToArray();
        var types = (await service.GetTypes()).ToArray();

        Assert.True(brands[0].Selected);
        Assert.True(types[0].Selected);
        Assert.Equal(ExpectedBrands, brands.Select(option => option.Text));
        Assert.Equal(ExpectedTypes, types.Select(option => option.Text));
    }

    [Fact]
    public async Task SeparatesCachedResultsByRequestedPageSize()
    {
        var service = CreateService();
        using var cache = new MemoryCache(new MemoryCacheOptions());
        var cached = new CachedCatalogViewModelService(cache, service);
        _items.ListAsync(Arg.Any<CatalogFilterPaginatedSpecification>(), Arg.Any<CancellationToken>())
            .Returns(new List<CatalogItem>());
        _items.CountAsync(Arg.Any<CatalogFilterSpecification>(), Arg.Any<CancellationToken>()).Returns(8);

        var shortPage = await cached.GetCatalogItems(0, 2, null, null);
        var longPage = await cached.GetCatalogItems(0, 8, null, null);
        var again = await cached.GetCatalogItems(0, 2, null, null);

        Assert.NotNull(shortPage.PaginationInfo);
        Assert.NotNull(longPage.PaginationInfo);
        Assert.Equal(4, shortPage.PaginationInfo.TotalPages);
        Assert.Equal(1, longPage.PaginationInfo.TotalPages);
        Assert.Same(shortPage, again);
        await _items.Received(2).ListAsync(Arg.Any<CatalogFilterPaginatedSpecification>(), Arg.Any<CancellationToken>());
    }
}
