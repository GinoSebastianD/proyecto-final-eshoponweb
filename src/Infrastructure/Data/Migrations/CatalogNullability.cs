using Microsoft.EntityFrameworkCore.Migrations;

namespace Microsoft.eShopWeb.Infrastructure.Data.Migrations;

internal static class CatalogNullability
{
    public static void UpdateItemsAndState(MigrationBuilder builder, bool required)
    {
        Update<string>(builder, "Orders", "ShipToAddress_State", "nvarchar(60)", required, 60);
        Update<string>(builder, "OrderItems", "ItemOrdered_ProductName", "nvarchar(50)", required, 50);
        Update<string>(builder, "OrderItems", "ItemOrdered_PictureUri", "nvarchar(max)", required);
        Update<int>(builder, "OrderItems", "ItemOrdered_CatalogItemId", "int", required);
        Update<string>(builder, "Catalog", "Description", "nvarchar(max)", required);
    }

    public static void Update<T>(MigrationBuilder builder, string table, string column, string storeType, bool required, int? length = null)
    {
        object? backfill = required ? typeof(T) == typeof(string) ? string.Empty : default(T) : null;
        builder.AlterColumn<T>(column, table: table, type: storeType, maxLength: length,
            nullable: !required, defaultValue: backfill, oldClrType: typeof(T), oldType: storeType,
            oldMaxLength: length, oldNullable: required);
    }
}
