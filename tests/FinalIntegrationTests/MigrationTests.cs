using Microsoft.EntityFrameworkCore.Migrations;
using Microsoft.EntityFrameworkCore.Migrations.Operations;
using Microsoft.eShopWeb.Infrastructure.Data.Migrations;
using Xunit;

namespace FinalIntegrationTests;

public class MigrationTests
{
    [Theory]
    [InlineData(typeof(FixShipToAddress), 4)]
    [InlineData(typeof(MissingMigration20250207), 5)]
    [InlineData(typeof(Updates), 5)]
    public void MigratingAndRollingBackPreservesColumnDefinitions(Type migrationType, int count)
    {
        var migration = Assert.IsType<Migration>(Activator.CreateInstance(migrationType), exactMatch: false);
        Assert.Equal(count, migration.UpOperations.Count);
        Assert.Equal(count, migration.DownOperations.Count);

        foreach (var (upOperation, downOperation) in migration.UpOperations.Zip(migration.DownOperations))
        {
            var up = Assert.IsType<AlterColumnOperation>(upOperation);
            var down = Assert.IsType<AlterColumnOperation>(downOperation);
            Assert.Equal((up.Table, up.Name, up.ColumnType, up.MaxLength), (down.Table, down.Name, down.ColumnType, down.MaxLength));
            Assert.False(up.IsNullable);
            Assert.True(up.OldColumn.IsNullable);
            Assert.True(down.IsNullable);
            Assert.False(down.OldColumn.IsNullable);
            Assert.Null(down.DefaultValue);

            if (up.ClrType == typeof(int))
                Assert.Equal(0, up.DefaultValue);
            else
                Assert.Equal(string.Empty, up.DefaultValue);
        }
    }
}
