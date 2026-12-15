# QuickInfoService demo

A small .NET 10 Blazor Server app with a searchable Quick Info UI and a JSON backend API. Both use the same in-memory `QuickInfoService`.

## Run

From this directory:

```powershell
dotnet run
```

Open the local URL printed by `dotnet run` and search for a term such as `Blazor`, `LINQ`, or `async/await`.

## API

- `GET /api/quick-info` lists the available entries.
- `GET /api/quick-info/{term}` returns one entry, for example `/api/quick-info/Blazor`.
- An unknown term returns `404 Not Found`.

The sample data is intentionally in-memory so the UI and backend can be extended independently without a database or external service.
