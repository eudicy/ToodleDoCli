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

## Testing

### Verify a change

Run from the repository root:

```bash
dotnet tool restore
rm -rf TestResults
dotnet test --coverage --coverage-output-format cobertura --results-directory TestResults
dotnet reportgenerator -reports:"TestResults/*.cobertura.xml" -targetdir:TestResults/coverage-report -reporttypes:TextSummary
```

A change is verified when `dotnet test` prints `failed: 0` and
`TestResults/coverage-report/Summary.txt` shows the new code as covered.
Code that no test loads is missing from the summary, not listed at 0 %.

### Where tests go

- Behaviour a CLI user sees: a Reqnroll scenario in
  `ToodleDo.Acceptance.Tests/Features/`. Steps run the built CLI as a process
  and assert on its exit code and output, so the scenario tests the binary,
  not internals.
- Logic below the CLI surface: an xUnit v3 test in `ToodleDo.Tests`.
- Watch a new test fail before you implement, or it may pass for the wrong
  reason.

### Test infrastructure rules

- Every test project is a Microsoft.Testing.Platform executable:
  `<OutputType>Exe</OutputType>`, `xunit.v3.mtp-v2` (with
  `Reqnroll.xunit.v3` for scenarios) and
  `Microsoft.Testing.Extensions.CodeCoverage`. `global.json` selects MTP, so
  one VSTest project fails the whole `dotnet test` run.
- Never pass `--coverage-output`: every test project would write the same
  file and the last one wins.
- Never use `/p:CollectCoverage` or `--collect:"XPlat Code Coverage"`: they
  need coverlet and VSTest, which this repository does not use, and fail
  silently.
