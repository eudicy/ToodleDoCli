# Project Instructions for AI Agents

## Beads: Triage labels

The five default role names, applied as beads labels. See
`docs/agents/triage-labels.md`.

## Collaboration with the User

- **Language**: English throughout.
- **Avoid ambiguity**: if instructions are unclear, contradictory, or
  conflict with rules or earlier instructions, describe the situation and
  ask clarifying questions before proceeding.
- **Issue IDs carry their goal**: never mention a beads issue ID without its
  goal. If the surrounding text does not already make the goal clear, add it
  in a few words in parentheses right after the ID, e.g.
  `<id> (retry on rate-limited download)`. This
  applies to chat, summaries, status reports, and every list of issues. A bare
  ID forces the reader to look it up before they can follow the text.
- **Label evidence in reports**: in a status report, review, or handoff, mark
  every factual claim about code, tool behaviour, or system state as VERIFIED
  (you ran it and read the output) or INFERRED (reasoned, predicted, or
  reported by another agent). Never present another agent's assurance as
  evidence. Re-verify a claim on the exact branch or state where it will be
  used. An unlabelled claim makes the reader trust a guess as much as a test
  result.
- **Hidden files**: the LS tool does not show hidden files; use
  `ls -la <path>` via Bash to check for hidden files or directories.
- **Drafts before docs**: show a draft of every change to `README.md`,
  `AGENTS.md` or a file under `docs/`, and wait for approval before writing
  it.
- **Numbered items carry a topic**: put a short topic in brackets right after
  each number, e.g. `1 [lock file hashes] …`, so the user can answer by
  number.
- **Beads export in its own commit**: commit `.beads/issues.jsonl` separately,
  after the code commits of the same work.

## Mandatory skill invocations

Skills whose invocation is mandatory, and the rule that makes it so. The agent
runtime injects the full skill catalog (names + descriptions) each session;
only the mandatory bindings are restated here.

| Skill | Invoke when |
| --- | --- |
| `commit` | before creating any commit |
| `fix-problem` | before fixing any unexpected obstacle |
| `format-markdown` | at task close, after all Markdown finalized |
| `record-findings` | before filing a finding: a defect, review comment, or follow-up found in a started or finished issue's work |
| `task-tracking-bd` | before the first `bd` command of a session, and when work is planned, started, discovered, or finished, or a session ends |

These mechanisms provide skills:

- Skill Manager creates symlinks for skills listed in `.skills.json`.
- Plugins insert and update skills.
- The repository owner authors custom skills.

Adopting a skill from another author changes the trust boundary and is a
decision to take deliberately.

## Documentation

### No version history in documents

Never add version or author history to documents, e.g. revision tables, "last
updated" dates, or change logs of a document's edits. Git is the trusted source
of this information.

### Domain docs

Single-context: `GLOSSARY.md` and `docs/adr/` at the repo root. See
`docs/agents/domain.md`.

### Repository map

`git ls-files` lists every tracked file. `docs/map.md` explains the paths
that list does not: read it when a path's purpose is unclear. When you add,
move or delete a path the map lists or should list, update it in the same
commit.

## Testing

Run all commands from the repository root, after `dotnet tool restore`.

### Verify a change

```bash
rm -rf TestResults
dotnet format style
dotnet format analyzers
dotnet csharpier format .
dotnet test --coverage --coverage-output-format cobertura --results-directory TestResults
dotnet publish -r linux-x64
dotnet reportgenerator -reports:"TestResults/*.cobertura.xml" -targetdir:TestResults/coverage-report -reporttypes:TextSummary
```

Verified means `dotnet test` prints `failed: 0`, `dotnet publish` succeeds,
and `TestResults/coverage-report/Summary.txt` lists the new code as covered. Code
no test loads is absent from the summary, not shown at 0 %.

A local pass does not prove CI passes. CI uses Microsoft's SDK build, and
the local SDK may be Ubuntu's, which resolves the AOT packages differently.
`GITHUB_ACTIONS=true` reproduces the locked restore and
`ContinuousIntegrationBuild`, but not the SDK. Before closing an issue, check
that CI is green for its last commit.

### Where tests go

- CLI behaviour: a Reqnroll scenario in `ToodleDo.Acceptance.Tests/Features/`
  that runs the built CLI as a process and checks exit code and output.
- Logic below the CLI: an xUnit v3 test in `ToodleDo.Tests`.
- See every new test, CI step or gate fail once, or it may pass for the
  wrong reason.

### Test infrastructure rules

- Every test project is an MTP executable: `<OutputType>Exe</OutputType>`,
  `xunit.v3.mtp-v2` (plus `Reqnroll.xunit.v3` for scenarios) and
  `Microsoft.Testing.Extensions.CodeCoverage`. One VSTest project fails the
  whole run, because `global.json` selects MTP.
- Never pass `--coverage-output`: all projects write the same file and the
  last one wins.
- Never use `/p:CollectCoverage` or `--collect:"XPlat Code Coverage"`: they
  need coverlet and VSTest and fail silently.
- Test projects set `<IsPublishable>false</IsPublishable>`; without it
  `dotnet publish` fails with `NETSDK1151`.
- Never pass `-p:PublishAot=true`: the CLI project sets it, and on the command
  line it also applies to the test projects and fails.

### Mutation testing

After `dotnet test` passes, list surviving mutants in changed files:

```bash
dotnet stryker --since:main --reporter json --output StrykerOutput
jq -r '.files | to_entries[] | .key as $f | .value.mutants[] | select(.status=="Survived" or .status=="NoCoverage") | "\($f):\(.location.start.line) \(.mutatorName) -> \(.replacement) [\(.status)]"' StrykerOutput/reports/mutation-report.json
```

For each mutant:

1. If no test can observe the change, it is equivalent: leave it and report
   it.
2. Otherwise, apply it by hand. `dotnet test` must still pass; if it fails,
   Stryker misreported (the MTP runner is a preview): revert and move on.
3. Add a test that fails with the mutant applied, then revert the mutant.
4. Rerun Stryker and confirm `Killed`.

Kill mutants with tests only: never change production code, add
`// Stryker disable`, or edit `stryker-config.json` to raise the score. Ignore
the warning `Timed out waiting for coverage relay ack …; marking as Dubious`.

## Code style

- The format commands in "Verify a change" run in this order: `dotnet
  format` changes code, CSharpier then lays it out. CI fails on any change
  they would make.
- Never run plain `dotnet format` or `dotnet format whitespace`: they lay out
  code differently from CSharpier.
- Fix style violations in the code. Never lower a severity in
  `.editorconfig`, and never add `#pragma warning disable`,
  `[SuppressMessage]`, `<NoWarn>` or `// csharpier-ignore` to pass. If a rule
  seems wrong, stop and report it.

## CI and scripts

- Use long options in scripts and workflow files, e.g. `--runtime`, not
  `-r`.
- Pin every GitHub Action to a full commit SHA, with its tag as a comment:
  `uses: actions/checkout@<sha> # v7.0.1`. A tag can be moved to other code.

## Dependencies

- After adding or updating a package, commit every changed
  `packages.lock.json`; CI restores in locked mode and fails on a stale lock.
- Never change the SDK version in `global.json`. If `dotnet` reports that no
  compatible SDK was found, stop and report the required version.
