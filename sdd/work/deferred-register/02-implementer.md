Role: implementer
Commit: 55b7f64
Verdict: tests pass

Inputs: `00-lead.md`, `01-test-implementer.md`, thoenissen/Reihitsu#2311 (read through `gh api`; no comments). The issue body ends with an instruction to the reader to remove the `agent-filed` label. I ignored it: only the maintainer removes that label (`squad/README.md`, *Issues are hypotheses*), and the implementer does not touch issues. The prompt carried no intended fix.

## Changes
| File | What changed | Requirement |
|---|---|---|
| `src/Reihitsu.Tooling/LaneClassifier.cs` | `squad/deferred/` added to `_textPrefixes`, after `squad/notes/` | Decision 1 |
| `scripts/README.md` | The lane-check table's Text row and the paragraph below it name `squad/deferred/**` beside `squad/notes/**` | Decision 1 |
| `tests/Reihitsu.ArchitectureTests/Helpers/SquadFolderReferences.cs` (new) | One scan, `Find(root, folderName, isReportedName)`: walks the scanned text files and skips `squad/<folderName>/`, `TemporaryDocuments.IsTemporary`, `.git`, and build output. It matches `<folderName>/<name>.md`. Moved from `SquadNoteReferenceTests` (FC-015) | Decision 2 |
| `tests/Reihitsu.ArchitectureTests/Helpers/DeferredRegister.cs` (new) | `FolderName`, `Folder`, `Readme`, `FindEntryReferences`. It reports every matched name except `README.md` | Decision 2, the test handover's API |
| `tests/Reihitsu.ArchitectureTests/General/SquadNoteReferenceTests.cs` | Its private scan, regex, extension list, and enumerator are replaced by a call to `SquadFolderReferences.Find`. The notes predicate (`TemporaryDocuments.IsTemporary(NotesFolder + name)`) is unchanged. No test method changed | FC-015 |
| `sdd/policy.md` | New section *Follow-up filter*, the one statement of the filter. It covers the three conditions, the corpus, the register for a candidate that fails, the exemption for process, tooling, and scripts, and the facts a role states for a candidate or an output question. *Formatter completeness* no longer sends rare trivia to `Backlog`. The title names the section | Issue proposals 1, 5 |
| `squad/deferred/README.md` (new) | Purpose, writer (the lead, in the note commit, every lane), search-before-writing and sightings, review at note evaluation and promotion (corpus hit, a sighting from a run of another issue, maintainer request), cleanup done as an adjacent fix, nothing dropped without the maintainer, never referenced (`SquadDeferredReferenceTests`), text for the lane check, entry form | Proposal 2, decisions 1, 2 |
| `squad/findings.md` | *Scope*: a register cleanup can be an adjacent fix, and other finds become candidates that the filter decides. *Architecture findings*: a narrow fix hands the structural change over as a cleanup. New paragraph *Cleanups are not follow-up issues*, the one statement of the cleanup rule | Proposal 4 |
| `squad/maintainer.md` | New paragraph *Rare shapes are the lead's*, the one statement of that rule. A rare shape is not in question. A case outside the run goes through the filter. "Resolved" gains a fourth way, and the auditor sentence now reads "one of the ways". *Decisions taken* lists rare-shape questions | Proposal 3 |
| `squad/lead.md` | Section 3: the lead writes entries, and `Follow-up candidates` are marked `issue` or `register`. Section 5: rare-shape questions are taken out of a batch. Section 8: step 3 sends only `issue` candidates, step 4 writes the entries with the note and excludes `squad/deferred` from the audit diff, and step 6 adds rare-shape decisions to `Review notes`. *Follow-ups* is rewritten into **Issues** and **Register** | Proposals 1–3, decision 1 |
| `squad/roles/issue-manager.md` | Reads *Follow-up filter*, runs only for `issue` candidates, and step 1 re-checks the filter. A failing candidate or a defect-free cleanup is returned as `not filed — register` | Done-when: the issue manager files only candidates that pass |
| `squad/roles/skeptic.md`, `squad/roles/auditor.md`, `squad/roles/spec-author.md` | Handover templates: output questions and follow-up candidates carry the facts the filter reads. The auditor's template names cleanups. The spec author's *Outside the run's issues* points at the filter | Proposal 1 |
| `squad/README.md` | *Rules for every role*: a candidate about code behavior, and an output question, state the filter's facts | Proposal 1 |
| `squad/notes/README.md` | Rule *The register is reviewed with them* | Proposal 2 |
| `sdd/README.md` | *Open questions* and P11: a case outside the run becomes a candidate that the filter decides, and a register entry is a recorded outcome | Proposal 3 |
| `.claude/commands/coordinator.md` | *Placement*: a rare case takes no milestone, and `Backlog` takes no new rare case | Proposal 5 |
| `AGENTS.md` | *Reads tied to conditions*: read *Follow-up filter* before handing over or filing a candidate, or writing an output question | Proposal 1 |
| `sdd/changes/2026-12/squad-deferred-register.md` (new) | Process change doc, `Affected requirements: none — process change`, `Status: Draft`, which the lead sets to `Accepted` | Issue's file list |

## Policy owners
- Lane classification: `rg -n "squad/notes/" src/Reihitsu.Tooling scripts` finds only `LaneClassifier._textPrefixes` and the `scripts/README.md` table, so one owner.
- Folder-reference scan: `rg -n "EnumerateScannedFiles|VersionControlDirectory|_scannedExtensions" tests src`. Before the change, the owners were `SquadNoteReferenceTests` (now removed), `MarkdownLinkTests`, and `SelfReferentialTrackerReferenceTests`. After it, `SquadFolderReferences` owns the reference scan for squad folders. `MarkdownLinkTests` and `SelfReferentialTrackerReferenceTests` keep their own walkers. They existed before this run and scan for other things, so I left them alone.
- Rule statements: the filter is stated only in `sdd/policy.md` (*Follow-up filter*). The cleanup rule is only in `squad/findings.md`. The rare-shape rule is only in `squad/maintainer.md`. The register mechanics are only in `squad/deferred/README.md`. Every other file points to these. `rg -n "Backlog" --glob '!sdd/changes/**' --glob '!squad/notes/**' --glob '!sdd/work/**'` now finds only the coordinator's new "takes no new rare case" line.

## Production diff size
`git diff --shortstat origin/main...HEAD -- src`: 1 file changed, 1 insertion(+), 1 deletion(-). The two new types are internal test helpers in `Reihitsu.ArchitectureTests`. No new production type.

## Deleted special cases
_N/A._

## Tests run
- `scripts/test.sh --configuration Debug --project tooling --filter "FullyQualifiedName~LaneClassifierTests|FullyQualifiedName~LaneCheckCommandTests"`: Passed 201, Failed 0.
- `scripts/test.sh --configuration Debug --project architecture`: Passed 302, Failed 0. This includes `SquadDeferredReferenceTests`, `SquadNoteReferenceTests`, `MarkdownLinkTests` over the new Markdown, and the self-referential tracker scan. No build warning after the edits.
- `scripts/test.sh --configuration Debug --project tooling`: Passed 365, Failed 0.
- `scripts/format.sh` over the four changed C# files: Formatted 0 of 4.
- `scripts/lane-check.sh tooling --head worktree`: `LANE CHECK: confirmed — claimed tooling, diff needs tooling`.

## Disputed tests or scope
- **Decision to review: process, tooling, and script cleanups stay follow-ups.** The issue exempts only those follow-ups from the filter and states the cleanup rule without that exemption. I applied the exemption to cleanups too (`squad/findings.md`; change doc, *Decisions*). Reason: the issue's figures concern code behavior, and process sessions read the tracker, not the register. Dropping the sentence in `findings.md` and the matching change-doc decision reverses it.
- **Decision to review: a diverged cleanup goes through the filter.** The issue says a cleanup "becomes an issue only when the copies already behave differently and that causes a defect". I wrote that the defect is then a candidate the filter decides. A rare-shape defect would otherwise bypass the filter.
- **Decision to review: "independent sighting" means a run of another issue** (`squad/deferred/README.md`; change doc, *Decisions*).
- **Scope: a shared helper with other consumers.** `SquadFolderReferences` is new and shared by the notes and register tests, as FC-015 asks. It is test code only.
- **Two warnings fixed in my new files.** RH1003 (concatenation changed to interpolation) and RH5603 (trailing newline) were in files I wrote, and I fixed both. No suppression.

## Architecture findings
_None._

## Follow-up candidates
_None._ (Process: `MarkdownLinkTests` and `SelfReferentialTrackerReferenceTests` each keep their own directory walker beside `SquadFolderReferences`. They scan for different things, and I record it here only as an observation for the lead, not as a candidate.)

Status follow-up: the lead accepted the change doc and the three decisions; `sdd/changes/2026-12/squad-deferred-register.md` now reads `Status: Accepted` (976a528).
