# ToodleDo CLI

## Concept

**Problem:** Toodledo has no official tool for the terminal. People who
work in the terminal must switch to a browser for their tasks. They cannot
back up their tasks automatically.

**Audience:** command-line users who keep their tasks in Toodledo.

**Solution:** We build a small command-line tool to manage and back up
Toodledo tasks. People can run it by hand, on a schedule (cron), or
through AI agents. Its code stays easy to read, so users can check what it
does with their account.

## Related projects

No existing tool is both maintained and small enough to check. See
[Prior art](docs/prior-art.md) for the full list, the criteria and the
projects we use as references.

## Development

You need exactly the .NET SDK version named in `global.json`; to change it,
follow [Upgrade the .NET SDK](docs/upgrade-dotnet-sdk.md). Run all commands
from the repository root. [Repository map](docs/map.md) explains files and
folders whose name does not tell their purpose.

After cloning, and whenever `dotnet-tools.json` changes, install the pinned
tools:

```bash
dotnet tool restore
```

### Build and run

Run the CLI from source:

```bash
dotnet run --project ToodleDo.Cli
```

Build the Native AOT binary for Linux:

```bash
dotnet publish -r linux-x64
./ToodleDo.Cli/bin/Release/net10.0/linux-x64/publish/toodledocli
```

The binary runs without a .NET runtime; copy `toodledocli` to wherever you
need it. `toodledocli.dbg` next to it holds debug symbols and is not needed to
run. Native AOT needs `clang` and `zlib1g-dev`
(`sudo apt-get install clang zlib1g-dev` on Debian or Ubuntu).

### Format the code

CSharpier formats the layout, and `dotnet format` fixes the code style.
Run both before you commit; CI fails if either would change a file:

```bash
dotnet format style
dotnet format analyzers
dotnet csharpier format .
```

The style rules are in `.editorconfig`, and most of them also fail the
build. Do not run plain `dotnet format` or `dotnet format whitespace`:
they lay out the code differently from CSharpier.

CSharpier has plugins for VS Code, Visual Studio and Rider that format on
save; see [Editors](https://csharpier.com/docs/Editors).

### Run the tests with a coverage report

```bash
rm -rf TestResults
dotnet test --coverage --coverage-output-format cobertura --results-directory TestResults
dotnet reportgenerator -reports:"TestResults/*.cobertura.xml" -targetdir:TestResults/coverage-report -reporttypes:Html
```

Open `TestResults/coverage-report/index.html`. The first command deletes old
results, which the report would otherwise merge in.

### Run mutation tests

Mutation tests change the code on purpose and check that a test fails. A
mutant that survives points to code the tests run but do not check.

```bash
dotnet stryker
```

Open the newest `StrykerOutput/<date-time>/reports/mutation-report.html`. To
test only the files changed on your branch, run `dotnet stryker --since:main`.

Stryker supports Microsoft.Testing.Platform only as a preview. Before you
write a test for a surviving mutant, make the same change by hand and check
that `dotnet test` still passes.
