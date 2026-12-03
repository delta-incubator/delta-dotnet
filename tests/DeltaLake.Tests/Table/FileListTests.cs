using DeltaLake.Table;

namespace DeltaLake.Tests.Table;

// An empty table returns no elements, so it does not exercise element ownership.
public sealed class FileListTests
{
    private const int Inserts = 3;

    [Fact]
    public async Task FilesAsync_Returns_Every_File_Of_A_Non_Empty_Table()
    {
        var (engine, table) = await SetupMultiFileTable();
        using var _ = engine;
        using var __ = table;

        for (var i = 0; i < 20; i++)
        {
            var files = await table.FilesAsync();
            Assert.Equal(Inserts, files.Length);
            Assert.All(files, f => Assert.EndsWith(".parquet", f));
        }
    }

    [Fact]
    public async Task FileUrisAsync_Returns_Every_File_Of_A_Non_Empty_Table()
    {
        var (engine, table) = await SetupMultiFileTable();
        using var _ = engine;
        using var __ = table;

        for (var i = 0; i < 20; i++)
        {
            var uris = await table.FileUrisAsync();
            Assert.Equal(Inserts, uris.Length);
            Assert.All(uris, u => Assert.EndsWith(".parquet", u));
        }
    }

    private static async Task<(Interfaces.IEngine engine, Interfaces.ITable table)> SetupMultiFileTable()
    {
        var (engine, table) = await TableHelpers.SetupTable($"memory:///{Guid.NewGuid():N}", 10);
        var schema = table.Schema();
        var options = new InsertOptions { SaveMode = SaveMode.Append };
        for (var i = 1; i < Inserts; i++)
        {
            await table.InsertAsync([TableHelpers.BuildBasicRecordBatch(10)], schema, options, CancellationToken.None);
        }

        return (engine, table);
    }
}
