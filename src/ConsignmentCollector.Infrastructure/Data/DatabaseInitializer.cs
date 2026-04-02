using ConsignmentCollector.Domain.Entities;
using Microsoft.Data.Sqlite;

namespace ConsignmentCollector.Infrastructure.Data;

/// <summary>
/// Lightweight schema initializer — creates tables if they don't exist.
/// Uses raw Microsoft.Data.Sqlite to avoid EF Core overhead for a simple schema.
/// </summary>
public static class DatabaseInitializer
{
    public static async Task InitializeAsync(string dbPath)
    {
        var connectionString = $"Data Source={dbPath}";
        await using var connection = new SqliteConnection(connectionString);
        await connection.OpenAsync();

        await using var cmd = connection.CreateCommand();
        cmd.CommandText = """
            CREATE TABLE IF NOT EXISTS ConsignmentItems (
                Id              TEXT PRIMARY KEY NOT NULL,
                Name            TEXT NOT NULL,
                Description     TEXT,
                Sku             TEXT,
                Category        TEXT,
                Brand           TEXT,
                Condition       TEXT,
                AskingPrice     REAL NOT NULL DEFAULT 0,
                MinPrice        REAL NOT NULL DEFAULT 0,
                SalePrice       REAL,
                Status          INTEGER NOT NULL DEFAULT 0,
                StoreName       TEXT NOT NULL,
                StoreLocation   TEXT,
                DateConsigned   TEXT NOT NULL,
                ExpirationDate  TEXT,
                SoldDate        TEXT,
                PhotoPaths      TEXT,
                Notes           TEXT,
                SyncState       INTEGER NOT NULL DEFAULT 1,
                UpdatedAt       TEXT NOT NULL,
                CreatedAt       TEXT NOT NULL,
                Version         INTEGER NOT NULL DEFAULT 1
            );

            CREATE INDEX IF NOT EXISTS IX_Items_Status ON ConsignmentItems(Status);
            CREATE INDEX IF NOT EXISTS IX_Items_StoreName ON ConsignmentItems(StoreName);
            CREATE INDEX IF NOT EXISTS IX_Items_SyncState ON ConsignmentItems(SyncState);
            CREATE INDEX IF NOT EXISTS IX_Items_UpdatedAt ON ConsignmentItems(UpdatedAt);

            CREATE TABLE IF NOT EXISTS Stores (
                Id              TEXT PRIMARY KEY NOT NULL,
                Name            TEXT NOT NULL,
                Address         TEXT,
                Phone           TEXT,
                ContactPerson   TEXT,
                Notes           TEXT,
                CommissionRate  REAL NOT NULL DEFAULT 0.40,
                CreatedAt       TEXT NOT NULL,
                UpdatedAt       TEXT NOT NULL
            );
        """;

        await cmd.ExecuteNonQueryAsync();
    }
}
