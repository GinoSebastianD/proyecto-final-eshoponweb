using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Microsoft.eShopWeb.Infrastructure.Data.Migrations
{
    /// <inheritdoc />
    public partial class Updates : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
            => CatalogNullability.UpdateItemsAndState(migrationBuilder, required: true);

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
            => CatalogNullability.UpdateItemsAndState(migrationBuilder, required: false);
    }
}
