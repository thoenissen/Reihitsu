Role: auditor
Commit: 87c1271
Verdict: pass, text cleanup

My prompt carried no intended fix, suspected cause, or hoped-for verdict.

## Scope

Repair delta `cb377c2..87c1271` on `claude/cool-ritchie-qr6913`, against the findings of `09-auditor.md`. HEAD is 87c1271. `git ls-remote origin refs/heads/main` gives 6bb4a8a, which is merged. The diff is what handovers 10–14 describe: `LaneClassifier` and its tests, the `scripts/README.md` lane table, the new `Helpers/TemporaryDocuments` and its tests, the three scanner classes moved onto it, the process change doc `squad-fewer-repair-rounds.md`, and text edits to `AGENTS.md`, `CLAUDE.md`, `sdd/formatter-architecture.md`, `squad/failure-classes.md`, `squad/lead.md`, `squad/notes/README.md`, and four role files. Commits after aa91850 touch only `sdd/work/`.

Scope grew: the first audit saw no compiled production code, and this repair changes `src/Reihitsu.Tooling/LaneClassifier.cs` (decision 12) and adds a change doc (decision 13). I audited both in full. I trusted the cleaner's build (0 warnings) and the roles' runs (tooling 260, architecture 278 green). No finding depends on a re-run.

### Previous findings

| # | Status | Evidence |
|---|---|---|
| 1 | closed | The read condition is now "write or change a code fix" in `AGENTS.md:49`, `implementer.md:10`, `spec-author.md:10`, `skeptic.md:10`, and `test-implementer.md:10`. `auditor.md:10` already said so. `skeptic.md:39` (question 10) keeps "a code fix that calls one". That is the scope of a question, not a read condition, and it is correct there |
| 2 | closed | `sdd/formatter-architecture.md` keeps only the `Reihitsu.Formatter` bullet, under `## The formatting pipeline`, and its intro points to `AGENTS.md` *High-level architecture*. `git grep` finds no link to the old `#assemblies` anchor |
| 3 | closed | Decision 12: the three files are tooling in `LaneClassifier` and in the `scripts/README.md:159-160` table, with test rows (see *Guard scope*) |
| 4 | closed | One owner, `TemporaryDocuments.IsTemporary`. `rg` over `tests/` and `src/` finds no remaining private `sdd/work/` or `squad/notes/` skip. `SelfHosting/WorkingDocumentsTests` checks a different decision (the folder must be empty) |
| 5 | closed | `.git/description.md` fixtures in `OwnershipMapHomeSearchReportsEveryCopy`, `ScanSkipsTemporaryFoldersAndBuildOutput`, and `ScanIgnoresReadmePlaceholdersNotesAndBuildOutput`. The 10 mutation check shows each one fails without its `.git` skip |
| 6 | closed | `spec-author.md:10`: "a formatter spec or the spec of a code fix" |
| 7 | closed for the line it listed (`CLAUDE.md:5`). A member it did not name still fails: see #14 |
| 8 | closed | `squad/notes/README.md:10` names `AGENTS.md` and the process files under `squad/` and `sdd/` |
| 9 | closed | `sdd/changes/2026-11/squad-fewer-repair-rounds.md`: `Accepted`, `Affected requirements: none — process change`, What/Why/Visible output changes/Decisions/Alternatives. It names no note, and its `Depends on` link resolves. Lead decision 15 limits it to #2008. I agree: #2005 and #2007 move text, and decision 12 keeps a gate the text already had |
| 10 | closed | `squad/failure-classes.md:96` is now a pointer that states no trigger of its own. `findings.md` is the only statement of when a class is refused |
| 11 | closed | `spec-author.md:53` "must at least parse, and is named parsed only when it was not compiled" agrees with `:54` and the template's `Examples checked` (`:89`) |
| 12 | closed | `failure-classes.md:159` and `test-implementer.md:45` exempt the one- and two-element boundary cells |
| 13 | closed | `lead.md:116` names the consumer of the `shape` marker. `skeptic.md:31` and the change doc agree with it |

## thoenissen/Reihitsu#2005

### Findings
| # | Severity | Location | Failure class | Repeats | Scope relation | What goes wrong | Suggested change |
|---|---|---|---|---|---|---|---|
| 14 | low | `AGENTS.md:3` | FC-031 (text describes the previous state) | #7 | PR-introduced (exposed) | The line is unchanged since `main`: "anything that holds regardless of which agent runs belongs here." After the move, most agent-independent rules live in `sdd/policy.md`, `sdd/asking-the-maintainer.md`, `sdd/formatter-architecture.md`, and `create-rule-doc`, and `AGENTS.md:44` says "The rules below live in their own files". A contributor who follows line 3 puts a new rule into `AGENTS.md`, which works against the goal of #2005 (a small always-loaded file). The class is statements that `AGENTS.md` is the only home of the repository instructions. #7 listed `CLAUDE.md:5`, and `CONTRIBUTING.md:49` was fixed in the first pass; both now hold. `git grep` for "repository instructions", "belongs here", and "single source" finds no other member | "…anything that holds regardless of which agent runs belongs here or in one of the files *Reads tied to conditions* names." |

Why `pass, text cleanup`: #14 changes one sentence of Markdown instructions. It cannot reach compiled behavior, diagnostics, or rule metadata. `AGENTS.md` is a tooling path, so the fix stays in the tooling lane.

### Guard scope
| Decision | Inspected span | Counterpart predicate | Agreement | Verdict |
|---|---|---|---|---|
| Agent instructions under `sdd/` are tooling | `LaneClassifier.ClassifyPath`: exact path, `OrdinalIgnoreCase`, in `_toolingInstructionFiles`. Checked after `sdd/changes/` and before `_textPrefixes` | `scripts/README.md:159-160` table; the moved homes the run added (`git diff --diff-filter=A`: the three `sdd/*.md` files, the squad parts, which are tooling under `squad/`; and `create-rule-doc`, which is tooling under `.claude/`) | Yes. Every moved home that is not already under a tooling prefix is in the list. Neighbouring names stay text: `sdd/specs/policy.md`, `sdd/policy-draft.md`, `sdd/formatter-architecture.txt`, root `policy.md`, `documentation/asking-the-maintainer.md`, and `sdd/README.md`, which was text before this run | ok |
| Which Markdown is temporary | `TemporaryDocuments.IsTemporary`: ordinal `StartsWith("sdd/work/")`, or `StartsWith("squad/notes/")` and not equal to `squad/notes/README.md` | Its three callers. `MarkdownLinkTests` keeps its behavior. `PhaseOwnershipDocumentationTests` now scans the notes README, which is pinned by the test, and I found no reason for the old stricter skip. `SquadNoteReferenceTests` uses it for the reference check (`IsTemporary(NotesFolder + name)` is the old `name != README.md`, because the name group holds no `/`), and its scan also skips all of `NotesFolder`. That extra skip is the scope of the rule the class enforces, not a temporary-documents decision; the summary says so, and the README fixture row pins it | ok |
| Skipping `.git` | `MarkdownLinkTests`, `SquadNoteReferenceTests`: directory name at any depth. `PhaseOwnershipDocumentationTests`: root `.git/` prefix | `BuildOutputDirectories` summary: each scan decides `.git` itself | Differ below the root. This was there before the run, and no nested `.git` exists | hint |

### Policy ownership
| Policy | Owners found by rg | Verdict |
|---|---|---|
| Lane category of the moved agent instructions | `LaneClassifier._toolingInstructionFiles` and the `scripts/README.md` table, the same pairing as every other category. `squad/lanes.md` points to the table and lists no paths | one owner (the table), one implementation |
| Temporary Markdown | `Helpers/TemporaryDocuments` only | one owner |
| Assembly descriptions | `AGENTS.md:67-72`. `sdd/formatter-architecture.md` keeps only the long formatter bullet, and `AGENTS.md:67` points to it | one owner each |
| Read condition for `sdd/formatter-architecture.md` | `AGENTS.md:49` and five role files | all agree |
| Statements that `AGENTS.md` is the home of the instructions | `AGENTS.md:3`, `CLAUDE.md:5`, `CONTRIBUTING.md:49` | `AGENTS.md:3` is stale (#14) |

### Assertion adequacy
| Test | Invariant | Falsifying observation | Helper | Verdict |
|---|---|---|---|---|
| `ClassifyPathTreatsTheAgentInstructionsUnderSddAsTooling` (9 rows) | The three files are tooling, with or without the proof, in any casing | The check placed after `_textPrefixes` (all rows get `Text`, which the 10 red run shows), an ordinal compare (the case rows fail), or a file dropped from the list | `ClassifyPath`, `AreEqual` on the exact category | adequate |
| `ClassifyPathAssignsTheCategoryOfEachKindOfPath` (9 new rows) | The rest of `sdd/` stays text, and `sdd/changes/` stays change doc | A file-name-only match (`sdd/specs/policy.md` and `documentation/…` become tooling), a prefix match without the extension (`sdd/policy-draft.md`, `.txt`), or the list checked before `sdd/changes/` (only for a change doc that shares a name, which does not happen today) | same | adequate |
| `TemporaryDocumentsTests` (3 methods, 17 rows) | Below `sdd/work/` and below `squad/notes/` apart from its README is temporary; neighbours are not | A missing slash (`sdd/workflow.md`, `squad/notes.md`), `Contains` instead of `StartsWith` (`documentation/sdd/work/…`), the README exception dropped, or the exception widened to any `README.md` (`notes/archive/README.md`) | `IsTrue`/`IsFalse` per row | adequate |
| `OwnershipMapHomeSearchReportsEveryCopy` (changed) | Every permanent copy is reported, the notes README included; work docs, dated notes, `.git`, build output, and non-Markdown are skipped | `AreSequenceEqual` on the exact list | `CreateGuardFixture` | adequate |
| `ScanSkipsTemporaryFoldersAndBuildOutput` (changed) | `.git` is skipped as well | `HasCount(1)` plus `StartsWith("sdd/workflow.md:1:")` | `FixtureDirectory` | adequate |
| `ScanIgnoresReadmePlaceholdersNotesAndBuildOutput` (changed) | The notes README may name a dated note, and `.git` is not scanned | `IsEmpty`. Dropping the notes-folder scan skip or the `.git` skip adds a finding | `FixtureDirectory` | adequate |

### Failure classes dismissed
- FC-001/FC-002/FC-003: traced under *Guard scope*. Each condition of the classifier and of `IsTemporary` has rows on both sides.
- FC-015/FC-016: the repair removes the three copies (#4), the second assembly home (#2), and the second trigger (#10). It adds no new copy. The classifier's file list sits beside the table that states it, which is the repository's pattern for every category.
- FC-017: see *Assertion adequacy*. No test is weaker than its guarantee.
- FC-031: the summaries of `LaneClassifier` (`_toolingInstructionFiles`, `_textPrefixes`), of `TemporaryDocuments`, and of the three scanner classes and changed methods describe the new code. #14 is the one prose member left.
- FC-032…FC-037: no analyzer, formatter, or CLI change. The classifier change is a tooling change with its own red-then-green tests, recorded in 10 and 11.
- FC-004…FC-014, FC-018…FC-030, FC-038…FC-044: no trivia, rewrite, code-fix, formatter-stability, or unsupported-shape code changes.

## thoenissen/Reihitsu#2007

### Findings
_None._ #8 is closed. `squad/notes/README.md:10` lists `failure-classes.md` next to "a squad part such as `findings.md`". The README's *Parts* table does not count the catalog as a part, but the list reads as a list of separate homes, so I did not report it.

### Guard scope
_N/A — the repair adds no predicate here._

### Policy ownership
_N/A — unchanged since 09._

### Assertion adequacy
_N/A — no #2007 test._

### Failure classes dismissed
The same as #2005.

## thoenissen/Reihitsu#2008

### Findings
_None._ #9 through #13 are closed (see *Previous findings*). The change doc's text matches the files: the matrices and who applies them, the `shape` marker and its consumer, the parsed-only marking, and the boundary-cell exemption.

### Guard scope
_N/A — process text._

### Policy ownership
| Policy | Owners found by rg | Verdict |
|---|---|---|
| When a class that comes back is refused | `squad/findings.md`. `failure-classes.md:96` and the change doc point there and state no trigger | one owner |
| What the `shape` marker means | `skeptic.md:31` sets it, and `lead.md:116` consumes it. The change doc describes it and adds no rule | one owner |

### Assertion adequacy
_N/A — #2008 adds no test._

### Failure classes dismissed
The same as #2005.

## Whole run

- Check 9 (scope): every repair edit maps to a finding of 09 through decisions 11–15. The classifier change and the change doc are lead decisions 12 and 13.
- Check 10 (visible output): _N/A._ No visible surface, test of one, or rule page changes.
- Check 11 (special cases): _N/A._ The only production change is a tooling path list.

## Architecture findings

#14 repeats the class of #7: the same statement, that `AGENTS.md` alone holds the instructions, in a third place. It is one stale sentence of prose, with no shared decision between components. The lead decides it under `findings.md`, *Architecture findings*. A text cleanup of the one line ends the class, because `git grep` finds no other member.

## Hints

- Decision 12 restores `main`'s gate, cost included. A bug-fix run (production paths, no change doc) that renames a formatter guard has to update the phase map in `sdd/formatter-architecture.md`, because `EveryGuardNameInOwnershipMapResolves` requires it. That run now gets "production and tooling paths without a change doc fit neither the bug-fix nor the behavior-change lane", as it did on `main` when the map was in `AGENTS.md`. At cb377c2 the same diff fitted the bug-fix lane. No PR in recent history hit this (each `AGENTS.md` edit on `main` came with a change doc), so it is the accepted price of the decision, not a defect.
- The three scanners skip `.git` in two ways: at any depth in two classes, and at the root only in `PhaseOwnershipDocumentationTests`. This was there before the run (10 names it too), and no result differs today.
- `_toolingInstructionFiles` repeats the list of `sdd/` homes that `AGENTS.md` *Reads tied to conditions* links. No test ties the two together, so a fourth file moved out of `AGENTS.md` would be classified as text until someone adds it by hand.

## Follow-up candidates

- Still open from 02 and `00-lead.md`: a script or `apply-fix.sh` mode that compiles a fixture and prints its compiler errors (#2008, decision 8). The change doc names it.
