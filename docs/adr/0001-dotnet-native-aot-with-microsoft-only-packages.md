# .NET Native AOT with Microsoft-only packages

`toodledocli` is written in C# on .NET 10 and ships as a Native AOT
single-file binary. The maintainer, its first user, prefers .NET, and a
self-contained binary runs from cron on servers without a .NET runtime.

A binary weakens the promise that users can read the code that touches their
**Account**. Three rules narrow that gap:

- Builds are deterministic, so a release can be rebuilt and compared. A
  rebuild matches only with `ContinuousIntegrationBuild=true` in the same
  container image, because the binary records the host's compiler versions.
  The release workflow proves this by rebuilding each release and comparing
  the SHA-256.
- Runtime packages are limited to those Microsoft publishes as part of .NET,
  such as `Microsoft.Extensions.*` and `System.CommandLine`, and must be
  Native AOT compatible. A third-party runtime package needs its own ADR
  before it is added. Test-only packages such as xUnit do not ship in the
  binary and are exempt.
- Every package is pinned with `packages.lock.json` and `RestoreLockedMode`.

## Considered Options

- **Python, standard library only**: the source users read is the code that
  runs, and Python ships with common Linux distributions. Rejected in favour
  of the maintainer's preferred language.
- **Go**: a single static binary, but not the maintainer's language and not
  installed on the development machine.
- **TypeScript on Node or Bun**: the npm dependency tree is hard to audit.
- **.NET with no NuGet packages at runtime**: smallest audit surface, but it
  forces hand-rolled logging and argument parsing. Packages from the same
  publisher as the runtime add little audit risk, so the rule cost more
  than it gave.

## Consequences

- Native AOT cannot cross-compile across operating systems, so each
  platform's release binary needs its own build host.
- JSON handling uses source-generated serialisation or `JsonNode`, because
  reflection-based serialisation is not AOT-safe.
