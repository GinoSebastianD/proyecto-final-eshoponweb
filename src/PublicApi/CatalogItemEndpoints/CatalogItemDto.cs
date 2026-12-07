using Microsoft.eShopWeb.ApplicationCore.Entities;
using Microsoft.eShopWeb.ApplicationCore.Interfaces;

namespace Microsoft.eShopWeb.PublicApi.CatalogItemEndpoints;

public class CatalogItemDto
{
    public int Id { get; set; }
    public string Name { get; set; }
    public string Description { get; set; }
    public decimal Price { get; set; }
    public string PictureUri { get; set; }
    public int CatalogTypeId { get; set; }
    public int CatalogBrandId { get; set; }

    internal static CatalogItemDto From(CatalogItem item, IUriComposer uriComposer) => new()
    {
        Id = item.Id,
        CatalogBrandId = item.CatalogBrandId,
        CatalogTypeId = item.CatalogTypeId,
        Description = item.Description,
        Name = item.Name,
        PictureUri = uriComposer.ComposePicUri(item.PictureUri),
        Price = item.Price
    };
}
