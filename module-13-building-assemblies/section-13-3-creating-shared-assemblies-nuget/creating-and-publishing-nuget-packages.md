# Creating and Publishing NuGet Packages (.NET 10)

In modern .NET, **NuGet packages (`.nupkg`)** are the standard way to share class libraries across applications and teams—completely replacing the legacy `.NET Framework` Global Assembly Cache (GAC).

This guide walks through creating a `.nupkg`, optionally signing it, and publishing it to either a local/private feed or a NuGet server.

---

## Step 1 — Configure Package Metadata

Every SDK-style `.csproj` can produce a NuGet package out of the box—no separate `.nuspec` file required.

### Option A: Visual Studio UI
Right-click your Class Library project → **Properties** → **Package → General**, and fill in:
* **Package ID** (unique name on the feed, e.g., `Contoso.UnitConverter`)
* **Package Version** (Semantic Versioning: `Major.Minor.Patch`, e.g., `1.2.0`)
* **Authors / Company / Description / Tags**
* *(Optional)* Check **Generate NuGet package on build**

### Option B: Edit the `.csproj` Directly
```xml
<Project Sdk="Microsoft.NET.Sdk">
  <PropertyGroup>
    <TargetFramework>net10.0</TargetFramework>

    <!-- Required / core NuGet metadata -->
    <PackageId>Contoso.UnitConverter</PackageId>
    <Version>1.2.0</Version>
    <Authors>Your Team</Authors>
    <Company>Contoso</Company>
    <Description>Shared unit conversion utilities for .NET 10 applications.</Description>
    <PackageTags>units;conversion;shared</PackageTags>

    <!-- Recommended production extras -->
    <GenerateDocumentationFile>true</GenerateDocumentationFile>  <!-- Ships XML IntelliSense docs -->
    <IncludeSymbols>true</IncludeSymbols>                        <!-- Generates .snupkg for debugging -->
    <SymbolPackageFormat>snupkg</SymbolPackageFormat>
  </PropertyGroup>
</Project>
```

> **Tip:** A `.nupkg` file is literally a `.zip` archive! Rename any `.nupkg` to `.zip` and open it to inspect the generated `.nuspec` manifest, `lib/net10.0/*.dll`, and XML documentation files inside.

---

## Step 2 — Build the `.nupkg` File

### Option A: Visual Studio
* Right-click the Class Library project in Solution Explorer → **Pack**.
* By default, the `.nupkg` is written to `bin\Release\` (or `bin\Debug\`), unless you set `<PackageOutputPath>` in the `.csproj`.

### Option B: .NET CLI
```powershell
# Packs in Release mode into bin/Release/
dotnet pack -c Release

# Or specify a custom output folder
dotnet pack -c Release -o ./artifacts
```

---

## Step 3 — (Optional) Sign the Package

For enterprise, government/DoD, or public supply-chain security, teams often **author-sign** packages with an X.509 code-signing certificate so consumers can verify the package hasn't been tampered with:

```powershell
dotnet nuget sign ./artifacts/Contoso.UnitConverter.1.2.0.nupkg `
  --certificate-path ./certs/signing-cert.pfx `
  --certificate-password <PASSWORD> `
  --timestamper http://timestamp.digicert.com
```

*(Note: Package signing is **different** from legacy strong-naming `.snk` keys—package signing verifies publisher identity and tamper-resistance during `dotnet restore`.)*

---

## Step 4 — Publish to a NuGet Feed / Server

Where you push the `.nupkg` depends on who should consume it:

### Option 1: Local Folder or Internal Network Share *(Classroom / Air-Gapped Teams)*
No web server needed—just copy or push the `.nupkg` into a shared folder:
```powershell
dotnet nuget push ./artifacts/Contoso.UnitConverter.1.2.0.nupkg --source "\\fileserver\NuGetFeed"
```
*(Or set `<PackageOutputPath>../../LocalFeed</PackageOutputPath>` in `.csproj` as done in `UnitConverterLib`.)*

### Option 2: Public `nuget.org` *(Open-Source Libraries)*
1. Sign in at [nuget.org](https://www.nuget.org/) and create an **API Key** under **Account → API Keys** (scoped to your package prefix with an expiration date).
2. Push the package:
   ```powershell
   dotnet nuget push ./artifacts/Contoso.UnitConverter.1.2.0.nupkg `
     --api-key <YOUR_NUGET_API_KEY> `
     --source https://api.nuget.org/v3/index.json
   ```
   *(Once published, packages on `nuget.org` are **immutable**—you cannot overwrite `1.2.0`; you must publish `1.2.1`.)*

### Option 3: Private Enterprise NuGet Server *(Most Real-World Teams)*
Common private servers include **Azure Artifacts**, **GitHub Packages**, **JFrog Artifactory**, **Sonatype Nexus**, or self-hosted **BaGet**:

1. Register the feed once (or commit it in `nuget.config`):
   ```powershell
   dotnet nuget add source https://pkgs.dev.azure.com/myorg/_packaging/InternalFeed/nuget/v3/index.json `
     --name "InternalFeed"
   ```
2. Push the package (using an API key, PAT, or interactive credential provider):
   ```powershell
   dotnet nuget push ./artifacts/Contoso.UnitConverter.1.2.0.nupkg `
     --source "InternalFeed" `
     --api-key <TOKEN_OR_AZDO>
   ```

### Option 4: Automated CI/CD Pipeline *(Production Best Practice)*
In real teams, developers rarely run `dotnet nuget push` from their laptops. Instead, pushing a Git tag (e.g., `v1.2.0`) triggers a CI pipeline (GitHub Actions / Azure DevOps / GitLab CI) that automatically runs:
1. `dotnet test`
2. `dotnet pack -c Release -p:Version=1.2.0`
3. `dotnet nuget sign ...` *(if required)*
4. `dotnet nuget push ...` *(using a secret stored in the CI vault—never committed to Git!)*

---

## Step 5 — Consuming the Package in Client Apps

### 1. Commit a `nuget.config` in Your Repo Root
NuGet automatically walks up the folder tree to find `nuget.config`:

```xml
<?xml version="1.0" encoding="utf-8"?>
<configuration>
  <packageSources>
    <!-- Omit <clear /> to keep nuget.org active alongside your private feed -->
    <add key="InternalFeed" value="https://pkgs.dev.azure.com/myorg/_packaging/InternalFeed/nuget/v3/index.json" />
  </packageSources>

  <!-- Security Best Practice: Package Source Mapping prevents dependency-confusion attacks -->
  <packageSourceMapping>
    <packageSource key="InternalFeed">
      <package pattern="Contoso.*" />
    </packageSource>
    <packageSource key="nuget.org">
      <package pattern="*" />
    </packageSource>
  </packageSourceMapping>
</configuration>
```

### 2. Install the Package
* **Visual Studio:** Right-click project → **Manage NuGet Packages…** → pick your feed → **Browse** → **Install**.
* **.NET CLI:**
  ```powershell
  dotnet add package Contoso.UnitConverter --version 1.2.0
  ```

---

## Common Gotcha: The Local NuGet Cache

The first time a machine restores `Contoso.UnitConverter` `1.2.0`, NuGet caches it in `%USERPROFILE%\.nuget\packages\contoso.unitconverter\1.2.0\`.

If you edit the library and re-pack it as **`1.2.0`** again, clients will silently keep using the **old cached copy**!
* **Always bump the version** (`1.2.0` → `1.2.1`) when publishing changes.
* During local testing, if you need to clear the cache:
  ```powershell
  dotnet nuget locals global-packages --clear
  ```
