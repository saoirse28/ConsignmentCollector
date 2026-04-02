using ConsignmentCollector.Domain.Entities;
using ConsignmentCollector.Domain.Enums;
using ConsignmentCollector.Domain.Interfaces;
using Microsoft.Data.Sqlite;
using Microsoft.Extensions.Logging;

namespace ConsignmentCollector.Infrastructure.Data;

/// <summary>
/// SQLite implementation of <see cref="IConsignmentItemRepository"/>.
/// Raw SQL for minimal dependencies — no ORM needed for this schema size.
/// </summary>
public sealed class ConsignmentItemRepository : IConsignmentItemRepository
{
    private readonly string _connectionString;
    private readonly ILogger<ConsignmentItemRepository> _logger;

    public ConsignmentItemRepository(string dbPath, ILogger<ConsignmentItemRepository> logger)
    {
        _connectionString = $"Data Source={dbPath}";
        _logger = logger;
    }

    public async Task<ConsignmentItem?> GetByIdAsync(Guid id, CancellationToken ct = default)
    {
        await using var conn = await OpenConnectionAsync(ct);
        await using var cmd = conn.CreateCommand();
        cmd.CommandText = "SELECT * FROM ConsignmentItems WHERE Id = @id";
        cmd.Parameters.AddWithValue("@id", id.ToString());

        await using var reader = await cmd.ExecuteReaderAsync(ct);
        return await reader.ReadAsync(ct) ? MapFromReader(reader) : null;
    }

    public async Task<IReadOnlyList<ConsignmentItem>> GetAllAsync(CancellationToken ct = default)
    {
        await using var conn = await OpenConnectionAsync(ct);
        await using var cmd = conn.CreateCommand();
        cmd.CommandText = "SELECT * FROM ConsignmentItems WHERE SyncState != 3 ORDER BY UpdatedAt DESC";

        var items = new List<ConsignmentItem>();
        await using var reader = await cmd.ExecuteReaderAsync(ct);
        while (await reader.ReadAsync(ct))
            items.Add(MapFromReader(reader));

        return items;
    }

    public async Task<IReadOnlyList<ConsignmentItem>> SearchAsync(string query, CancellationToken ct = default)
    {
        await using var conn = await OpenConnectionAsync(ct);
        await using var cmd = conn.CreateCommand();
        cmd.CommandText = """
            SELECT * FROM ConsignmentItems
            WHERE SyncState != 3
              AND (Name LIKE @q OR Description LIKE @q
                   OR Sku LIKE @q OR StoreName LIKE @q
                   OR Category LIKE @q OR Brand LIKE @q)
            ORDER BY UpdatedAt DESC
        """;
        cmd.Parameters.AddWithValue("@q", $"%{query}%");

        var items = new List<ConsignmentItem>();
        await using var reader = await cmd.ExecuteReaderAsync(ct);
        while (await reader.ReadAsync(ct))
            items.Add(MapFromReader(reader));

        return items;
    }

    public async Task<IReadOnlyList<ConsignmentItem>> GetByStoreAsync(string storeName, CancellationToken ct = default)
    {
        await using var conn = await OpenConnectionAsync(ct);
        await using var cmd = conn.CreateCommand();
        cmd.CommandText = "SELECT * FROM ConsignmentItems WHERE StoreName = @store AND SyncState != 3 ORDER BY UpdatedAt DESC";
        cmd.Parameters.AddWithValue("@store", storeName);

        var items = new List<ConsignmentItem>();
        await using var reader = await cmd.ExecuteReaderAsync(ct);
        while (await reader.ReadAsync(ct))
            items.Add(MapFromReader(reader));

        return items;
    }

    public async Task<IReadOnlyList<ConsignmentItem>> GetByStatusAsync(ItemStatus status, CancellationToken ct = default)
    {
        await using var conn = await OpenConnectionAsync(ct);
        await using var cmd = conn.CreateCommand();
        cmd.CommandText = "SELECT * FROM ConsignmentItems WHERE Status = @status AND SyncState != 3 ORDER BY UpdatedAt DESC";
        cmd.Parameters.AddWithValue("@status", (int)status);

        var items = new List<ConsignmentItem>();
        await using var reader = await cmd.ExecuteReaderAsync(ct);
        while (await reader.ReadAsync(ct))
            items.Add(MapFromReader(reader));

        return items;
    }

    public async Task AddAsync(ConsignmentItem item, CancellationToken ct = default)
    {
        await using var conn = await OpenConnectionAsync(ct);
        await using var cmd = conn.CreateCommand();
        cmd.CommandText = """
            INSERT INTO ConsignmentItems
                (Id, Name, Description, Sku, Category, Brand, Condition,
                 AskingPrice, MinPrice, SalePrice, Status, StoreName, StoreLocation,
                 DateConsigned, ExpirationDate, SoldDate, PhotoPaths, Notes,
                 SyncState, UpdatedAt, CreatedAt, Version)
            VALUES
                (@id, @name, @desc, @sku, @cat, @brand, @cond,
                 @askPrice, @minPrice, @salePrice, @status, @store, @loc,
                 @consigned, @exp, @sold, @photos, @notes,
                 @syncState, @updatedAt, @createdAt, @version)
        """;
        BindParameters(cmd, item);
        await cmd.ExecuteNonQueryAsync(ct);
    }

    public async Task UpdateAsync(ConsignmentItem item, CancellationToken ct = default)
    {
        await using var conn = await OpenConnectionAsync(ct);
        await using var cmd = conn.CreateCommand();
        cmd.CommandText = """
            UPDATE ConsignmentItems SET
                Name = @name, Description = @desc, Sku = @sku, Category = @cat,
                Brand = @brand, Condition = @cond, AskingPrice = @askPrice,
                MinPrice = @minPrice, SalePrice = @salePrice, Status = @status,
                StoreName = @store, StoreLocation = @loc, DateConsigned = @consigned,
                ExpirationDate = @exp, SoldDate = @sold, PhotoPaths = @photos,
                Notes = @notes, SyncState = @syncState, UpdatedAt = @updatedAt,
                Version = @version
            WHERE Id = @id
        """;
        BindParameters(cmd, item);
        var rows = await cmd.ExecuteNonQueryAsync(ct);
        _logger.LogDebug("Updated {Rows} row(s) for item {Id}", rows, item.Id);
    }

    public async Task DeleteAsync(Guid id, CancellationToken ct = default)
    {
        await using var conn = await OpenConnectionAsync(ct);
        await using var cmd = conn.CreateCommand();
        cmd.CommandText = "DELETE FROM ConsignmentItems WHERE Id = @id";
        cmd.Parameters.AddWithValue("@id", id.ToString());
        await cmd.ExecuteNonQueryAsync(ct);
    }

    public async Task<IReadOnlyList<ConsignmentItem>> GetPendingSyncAsync(CancellationToken ct = default)
    {
        await using var conn = await OpenConnectionAsync(ct);
        await using var cmd = conn.CreateCommand();
        cmd.CommandText = "SELECT * FROM ConsignmentItems WHERE SyncState != 0 ORDER BY UpdatedAt ASC";

        var items = new List<ConsignmentItem>();
        await using var reader = await cmd.ExecuteReaderAsync(ct);
        while (await reader.ReadAsync(ct))
            items.Add(MapFromReader(reader));

        return items;
    }

    // --- Private helpers ---

    private async Task<SqliteConnection> OpenConnectionAsync(CancellationToken ct)
    {
        var conn = new SqliteConnection(_connectionString);
        await conn.OpenAsync(ct);
        return conn;
    }

    private static void BindParameters(SqliteCommand cmd, ConsignmentItem i)
    {
        cmd.Parameters.AddWithValue("@id", i.Id.ToString());
        cmd.Parameters.AddWithValue("@name", i.Name);
        cmd.Parameters.AddWithValue("@desc", (object?)i.Description ?? DBNull.Value);
        cmd.Parameters.AddWithValue("@sku", (object?)i.Sku ?? DBNull.Value);
        cmd.Parameters.AddWithValue("@cat", (object?)i.Category ?? DBNull.Value);
        cmd.Parameters.AddWithValue("@brand", (object?)i.Brand ?? DBNull.Value);
        cmd.Parameters.AddWithValue("@cond", (object?)i.Condition ?? DBNull.Value);
        cmd.Parameters.AddWithValue("@askPrice", i.AskingPrice);
        cmd.Parameters.AddWithValue("@minPrice", i.MinPrice);
        cmd.Parameters.AddWithValue("@salePrice", (object?)i.SalePrice ?? DBNull.Value);
        cmd.Parameters.AddWithValue("@status", (int)i.Status);
        cmd.Parameters.AddWithValue("@store", i.StoreName);
        cmd.Parameters.AddWithValue("@loc", (object?)i.StoreLocation ?? DBNull.Value);
        cmd.Parameters.AddWithValue("@consigned", i.DateConsigned.ToString("O"));
        cmd.Parameters.AddWithValue("@exp", (object?)i.ExpirationDate?.ToString("O") ?? DBNull.Value);
        cmd.Parameters.AddWithValue("@sold", (object?)i.SoldDate?.ToString("O") ?? DBNull.Value);
        cmd.Parameters.AddWithValue("@photos", (object?)i.PhotoPaths ?? DBNull.Value);
        cmd.Parameters.AddWithValue("@notes", (object?)i.Notes ?? DBNull.Value);
        cmd.Parameters.AddWithValue("@syncState", (int)i.SyncState);
        cmd.Parameters.AddWithValue("@updatedAt", i.UpdatedAt.ToString("O"));
        cmd.Parameters.AddWithValue("@createdAt", i.CreatedAt.ToString("O"));
        cmd.Parameters.AddWithValue("@version", i.Version);
    }

    private static ConsignmentItem MapFromReader(SqliteDataReader r) => new()
    {
        Id = Guid.Parse(r.GetString(r.GetOrdinal("Id"))),
        Name = r.GetString(r.GetOrdinal("Name")),
        Description = r.IsDBNull(r.GetOrdinal("Description")) ? null : r.GetString(r.GetOrdinal("Description")),
        Sku = r.IsDBNull(r.GetOrdinal("Sku")) ? null : r.GetString(r.GetOrdinal("Sku")),
        Category = r.IsDBNull(r.GetOrdinal("Category")) ? null : r.GetString(r.GetOrdinal("Category")),
        Brand = r.IsDBNull(r.GetOrdinal("Brand")) ? null : r.GetString(r.GetOrdinal("Brand")),
        Condition = r.IsDBNull(r.GetOrdinal("Condition")) ? null : r.GetString(r.GetOrdinal("Condition")),
        AskingPrice = r.GetDecimal(r.GetOrdinal("AskingPrice")),
        MinPrice = r.GetDecimal(r.GetOrdinal("MinPrice")),
        SalePrice = r.IsDBNull(r.GetOrdinal("SalePrice")) ? null : r.GetDecimal(r.GetOrdinal("SalePrice")),
        Status = (ItemStatus)r.GetInt32(r.GetOrdinal("Status")),
        StoreName = r.GetString(r.GetOrdinal("StoreName")),
        StoreLocation = r.IsDBNull(r.GetOrdinal("StoreLocation")) ? null : r.GetString(r.GetOrdinal("StoreLocation")),
        DateConsigned = DateTime.Parse(r.GetString(r.GetOrdinal("DateConsigned"))),
        ExpirationDate = r.IsDBNull(r.GetOrdinal("ExpirationDate")) ? null : DateTime.Parse(r.GetString(r.GetOrdinal("ExpirationDate"))),
        SoldDate = r.IsDBNull(r.GetOrdinal("SoldDate")) ? null : DateTime.Parse(r.GetString(r.GetOrdinal("SoldDate"))),
        PhotoPaths = r.IsDBNull(r.GetOrdinal("PhotoPaths")) ? null : r.GetString(r.GetOrdinal("PhotoPaths")),
        Notes = r.IsDBNull(r.GetOrdinal("Notes")) ? null : r.GetString(r.GetOrdinal("Notes")),
        SyncState = (SyncState)r.GetInt32(r.GetOrdinal("SyncState")),
        UpdatedAt = DateTime.Parse(r.GetString(r.GetOrdinal("UpdatedAt"))),
        CreatedAt = DateTime.Parse(r.GetString(r.GetOrdinal("CreatedAt"))),
        Version = r.GetInt64(r.GetOrdinal("Version"))
    };
}
