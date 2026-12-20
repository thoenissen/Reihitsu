Role: implementer
Commit: b36718a
Verdict: #2341: tests pass; #2345: tests pass (text only, no tests)

The prompt carried no intended fix, suspected cause, or hoped-for verdict to ignore. Decisions taken rows 2 and 3 of `00-lead.md` are followed as written.

## thoenissen/Reihitsu#2341

### Changes
| File | What changed | Requirement |
|---|---|---|
| `scripts/test.sh` | The project loop no longer exits at a failing project: each run's status is caught (`|| status=$?`, both with and without the timing log), failing project names are collected, and after the loop the script prints `test.sh: <n> of <m> test project(s) failed:` and one indented line per failing project (file name without `.csproj`) to standard error, then exits with the first failing project's status. Header comment states the behavior; the stale comment "written before a failing run ends the script" is gone. | Item 3; decision 3 |
| `scripts/README.md` | New section *Failing projects*; the `test.sh` table row links it; *The timing log* no longer says a run stops at a failing project. | Item 3 |
| `squad/roles/implementer.md` | Step 7: focused tests of the changed rule, phase, or helper with `--filter`, then `--project architecture`; never a whole Analyzer or Formatter project or the default run; a validator failure returns as a repair round. | Item 1 |
| `squad/roles/test-implementer.md` | New paragraph after "Watch every new test fail": same focused-run rule. | Item 1 |
| `squad/roles/validator.md` | Runs `scripts/verify-text-only.sh` (defaults: merge base with `origin/main` vs `HEAD`) after `prepare.sh`; on exit 0 runs only `scripts/test.sh --project architecture`, otherwise `build.sh` + `test.sh --no-build`; CI still runs the full set. Line-count rows on a text-only diff need a `build.sh` first (their command uses `--no-build`). *Must not* and the handover `Steps` table updated. | Item 2 |
| `squad/lanes.md` | After *Order*: the validator's text-only exception and the focused-only rule for implementer and test implementer. | Items 1, 2 |
| `squad/README.md`, `.claude/agents/validator.md` | Validator's role description names the text-only case. | Item 2 |
| `squad/notes/README.md` | `Cost` template: for every repair round a validator failure caused, the failing project and test and whether the focused runs would have been expected to catch it. `Time` rule and template: full and focused runs counted per test project and role. | Item 4 |

Item 4's log half needs no script change: every timing-log line already carries `scope` and `role` (test implementer's handover, *Not covered*).

### Policy owners
- "Which test projects the default run covers": `rg -n "default (test )?(set|run)" squad .claude scripts/README.md AGENTS.md` — single owner stays `scripts/README.md`, *The default test run*; the new texts link it or name `--project architecture` only.
- "Text-only proof": owner `scripts/verify-text-only.sh` / `scripts/README.md`, *The text-only proof*; the validator calls it, no copy of its rules.

### Production diff size
`git diff --shortstat origin/main...HEAD -- src`: empty (no `src` change). Whole diff of this commit: 10 files, 75 insertions, 32 deletions; script logic only in `scripts/test.sh`. No new type.

### Deleted special cases
_N/A._

### Tests run
- `scripts/test.sh --configuration Debug --project tooling --filter "FullyQualifiedName~TestScriptFailureReportTests|FullyQualifiedName~TestScriptTimingLogTests|FullyQualifiedName~BuildScriptTimingLogTests"`: Passed 47, Failed 0.
- `scripts/test.sh --configuration Debug --project tooling`: Passed 421, Failed 0.

### Disputed tests or scope
_None._

### Architecture findings
_None._

### Follow-up candidates
_None._

## thoenissen/Reihitsu#2345

### Changes
| File | What changed | Requirement |
|---|---|---|
| `squad/lead.md` | Section 4: every spawn prompt gives the timing-log prefix `SQUAD_ROLE=<role> REIHITSU_TIMING_LOG=<repository root>/sdd/work/<slug>/timing.log` with the absolute path, linking `README.md` *Rules for every role*. | Decision 2 |

### Policy owners
`rg -n "SQUAD_ROLE|REIHITSU_TIMING_LOG" squad scripts/README.md`: the rule is owned by `squad/README.md` (*Rules for every role*) and the format by `scripts/README.md` (*The timing log*); `lead.md` only links the former.

### Production diff size
No script or `src` change.

### Deleted special cases
_N/A._

### Tests run
Markdown only; covered by the architecture run below.

### Disputed tests or scope
_None._

### Architecture findings
_None._

### Follow-up candidates
_None._

## Whole run

- `scripts/test.sh --configuration Debug --project architecture`: Passed 302, Failed 0.
- `bash -n scripts/test.sh`: ok (shellcheck not installed).
- `scripts/lane-check.sh tooling --head worktree`: `LANE CHECK: confirmed — claimed tooling, diff needs tooling`.
- Every run above was recorded with `SQUAD_ROLE=implementer` in `sdd/work/test-runs-timing-log/timing.log` (not staged).
- No C# or build file changed in this commit (the test implementer's C# test files are earlier commits).
