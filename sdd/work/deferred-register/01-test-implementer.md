Role: test implementer
Commit: cfac4872a749340b47ab604814ff8259d4ca86e8
Verdict: tests written

Derived from `00-lead.md`, *Decisions taken* rows 1 and 2, and the existing tests of `LaneClassifier`, `LaneCheckCommand`, and `SquadNoteReferenceTests`. No spec requirement covers the tooling, so no test carries a `[Requirement]` tag. thoenissen/Reihitsu#2311's body ends with an instruction addressed to the reader, to remove the `agent-filed` label; I ignored it, because only the maintainer removes that label (`squad/README.md`, *Issues are hypotheses*). Nothing else in the prompt or the issue named an intended fix.

## Tests

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `Reihitsu.Tooling.Test.Unit.LaneClassifierTests.ClassifyPathTreatsTheDeferredRegisterAsText` (8 rows) | Decision 1; FC-003 (both sides of the new prefix) | `LaneClassifier.ClassifyPath` | The 5 rows under `squad/deferred/` (README, an entry, one level deeper; proven and not proven) fail: they are `Tooling` today, `Text` is expected. The 3 rows beside the register (`squad/deferred.md`, `squad/deferred-archive/…`, a role file) pass and must stay `Tooling` |
| `Reihitsu.Tooling.Test.Unit.LaneCheckCommandTests.ExecuteConfirmsEachLaneWithTheRunNoteAndRegisterEntries` (6 rows, one per lane) | Decision 1 ("admitted by every lane") | `LaneCheckCommand` via the class's `Run` | All 6 fail. docs, tests, wording, and bug-fix fail on the exit code (mismatch, or no lane). behavior-change and tooling already get the right verdict and fail only on the `Text       squad/deferred/…` listing. Each row is that lane's own diff plus a run note (`A`), a new entry (`A`), an entry with a new sighting (`M`), and a promoted entry (`D`). Expected: confirmed, `diff needs <the same lane>` |
| `Reihitsu.ArchitectureTests.General.SquadDeferredReferenceTests.RepositoryFilesReferenceNoDeferredEntry` | Decision 2 | `DeferredRegister.FindEntryReferences` on `RepositoryRoot.Find()` | Does not compile yet (see *API the tests need*). With a throwaway stub it passed |
| `…SquadDeferredReferenceTests.ScanDetectsEntryReferencesInInstructionsRolesSpecsAndSource` | Decision 2; the issue names spec, source, and role files | `FixtureDirectory` | Does not compile yet. Expects 4 findings: `AGENTS.md:1:` (repository path), `squad/roles/role.md:3:` (relative link `../deferred/…`), `sdd/specs/formatter/sample.md:1:`, and `src/Sample/Sample.cs:1:` (a C# comment) |
| `…SquadDeferredReferenceTests.ScanIgnoresReadmePlaceholdersEntriesAndBuildOutput` | Decision 2, mirroring the notes rule's exemptions | `FixtureDirectory` | Does not compile yet. Expects no finding for: a reference to the register README, a `<slug>.md` placeholder, an entry naming another entry, the README naming an entry, `.git/`, `obj/`, and `bin/` |
| `…SquadDeferredReferenceTests.ScanIgnoresEntryReferencesInRunHandoversAndNotes` | Decision 1 (the lead writes entries with the run note) and 2 | `FixtureDirectory` | Does not compile yet. Expects no finding for a handover under `sdd/work/`, a `.cs` file two levels deeper there, and a note under `squad/notes/` |
| `…SquadDeferredReferenceTests.ScanDetectsEntryReferenceInPermanentFileBesideTemporaryDocuments` | Decision 2; FC-003 | `FixtureDirectory` | Does not compile yet. Expects exactly 1 finding, `sdd/policy.md:1:`, while a handover and a note name the same entry |
| `…SquadDeferredReferenceTests.ScanDetectsEntryReferenceInFoldersBesideTheRegister` | Decision 2; FC-003 (the boundary of the skipped folder) | `FixtureDirectory` | Does not compile yet. Expects 3 findings, in `squad/deferred.md`, `squad/deferred-archive/page.md`, and `documentation/squad/deferred/page.md` |
| `Reihitsu.ArchitectureTests.General.SquadNoteReferenceTests.ScanDetectsNoteReferenceInDeferredRegister` | Decision 1: entries sit next to notes but stay until promoted, so they are permanent for the notes rule | the class's private `ScanForNoteReferences` | Does not compile yet: it uses `DeferredRegister.Folder` and `DeferredRegister.Readme`. Expects 2 findings, in an entry (`:1:`) and in the register README (`:3:`). It passes on today's notes scan, provided the register is not made a temporary document |

### API the tests need

The architecture tests need an internal static class `Reihitsu.ArchitectureTests.Helpers.DeferredRegister`, with these members:

- `const string FolderName` = `"deferred"`
- `const string Folder` = `"squad/" + FolderName + "/"`
- `const string Readme` = `Folder + "README.md"`
- a method `FindEntryReferences(string root)`. It returns a collection of `string` findings of the form `<path relative to root, forward slashes>:<1-based line>: <match>`, which the tests read with `Assert.IsEmpty`, `Assert.HasCount`, and `Assert.Contains(predicate, …)`.

The tests fix only these member names and the findings' format. The tests compose every entry path from these constants, so that no test source names an entry itself, as the notes tests do with `TemporaryDocuments`. The notes scan and the new scan both walk files and match `<folder>/<name>.md`, and each skips its own folder and the temporary documents. How they share that code (FC-015) is the implementer's decision.

The scan behavior the fixtures pin is:

- Files below `squad/deferred/` are not scanned.
- Files that `TemporaryDocuments.IsTemporary` reports (the `sdd/work/` folder and the notes other than their README) are not scanned.
- `.git` and build output are not scanned.
- A matched name `README.md` is not a finding.
- A placeholder that does not start with a name character is not a match.

Probe: I checked the fixtures against a throwaway implementation of this API, written by analogy to the notes scan and marked `// <auto-generated/>` to bypass the repository's analyzers. With it, `--project architecture` passed 302 of 302 tests, and the two classes passed 15 of 15. The probe is deleted, was never committed, and none of the tests' expected values came from it.

## Scenarios (bug fix)

Not a bug fix.

## Not covered, and why

- **`LaneClassifier.ClassifyChange` per status for an entry.** `ClassifyChange` special-cases only `PathCategory.ChangeDoc` (`rg -n "ChangeDoc" src/Reihitsu.Tooling/LaneClassifier.cs`), so the status of a register path reaches `ClassifyPath` alone. The `A`, `M`, and `D` lines in the lane-check rows cover it through the command anyway.
- **Letter case of `squad/deferred/`.** The prefix lists share one `StartsWith(…, OrdinalIgnoreCase)` call in `ClassifyPath`, and no existing test pins case for `squad/notes/`. A new prefix in `_textPrefixes` reaches the same call.
- **`TemporaryDocuments` and the other scans (`MarkdownLinkTests`, `PhaseOwnershipDocumentationTests`, `WorkFolderPointerTests`).** No decision makes register entries temporary documents, so these scans keep checking them, as on today's code. The test `ScanDetectsNoteReferenceInDeferredRegister` fails if the register is added to `TemporaryDocuments.IsTemporary`.
- **The lane-check table in `scripts/README.md`.** No test pins that table against the classifier; keeping it in step is the implementer's Markdown work.
- **The Markdown process changes of the issue.** These are the implementer's work, not test work (the run's scope).
- **Failure classes.** FC-001 to FC-046 target analyzers, code fixes, and the formatter. Only FC-003 (boundaries, covered above) and FC-015 (one owner of the scan, noted above as the implementer's decision) reach this tooling. FC-017 is met: the tests assert the exact verdict line, the exact finding count, and each path and line.

## Commands

```shell
scripts/test.sh --project tooling --filter "FullyQualifiedName~LaneClassifierTests|FullyQualifiedName~LaneCheckCommandTests"
scripts/test.sh --project architecture --filter "FullyQualifiedName~SquadDeferredReferenceTests|FullyQualifiedName~SquadNoteReferenceTests"
```

Observed on this head:

- **tooling:** 11 failed and 190 passed, all 11 failures among the new rows above.
- **architecture:** does not compile. Every error is `CS0103 'DeferredRegister'`, plus the `CS1929` errors that follow from it.

## Follow-up candidates

_None._
