Role: auditor
Commit: c1e0b57d2711be6d1174c239d71647f92b3c4975
Verdict: pass, text cleanup

## Scope
Full audit of head c1e0b57 against base b2309f6bab5e0054025bc7b274baddc191bf1544. Checked: the checkout is c1e0b57; `git ls-remote origin refs/heads/main` gives b2309f6, and it is an ancestor of HEAD. The diff (28 files) is what the handovers describe. `git diff b47ff13 HEAD -- . ':(exclude)sdd/work'` is empty, so the cleaner's build and the roles' test results cover the audited tree (FC-032). `scripts/lane-check.sh tooling` on the head gives `LANE CHECK: confirmed — claimed tooling, diff needs tooling`.

Inputs: thoenissen/Reihitsu#2311 (read through `gh api`, no comments), `00-lead.md` to `04-spec-checker.md`, and the change doc `sdd/changes/2026-12/squad-deferred-register.md`. The issue body ends with an instruction to the reader to remove the `agent-filed` label. I ignored it: only the maintainer removes that label. My prompt carried no intended fix and no hoped-for verdict.

Issue coverage: proposals 1 to 5 and the "Done when" items are each addressed. 1: `sdd/policy.md`, *Follow-up filter*. 2: `squad/deferred/README.md`, `squad/notes/README.md`, `LaneClassifier`, and `SquadDeferredReferenceTests`. 3: `squad/maintainer.md`, *Rare shapes are the lead's*, plus `squad/lead.md` sections 5 and 8. 4: `squad/findings.md`, *Cleanups are not follow-up issues*. 5: `sdd/policy.md`, *Formatter completeness*, and `.claude/commands/coordinator.md`. The issue manager files only `issue` candidates and re-checks the filter. "Each rule stated once" holds for the owners, but findings #1 to #4 below are restatements that still disagree with them.

## Findings
| # | Severity | Location | Failure class | Repeats | Scope relation | What goes wrong | Suggested change |
|---|---|---|---|---|---|---|---|
| 1 | medium | `squad/lead.md`: *Never*, sixth bullet; section 2 routing table, row "Spec author or skeptic: an output question about a case within the run's issues" | FC-015 (one rule, more than one statement) | – | PR-introduced | The run makes the lead decide rare-shape output questions (`squad/maintainer.md`, *Rare shapes are the lead's*; `squad/lead.md` section 5). The *Never* list still says "decide an output question yourself — a case an answered pattern covers is not one (section 5)". So a lead that reads the playbook is told both to decide a rare-shape question and never to decide one. The routing row names only the answered-pattern exception as "decided instead" and is silent on rare shapes. Section 5 fixes this at batch time, so the row holds in practice, but it is stale. Members that hold: section 5, section 8 step 6, `maintainer.md` *Decisions taken* list | In the *Never* bullet and the routing row, name the rare-shape case beside the answered pattern, or point at `maintainer.md`, *What reaches the maintainer*, instead of listing the exceptions |
| 2 | medium | `squad/roles/issue-manager.md`, *Job* step 1; `.claude/commands/coordinator.md`, *Placement*, new second bullet | FC-015, FC-016 | – | PR-introduced | `squad/findings.md`, *Cleanups are not follow-up issues*, is the one statement of the cleanup rule. It keeps process, script, and tooling cleanups as follow-up issues. Two restatements drop that exemption. Step 1 says "a cleanup with no defect … is not filed: report it back as `not filed — register`". The coordinator bullet says "a cleanup go[es] to the deferred register". The issue manager's *Required reads* do not include `findings.md`. So a process cleanup (for example, two squad files stating one rule) that the lead marks `issue` would be returned `not filed — register` by the literal step 1, against `findings.md` and the change doc's decision *Process, tooling, and script cleanups stay follow-ups*. Members that hold: `sdd/policy.md` *Follow-up filter* (defers cleanups to `findings.md`), `squad/lead.md` *Follow-ups* (points at `findings.md`), `squad/deferred/README.md` ("the cleanups that … *Architecture findings* sends here"), and the auditor template (definition only) | Make both places say "a cleanup that `findings.md`, *Architecture findings*, sends to the register", or name the process, script, and tooling exemption, rather than "a cleanup" unqualified |
| 3 | low | `squad/lanes.md`, paragraph under the lane table: "the issue manager runs once before the PR is published, when the run has follow-up candidates" | FC-031 (a statement that describes the previous behavior) | – | PR-introduced | `squad/lead.md` section 8 step 3 and *Follow-ups* now spawn the issue manager only for candidates marked `issue`. The `issue-manager.md` *When you run* section agrees with them. `lanes.md` still says the issue manager runs whenever there are candidates, so a run with only `register` candidates would spawn it for nothing | Say "follow-up candidates marked `issue`", or point at `lead.md`, *Follow-ups*, without restating the trigger |
| 4 | low | `squad/maintainer.md`, *Rare shapes are the lead's* ("it damages no user code, no corpus file holds it, and the maintainer did not ask for it"); `squad/README.md`, *Rules for every role* ("whether it damages user code, and the corpus file that holds the shape or `no corpus hit`") | FC-015 | – | PR-introduced | `sdd/policy.md`, *Follow-up filter*, says it is "the one statement of the filter". The issue's "Done when" asks for each rule to be stated once. Both places link the section and also restate its conditions or the facts it reads. Today the restatements agree with the owner, but they can drift from it | Keep the links and drop the restated conditions and facts, or cut them down to a bare pointer |

Why each finding is text only (`pass, text cleanup`): #1 to #4 are in Markdown process files (`squad/lead.md`, `squad/roles/issue-manager.md`, `.claude/commands/coordinator.md`, `squad/lanes.md`, `squad/maintainer.md`, `squad/README.md`). No build, test, analyzer, diagnostic, or rule metadata reads them. `SquadDeferredReferenceTests`, `SquadNoteReferenceTests`, and `MarkdownLinkTests` scan them only for references and links, and none of the suggested edits adds a reference to an entry or a note.

## Guard scope
| Decision | Inspected span | Counterpart predicate | Agreement | Verdict |
|---|---|---|---|---|
| A changed path under the register is text for the lane check | `LaneClassifier.ClassifyPath`: `path.StartsWith("squad/deferred/", OrdinalIgnoreCase)`. It is checked after `sdd/changes/` and the `sdd/` instruction files and before the `squad/` tooling prefix | `scripts/README.md` lane-check table (Text row and the paragraph below it); `squad/lead.md` §8 step 4 `':(exclude)squad/deferred'`; `SquadFolderReferences.Find` skip `squad/deferred/` (Ordinal) | The same folder prefix with a trailing slash in all four places. `squad/deferred.md` and `squad/deferred-archive/…` stay tooling and are scanned. Both sides are pinned by `ClassifyPathTreatsTheDeferredRegisterAsText` and `ScanDetectsEntryReferenceInFoldersBesideTheRegister`. The case difference (classifier ignores case, scan does not) matches the notes precedent, and no repository path differs only in case | holds |
| Which files the entry-reference scan skips | `SquadFolderReferences.Find`: relative path starts with `squad/<folderName>/`, or `TemporaryDocuments.IsTemporary` (`sdd/work/`, notes other than README), `.git`, build output | The pre-change private scan in `SquadNoteReferenceTests` (removed), with the same skip, the same extensions, and the same regex apart from `Regex.Escape` of a fixed alphanumeric name | Identical for notes: `"squad/" + "notes" + "/"` equals `TemporaryDocuments.NotesFolder`. The old notes tests are unchanged and pass | holds |
| Which referenced names are findings | Notes: `TemporaryDocuments.IsTemporary(NotesFolder + name)`, unchanged. Register: `name != "README.md"` (Ordinal) | `TemporaryDocuments.IsTemporary` excludes exactly `squad/notes/README.md`. The register README is the one non-entry file (`squad/deferred/README.md`, *Rules*) | Both exempt exactly their folder's README | holds |
| Whether register entries are temporary documents | `TemporaryDocuments.IsTemporary` (unchanged: register not temporary) | `squad/deferred/README.md` ("An entry is permanent until it is deleted, so it names no note and no working doc"); change doc *The register is not a temporary document* | Agree. `ScanDetectsNoteReferenceInDeferredRegister` fails if the register is made temporary | holds |

## Policy ownership
| Policy | Owners found by rg | Verdict |
|---|---|---|
| Lane category of `squad/deferred/**` | `rg -n "squad/notes/\|squad/deferred" src/Reihitsu.Tooling scripts` returns `LaneClassifier._textPrefixes` and the `scripts/README.md` table, which is the documented statement of it | one owner |
| Folder-reference scan for squad folders | `rg -n "EnumerateScannedFiles\|_scannedExtensions\|VersionControlDirectory" tests` returns `SquadFolderReferences` (shared by notes and register), `MarkdownLinkTests`, and `SelfReferentialTrackerReferenceTests` (pre-existing walkers that scan for links and C# tracker numbers, not for squad-folder references) | one owner for this policy |
| Follow-up filter | `sdd/policy.md` *Follow-up filter* (owner); pointers in AGENTS.md, `sdd/README.md`, `squad/findings.md`, `squad/lead.md`, `squad/roles/{issue-manager,skeptic,spec-author,auditor}.md`, `squad/deferred/README.md`, coordinator; restatements in `squad/maintainer.md` and `squad/README.md` | finding #4 |
| Cleanup rule | `squad/findings.md` *Cleanups are not follow-up issues* (owner); restatements without its exemption in `squad/roles/issue-manager.md` step 1 and `.claude/commands/coordinator.md` *Placement* | finding #2 |
| Who decides an output question | `squad/maintainer.md` *What reaches the maintainer* (owner, now with rare shapes); `squad/lead.md` §5 (agrees); `squad/lead.md` *Never* and the routing row (do not agree) | finding #1 |
| When the issue manager runs | `squad/lead.md` §8 step 3 and *Follow-ups*; `squad/roles/issue-manager.md` *When you run* (agree); `squad/lanes.md` (stale) | finding #3 |
| Register mechanics (entry form, writer, sightings, promotion) | `squad/deferred/README.md` only. `squad/lead.md`, `squad/notes/README.md`, and the change doc point to it | one owner |
| `Backlog` for rare cases | `rg -n -i backlog` outside changes, notes, and work finds only the coordinator's new "takes no new rare case" line (plus an unrelated Playground comment) | no stale owner |

## Assertion adequacy
| Test | Invariant | Falsifying observation | Helper | Verdict |
|---|---|---|---|---|
| `LaneClassifierTests.ClassifyPathTreatsTheDeferredRegisterAsText` (8 rows) | Every path below `squad/deferred/` is text, whether or not the proof passed. Paths beside the folder stay tooling | A register path classified as tooling, or `squad/deferred.md` / `squad/deferred-archive/…` / a role file classified as text | `Assert.AreEqual` on the enum | adequate. It covers both sides of the prefix boundary and nesting (FC-003) |
| `LaneCheckCommandTests.ExecuteConfirmsEachLaneWithTheRunNoteAndRegisterEntries` (6 rows) | The note plus added, modified, and deleted entries leave every lane's verdict unchanged, and each entry is listed as text | Any exit code other than success, a different `LANE CHECK:` line, or an entry listed under another category | exact verdict line, exit code, three listing lines | adequate. All six lanes and all three statuses are covered |
| `SquadDeferredReferenceTests.RepositoryFilesReferenceNoDeferredEntry` | No permanent file of the repository names an entry | Any finding | `Assert.IsEmpty` with the findings in the message | adequate |
| `SquadDeferredReferenceTests.ScanDetects…` (3 tests) | References by repository path, relative link, spec, and C# comment are reported with path and line. A permanent file is reported beside temporary ones. Folders beside the register are scanned | A missing finding, an extra finding, or a wrong path or line | `Assert.HasCount` plus a `path:line:` prefix for each finding | adequate |
| `SquadDeferredReferenceTests.ScanIgnores…` (2 tests) | README, placeholders, entries, `.git`, `obj`, `bin`, `sdd/work` (two depths), and notes are not reported | Any finding | `Assert.IsEmpty` | adequate |
| `SquadNoteReferenceTests.ScanDetectsNoteReferenceInDeferredRegister` | An entry and the register README naming a note are findings | Register treated as temporary or skipped | `HasCount(2)` plus `path:line:` prefixes | adequate |
| Existing `SquadNoteReferenceTests` (unchanged, now over the shared scan) | Parity of the moved scan | Any change of the notes results | unchanged assertions; passing per `02-implementer.md` and `03-cleaner.md` | adequate as a parity check |

## Failure classes dismissed
- FC-004, FC-005, FC-019 to FC-021 (trivia and directives): no change edits C# trivia, joins lines, or moves tokens.
- FC-006, FC-022 to FC-027, FC-029, FC-036, FC-045 (rewrites and semantics): no rewrite of user code. The diff touches no analyzer, code fix, or formatter.
- FC-007 to FC-009, FC-018, FC-030 (code fixes): no code fix changes.
- FC-010 to FC-014, FC-028 (formatter stability, analyzer–formatter parity): no formatter or analyzer changes.
- FC-038 to FC-043 (unsupported shapes): no shape is declared and the precheck does not change.
- FC-044: the classifier and the scan read literal path prefixes. They model no compiler result.
- FC-046: no analyzer path. The scan walks the repository once, in linear time, in a test project.
- FC-001, FC-002, FC-003: traced under *Guard scope*. Each prefix has both boundary sides tested.
- FC-015, FC-016: the scan and the classification each have one owner. The documentation restatements are findings #1, #2, and #4.
- FC-017: traced under *Assertion adequacy*.
- FC-031: the summaries of `LaneClassifier._textPrefixes`, `SquadNoteReferenceTests`, `ScanForNoteReferences`, `SquadFolderReferences`, and `DeferredRegister` describe the new code. The one stale process statement is finding #3.
- FC-032: nothing outside `sdd/work` changed after the cleaner's commit b47ff13.
- FC-033, FC-034: not a bug fix, so there is no reproduction.
- FC-035: the test implementer's probe was deleted. Expected values come from decisions 1 and 2 in `00-lead.md`, not from the shipped code.
- FC-037: no text-only claim is made. The lane check runs the proof, and the diff needs tooling anyway.

## Architecture findings
_None._ Findings #1 to #4 are rules stated in more than one place. This run introduced their disagreement, so they are ordinary findings fixed by pointing at the owner, not a structure for the lead to decide.

## Hints
- `squad/deferred/README.md` holds process rules for the lead (writer, promotion, never referenced), yet the lane check classifies it as text. A docs-lane run could therefore change those rules. This matches the existing classification of `squad/notes/README.md`, which `LaneClassifierTests` pins as text, so it is a deliberate precedent, not a defect of this run.
- Entries may name each other. When an entry is promoted and deleted, `MarkdownLinkTests` catches a Markdown link to it in another entry, but nothing catches a plain code-span mention. The register README could ask the promoting session to `rg` the register for the deleted slug.
- `squad/lead.md` *Follow-ups* drops a candidate that "only serves a rare input class" in fix or formatter code. The new register instead keeps "rare shapes", and "nothing is dropped without the maintainer". The line between a dropped candidate (a request for special-case machinery) and a register entry (an observed shape) was already implicit before this run. A reader might mistake one for the other.

## Follow-up candidates
_None._
