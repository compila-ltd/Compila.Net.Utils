# Compila.Net.Utils

Utils for Compila Development

## Branches and versions

| Branch            | Target framework | Package versions |
|-------------------|------------------|------------------|
| `master`, `net10` | .NET 10          | `1.10.x`         |
| `net9`            | .NET 9           | `1.1.x`          |
| `net8`            | .NET 8           | `1.0.x`          |

## Build and test

```bash
dotnet build
dotnet test
```

`global.json` enables Microsoft Testing Platform for `dotnet test` (required by xUnit v3 on .NET 10 SDK and later).

## Releasing to NuGet.org

The git tag defines the published version:

1. Optionally update `<Version>` in `Compila.Net.Utils/Compila.Net.Utils.csproj` (used for local builds; the workflow warns if it differs from the tag).
2. Create and push a tag `v<major>.<minor>.<patch>` (e.g. `v1.10.2`) on the right branch. This builds, validates and tests the package.
3. Publish a GitHub Release for that tag. This runs the workflow again and pushes the package to NuGet.org.
