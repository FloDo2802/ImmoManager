# ImmoManager

Monolithische .NET 8 WinForms-Anwendung zur Verwaltung vermieteter Immobilien, Wohnungen (inkl. Raum-Quadratmeterangaben) und Mieter – sauber geschichtet nach **SRP** und **Dependency Inversion (Ports & Adapters / Repository Pattern)**.

## Architektur & Schichten

```text
ImmoManager.UI (WinForms, net8.0-windows, Composition Root)
   ├── nutzt -> ImmoManager.Logic (Geschäftslogik, Validatoren, Services)
   │               └── nutzt -> ImmoManager.DataAccess.Abstractions (Ports / Repository-Interfaces)
   │                               └── nutzt -> ImmoManager.Domain (Entitäten)
   └── verdrahtet im Composition Root genau ein austauschbares Backend:
                   ├── ImmoManager.DataAccess.Sqlite   (Microsoft.Data.Sqlite / lokale DB-Datei)
                   └── ImmoManager.DataAccess.InMemory (Offline-Demo & Tests)
```

### Warum ist das Backend einfach austauschbar?
- **`ImmoManager.Logic` kennt weder SQLite noch SQL**: Alle Services hängen ausschließlich von den Interfaces in `ImmoManager.DataAccess.Abstractions` (`IImmobilieRepository`, `IWohnungRepository`, `IMieterRepository`, `IDataStoreInitializer`) ab.
- Um auf ein anderes Backend zu wechseln (z. B. **MySQL**, **PostgreSQL** oder einen **REST-Web-Host**), wird lediglich ein neues Projekt erstellt, das diese 4 Interfaces implementiert, und in `ServiceProviderFactory.cs` / `appsettings.json` registriert. **Weder `Logic` noch `UI` müssen geändert werden.**

## Datenbank-Setup (SQLite)

1. Die Konfiguration erfolgt über `src/ImmoManager.UI/appsettings.json`:
   ```json
   {
     "DataAccess": {
       "Provider": "Sqlite",
       "ConnectionString": "Data Source=data/immomanager.db",
       "SeedDemoData": true
     }
   }
   ```
2. Beim ersten Start legt `SqliteSchemaInitializer` die lokale SQLite-Datei (`data/immomanager.db`) sowie alle Tabellen und Indizes automatisch an (das DDL-Skript liegt zusätzlich unter `database/schema.sql`).
3. Foreign Keys (`ON DELETE CASCADE` / `ON DELETE SET NULL`) werden über `PRAGMA foreign_keys = ON;` bei jeder Verbindung aktiviert.

## Build & Tests (.NET 8)

```powershell
dotnet build ImmoManager.sln
dotnet test ImmoManager.sln
dotnet run --project src/ImmoManager.UI/ImmoManager.UI.csproj
```
