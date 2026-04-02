using ConsignmentCollector.Domain.Entities;
using ConsignmentCollector.Domain.Interfaces;
using Microsoft.Data.Sqlite;
using Microsoft.Extensions.Logging;

namespace ConsignmentCollector.Infrastructure.Data;

public sealed class StoreRepository : IStoreRepository
{
    private readonly string _connectionString;
    private readonly ILogger<StoreRepository> _logger;

    public StoreRepository(string dbPath, ILogger<StoreRepository> logger)
    {
        _connectionString = $"Data Source={dbPath}";
        _logger = logger;
    }

    public async Task<Store?> GetByIdAsync(Guid id, CancellationToken ct = default)
    {
        await using var conn = new SqliteConnection(_connectionString);
        await conn.OpenAsync(ct);
        await using var cmd = conn.CreateCommand();
        cmd.CommandText = "SELECT * FROM Stores WHERE Id = @id";
        cmd.Parameters.AddWithValue("@id", id.ToString());

        await using var reader = await cmd.ExecuteReaderAsync(ct);
        return await reader.ReadAsync(ct) ? MapFromReader(reader) : null;
    }

    public async Task<IReadOnlyList<Store>> GetAllAsync(CancellationToken ct = default)
    {
        await using var conn = new SqliteConnection(_connectionString);
        await conn.OpenAsync(ct);
        await using var cmd = conn.CreateCommand();
        cmd.CommandText = "SELECT * FROM Stores ORDER BY Name";

        var stores = new List<Store>();
        await using var reader = await cmd.ExecuteReaderAsync(ct);
        while (await reader.ReadAsync(ct))
            stores.Add(MapFromReader(reader));

        return stores;
    }

    public async Task AddAsync(Store store, CancellationToken ct = default)
    {
        await using var conn = new SqliteConnection(_connectionString);
        await conn.OpenAsync(ct);
        await using var cmd = conn.CreateCommand();
        cmd.CommandText = """
            INSERT INTO Stores (Id, Name, Address, Phone, ContactPerson, Notes, CommissionRate, CreatedAt, UpdatedAt)
            VALUES (@id, @name, @addr, @phone, @contact, @notes, @commission, @created, @updated)
        """;
        BindParameters(cmd, store);
        await cmd.ExecuteNonQueryAsync(ct);
    }

    public async Task UpdateAsync(Store store, CancellationToken ct = default)
    {
        await using var conn = new SqliteConnection(_connectionString);
        await conn.OpenAsync(ct);
        await using var cmd = conn.CreateCommand();
        cmd.CommandText = """
            UPDATE Stores SET Name=@name, Address=@addr, Phone=@phone,
                ContactPerson=@contact, Notes=@notes, CommissionRate=@commission,
                UpdatedAt=@updated
            WHERE Id=@id
        """;
        BindParameters(cmd, store);
        await cmd.ExecuteNonQueryAsync(ct);
    }

    public async Task DeleteAsync(Guid id, CancellationToken ct = default)
    {
        await using var conn = new SqliteConnection(_connectionString);
        await conn.OpenAsync(ct);
        await using var cmd = conn.CreateCommand();
        cmd.CommandText = "DELETE FROM Stores WHERE Id=@id";
        cmd.Parameters.AddWithValue("@id", id.ToString());
        await cmd.ExecuteNonQueryAsync(ct);
    }

    private static void BindParameters(SqliteCommand cmd, Store s)
    {
        cmd.Parameters.AddWithValue("@id", s.Id.ToString());
        cmd.Parameters.AddWithValue("@name", s.Name);
        cmd.Parameters.AddWithValue("@addr", (object?)s.Address ?? DBNull.Value);
        cmd.Parameters.AddWithValue("@phone", (object?)s.Phone ?? DBNull.Value);
        cmd.Parameters.AddWithValue("@contact", (object?)s.ContactPerson ?? DBNull.Value);
        cmd.Parameters.AddWithValue("@notes", (object?)s.Notes ?? DBNull.Value);
        cmd.Parameters.AddWithValue("@commission", s.CommissionRate);
        cmd.Parameters.AddWithValue("@created", s.CreatedAt.ToString("O"));
        cmd.Parameters.AddWithValue("@updated", s.UpdatedAt.ToString("O"));
    }

    private static Store MapFromReader(SqliteDataReader r) => new()
    {
        Id = Guid.Parse(r.GetString(r.GetOrdinal("Id"))),
        Name = r.GetString(r.GetOrdinal("Name")),
        Address = r.IsDBNull(r.GetOrdinal("Address")) ? null : r.GetString(r.GetOrdinal("Address")),
        Phone = r.IsDBNull(r.GetOrdinal("Phone")) ? null : r.GetString(r.GetOrdinal("Phone")),
        ContactPerson = r.IsDBNull(r.GetOrdinal("ContactPerson")) ? null : r.GetString(r.GetOrdinal("ContactPerson")),
        Notes = r.IsDBNull(r.GetOrdinal("Notes")) ? null : r.GetString(r.GetOrdinal("Notes")),
        CommissionRate = r.GetDecimal(r.GetOrdinal("CommissionRate")),
        CreatedAt = DateTime.Parse(r.GetString(r.GetOrdinal("CreatedAt"))),
        UpdatedAt = DateTime.Parse(r.GetString(r.GetOrdinal("UpdatedAt")))
    };
}
