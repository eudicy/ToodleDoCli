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

### Run the tests with a coverage report

You need the .NET 10 SDK. Run these commands from the repository root:

```bash
dotnet tool restore
rm -rf TestResults
dotnet test --coverage --coverage-output-format cobertura --results-directory TestResults
dotnet reportgenerator -reports:"TestResults/*.cobertura.xml" -targetdir:TestResults/coverage-report -reporttypes:Html
```

1. `dotnet tool restore` installs the tools pinned in `dotnet-tools.json`.
2. `rm -rf TestResults` removes old results, so that the report does not
   merge coverage from earlier runs.
3. `dotnet test` runs all test projects and writes one Cobertura file per
   project.
4. `dotnet reportgenerator` merges the Cobertura files into one HTML report.

Open `TestResults/coverage-report/index.html` in a browser to view the
report.
