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
- `GET /api/quick-info/{term}` returns one entry, for example `/api/quick-info/Blazor`.
- An unknown term returns `404 Not Found`.

The sample data is intentionally in-memory so the UI and backend can be extended independently without a database or external service.

## Deploy to Azure App Service

Two GitHub Actions workflows run in this repository:

- `.github/workflows/main_gopivadapalli07.yml` builds the app and deploys it to the `gopivadapalli07` App Service on pushes to `main` and on manual runs.
- `.github/workflows/deploy-azure.yml` only checks that the app builds, on pull requests and pushes to `main`. It does not deploy.

The deployment workflow signs in with the `AZUREAPPSERVICE_CLIENTID_*`, `AZUREAPPSERVICE_TENANTID_*`, and `AZUREAPPSERVICE_SUBSCRIPTIONID_*` repository secrets, found in **Settings → Secrets and variables → Actions → Secrets**.

Configure a federated identity credential on the Entra application for this repository's `main` branch (subject `repo:<OWNER>/<REPOSITORY>:ref:refs/heads/main`) and grant its service principal only the permissions needed to deploy to the target App Service. The workflow uses OIDC; do not add a publish profile or client secret.
