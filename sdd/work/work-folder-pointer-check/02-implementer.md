Role: implementer
Commit: 7a8bdc531446ae63f477bb9e86a134d8b6c83e68
Verdict: tests pass

Inputs: issue thoenissen/Reihitsu#2219, `00-lead.md` (Decisions taken 1–3), `01-test-implementer.md`. The prompt carried no intended fix or verdict.

## Changes
| File | What changed | Requirement |
|---|---|---|
| `tests/Reihitsu.ArchitectureTests/Sdd/WorkFolderPointer.cs` | New `internal readonly record struct WorkFolderPointer(string FilePath, int Line, string MatchedText)`, shaped like `General/TrackerReference.cs` | — (issue goal) |
| `tests/Reihitsu.ArchitectureTests/Sdd/WorkFolderPointerTests.cs` | Added `#region Constants` (scanned folders `sdd/changes`, `sdd/specs`; two `Regex` with `Regex.InfiniteMatchTimeout`) and `#region Methods` with `internal static ScanForWorkFolderPointers(string rootDirectory)`: reads every `*.md` below the two folders (ordinal path order; missing folder skipped), `File.ReadAllLines` per file (so CRLF yields no `\r`), reports each match of both patterns per line in column order. No test line changed | — |
| `sdd/README.md` | *Temporary working docs*: new bullet stating the rule (a change doc or spec keeps the facts, not a path into a concrete run's `work/<slug>/` or a handover by number; placeholder descriptions stay allowed). *Checks*: new paragraph naming `WorkFolderPointerTests`, what it reads, the two flagged forms, and what passes (Decision 2) | — |

Patterns:
- Path: `(?:(?<![A-Za-z0-9_-])sdd/|(?<![A-Za-z0-9_./-])(?:\.\./)+)work/` + a slug starting with a letter or digit + optional `/segment` parts; trailing `.` excluded from the match. So `sdd/work/`, `sdd/work/<slug>/…`, `sdd/workflow.md`, `sdd/work-archive/…`, `/work/src`, `a//work/src`, `a/work/src` do not match. A relative link is matched by its `../…work/<name>` shape, not resolved (the test handover left both open), so `../work/x` from any depth is flagged.
- Handover: `(?<![A-Za-z0-9_-])handovers?[ \t]+[0-9]+(?![A-Za-z0-9_])`, case-insensitive. Unpinned `sdd/work/<slug>/04-skeptic.md` (Decision 3) passes, since `<` cannot start a slug.

## Policy owners
- `rg -n "sdd/work|handovers?\b" tests/Reihitsu.ArchitectureTests --glob '*.cs' -l`: `Helpers/TemporaryDocuments.cs` (`RunWorkFolder = "sdd/work/"`, decides which *files* are temporary), its tests, `General/SquadNoteReferenceTests.cs` and `General/MarkdownLinkTests.cs`, `Formatter/PhaseOwnershipDocumentationTests.cs` (fixtures only). None scans file *content* for pointers into the folder, so the content patterns have no other owner; `TemporaryDocuments` was not reused because the scan selects files by folder (`sdd/changes`, `sdd/specs`), which the work folder is never under.

## Production diff size
`git diff --shortstat origin/main...HEAD -- src`: empty (no production change). New type: `WorkFolderPointer` (test project).

## Deleted special cases
_N/A._

## Tests run
- Before the change the project did not compile (CS0103/CS1061), as the test handover says.
- `scripts/test.sh --configuration Debug --project architecture --filter "FullyQualifiedName~Reihitsu.ArchitectureTests.Sdd.WorkFolderPointerTests"`: `Passed!  - Failed: 0, Passed: 13, Skipped: 0, Total: 13`
- `scripts/test.sh --configuration Debug --project architecture`: `Passed!  - Failed: 0, Passed: 295, Skipped: 0, Total: 295`
- `scripts/format.sh` over both C# files before the tests (it reformatted `WorkFolderPointer.cs`).

## Disputed tests or scope
_None._

## Architecture findings
_None._

## Follow-up candidates
_None._
