Role: test implementer
Commit: d34e5915c25e2774d97d635276b9339a320e8ba1
Verdict: tests written

Inputs: issue thoenissen/Reihitsu#2219 and `00-lead.md` (Decisions taken 1 and 2). The prompt carried no intended fix or verdict.

## Members the implementer provides

The tests live in `tests/Reihitsu.ArchitectureTests/Sdd/WorkFolderPointerTests.cs` (class `WorkFolderPointerTests`, namespace `Reihitsu.ArchitectureTests.Sdd`). Following `SquadNoteReferenceTests` and `SelfReferentialTrackerReferenceTests`, the scan belongs in the test class, and the finding type is a record struct of its own file, like `General/TrackerReference.cs`. Until both exist the project does not compile (CS0103, CS1061 only).

- In `WorkFolderPointerTests`, a `#region Methods` after `#region Tests`, holding
  `internal static IReadOnlyList<WorkFolderPointer> ScanForWorkFolderPointers(string rootDirectory)` (`private` works too). It scans the files below `<rootDirectory>/sdd/changes/` and `<rootDirectory>/sdd/specs/` and nothing else.
- `tests/Reihitsu.ArchitectureTests/Sdd/WorkFolderPointer.cs`:
  `internal readonly record struct WorkFolderPointer(string FilePath, int Line, string MatchedText);` — `FilePath` is relative to the scanned root with forward slashes, `Line` is one-based, and `MatchedText` is the matched pointer text without surrounding punctuation or a carriage return.

The tests pin these `MatchedText` values: `sdd/work/sample-run/04-skeptic.md`, `sdd/work/sample-run/` (the trailing slash belongs to the match), `../../work/sample-run/04-skeptic.md` (the raw link target, not a resolved path), `handover 05`, `Handover 3` (case as written), `handover 02`, `handover 03`. For `sdd/work/sample-run` without a slash and for `handovers 04 and 06`, only file and line are pinned.

## Tests
| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `RepositoryChangeDocsAndSpecsHoldNoWorkFolderPointers` | — (the issue's goal: the repository check) | `RepositoryRoot.Find` | does not compile; passes once the scan exists, because `00-lead.md`'s intake check found no current offender |
| `ScanDetectsWorkFolderFilePathInChangeDoc` | FC-003 (flagged side: a concrete file path) | `FixtureDirectory` | does not compile; fails against an empty-result stub |
| `ScanDetectsWorkFolderPathInSpecs` | FC-003 (a concrete run folder, with and without trailing slash; spec at top level and in a subfolder) | `FixtureDirectory` | as above |
| `ScanDetectsRelativeLinkIntoWorkFolder` | FC-003 (relative Markdown link form) | `FixtureDirectory` | as above |
| `ScanDetectsHandoverByNumber` | FC-003 (two digits, one digit, capitalized, plural) | `FixtureDirectory` | as above |
| `ScanDetectsHandoverByNumberInSpec` | FC-003 (handover form in `sdd/specs`) | `FixtureDirectory` | as above |
| `ScanReportsEveryPointerOfAFile` | FC-017 (every finding, two on one line) | `FixtureDirectory` | as above |
| `ScanReportsLineOfPointerInCrlfFile` | FC-033 (line ending) | `FixtureDirectory` | as above |
| `ScanDetectsChangeDocPointerBesideIgnoredFiles` | FC-003 (scope: only the change doc is reported) | `FixtureDirectory` | as above |
| `ScanAcceptsGeneralDescriptionsOfWorkFolder` | FC-003 (passing side: `sdd/work/`, `sdd/work/<slug>/`, `sdd/work/<slug>/<nn>-<role>.md`, the layout tree, taken from `sdd/changes/2026-10/introduce-sdd.md`) | `FixtureDirectory` | does not compile; passes against an empty-result stub, so it constrains only a real scan |
| `ScanAcceptsHandoverWithoutNumber` | FC-003 (passing side: handover, handovers, handover's, "handover of 2") | `FixtureDirectory` | as above |
| `ScanAcceptsWorkPathsOutsideRunWorkFolder` | FC-003 (passing side: `/work/src`, `--- a//work/src/A.cs`, `a/work/src/A.cs` as in the `sdd/changes/2026-11` diff-header docs; `sdd/workflow.md`, `sdd/work-archive/run.md`) | `FixtureDirectory` | as above |
| `ScanIgnoresFilesOutsideChangeDocsAndSpecs` | FC-003 (scope: `sdd/README.md`, `sdd/work/…`, `squad/lead.md`, `AGENTS.md` are not read) | `FixtureDirectory` | as above |

Observed failure check: with a temporary stub returning an empty list (analyzers off, since removed), the 8 detection tests failed on `Assert.HasCount` and the 5 others passed.

## Not covered, and why

- No requirement tags: the tooling lane writes no spec, and the check verifies no requirement.
- Catalog matrices (token, trivia, parents, documentation comment, ordering, cost, tab width): none apply. The change is a text scan over Markdown with no Roslyn, formatter, or code fix. FC-035 does not apply: the expected values come from the issue's wording and the existing change docs, not from code.
- A placeholder slug with a concrete file name (`sdd/work/<slug>/04-skeptic.md`) is not pinned either way. The issue uses that very shape to stand for a concrete offender, so either verdict would be a guess.
- A bare handover file name without the folder (`04-skeptic.md`) and a number on the next line (`handover` + line break + `05`) are not pinned: the issue names neither form.
- A relative link that does not resolve into `sdd/work/` (for example `../work/x` from `sdd/changes/2026-10/`) is not pinned, so the implementer may either resolve links or match the `../` + `work/` shape.
- `sdd/specs/requirement-ids.txt` and other non-Markdown files are not pinned: the existing ones hold no prose.

## Commands

```shell
scripts/test.sh --project architecture --filter "FullyQualifiedName~Reihitsu.ArchitectureTests.Sdd.WorkFolderPointerTests"
```

## Follow-up candidates

_None._
