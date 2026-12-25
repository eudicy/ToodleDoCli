# Upgrade the .NET SDK

`global.json` pins the SDK exactly, and the lock files pin packages that come
with the SDK. Upgrade both together:

1. Install the new SDK, e.g. with `dotnet-install.sh --version <version>`.
2. Set `"version"` in `global.json` to the new version.
3. Refresh the lock files with an empty package cache, then verify the build:

   ```bash
   NUGET_PACKAGES=$(mktemp -d) dotnet restore --force-evaluate
   dotnet test
   dotnet publish -r linux-x64
   ```

   With an empty cache, NuGet downloads every package from nuget.org, as CI
   does. A package already in `~/.nuget/packages` may come from another
   source, such as Ubuntu's SDK, and its hash makes CI fail with `NU1403`.

4. Commit `global.json` and all `packages.lock.json` files together.
