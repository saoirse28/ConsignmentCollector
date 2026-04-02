# Consignment Collector

A .NET MAUI mobile app for tracking items across multiple consignment stores. Offline-first with automatic sync, fingerprint lock, and structured logging.

## Architecture

```
ConsignmentCollector/
├── ConsignmentCollector.sln
└── src/
    ├── ConsignmentCollector.Domain/          ← Entities, value objects, repository interfaces
    │   ├── Entities/                         ConsignmentItem, Store
    │   ├── Enums/                            ItemStatus, SyncState
    │   └── Interfaces/                       IConsignmentItemRepository, IStoreRepository
    │
    ├── ConsignmentCollector.Application/     ← Business logic, DTOs, service interfaces
    │   ├── DTOs/                             ConsignmentItemDto, UpsertItemRequest
    │   ├── Exceptions/                       NotFoundException, ValidationException
    │   ├── Interfaces/                       IConnectivityService, IBiometricService, ISyncService
    │   └── Services/                         ConsignmentItemService (CRUD + validation)
    │
    ├── ConsignmentCollector.Infrastructure/  ← SQLite, sync engine, Serilog
    │   ├── Data/                             DatabaseInitializer, Repositories
    │   ├── Sync/                             SyncService (offline-first, last-write-wins)
    │   ├── Logging/                          SerilogConfigurator
    │   └── DependencyInjection.cs            Service registration
    │
    └── ConsignmentCollector.App/             ← .NET MAUI presentation
        ├── Services/                         BiometricService, ConnectivityService, GlobalExceptionHandler
        ├── ViewModels/                       Login, ItemList, ItemDetail, ItemEdit
        ├── Pages/                            XAML pages + code-behind
        └── Converters/                       StatusColor, SyncStateIcon
```

### Clean Architecture Layers

```
  ┌─────────────────────────────────────┐
  │         App (Presentation)          │  Pages, ViewModels, Converters
  │  Depends on → Application          │  Platform services (biometric, connectivity)
  ├─────────────────────────────────────┤
  │        Application (Use Cases)      │  DTOs, service interfaces, business logic
  │  Depends on → Domain               │  Validation, mapping
  ├─────────────────────────────────────┤
  │          Domain (Core)              │  Entities, enums, repository interfaces
  │  No dependencies                    │  Pure business rules
  ├─────────────────────────────────────┤
  │       Infrastructure (Details)      │  SQLite repos, Serilog, sync engine
  │  Implements → Application + Domain  │  Platform specifics
  └─────────────────────────────────────┘
```

## Key Features

### 🔒 Biometric Lock
- Fingerprint / Face ID gate on launch
- Password fallback on supported platforms
- Implemented via `IBiometricService` (platform-agnostic interface)

### 📴 Offline-First with Sync
- All data stored locally in SQLite
- Every mutation tracks `SyncState` (Created / Updated / Deleted)
- Sync engine pushes pending changes when connectivity returns
- Last-write-wins conflict resolution (configurable)
- Pluggable remote endpoint — replace `PushBatchAsync`/`PullBatchAsync` with real HTTP calls

### 📝 Serilog Logging
- Structured file logging (rolling daily)
- Separate error log (30-day retention)
- 14-day retention for general logs
- All operations logged with contextual properties

### ⚠️ Global Exception Handling
- Catches unhandled exceptions from all contexts (AppDomain, TaskScheduler)
- Logs via Serilog before showing user-friendly error dialogs
- Validation errors shown with per-field messages
- NotFound errors shown with entity context

### 🚫 No Commercial Packages
All dependencies are open-source (MIT / Apache 2.0):
| Package | License | Purpose |
|---------|---------|---------|
| Microsoft.Data.Sqlite | MIT | Local database |
| Serilog | Apache 2.0 | Structured logging |
| Serilog.Sinks.File | Apache 2.0 | File log output |
| Serilog.Extensions.Logging | Apache 2.0 | Microsoft.Extensions.Logging bridge |

## Build & Run

### Prerequisites
- [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0) (preview)
- Visual Studio 2025+ or VS Code with C# Dev Kit
- Platform SDKs: Android (API 26+) or iOS 15+

### Commands

```bash
# Restore
dotnet restore ConsignmentCollector.sln

# Build for Android
dotnet build src/ConsignmentCollector.App -f net10.0-android

# Build for iOS
dotnet build src/ConsignmentCollector.App -f net10.0-ios

# Run on Android emulator
dotnet build -t:Run src/ConsignmentCollector.App -f net10.0-android
```

## Configuration

### Adding a Remote Sync Backend

Replace the stub methods in `SyncService.cs`:

```csharp
// Replace PushItemAsync with:
private async Task PushItemAsync(ConsignmentItem item, CancellationToken ct)
{
    var json = JsonSerializer.Serialize(item);
    var content = new StringContent(json, Encoding.UTF8, "application/json");
    await _httpClient.PutAsync($"/api/items/{item.Id}", content, ct);
}

// Replace PullBatchAsync with:
private async Task<List<ConsignmentItem>> PullBatchAsync(CancellationToken ct)
{
    var response = await _httpClient.GetAsync("/api/items/since/" + _lastSyncTime, ct);
    var json = await response.Content.ReadAsStringAsync(ct);
    return JsonSerializer.Deserialize<List<ConsignmentItem>>(json) ?? [];
}
```

### Platform Permissions

#### Android (`Platforms/Android/AndroidManifest.xml`)
```xml
<uses-permission android:name="android.permission.USE_BIOMETRIC" />
<uses-permission android:name="android.permission.INTERNET" />
<uses-permission android:name="android.permission.ACCESS_NETWORK_STATE" />
```

#### iOS (`Platforms/Info.plist`)
```xml
<key>NSFaceIDUsageDescription</key>
<string>Used to unlock the app securely</string>
```

## Data Model

### ConsignmentItem
| Field | Type | Description |
|-------|------|-------------|
| Id | Guid | Unique identifier |
| Name | string | Display name |
| StoreName | string | Which consignment store |
| AskingPrice | decimal | Listed price |
| MinPrice | decimal | Lowest acceptable price |
| SalePrice | decimal? | Actual sale price (null until sold) |
| Status | ItemStatus | Draft → Listed → Active → Sold/Returned/Expired |
| SyncState | SyncState | Pending sync status |
| Version | long | Optimistic concurrency |

## License

MIT — do whatever you want with it.
