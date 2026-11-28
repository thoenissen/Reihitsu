Role: test implementer
Commit: cbb63cc (base of this repair; the commit adding this handover holds the test change)
Verdict: tests written

Repair round 1, lead decision 10. My prompt carried no intended fix, suspected cause, or hoped-for verdict beyond the routed finding; the link itself is left for the implementer.

## Tests

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `MarkdownLinkTests.EveryRelativeMarkdownLinkResolves` (scanner changed: `squad/notes/README.md` is scanned, every other file under `squad/notes/` stays skipped) | — (tooling) | `ScanForBrokenLinks` | Red, for exactly one link: `squad/notes/README.md:47: ../README.md#escalations`. Green once the link points at `../maintainer.md#escalations` |
| `MarkdownLinkTests.ScanChecksNotesReadmeButSkipsDatedNotes` (new; the README side of the condition, with a dated note holding the same broken link beside it) | — | `FixtureDirectory` | Green: one finding, `squad/notes/README.md:3: ../README.md#escalations`; the dated note is not reported |
| `MarkdownLinkTests.ScanAcceptsNotesReadmeWithResolvingLinks` (new; the README is accepted when its link resolves) | — | `FixtureDirectory` | Green |
| `MarkdownLinkTests.ScanSkipsTemporaryFoldersAndBuildOutput` (unchanged; the dated-note side: `squad/notes/2026-01-01-run.md` is skipped) | — | `FixtureDirectory` | Green |

The scanner change is one constant, `NotesReadme = NotesFolder + "README.md"`, and the skip condition now reads: under `sdd/work/`, or under `squad/notes/` and not `NotesReadme`. This matches the exclusion `SquadNoteReferenceTests` already makes for the same README. The class summary and the skip test's summary now say "dated notes".

**Mutation check.** With the README exception removed from the condition (old behavior), `ScanChecksNotesReadmeButSkipsDatedNotes` failed and the other 11 tests passed, `EveryRelativeMarkdownLinkResolves` included. So the new test is what catches a scanner that skips the README again. A scanner that skipped nothing under `squad/notes/` would report the dated note too, and both `ScanChecksNotesReadmeButSkipsDatedNotes` (count 2) and `ScanSkipsTemporaryFoldersAndBuildOutput` would fail.

## Not covered, and why

- **Other permanent files in `squad/notes/`.** There are none today; `ls squad/notes | grep -v '^20'` lists only `README.md`. A new permanent file there would be skipped until it is named, as `SquadNoteReferenceTests` also handles it.
- **Failure classes.** The catalog covers analyzer, code-fix, and formatter behavior, and this change touches none of it.

## Commands

```shell
scripts/test.sh --project architecture --filter "FullyQualifiedName~MarkdownLinkTests"
```

On this commit: 12 tests, 1 failed (`EveryRelativeMarkdownLinkResolves`, the expected-red link above), 11 passed.

## Follow-up candidates

_None._
