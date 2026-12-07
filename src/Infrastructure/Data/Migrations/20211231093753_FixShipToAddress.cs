using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Microsoft.eShopWeb.Infrastructure.Data.Migrations
{
    public partial class FixShipToAddress : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            CatalogNullability.Update<string>(migrationBuilder, "Orders", "ShipToAddress_ZipCode", "nvarchar(18)", required: true, length: 18);

            CatalogNullability.Update<string>(migrationBuilder, "Orders", "ShipToAddress_Street", "nvarchar(180)", required: true, length: 180);

            CatalogNullability.Update<string>(migrationBuilder, "Orders", "ShipToAddress_Country", "nvarchar(90)", required: true, length: 90);

            CatalogNullability.Update<string>(migrationBuilder, "Orders", "ShipToAddress_City", "nvarchar(100)", required: true, length: 100);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            CatalogNullability.Update<string>(migrationBuilder, "Orders", "ShipToAddress_ZipCode", "nvarchar(18)", required: false, length: 18);

            CatalogNullability.Update<string>(migrationBuilder, "Orders", "ShipToAddress_Street", "nvarchar(180)", required: false, length: 180);

            CatalogNullability.Update<string>(migrationBuilder, "Orders", "ShipToAddress_Country", "nvarchar(90)", required: false, length: 90);

            CatalogNullability.Update<string>(migrationBuilder, "Orders", "ShipToAddress_City", "nvarchar(100)", required: false, length: 100);
        }
    }
}
