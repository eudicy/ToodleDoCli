# Prior Art

This document lists existing tools that connect to Toodledo from the
terminal or from AI agents. It explains why none of them solves our
problem. It also names the projects that are useful references for our
own implementation.

Many of these tools are MCP servers. An MCP server lets an AI agent use a
service, here Toodledo.

## How the projects were checked

The search covered GitHub, the Python and Perl package indexes (PyPI and
CPAN), directories of MCP servers and the Toodledo forums. Each project was
then checked with these criteria:

1. **Dependency updates:** a commit changed a dependency file in the last
   3 months. Dependency files list the libraries a project uses, for
   example `go.mod`, `go.sum`, `package.json`, `package-lock.json`,
   `.csproj` and `pyproject.toml`.
2. **Activity:** the project has more than 10 commits, and the last commit
   is less than 6 months old.
3. **API version:** the source code uses the current Toodledo API v3
   (`https://api.toodledo.com/3`).

The check was done on 2026-12-16. Time windows count back from that day.

Commit counts and dates come from the GitHub API. The API version comes
from a search of the source code for `api.toodledo.com/<version>`. The
API version was checked only for projects that passed criterion 2.

## Results

No project is a maintained command-line tool that is small enough to
check easily.

- Only one project passes criterion 1: `iamrestrepo/toodledo-mcp`. It set
  its dependencies in its first release (v0.1.0) and has not changed them
  since. It is a remote MCP server: it runs on Cloudflare, not on the
  user's machine. It is not a command-line tool.
- Three projects pass criterion 2. All three use API v3. Only one of them
  is a command-line tool, and it is very large.

### Recent projects

This table lists the projects with a commit in the last 12 months. Only
three of them pass criterion 2.

| Project | Kind | Language | Commits | Last commit | Last dependency change | API v3 |
| --- | --- | --- | --- | --- | --- | --- |
| [printing-press-library (toodledo)](https://github.com/mvanhorn/printing-press-library/tree/main/library/productivity/toodledo) | CLI and MCP server | Go | 13 | 2026-11-23 | 2026-08-17 | yes |
| [jikamens/toodledo-python](https://github.com/jikamens/toodledo-python) | Library | Python | 162 | 2026-11-23 | 2024-01-02 | yes |
| [tec-astra-pedro/toodledo-mcp-server](https://github.com/tec-astra-pedro/toodledo-mcp-server) | MCP server | TypeScript | 82 | 2026-07-07 | 2026-07-03 | yes |
| [iamrestrepo/toodledo-mcp](https://github.com/iamrestrepo/toodledo-mcp) | Remote MCP server | TypeScript | 3 | 2026-11-05 | 2026-11-03 | not checked |
| [budney/Toodledo-go-mcp](https://github.com/budney/Toodledo-go-mcp) | MCP server | Go | 5 | 2026-06-12 | 2026-05-21 | not checked |
| [hson/toodledo-cli](https://github.com/hson/toodledo-cli) | CLI and MCP server | Go | 1 | 2026-05-10 | 2026-05-10 | not checked |
| [EdivadGit/MCP-Toodledo.com](https://github.com/EdivadGit/MCP-Toodledo.com) | MCP server | JavaScript | 1 | 2026-04-22 | 2026-04-22 | not checked |
| [wwilson1017/toodledo-mcp](https://github.com/wwilson1017/toodledo-mcp) | MCP server | TypeScript | 10 | 2026-04-12 | 2026-03-11 | not checked |
| [ChrisJCraft/ToodledoConsole](https://github.com/ChrisJCraft/ToodledoConsole) | CLI | C# | 57 | 2026-02-24 | 2026-02-17 | not checked |

Notes on the table:

- **printing-press-library:** the commit count covers only the `toodledo`
  folder of a large repository. The last change to `go.mod` did not
  update any library. `go.sum` has not changed since the CLI was added on
  2026-06-17. The CLI has 117 Go files with about 947 KB of generated
  code.
- **hson/toodledo-cli:** small, with 21 Go files and about 76 KB. Its
  README says that the login redirects to `http://localhost`. That needs
  a browser on the same machine, so the login does not work on a server
  without a desktop.
- **ChrisJCraft/ToodledoConsole:** needs .NET 8. Its README says that it
  opens a browser for the login. So the login does not work on a server
  without a desktop either.

### Older projects

This table lists the projects without a commit in the last 12 months.

| Project | Kind | Language | Last activity | Note |
| --- | --- | --- | --- | --- |
| [alswl/go-toodledo](https://github.com/alswl/go-toodledo) | CLI, text user interface and library | Go | 2025-08-27 | Archived |
| [wsargent/toodledo](https://github.com/wsargent/toodledo) | Library and CLI | Ruby | 2018-09-13 | Uses the old API v1 |
| [snicker/cmDo](https://github.com/snicker/cmDo) | CLI | C# | 2019-04-25 | Windows only; can only add tasks |
| [App::Toodledo](https://metacpan.org/dist/App-Toodledo) | Library | Perl | 2017-08-10 | Date of the last CPAN release |
| [gadeleon/toodledo_cli_client](https://github.com/gadeleon/toodledo_cli_client) | CLI | Python | 2016-08-19 | |
| [insanum/tdcli](https://github.com/insanum/tdcli) | CLI | Go | 2016-06-08 | |
| [handyman5/poodledo](https://github.com/handyman5/poodledo) | Library and CLI | Python | 2012-11-05 | |
| [gmuller/todo-cl](https://github.com/gmuller/todo-cl) | CLI | C# | 2012-08-25 | Windows only; uses the old API v1 |
| [parroty/toodledo](https://github.com/parroty/toodledo) | Library and CLI | Ruby | 2011-12-09 | Fork of `wsargent/toodledo` |

### Hosted services

[Zapier](https://zapier.com/mcp/toodledo) and
[viaSocket](https://viasocket.com/mcp/toodledo) offer Toodledo as a
hosted MCP service. Their code and dependencies are not public, so the
criteria cannot be applied. Access to the Toodledo account goes through
the service provider.

## Backups

Toodledo offers a manual
[Backup/Restore tool](https://www.toodledo.com/tools/import_export.php)
in the browser. It has no scheduled backup. The feature request
[Automatic daily backups](https://roadmap.toodledo.com/feature-requests/p/automatic-daily-backups)
has been open since 2018-10-04.

Users have built their own workarounds:

- [Scripts with wget](https://www.toodledo.com/forums/3/2227/-11092/read.html)
  that need saved browser login cookies.
- [Backup To-Do](https://erikdemaine.org/software/backuptodo/), a Python
  script without support for notebooks.

## Useful references for our implementation

| Project | License | Why it is useful |
| --- | --- | --- |
| tec-astra-pedro/toodledo-mcp-server | MIT | API v3 client for tasks, folders, lists, notes and the account, in about 1,900 lines of TypeScript, with 7 test files. |
| jikamens/toodledo-python | none detected by GitHub | Long-lived API v3 library, about 1,500 lines of Python. Shows the login and the API data handling. |
| hson/toodledo-cli | MIT | Go CLI with JSON output for agents. Shows a compact command structure. |
| printing-press-library (toodledo) | Apache-2.0 | Large feature set. Useful as a list of what users may expect, not as code to copy. |

Check the license before copying code. Code without a license may not be
copied.
