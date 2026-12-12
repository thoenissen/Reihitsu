Role: auditor
Commit: 5f64c441154bbfdb35efedd5e3c9dfb39b5fc0fd
Verdict: pass

Inputs: issue thoenissen/Reihitsu#2219, `00-lead.md` (Decisions 5–8), `05-auditor.md`, handovers 06–08, `git diff bba9b0e..HEAD`. The prompt carried no intended fix, suspected cause, or hoped-for verdict.

## Scope

Repair delta against `bba9b0ef8a1ff757f68624ab7f673b785125649a`. Head `5f64c441154bbfdb35efedd5e3c9dfb39b5fc0fd` (checked out, clean tree); `origin/main` = `git ls-remote origin refs/heads/main` = `dbf08c71f75c8418acc686c137f6ae847965a19b`, an ancestor of the head (merged). The delta is what handovers 06–08 describe: `tests/Reihitsu.ArchitectureTests/Helpers/TemporaryDocuments.cs`, `tests/Reihitsu.ArchitectureTests/Sdd/WorkFolderPointerTests.cs`, `sdd/README.md` (*Checks*), and this run's `sdd/work/` folder. No file outside the test project and `sdd/README.md` changed; `f3618bf..HEAD` touches only `sdd/work/`, so the cleaner's build (0 warnings) and its 13/13 `WorkFolderPointerTests` run hold for the audited code. `scripts/lane-check.sh tooling`: "confirmed — claimed tooling, diff needs only tests". Scope did not grow: no spec, change doc, production path, or visible surface.

Previous findings:
- #1 (FC-015, pattern repeats the work-folder location) — **closed**. `TemporaryDocuments` gains `RunWorkFolderName = "work"` and composes `RunWorkFolder = "sdd/" + RunWorkFolderName + "/"` (value unchanged, so `IsTemporary` and the `TemporaryDocumentsTests` DataRows are unaffected), mirroring `NotesFolderName`/`NotesFolder`. `_workFolderPathPattern` now builds the repository-path alternative from `Regex.Escape(TemporaryDocuments.RunWorkFolder)` and the relative alternative from `Regex.Escape(TemporaryDocuments.RunWorkFolderName) + "/"`. The regex is the old one with the shared `work/` distributed into both alternatives (`Regex.Escape` leaves `/` and letters alone; the interpolated verbatim string holds no braces of its own), so every boundary probed in `05-auditor.md` holds unchanged. A moved folder now fails loud: the fixtures write literal `sdd/work/<run>/…` text, which the detection tests would stop matching.
- Hint on the *Checks* paragraph (Decision 6) — taken; the new text matches the patterns (below).

## Findings
| # | Severity | Location | Failure class | Repeats | Scope relation | What goes wrong | Suggested change |
|---|---|---|---|---|---|---|---|

_N/A — no finding in the repair delta._

## Guard scope
| Decision | Inspected span | Counterpart predicate | Agreement | Verdict |
|---|---|---|---|---|
| A repository path points into a concrete run folder | One line; `TemporaryDocuments.RunWorkFolder` (escaped) not preceded by `[A-Za-z0-9_-]`, then a name starting with `[A-Za-z0-9]` | `TemporaryDocuments.IsTemporary` (`StartsWith(RunWorkFolder)`) | Both now read the same constant; boundaries unchanged from `05-auditor.md` (equivalent regex) | holds |
| A relative link target points into a run folder | One line; a `../` chain not preceded by `[A-Za-z0-9_./-]`, then `RunWorkFolderName` (escaped) and `/` | `RunWorkFolder` is composed from the same `RunWorkFolderName` | Agree by construction | holds |
| A handover is named by its number | unchanged by the repair | — | — | holds (`05-auditor.md`) |

## Policy ownership
| Policy | Owners found by rg | Verdict |
|---|---|---|
| Location of the runs' working folder | `rg -n RunWorkFolder tests`: `Helpers/TemporaryDocuments.cs:37,43` (owner), `TemporaryDocumentsTests.cs:21–23`, `WorkFolderPointerTests.cs:39` (pattern); `SquadNoteReferenceTests.cs:41` builds its pattern from `NotesFolderName` the same way. Remaining `sdd/work` text in the project is fixture content and doc comments; `Reihitsu.SelfHosting.Test/Repository/WorkingDocumentsTests.cs` keeps its pre-existing literal in another project, untouched | one owner in the project; #1 closed |
| The rule statement / description of the check | `sdd/README.md` *Temporary working docs* and *Checks*; unchanged elsewhere | one statement |

## Assertion adequacy
| Test | Invariant | Falsifying observation | Helper | Verdict |
|---|---|---|---|---|

_N/A — the repair adds or changes no test; the 13 `WorkFolderPointerTests` assessed in `05-auditor.md` are byte-identical and pass against the rebuilt pattern (07-cleaner.md)._

## Failure classes dismissed

- FC-015 — the one class the repair addresses; closed above.
- FC-031 — the `_workFolderPathPattern` summary now names `TemporaryDocuments.RunWorkFolder` and `RunWorkFolderName` as the sources and still lists the passing shapes accurately; the `RunWorkFolderName` summary matches `NotesFolderName`'s wording and use.
- FC-046 — the rebuilt pattern is the same regex; linear per line, `Regex.InfiniteMatchTimeout` on repository-owned input.
- Every other class — dismissed in `05-auditor.md` for the same files; the repair moved no other guard and added no test.

Check 8: no `TODO`, no commented-out code, no tracker number in the changed files. Check 9: no edit outside the run's scope. Check 10: no visible surface. Check 11: no special case added.

`sdd/README.md` *Checks* against the patterns: "`<name>` starts with a letter or a digit" matches `[A-Za-z0-9]` after both alternatives; "the word `handover` or `handovers`, in any case, followed by spaces or tabs and a number" matches `handovers?[ \t]+[0-9]+` with `IgnoreCase`; `<slug>` passes and `sdd/work/example-run/` is flagged, as stated. `sdd/README.md` is not scanned by the check, so its example path does not trip it.

## Architecture findings

_None._

## Hints

_None._

## Follow-up candidates

_None._
