Role: auditor
Commit: cb377c2
Verdict: findings

My prompt carried no intended fix, suspected cause, or hoped-for verdict.

## Scope

Full audit of `origin/main` 6bb4a8a...cb377c2 (`git ls-remote` confirms 6bb4a8a; it is merged; HEAD f7fc9b3 adds only the lead's note on top of cb377c2). The diff is what handovers 01–08 describe: 66 files, Markdown apart from `PhaseOwnershipDocumentationTests.cs` and the new `MarkdownLinkTests.cs`. No `src/` change. I trusted the cleaner's build and the roles' architecture runs (261 passed at bdfeedb; later commits add only `sdd/work/` files, which the scanners skip). No finding depends on a re-run.

Sizes (`wc -c`): `AGENTS.md` 41,422 to 10,958 (target about 12k, met). `squad/README.md` 31,781 to 10,127 (target about 10.6k, met).

Moved text: I compared every non-blank line of `AGENTS.md` and of `squad/README.md` at `origin/main` with the union of their new homes. The only lines not found word for word are changed headings, rewritten intro sentences, and re-pointed links. Then I looked for lines that now appear in more than one home (finding 2).

## thoenissen/Reihitsu#2005

### Findings
| # | Severity | Location | Failure class | Repeats | Scope relation | What goes wrong | Suggested change |
|---|---|---|---|---|---|---|---|
| 1 | medium | `AGENTS.md:49`, `squad/roles/implementer.md:10`, `squad/roles/spec-author.md:10` | FC-001 (read condition narrower than the content it gates) | – | PR-introduced | The convention "Formatting-aware code fixes should delegate final layout to `ReihitsuFormatter.FormatNodeInDocumentAsync` … instead of editing trivia manually" (`sdd/formatter-architecture.md:40`) used to load in every session. Its only home is now behind the condition "a code fix that calls it" (the formatter). An agent writing a new code fix, or changing one that edits trivia by hand, is the reader the rule exists for, and that agent does not meet the condition. The *Code-fix coverage* read that does trigger (`AGENTS.md:47`) does not carry the rule. `rg` finds no other home, including `sdd/specs/shared/code-fixes.md`. The rule keeps its wording but loses its reach, against the issue's "No rule changes meaning". | Tie the read to "before you write or change a code fix" (AGENTS.md index, implementer, spec author), or keep this one short bullet in `AGENTS.md` *Key conventions*. |
| 2 | medium | `sdd/formatter-architecture.md:8-12` vs `AGENTS.md:68-72` | FC-015 (one statement in two homes) | – | same requirement (Done when 2: "Every moved section has one home") | Five assembly bullets appear word for word in both files: `Reihitsu.Cli`, `Reihitsu.Core`, `Reihitsu.Analyzer`, `Reihitsu.Analyzer.Package`, and the test-project bullet. Only the `Reihitsu.Formatter` bullet differs. The issue asked for the formatter detail to move and "a short paragraph per assembly" to stay. Two copies drift apart (`findings.md`, *Architecture findings*, third cause). The implementer's line comparison checked that each old line exists somewhere in the new homes, not that it exists only once. | Keep the five non-formatter bullets only in `AGENTS.md`. In `sdd/formatter-architecture.md`, `## Assemblies` keeps only the long `Reihitsu.Formatter` bullet, or points to `AGENTS.md` for the rest. |
| 3 | medium | `src/Reihitsu.Tooling/LaneClassifier.cs:15` (`_textPrefixes` holds `sdd/`), `scripts/README.md:159-160` | – (process gate) | – | PR-introduced | `AGENTS.md` and `CLAUDE.md` are deliberately tooling paths, so a change to agent instructions runs the tooling lane, auditor included. This change moves about 33k characters of those instructions (`sdd/policy.md`, `sdd/asking-the-maintainer.md`, `sdd/formatter-architecture.md`) into `sdd/**`, which the classifier counts as text. A later edit to the policy that the judging roles apply now passes `scripts/lane-check.sh docs`, and the docs lane runs no auditor (`squad/lanes.md` table). The 01 handover notes the new category and leaves it unchanged. `00-lead.md` records no decision on it. `sdd/README.md` is a text path too, so there is precedent, but nobody decided that the moved text should get the weaker gate. | The lead decides and records it under *Decisions taken*. Either keep the docs-lane gate, with the reason, or add the three paths to the tooling category in `LaneClassifier`, with `LaneClassifierTests` rows and a `scripts/README.md` table edit. |
| 4 | medium | `MarkdownLinkTests.cs:29-41`, `PhaseOwnershipDocumentationTests.cs:53-59`, existing `SquadNoteReferenceTests.cs:34-45` | FC-015 | – | PR-introduced | The decision "which repository Markdown is temporary and skipped" now has three private copies: `RunWorkFolder`, `NotesFolder`, and a notes-README exception. The copies already differ. `MarkdownLinkTests` scans `squad/notes/README.md`. `PhaseOwnershipDocumentationTests` skips it. `SquadNoteReferenceTests` treats the README as permanent. Nothing in the diff justifies the difference or proves parity. The repository already centralized the sibling decision in `Helpers/BuildOutputDirectories` (#1998: "one build-output check"). A new temporary folder would have to be added three times. | One helper in `tests/Reihitsu.ArchitectureTests/Helpers/` (for example `TemporaryDocuments.IsSkipped(relativePath)`, with the notes-README exception), used by all three classes. The map-home search may keep its stricter skip only if it states why. |
| 5 | low | `PhaseOwnershipDocumentationTests.cs:523`, `MarkdownLinkTests.cs:520` | FC-003 | – | PR-introduced | Both scanners skip `.git`, and no fixture test writes a Markdown file under `.git/`. That side of the condition is untested. | Add a `.git/x.md` file to `OwnershipMapHomeSearchReportsEveryCopy` and to `ScanSkipsTemporaryFoldersAndBuildOutput`. |
| 6 | low | `squad/roles/spec-author.md:10` | – | – | PR-introduced | "or a code fix's that calls the formatter" is ungrammatical, and the reader has to guess the meaning. | "or the spec of a code fix that calls the formatter" (and see finding 1). |
| 7 | low | `CLAUDE.md:5` | FC-031 (text describes the previous state) | – | PR-introduced | It still calls `AGENTS.md` "the single source of repository instructions". `CONTRIBUTING.md:49` was updated for the same claim; this line was not. | Say that `AGENTS.md` holds the repository instructions and names the files that hold the rest. |

### Guard scope
| Decision | Inspected span | Counterpart predicate | Agreement | Verdict |
|---|---|---|---|---|
| When to read `sdd/formatter-architecture.md` | `AGENTS.md:49`: "change `Reihitsu.Formatter`, a code fix that calls it, or the CLI's formatting flow". Same in `implementer.md:10`. `skeptic.md`/`test-implementer.md`: "a code fix that calls one" | The content it gates: the delegation convention for every formatting-aware code fix (`formatter-architecture.md:40`) | No. A code fix that does not call the formatter yet is outside the condition but inside the rule | finding 1 |
| When to read *Code-fix coverage* | `AGENTS.md:47`: code fix, formatter phase, spec requirement or test about either, or a decision to refuse | `implementer.md:9`, `auditor.md` (at the start), `skeptic.md`/`spec-author.md`/`test-implementer.md` (at the start) | Yes | ok |
| When to read `create-rule-doc` | `AGENTS.md:50`: rule added, renamed, or removed, or a rule page written or changed | `spec-author.md:48`, `spec-checker.md:27` | Yes | ok |
| Map-home search skip | `.git/`, `sdd/work/`, all of `squad/notes/`, build output via `BuildOutputDirectories.Contains` | `MarkdownLinkTests` skip (`sdd/work/`, notes except README, `.git` and build-output directory names) | Differs on `squad/notes/README.md` without a stated reason. Harmless for the map, but it is a second owner | finding 4 |
| Link-scan skip | `MarkdownLinkTests.cs:360-366` | `SquadNoteReferenceTests` (README permanent, `sdd/work/` skipped) | Same boundary, separate copy | finding 4 |

### Policy ownership
| Policy | Owners found by rg | Verdict |
|---|---|---|
| Phase-ownership map | `<!-- formatter-phase-ownership:start -->` in Markdown outside `sdd/work`: only `sdd/formatter-architecture.md` (`OwnershipMapHasOneHome` enforces it) | one owner |
| *Code-fix coverage*, *Supported inputs*, *Issue intake* | `sdd/policy.md` only. Every prose reference (21 *Code-fix coverage*, 18 *Supported inputs*, 16 *Special cases*, 2 *Issue intake*) names `sdd/policy.md`. No `` `AGENTS.md`, * `` reference to a moved section is left outside `sdd/changes`, `sdd/work`, and dated notes | one owner |
| *Asking the maintainer* / *Output questions* | `sdd/asking-the-maintainer.md` only. `CLAUDE.md:13`, `lead.md`, the role files, and the commands point there | one owner |
| Rule-page conventions | `.claude/commands/create-rule-doc.md` *Repository-specific guidance* only | one owner |
| Assembly descriptions | `AGENTS.md:68-72` and `sdd/formatter-architecture.md:8-12` | finding 2 |
| Delegating code-fix layout to the formatter | `sdd/formatter-architecture.md:40` only | one owner, condition too narrow (finding 1) |
| Temporary Markdown folders | three test classes (finding 4) | finding 4 |
| Remaining `AGENTS.md` references | `squad/README.md:78` (TODO and tracker rule, still in *Key conventions*), `test-implementer.md:68` (code-fix test bases, still there), `scripts/format.sh:9` (*Workflow expectations*, still there), `lead.md:17` | all resolve to sections that stayed |

### Assertion adequacy
| Test | Invariant | Falsifying observation | Helper | Verdict |
|---|---|---|---|---|
| `OwnershipMapMatchesRuntimePhaseOrder`, `EveryGuardNameInOwnershipMapResolves` (path changed) | The map in its new home lists the phases in runtime order, and its guard names resolve | The map missing from `sdd/formatter-architecture.md` (explicit `File.Exists` assert), or the phases reordered | `ExtractOwnershipMap` | adequate |
| `OwnershipMapHasOneHome` | Exactly one Markdown file holds the start marker, and it is `OwnershipMapFile` | A copy left in `AGENTS.md`, or anywhere else outside the skipped folders | `FindOwnershipMapHomes`, `AreSequenceEqual` (exact list) | adequate |
| `OwnershipMapHomeSearchReportsEveryCopy` | The search reports every copy and skips work docs, notes, build output, and non-Markdown files | A skip that is too wide drops `AGENTS.md`; one that is too narrow adds a fixture path | `CreateGuardFixture` | adequate, except the `.git` side (finding 5) |
| 18 `GuardCheck*` tests (fixture path changed) | unchanged invariants | – | `CreateGuardFixture` | unchanged |
| `EveryRelativeMarkdownLinkResolves` | Every inline relative link outside temporary folders resolves to a path and, for Markdown, to a heading anchor | A link to a moved section that was not updated (the 01 mutation check shows it) | `ScanForBrokenLinks` | adequate for the corpus. Reference-style links, link titles, angle-bracket targets, HTML anchors, and setext headings are not parsed, and `rg` finds none in the repository's Markdown (hint) |
| 9 scanner fixture tests from 01 | Each condition of the scanner on both sides: missing file and existing file or directory; missing and present anchor; repeated-heading numbering; same-file anchor; external, code, and fenced links; fenced headings; skipped folders | Each test fails on the opposite branch. `HasCount` with `StartsWith` or `Contains` pins file, line, and target | `FixtureDirectory` | adequate |
| `ScanChecksNotesReadmeButSkipsDatedNotes`, `ScanAcceptsNotesReadmeWithResolvingLinks` (05) | The notes README is scanned and a dated note beside it is not | The old skip of all of `squad/notes/` (the 05 mutation check makes the first test fail); a skip of nothing yields count 2 | `FixtureDirectory`, `AreEqual` on the exact finding | adequate |

### Failure classes dismissed
- FC-001/FC-002/FC-003: traced above. FC-003 gives finding 5. Every other condition of both scanners has tests on both sides.
- FC-015/FC-016: findings 2 and 4. No other private copies of these decisions (`rg` for `sdd/work/`, `squad/notes/`, `formatter-phase-ownership` in `tests/` and `src/`).
- FC-017: see *Assertion adequacy*. Nothing weaker than its guarantee, apart from finding 5.
- FC-031: the summaries of `PhaseOwnershipDocumentationTests` (class, `ExtractOwnershipMap`, `FindUnresolvedGuardNames`, `CreateGuardFixture`, the two path-changed tests) describe the new home. No stale `AGENTS.md` mention is left in its comments. Finding 7 is the same class in prose.
- FC-032/FC-033/FC-034/FC-035/FC-037: no compiled production change, no reproduction, and no expected value taken from a patched copy. The change is Markdown plus test code, so nothing needs `verify-text-only` as proof.
- FC-004…FC-014, FC-018…FC-030, FC-036, FC-038…FC-044 (trivia, rewrites, code fixes, formatter stability, unsupported shapes): no analyzer, code-fix, formatter, or CLI code changes. The 13 `sdd/specs/` edits only re-point `` `AGENTS.md`, *X* `` to `` `sdd/policy.md`, *X* `` (word diff: 20 pointer tokens, no requirement text changed).

## thoenissen/Reihitsu#2007

### Findings
| # | Severity | Location | Failure class | Repeats | Scope relation | What goes wrong | Suggested change |
|---|---|---|---|---|---|---|---|
| 8 | low | `squad/notes/README.md:10` | FC-031 | – | PR-introduced (exposed) | "A note is deleted once its content is folded into a rule — in the playbook, a role file, `AGENTS.md`, `sdd/README.md`, or `failure-classes.md`". After this change, rules also live in the squad parts (`lanes.md`, `maintainer.md`, `findings.md`, `coverage-first.md`, `repairs.md`, `several-issues.md`) and in `sdd/policy.md`, `sdd/asking-the-maintainer.md`, and `sdd/formatter-architecture.md`. | List the new homes, or say "a squad or `sdd/` process file". |

Checked and holding: the core keeps the roles table, handovers, the two per-role multi-issue bullets, *Issues are hypotheses*, *Rules for every role*, and a glossary that points every handover term to its home. Every part has one home, with no duplicated lines across core, parts, and `lead.md`. Every role file's *Required reads* names each part the file refers to, with a condition; I cross-checked the references against the read lists per file. No read is tied to "when needed". The validator and issue manager read only the core, and their files use no part-only term beyond `lane` (in the glossary) and escalation 6 (the cleaner reads it). `lead.md` reads every part before the claim. The nine `.claude/agents/` wrappers point only at the role file. Anchors are covered by `EveryRelativeMarkdownLinkResolves`. Prose section references (`` `findings.md`, *Scope* `` and others) all name existing headings.

### Guard scope
_N/A — no predicate or guard added; read conditions are covered under #2005._

### Policy ownership
| Policy | Owners found by rg | Verdict |
|---|---|---|
| Escalation list | `squad/maintainer.md` `## Escalations` only. `squad/notes/README.md:47` now links there | one owner |
| Repairs, lanes, coverage first, scope, architecture findings, several issues | one part each (line comparison: no line in two homes) | one owner |

### Assertion adequacy
_N/A — #2007 adds no test of its own. The link scan is covered under #2005._

### Failure classes dismissed
The same as #2005. Nothing compiled changes.

## thoenissen/Reihitsu#2008

### Findings
| # | Severity | Location | Failure class | Repeats | Scope relation | What goes wrong | Suggested change |
|---|---|---|---|---|---|---|---|
| 9 | medium | run diff: no file under `sdd/changes/` | – (repository convention) | – | PR-introduced | `squad/notes/README.md:11`: "A rule that comes out of notes states its reason itself, in a process change doc under `sdd/changes/` (`Affected requirements: none — process change`)." #2008 cites run notes from 2026-11-03 to 2026-11-28 as its source and adds process rules: six matrices, refuse-at-repeat, the `shape question` verdict, a new first batch, and the example-check step. Earlier squad process changes carry such docs (`sdd/changes/2026-11/squad-*.md`). The spec checker's check 1 applied `sdd/README.md`'s behavior-change rule only. #2005 and #2007 move text, so they need none. | The spec author (or the implementer, in the tooling lane) adds `sdd/changes/2026-11/squad-fewer-repair-rounds.md` (name illustrative) with `Status`, `Affected requirements: none — process change`, and What/Why/Alternatives for the #2008 rules, including the departures in decisions 7–9. |
| 10 | medium | `squad/failure-classes.md:96` vs `squad/findings.md` (*Refuse the class first*, *A repeated class*) | FC-015 (one rule in two places) | – | PR-introduced | The catalog now states its own trigger: a rare class "comes back in the same run in a cell that an earlier enumeration of its class did not name", and only then is it refused "instead of getting another guard". `findings.md` refuses a rare input class at the first finding ("Refuse the class first when the finding concerns a rare input class, or repeats the class of an earlier audit finding"). The two statements already disagree. The catalog's version implies that a rare class may get a guard until it repeats, and it is keyed on "an earlier enumeration" rather than "an earlier audit finding". The pointer to `findings.md` at the end of the paragraph does not remove the second normative statement. | Cut the paragraph down to a pointer with no trigger of its own, for example: "A class whose next cell turns up in the same run is decided under *Refuse the class first* and *A repeated class* in `findings.md`." Or quote `findings.md`'s trigger verbatim. |
| 11 | medium | `squad/roles/spec-author.md:53` vs `:54` (and `:89`) | – (contradictory instruction) | – | PR-introduced | Bullet 1, unchanged, says "an example of a change not built yet must at least compile". The new bullet 2 says such an example "whose code may not compile beyond parsing is named under `Examples checked` as parsed only". Step 8 now gives two answers for the same example, and the spec author cannot satisfy bullet 1 with the tools bullet 2 names. | Change bullet 1 to match decision 8: "must at least parse, and is marked parsed only when it was not compiled". Or fold bullet 1 into bullet 2. |
| 12 | low | `squad/failure-classes.md:159`, `squad/roles/test-implementer.md:45` | FC-003 | – | PR-introduced | "Every fixture of such a rule has at least three elements" contradicts the matrix's own `Elements` axis (one; two; three or more) and its closing clause "one and two elements are the boundaries next to it". A test implementer who follows `test-implementer.md:45` literally drops the boundary cells. | "Every fixture except the one- and two-element boundary cells has at least three elements". The same in the test-implementer bullet. |
| 13 | low | `squad/roles/skeptic.md:31` | – | – | PR-introduced | The skeptic marks a question `shape` "so the lead asks it with its neighbours in the next batch". Neither `lead.md` (section 5, the verdict table) nor `maintainer.md` mentions the marker. Section 5 applies *Neighbours in the same batch* to every question in any case, so the marker has no consumer. | Name questions marked `shape` in `lead.md` section 5 *Neighbours in the same batch*, or drop the marker. |

Checked and holding: the six matrices cite existing classes (FC-003/004/005/006/016/019/020/021/026/027/040). Each names its condition and components. The skeptic (question 5) and the test implementer (matrix bullet) are told when to apply them, and the auditor already walks "its class matrices included". The spec author has *Before the full draft* and the `shape question` verdict. `lead.md` has the verdict row and the first batch. `maintainer.md` batching and escalation 1 agree with it. The skeptic's timing departure (it runs after the spec author in the behavior-change lane) is recorded in 02 and fits "does not change the roles' order". Step 8's description of `apply-fix.sh` (parse check, compile check of fix results via `invalid-result`) matches `scripts/README.md:71,87-88`.

### Guard scope
_N/A — process text, no predicate._

### Policy ownership
| Policy | Owners found by rg | Verdict |
|---|---|---|
| Refusing a rare class on repeat | `squad/failure-classes.md:96` and `squad/findings.md` | finding 10 |
| When output questions are batched | `squad/maintainer.md:22` (one statement); `lead.md` section 5 and `spec-author.md` *Before the full draft* point to it | one owner |

### Assertion adequacy
_N/A — #2008 adds no test (01: no test reads these files)._

### Failure classes dismissed
The same as #2005. Nothing compiled changes.

## Whole run

- Check 9 (scope): every edit belongs to one of the three issues' "links and required reads", or to the repair (`squad/notes/README.md:47` and its scanner test). No `src/` change. `00-lead.md` records the lane check as `confirmed — tooling`.
- Check 10 (visible output): _N/A._ No test of a visible surface, no rule page, no resource, and no formatter or CLI behavior changed.
- Check 11 (special cases): _N/A._ No production code.
- Verdict reason: findings 3 (classifier, or a recorded lead decision), 4, and 5 can touch compiled test or tooling code, so `pass, text cleanup` does not apply.

## Architecture findings

All three are "one rule is stated in more than one place" (`findings.md`, *Architecture findings*), introduced by this change:

- **Assembly descriptions:** `AGENTS.md` *High-level architecture* and `sdd/formatter-architecture.md` *Assemblies* (finding 2).
- **Which Markdown is temporary:** `SquadNoteReferenceTests`, `MarkdownLinkTests`, and `PhaseOwnershipDocumentationTests` each own the `sdd/work/` and `squad/notes/` skip, and they already differ on the notes README (finding 4). `Helpers/BuildOutputDirectories` is the existing pattern for one owner.
- **Refusing a rare class on repeat:** `squad/failure-classes.md` *Matrices for every change* and `squad/findings.md` *Refuse the class first* / *A repeated class* (finding 10).

## Hints

- The scanner's coverage is limited to inline links without a title. `rg` finds no reference-style definitions (apart from `CODE_OF_CONDUCT.md`), no `[x](path "title")`, no `<a href|name|id>`, no indented ATX headings, and no setext headings in the repository's Markdown today, so the test is complete for the corpus. A later document that uses one of those forms is silently unchecked.
- `IsFence` toggles on any line that starts with three backticks or tildes, whatever opened the block. A ```` ``` ```` block that contains a `~~~` line would invert the fence state. No such file exists today.
- Cost of the new matrices: *Both sides of a removed token* spans 4 sides × 4+ trivia members × 2 lines per removed token. The test implementer is told to cover "every cell … also where the skeptic did not list it". Coverage first trims this, but runs will show whether the matrix grows test cost faster than it saves repair rounds. That is the issue's own measure (share of repeat spawns).
- In *Both sides of a removed token*, the `Trivia` axis says "every member of [Trivia in a gap]", a matrix with two axes. Its own `Line` axis suggests only the `Trivia` members are meant.
- #2008 says its rules come from run notes. Under `squad/notes/README.md:10`, the PR that folds notes names them. Each note is only partly folded, so none qualifies for deletion, but the PR could name the source range as the issue does.

## Follow-up candidates

- From 02 and 00-lead, still open: a script or `apply-fix.sh` mode that compiles a fixture and prints its compiler errors, so the spec author can fully check examples of unbuilt changes (#2008, decision 8). If it is built, finding 11's interim wording ("parsed only") can be removed.
