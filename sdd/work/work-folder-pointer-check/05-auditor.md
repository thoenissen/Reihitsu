Role: auditor
Commit: bba9b0ef8a1ff757f68624ab7f673b785125649a
Verdict: findings

Inputs: issue thoenissen/Reihitsu#2219 (read through `gh api`), `00-lead.md`, handovers 01–04, `git diff origin/main...HEAD`. The prompt carried no intended fix, suspected cause, or hoped-for verdict.

## Scope

Full audit. Head `bba9b0ef8a1ff757f68624ab7f673b785125649a` (checked out, clean tree); base `origin/main` = `dbf08c71f75c8418acc686c137f6ae847965a19b`, an ancestor of the head (merged). The diff is what handovers 01–04 describe: `tests/Reihitsu.ArchitectureTests/Sdd/WorkFolderPointer.cs`, `tests/Reihitsu.ArchitectureTests/Sdd/WorkFolderPointerTests.cs`, `sdd/README.md`, and this run's `sdd/work/` folder. `scripts/lane-check.sh tooling`: "confirmed — claimed tooling, diff needs only tests" (a claim wider than the diff is allowed, `squad/lanes.md`). No production path, no visible surface (`squad/maintainer.md`): check 10 has nothing to decide.

Issue goals (`agent-filed`, proposals) against the tree: both forms are flagged in `sdd/changes/**` and `sdd/specs/**` (every file there is Markdown except `sdd/specs/requirement-ids.txt`, which holds IDs only); each finding names file and line in the failure message; general descriptions pass — a mirror of both patterns over the merged head's `sdd/changes` and `sdd/specs` finds no hit, including every working-folder sentence of `sdd/changes/2026-10/introduce-sdd.md`; `sdd/README.md` states the rule under *Temporary working docs* and the check under *Checks*. Every offender that thoenissen/Reihitsu#2215 removed (`git show 9fd45a3`: four `sdd/work/<concrete-run>/…` paths and `(handover 05, output question 1)`) is matched by the patterns.

## Findings
| # | Severity | Location | Failure class | Repeats | Scope relation | What goes wrong | Suggested change |
|---|---|---|---|---|---|---|---|
| 1 | medium | `tests/Reihitsu.ArchitectureTests/Sdd/WorkFolderPointerTests.cs:38` (`_workFolderPathPattern`) | FC-015 | – | PR-introduced | The location of the runs' working folder has an owner, `TemporaryDocuments.RunWorkFolder` ("The folder of the squad runs' working docs", `tests/Reihitsu.ArchitectureTests/Helpers/TemporaryDocuments.cs:37`), which every other scan of the project that knows the folder goes through; the sibling content scan `SquadNoteReferenceTests` builds its pattern from `TemporaryDocuments.NotesFolderName`. The new pattern hard-codes `sdd/` and `work/` as regex literals instead. If the folder moves, `TemporaryDocuments` and its tests follow and this check keeps passing while it no longer matches any pointer to the new folder — it fails silent, not loud. The implementer's *Policy owners* note justifies not reusing `TemporaryDocuments` for file selection only, not for the pattern's folder text, and proves no parity | Build both alternatives of the path pattern from the owner, as `SquadNoteReferenceTests` does: the repository-path alternative from `TemporaryDocuments.RunWorkFolder` (escaped), and the relative `../` alternative from a folder-name constant of `TemporaryDocuments` (for example a `RunWorkFolderName` that `RunWorkFolder` is composed of, like `NotesFolderName`/`NotesFolder`) |

## Guard scope
| Decision | Inspected span | Counterpart predicate | Agreement | Verdict |
|---|---|---|---|---|
| A repository path points into a concrete run folder | One line; `sdd/` not preceded by `[A-Za-z0-9_-]`, then `work/`, then a name starting with `[A-Za-z0-9]` and optional `/segment`s, trailing `.` excluded | `TemporaryDocuments.IsTemporary` (`StartsWith("sdd/work/")` on file paths) | Agree on the boundary: both exclude `sdd/workflow.md` and `sdd/work-archive/…` (pinned in `TemporaryDocumentsTests` DataRows and in `ScanAcceptsWorkPathsOutsideRunWorkFolder`); `sdd/work/` alone and `sdd/work/<slug>/…` pass. Probed: `https://github.com/…/blob/<branch>/sdd/work/run/04.md`, `/sdd/work/run/`, `sdd/work/2219/`, `sdd/work/run/04-skeptic.md#section`, `sdd/work/run.` are flagged; `sdd/work/{slug}/`, `sdd/work/.hidden` pass | holds; owner duplicated, finding #1 |
| A relative link target points into a run folder | One line; a `../` chain not preceded by `[A-Za-z0-9_./-]`, then `work/<name>` | `MarkdownLinkTests` resolves inline link targets, but decides only whether they exist — a different decision; it would fail a link into a deleted run folder only after the deletion | No shared decision; shape match accepted by the lead (Decision 4). Probed: `../work/run/a.md`, `../../work/…`, `../../../work/…`, `<../../work/run/a b.md>` (partial match, still flagged on its line) flagged; `./../../work/run/a.md` and `sdd/changes/../work/run/a.md` pass (see *Hints*) | holds |
| A handover is named by its number | One line, case-insensitive; `handover`/`handovers` not preceded by `[A-Za-z0-9_-]`, spaces or tabs, digits not followed by `[A-Za-z0-9_]` | none (no other owner, `rg` below) | — . Probed: `handover 05`, `HANDOVERS 12`, `handover\t05`, `handover 05-skeptic`, `handover 5's` flagged; `handover-05`, `handover_05`, `handover <nn>`, `handover of 2` pass; `handover #5`, `handover no. 5`, `handover (05)`, `handover` + NBSP + `05` pass (see *Hints*) | holds for the issue's form |
| Which files are scanned | `*.md` below exactly `<root>/sdd/changes` and `<root>/sdd/specs`, recursive; missing folder skipped | Lane-check classification of change docs (`sdd/changes/**`), `RequirementCoverageTests`/`SpecStructureTests` reading `sdd/specs` | Agree; the only non-Markdown file in either folder is `sdd/specs/requirement-ids.txt` (IDs, no prose) | holds |

## Policy ownership
| Policy | Owners found by rg | Verdict |
|---|---|---|
| Location of the runs' working folder (`sdd/work/`) | `rg -n -i 'sdd/work' tests scripts .github src --glob '*.cs' …`: `Helpers/TemporaryDocuments.cs:37` (`RunWorkFolder`, used by `SquadNoteReferenceTests`, `MarkdownLinkTests`, `PhaseOwnershipDocumentationTests` through `IsTemporary`); `Reihitsu.SelfHosting.Test/Repository/WorkingDocumentsTests.cs` (its own folder literal, pre-existing, outside this project); new: the literal inside `WorkFolderPointerTests._workFolderPathPattern` | Finding #1 |
| Which content counts as a pointer into a run folder / a handover by number | `rg -n -i 'sdd/work\|handovers?\b'` over `tests`, `scripts`, `.github`, `src`: no other content scan; `squad/roles/issue-manager.md:31` states the same idea for issue text, a different surface | one owner |
| The rule statement | `sdd/README.md:150` (*Temporary working docs*) and its description of the check at `sdd/README.md:179–184`; `rg` over `squad`, `sdd`, `AGENTS.md`, `.claude` finds no other statement for change docs and specs | one statement; the *Checks* paragraph describes the check and links the rule |

## Assertion adequacy
| Test | Invariant | Falsifying observation | Helper | Verdict |
|---|---|---|---|---|
| `RepositoryChangeDocsAndSpecsHoldNoWorkFolderPointers` | The repository's change docs and specs hold no pointer | Any finding; the message lists `file:line: text` | `RepositoryRoot.Find`, `Assert.IsEmpty` | adequate |
| `ScanDetectsWorkFolderFilePathInChangeDoc` | A concrete file path is reported with file, line, text | Count ≠ 1 or any field differs | `FixtureDirectory` | adequate |
| `ScanDetectsWorkFolderPathInSpecs` | A run folder with and without trailing slash, top-level and nested spec | Count ≠ 2; file/line differ; text of the first differs | `FixtureDirectory` | adequate (second text unpinned by design; file and line are the guarantee) |
| `ScanDetectsRelativeLinkIntoWorkFolder` | The relative link form is reported with its raw target | Count, file, line, or text differ | `FixtureDirectory` | adequate |
| `ScanDetectsHandoverByNumber` / `ScanDetectsHandoverByNumberInSpec` | Two-digit, one-digit, capitalized, plural forms, in change docs and specs | Count or file/line/text differ | `FixtureDirectory` | adequate |
| `ScanReportsEveryPointerOfAFile` | Every match is reported, two on one line | Count ≠ 3 or a match missing | `FixtureDirectory` | adequate |
| `ScanReportsLineOfPointerInCrlfFile` | CRLF lines are counted and `\r` is not in the text (FC-033) | Wrong line or text carrying `\r` | `FixtureDirectory` (writes bytes as given, UTF-8 without BOM) | adequate |
| `ScanAcceptsGeneralDescriptionsOfWorkFolder` / `ScanAcceptsHandoverWithoutNumber` / `ScanAcceptsWorkPathsOutsideRunWorkFolder` | The passing side of each boundary (FC-003), from the forms the repository writes | Any finding | `FixtureDirectory`, `Assert.IsEmpty` | adequate; green against an empty stub, constrained by the detection tests above |
| `ScanIgnoresFilesOutsideChangeDocsAndSpecs` / `ScanDetectsChangeDocPointerBesideIgnoredFiles` | Only `sdd/changes` and `sdd/specs` are read | A finding from `sdd/README.md`, `sdd/work/…`, `squad/…`, `AGENTS.md`; count ≠ 1 beside them | `FixtureDirectory` | adequate as a pair |

## Failure classes dismissed

- FC-001, FC-002 — traced above under *Guard scope*: each pattern's span is one line and its qualifiers ("concrete run", "by number") are explicit conditions (name must start with `[A-Za-z0-9]`; digits required after the word).
- FC-003 — both sides of each boundary are tested (detection and acceptance tests); the `../`-alternative's lookbehind has no passing-side test, recorded as a hint, since no shape it excludes is written in the repository.
- FC-004, FC-005, FC-019–FC-021 — no edit of tokens, trivia, or gaps; the change is a text scan of Markdown.
- FC-006, FC-022–FC-029, FC-036, FC-045 — no rewrite, no Roslyn semantics, no formatter.
- FC-007–FC-009, FC-018, FC-030, FC-043 — no code fix.
- FC-010–FC-014 — no formatter phase or analyzer.
- FC-016 — the sibling shapes of the issue's two forms are enumerated under *Guard scope*; the misses are shapes no change doc or spec has written (hint).
- FC-017 — every test's assertion matches its guarantee (table above).
- FC-031 — the new method's and fields' summaries describe the code; `WorkFolderPointer`'s parameter docs match the record.
- FC-032 — no compiled change on which earlier results depend; the cleaner's build and the implementer's 295-test architecture run were on 5c5d6a3/7a8bdc5, and the merge of `origin/main` changed no file of this check; a mirror of both patterns over the merged head finds no offender.
- FC-033 — CRLF covered by `ScanReportsLineOfPointerInCrlfFile`.
- FC-034 — the fixtures use the issue's own shapes (`(handover 05, output question 1)`, a concrete `sdd/work/<run>/04-skeptic.md`).
- FC-035 — expected values come from the issue text and existing change docs, not from the implementation.
- FC-037 — no comment-only claim.
- FC-038–FC-042 — no unsupported shape declared or checked.
- FC-044 — nothing computed by the compiler is modeled.
- FC-046 — not on the analyzer path; both patterns are linear per line (each repeated group starts with a fixed `/`, no nested overlapping quantifiers), and `Regex.InfiniteMatchTimeout` suits repository-owned input (`AGENTS.md`).

## Architecture findings

_None._ Finding #1 is a second owner of a folder location inside one test project, narrowly fixable by reusing the existing owner.

## Hints

- Shapes the patterns do not flag, none of which any change doc or spec has written (checked against the offenders thoenissen/Reihitsu#2215 removed and the current tree): `handover #5`, `handover no. 5`, `handover (05)`, a handover number after a non-breaking space or on the next line, a bare handover file name (`04-skeptic.md`) without the folder, `./../../work/<run>/…`, and prose such as "the run's lead note" that the squad note of thoenissen/Reihitsu#2215 mentions. The issue names only `sdd/work/<slug>/…` paths and "handover <nn>". The `../`-alternative's lookbehind excludes a preceding `.` or `/`; leftmost-match semantics already start the match at the first `../`, so its only effect is the `./../` and `a/../` misses.
- The *Checks* paragraph in `sdd/README.md` says "a handover named by its number" and "a placeholder … such as `<slug>`"; the check flags only the word followed by whitespace and digits, and a placeholder without brackets (`sdd/work/example-run/`) is flagged. Both readings are accurate for the examples given.
- The lane check reports the diff needs only the tests lane; the tooling claim is wider, which `squad/lanes.md` allows, and it skipped the skeptic that the tests lane would have run.

## Follow-up candidates

_None._
