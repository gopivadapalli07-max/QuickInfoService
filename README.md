# QuickInfoService demo

A small .NET 10 Blazor Server app with a searchable Quick Info UI and a JSON backend API. Both use the same in-memory `QuickInfoService`.

## Run

From this directory:

```powershell
dotnet run
```

Open the local URL printed by `dotnet run` and type a term such as `Blazor`, `LINQ`, or `async/await`; entering a recognized topic navigates directly to its detail page. You can also select a topic button or press Search.

## API

- `GET /api/quick-info` lists the available entries.
- `GET /api/quick-info/{term}` returns one entry, for example `/api/quick-info/Blazor`. Terms containing a slash also work, either as is (`/api/quick-info/async/await`) or encoded (`/api/quick-info/async%2Fawait`).
- An unknown term returns `404 Not Found`.

The sample data is intentionally in-memory so the UI and backend can be extended independently without a database or external service.

## Deploy to Azure App Service

The GitHub Actions workflow at `.github/workflows/deploy-azure.yml` builds and publishes the app on pull requests and pushes to `main`. It deploys to App Service on pushes to `main`; manual runs deploy only when started from `main`.

Configure these repository variables in **Settings → Secrets and variables → Actions → Variables**:

- `AZURE_WEBAPP_NAME`: the existing App Service name.
- `AZURE_CLIENT_ID`, `AZURE_TENANT_ID`, and `AZURE_SUBSCRIPTION_ID`: the Microsoft Entra application and Azure subscription identifiers for GitHub OIDC.

Configure a federated identity credential on the Entra application for this repository's `main` branch (subject `repo:<OWNER>/<REPOSITORY>:ref:refs/heads/main`) and grant its service principal only the permissions needed to deploy to the target App Service. The workflow uses OIDC; do not add a publish profile or client secret.
