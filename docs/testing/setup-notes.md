# Setup Notes

This document captures the repository-specific setup steps for the eShopOnWeb solution.

## 1. Required SDK versions

- The repository targets .NET 10.0.
- The SDK pin is defined in [global.json](../../global.json): `10.0.0` with roll-forward to the latest feature band.
- CI uses `.NET 10.0.x` in [.github/workflows/dotnetcore.yml](../../.github/workflows/dotnetcore.yml).

## 2. Prerequisites

Before setting up the repository, ensure the following are installed:

- Git
- .NET SDK 10.0.x
- PowerShell (`pwsh`) if you plan to run Playwright browser setup or codegen
- A browser for local validation
- Optional: SQL Server if you want to run with the default database configuration

## 3. Repository clone steps

```bash
git clone <repository-url>
cd eShopOnWeb
```

## 4. Package restore command

Run the restore step from the repository root:

```bash
dotnet restore
```

## 5. Build command

Build the solution from the repository root:

```bash
dotnet build eShopOnWeb.slnx --configuration Release
```

## 6. Test execution command

Run the full test suite from the repository root:

```bash
dotnet test eShopOnWeb.slnx --no-restore --verbosity normal
```

To run the Playwright end-to-end suite directly:

```bash
dotnet test tests/EndToEndTests/EndToEndTests.csproj
```

## 7. Application run steps

The Web application is the main user-facing app and is defined in [src/Web/Web.csproj](../../src/Web/Web.csproj).

### Run the web application

From the repository root:

```bash
dotnet run --project src/Web/Web.csproj
```

### Run the Public API as well

The README notes that the admin experience depends on both the Web app and the Public API. In practice, run the API and then the Web app:

```bash
dotnet run --project src/PublicApi/PublicApi.csproj
```

```bash
dotnet run --project src/Web/Web.csproj --launch-profile https
```

Then browse to:

- `https://localhost:5001/` for the storefront
- `https://localhost:5001/admin` for the admin area

## 8. Playwright browser installation steps

Playwright is already configured for the end-to-end test project in [tests/EndToEndTests/EndToEndTests.csproj](../../tests/EndToEndTests/EndToEndTests.csproj).

First build the test project to generate the Playwright script:

```bash
dotnet build tests/EndToEndTests/EndToEndTests.csproj
```

Then install the required browser binaries:

```powershell
pwsh tests/EndToEndTests/bin/Debug/net10.0/playwright.ps1 install
```

## 9. Common setup issues and their resolutions

### .NET SDK mismatch

- Symptom: `dotnet` reports that the requested SDK version is not installed.
- Resolution: install .NET SDK 10.0.x and confirm that [global.json](../../global.json) resolves correctly.

### Restore or build fails

- Symptom: package restore or build fails unexpectedly.
- Resolution: rerun `dotnet restore` from the repository root and ensure network access is available for NuGet packages.

### Playwright browser binaries are missing

- Symptom: Playwright tests fail with browser launch errors.
- Resolution: run the Playwright browser installation command shown above.

### Application fails to start due to database configuration

- Symptom: the app cannot initialize or throws database-related errors.
- Resolution: either ensure SQL Server is available for the default configuration or switch to the in-memory option by setting `UseOnlyInMemoryDatabase` to `true` in the Web app configuration.

### Build or run is blocked by a running process

- Symptom: file locking or build errors occur while the app is already running.
- Resolution: stop the running app before rebuilding the solution.

## 10. Verification steps to confirm the application is running successfully

After setup, verify the environment in the following order:

1. Confirm restore and build succeed:

   ```bash
   dotnet restore
   dotnet build eShopOnWeb.slnx --configuration Release
   ```

2. Confirm the web app starts:

   ```bash
   dotnet run --project src/Web/Web.csproj --launch-profile https
   ```

3. Open the app in a browser and verify that the storefront loads successfully at `https://localhost:5001/`.

4. If the Public API is also running, verify the admin route is reachable at `https://localhost:5001/admin`.

5. For end-to-end validation, run the Playwright smoke coverage:

   ```bash
   dotnet test tests/EndToEndTests/EndToEndTests.csproj
   ```

6. Optional manual check: confirm that seeded catalog content is rendered on the home page, such as known catalog entries that appear in the existing smoke test.
