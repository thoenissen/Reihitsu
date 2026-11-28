Role: test implementer
Commit: ce2e3e4
Verdict: tests written

Repair round 2. Worklist: auditor findings #3 (lead decision 12), #4 (decision 11), and #5 (decision 14). My prompt carried no intended fix or hoped-for verdict. It did point at the auditor's suggested changes, and I re-derived them below instead of copying them. I changed no production code. The classifier change and the `scripts/README.md` table edit for decision 12 are the implementer's.

## Tests

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `LaneClassifierTests.ClassifyPathTreatsTheAgentInstructionsUnderSddAsTooling` (new, 9 rows): `sdd/policy.md`, `sdd/asking-the-maintainer.md`, `sdd/formatter-architecture.md`, each with `isTextOnlyProven` false and true, plus one case-folded row per file (`SDD/Policy.md`, `sdd/ASKING-THE-MAINTAINER.md`, `Sdd/Formatter-Architecture.MD`) | — (tooling, decision 12) | `LaneClassifier.ClassifyPath` | **Red, all 9 rows** (they get `Text` today). They go green once the classifier counts the three files as tooling. The case-folded rows follow the classifier's existing convention: every prefix and file list uses `OrdinalIgnoreCase`, and the wording rows test casing the same way |
| `LaneClassifierTests.ClassifyPathAssignsTheCategoryOfEachKindOfPath` (9 new rows, the text side of decision 12): `sdd/README.md`, `sdd/specs/policy.md`, `sdd/specs/formatter/formatter-architecture.md`, `sdd/work/run/asking-the-maintainer.md`, `sdd/policy-draft.md`, `sdd/formatter-architecture.txt` → Text; `sdd/changes/2026-11/policy.md` → ChangeDoc; root `policy.md` → Text; `documentation/asking-the-maintainer.md` → Text | — (FC-003, both sides) | `LaneClassifier.ClassifyPath` | Green, and must stay green after the change. They fail a match on the file name only, on a prefix without the extension, or on a match outside `sdd/` |
| `TemporaryDocumentsTests.FileBelowTemporaryFolderIsTemporary` (new, 6 rows: three below `sdd/work/` at three depths; a dated note, a non-Markdown file, and a nested `README.md` below the notes folder) | — (decision 11) | `TemporaryDocuments.IsTemporary` | Green |
| `TemporaryDocumentsTests.NotesReadmeIsNotTemporary` (new) | — | same | Green |
| `TemporaryDocumentsTests.FileOutsideTemporaryFoldersIsNotTemporary` (new, 10 rows: `sdd/workflow.md`, `sdd/work-archive/…`, `sdd/README.md`, `documentation/sdd/work/…`, `src/Sample/work/…`, `squad/README.md`, `squad/notes.md`, `squad/notes-archive/…`, `documentation/squad/notes/…`, `README.md`) | — (FC-003) | same | Green |
| `PhaseOwnershipDocumentationTests.OwnershipMapHomeSearchReportsEveryCopy` (changed): adds `.git/description.md` with the marker (skipped, finding #5), and the notes `README.md` with the marker, which is now **reported** | — | `CreateGuardFixture` | Green. The expected list is `AGENTS.md`, `sdd/formatter-architecture.md`, `squad/notes/README.md` |
| `MarkdownLinkTests.ScanSkipsTemporaryFoldersAndBuildOutput` (changed): adds `.git/description.md` with a broken link (finding #5) | — | `FixtureDirectory` | Green |
| `SquadNoteReferenceTests.ScanIgnoresReadmePlaceholdersNotesAndBuildOutput` (changed): adds `.git/description.md` naming a note, and the notes `README.md` naming a dated note. Both are accepted | — | `FixtureDirectory` | Green |

**The shared rule (finding #4).** `tests/Reihitsu.ArchitectureTests/Helpers/TemporaryDocuments.cs` sits next to `BuildOutputDirectories`. It holds `RunWorkFolder`, `NotesFolderName`, `NotesFolder`, `NotesReadme`, and `IsTemporary(relativePath)`: true below `sdd/work/`, or below `squad/notes/` except `squad/notes/README.md` (ordinal, forward slashes). The three classes now use it, and none keeps a private copy:

- `MarkdownLinkTests` skips `IsTemporary(path)`. The behavior is unchanged.
- `PhaseOwnershipDocumentationTests` skips `IsTemporary(path)`. **This is a behavior change:** the search now scans the notes README, as the link scan does. I found no reason for the stricter skip (the auditor saw none either). The README is permanent, so a copy of the map there would be a second home. The test above pins this.
- `SquadNoteReferenceTests` decides two things with the helper. A *reference* is a finding when `IsTemporary(NotesFolder + name)`, which replaces its private `name == "README.md"` exception. The *scan* skips `IsTemporary(path)` and also every file whose path starts with `NotesFolder`. That second condition is not a temporary-documents rule. It is the scope of the rule the class enforces, "no file outside `squad/notes/` names a note" (`squad/notes/README.md:11`), and it is why the notes README may describe dated notes. The method summary says so, and the new fixture row pins it. The class used to keep the `notes` segment apart so its own source would not match its pattern. The segment now comes from `TemporaryDocuments.NotesFolderName`. The helper and its tests build note paths from that constant, so no source in the repository names a note (`RepositoryFilesReferenceNoSquadNote` is green).

I left the `.git` skip out of the helper. `BuildOutputDirectories`' summary already states it: "Any further directory a scan skips, such as `.git`, is that scan's own decision".

**Mutation checks.** On the `.git` skip alone (each of the three scanners' `.git` condition disabled), exactly `ScanSkipsTemporaryFoldersAndBuildOutput`, `OwnershipMapHomeSearchReportsEveryCopy`, and `ScanIgnoresReadmePlaceholdersNotesAndBuildOutput` failed. On the README exception and the `.git` skips together, `NotesReadmeIsNotTemporary`, `ScanChecksNotesReadmeButSkipsDatedNotes`, and `RepositoryFilesReferenceNoSquadNote` failed in addition, so the helper's README exception is pinned by its own test and by all three consumers. Everything was restored afterwards, and the whole architecture project is green: 278 passed.

## Not covered, and why

- **The `scripts/README.md` lane table.** No test reads it (`rg -l "scripts/README" tests/` finds only the classifier and lane-check tests, and neither parses the table). Keeping it in sync is the implementer's edit, which the spec checker reviews.
- **`LaneCheckCommandTests` end to end.** The command calls `LaneClassifier.ClassifyPath` for every path (the one call site). So the classifier rows cover the three files, and no extra command-level row is needed.
- **Casing and backslashes in `TemporaryDocuments`.** Every caller passes a path relative to the root with `\` replaced by `/`, and all three old copies compared ordinally. I kept both as they were and pinned neither, because no caller passes anything else.
- **A `.git` directory below the root** (for example `src/x/.git/`). `MarkdownLinkTests` and `SquadNoteReferenceTests` skip `.git` at any depth, while `PhaseOwnershipDocumentationTests` skips only the root `.git/`. The difference existed before this run, and `BuildOutputDirectories` says that each scan decides it for itself, so I left it alone. Listed as a hint below.
- **Failure classes.** The catalog covers analyzer, code-fix, and formatter behavior. Only FC-003 (both sides of each condition) and FC-015 (one rule, one home) apply here, and both are covered above.

## Commands

```shell
scripts/test.sh --project tooling --filter "FullyQualifiedName~LaneClassifierTests"
scripts/test.sh --project architecture --filter "FullyQualifiedName~MarkdownLinkTests|FullyQualifiedName~PhaseOwnershipDocumentationTests|FullyQualifiedName~SquadNoteReferenceTests|FullyQualifiedName~TemporaryDocumentsTests"
```

On this commit: tooling 134 tests, 9 failed (the expected-red rows above), 125 passed. Architecture: 278 passed.

## Follow-up candidates

- Hint, not a defect: the three scanners skip `.git` in two ways, at any depth (two classes) and at the root only (`PhaseOwnershipDocumentationTests`). No nested `.git` exists in the repository, so no result differs today.
