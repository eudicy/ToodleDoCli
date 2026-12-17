# Issue tracker: beads (bd)

Issues and specs for this repo live in beads, driven by the `bd` CLI.
`AGENTS.md` makes bd the only tracker. Do not file GitHub issues or
`.scratch/` markdown tickets, even though the git remote is GitHub.

`AGENTS.md` owns the rules for using bd here. Read its beads sections
before the first bd write of a session. The rules that most often bite
skill workflows:

- **Export after mutating**: once per response that changes bd, after the
  last bd command, run `bd export --all -o .beads/issues.jsonl`.
- **Multi-line text**: pass descriptions through a here-doc, never as a
  one-line string, so they render as Markdown in `bv`.
- **Edit from raw text**: read a description from
  `bd show <id> --json` (`.[0].description`), never from plain
  `bd show`, before writing it back.
- **No `bd list --all`**: use scoped queries, or `grep`/`jq` on
  `.beads/issues.jsonl` for bulk reads.
- **Findings gates**: never close one; only humans do.
- **IDs carry their goal**: never mention an issue ID without its goal.

## Conventions

- **Create an issue**:

  ```bash
  bd create "Title" -t task -p 2 --description "$(cat <<'EOF'
  ## Problem
  ...
  EOF
  )" --acceptance "..." --json
  ```

  Pick the type from the table in `AGENTS.md`. Add `-l <label>,<label>`
  for labels.
- **Read an issue**: `bd show <id> --json`, plus `bd comments <id> --json`
  for the conversation.
- **List issues**: `bd list --status open --json`, filtered with
  `--label <l>`, `--parent <id>` or `--status <s>,<s>`. Unblocked work:
  `bd ready --json`.
- **Make an issue a child of a parent**: `bd create ... --parent <parent-id>`,
  or `bd update <child-id> --parent <parent-id>` afterwards. A parent does
  not gate readiness: an epic with open children stays in `bd ready`.
- **Blocking**: `bd create ... --deps blocked-by:<id>,<id>`, or
  `bd dep add <blocked-id> <blocker-id>` afterwards. A ticket is unblocked
  when every blocker is closed; `bd ready` lists only unblocked issues.
- **Discovered work**: `bd create ... --deps discovered-from:<id>`.
- **Comment on an issue**: `bd comments add <id> "..."`.
- **Apply / remove labels**: `bd label add <id> <label>` /
  `bd label remove <id> <label>`. bd creates a label on first use.
- **Claim**: `bd update <id> --claim --json`.
- **Close**: `bd close <id> --reason "..." --json`. Put a longer
  explanation in a comment first.

## Pull requests as a triage surface

**PRs as a request surface: no.** _(Set to `yes` if this repo treats
external PRs as feature requests; `/triage` reads this flag.)_

When set to `yes`, read PRs with `gh pr view <number>` and
`gh pr diff <number>`, and record each accepted request as a bd issue.
Triage state lives on the bd issue, not on the PR.

## When a skill says "publish to the issue tracker"

Create a bd issue as in **Create an issue** above, then export.

## When a skill says "fetch the relevant ticket"

Read it as in **Read an issue** above.

## Wayfinding operations

Used by `/wayfinder`. The **map** is one epic with **child** issues as
tickets.

- **Map**: an epic labelled `wayfinder:map`, holding the Notes /
  Decisions-so-far / Fog body in its description.
  `bd create "..." -t epic -l wayfinder:map --description ...`.
- **Child ticket**: an issue created with `--parent <map-id>` and labelled
  `wayfinder:<type>` (`research`/`prototype`/`grilling`/`task`), with the
  question in its description.
- **Blocking**: see **Blocking** under Conventions.
- **Frontier query**: `bd ready --parent <map-id> --unassigned --json`;
  the first result wins. `bd ready` already drops claimed and blocked
  issues.
- **Claim**: `bd update <id> --claim --json`, the session's first write.
- **Resolve**: `bd comments add <id> "<answer>"`, then
  `bd close <id> --reason "..."`, then add a context pointer (gist + ID
  with its goal) under the `## Decisions so far` heading of the map's
  description. Edit the description from its raw text, as above.
