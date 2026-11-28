Role: implementer
Commit: dbdaf74
Verdict: tests pass

My prompt carried no intended fix, suspected cause, or hoped-for verdict. It only gave the order of the issues and the reporting asks.

## thoenissen/Reihitsu#2005

Commit 3fb446f.

### Changes
| File | What changed | Requirement |
|---|---|---|
| `AGENTS.md` | Moved out: *Code-fix coverage*, *Supported inputs*, *Issue intake*, *Asking the maintainer* with *Output questions*, the long formatter bullet of *High-level architecture*, the phase-ownership table with its markers, and four *Key conventions* bullets. New section *Reads tied to conditions*: eight bullets, each a "Before you …" condition. The formatter bullet is now one sentence that points to the architecture doc. The other assembly bullets and the other conventions stay as they were | Done-when 1 |
| `sdd/policy.md` (new) | *Code-fix coverage*, *Supported inputs*, *Issue intake — question the report*, word for word. Only relative links and one pointer changed: "(*Output questions* below)" now links to `asking-the-maintainer.md#output-questions` | Done-when 2 |
| `sdd/asking-the-maintainer.md` (new) | *Asking the maintainer* (now the H1) and *Output questions* (now H2), word for word | Done-when 2 |
| `sdd/formatter-architecture.md` (new) | The full `Reihitsu.*` assembly bullets, the phase-ownership block between `<!-- formatter-phase-ownership:start/end -->` (heading now H2, the `#code-fix-coverage` link now points to `policy.md`), and the *Key conventions* bullets on formatting-aware code fixes and on syntax-invalid or generated code, all word for word | Done-when 2, 4 |
| `.claude/commands/create-rule-doc.md` | The two *Key conventions* bullets on rule documentation and rule pages, word for word, under *Repository-specific guidance* | Done-when 2 |
| `squad/roles/{skeptic,spec-author,test-implementer,auditor,implementer,issue-manager}.md` | New `## Required reads` section with conditions, pointing to `sdd/policy.md`, `sdd/asking-the-maintainer.md`, and `sdd/formatter-architecture.md` | Done-when 3 |
| `squad/lead.md` | New `## Required reads`: at the start of a run, before the claim, `sdd/policy.md` and `sdd/asking-the-maintainer.md`. Section 1 step 2 points to it | Done-when 3 |
| Links and prose references in `CLAUDE.md`, `CONTRIBUTING.md`, `.claude/commands/{bump-version,coordinator,triage,generate-release-notes}.md`, `scripts/README.md`, `sdd/README.md`, 13 specs under `sdd/specs/`, `squad/README.md`, `squad/lead.md`, `squad/roles/*.md` | Every `` `AGENTS.md`, *<moved section>* `` and every `AGENTS.md#…` link now names the new file | Done-when 2 |

Kept as they were: `scripts/format.sh` and `squad/README.md` *Rules for every role* (both point to sections that stayed in `AGENTS.md`), and `test-implementer.md` line 59 (the code-fix test base classes stayed in *Key conventions*). Change docs under `sdd/changes/` are history and were not edited.

### Moved text is unchanged
I compared every line of `AGENTS.md` at cfedb74 with the new files (`sort -u | comm -23`). The only lines not found word for word are the changed headings (*Asking the maintainer*, *Output questions*, *Formatter phase ownership*) and the five lines whose relative link I changed.

### Tests run
- Before the change: `scripts/test.sh --configuration Debug --project architecture --filter "FullyQualifiedName~MarkdownLinkTests|FullyQualifiedName~PhaseOwnershipDocumentationTests"` gave `Failed: 3, Passed: 29`. The three failures were the ones the handover expects: `OwnershipMapMatchesRuntimePhaseOrder`, `EveryGuardNameInOwnershipMapResolves`, `OwnershipMapHasOneHome`.
- After: `scripts/test.sh --configuration Debug --project architecture` gave `Passed! - Failed: 0, Passed: 259`.

### Issue goals departed from
- **Home of the formatter architecture doc.** It is `sdd/formatter-architecture.md`, not `sdd/specs/formatter/architecture.md` (lead decision 1).
- **Key conventions split.** Four bullets moved: two rule-page bullets to `create-rule-doc`, two formatter and code-fix bullets to the architecture doc. The ID-range, suffix, analyzer-test, CLI-test, regex, `TODO`, and tracker-number bullets stay. Every code change that writes tests or source needs them, and they are short.
- **`.claude/skills/**`.** That directory does not exist, so there was nothing to change.

## thoenissen/Reihitsu#2007

Commit cd75663.

### Changes
| File | What changed | Requirement |
|---|---|---|
| `squad/README.md` (core) | Kept: the intro, *Roles*, *Handovers are files*, *Issues are hypotheses*, and *Rules for every role*. Also kept, as a short core *Several issues in one run*: its intro and the two bullets every role needs ("One agent per role", "One section per issue in every handover"). New: *Parts*, a table of the parts plus a short glossary of handover terms, each term pointing to its home | Done-when 1 |
| `squad/lanes.md` (new) | *Lanes*, word for word | Done-when 2 |
| `squad/maintainer.md` (new) | *What reaches the maintainer* (H1), *Escalations*, *Decisions taken*, word for word. Links to `#repairs`, `#scope`, and `#architecture-findings` now point to their new files | Done-when 2 |
| `squad/findings.md` (new) | *Scope* and *Architecture findings* (with "Refuse by the cause", "Failure classes, not instances", "A repeated class"), word for word | Done-when 2 |
| `squad/coverage-first.md` (new) | *Coverage first*, word for word | Done-when 2 |
| `squad/repairs.md` (new) | *Repairs*, word for word. Its `#architecture-findings` link now points to `findings.md` | Done-when 2 |
| `squad/several-issues.md` (new) | The other seven bullets of *Several issues in one run*, word for word, plus one intro sentence. Its `#scope` links now point to `findings.md` | Done-when 2 |
| `squad/lead.md` | *Notes* moved here as `## Notes`; it is lead-only. *Required reads* now lists every part at the start. The intro and section 1 step 4 point to `several-issues.md` | Done-when 2, 3 |
| `squad/roles/*.md` | *Required reads* now names the parts, each with a condition. Skeptic: maintainer at the start, findings before question 5, coverage-first before *Breaking inputs*. Spec author: maintainer at the start, lanes in the docs and wording lanes, coverage-first in the wording lane, repairs in a repair round. Test implementer: coverage-first before the matrix, maintainer when a visible expected value is undecided or looks wrong, repairs in a repair round. Implementer: findings before scope or architecture entries, repairs in a repair round. Auditor: findings at the start, lanes before check 9, maintainer before check 10, repairs in the repair round. Spec checker: lanes at the start, maintainer before check 6, repairs after a repair round. Cleaner: escalation 6 in maintainer. Validator and issue manager: the core only | Done-when 2 |
| `.claude/agents/*.md` (9 wrappers) | The sentence "`squad/README.md` holds the process every role follows: lanes, handovers, escalations, …" would be false after the split. It now reads "The role file names every other file you read, and when." The wrappers still point only to the role file | Done-when 2 |
| `.claude/commands/squad.md`, `AGENTS.md` (*The squad*), `sdd/README.md`, `sdd/templates/follow-up-issue.md`, `sdd/asking-the-maintainer.md`, `squad/failure-classes.md` | Links and prose references (`` `README.md`, *Scope* `` and similar) now point to the parts | Done-when 2 |

### Moved text is unchanged
I ran the same line comparison against `squad/README.md` at 3fb446f. The only lines not found word for word are the changed headings, the intro sentences I rewrote, and the lines whose `#anchor` I changed. No section reference `` `README.md`, *X* `` in `squad/` or `.claude/` names a section outside the core: what remains is *Issues are hypotheses* twice and *Rules for every role* once.

### Tests run
`scripts/test.sh --configuration Debug --project architecture` gave `Passed! - Failed: 0, Passed: 259`.

### Issue goals departed from
- The issue's example parts were "scope and architecture findings (lead, skeptic, auditor)" and "repair rounds (lead, implementer, test implementer)". I also gave findings to the implementer (its handover has `Architecture findings` and `Disputed tests or scope`). Repairs also go to the spec author, auditor, and spec checker, which all run in repair rounds.
- *Notes* went to `lead.md`, not to a part, because only the lead writes notes.

## thoenissen/Reihitsu#2008

Commit dbdaf74. This issue adds process rules rather than moving text.

### Changes
| File | What changed | Requirement |
|---|---|---|
| `squad/failure-classes.md` | New `### Matrices for every change` under *Class matrices*, with six matrices, each with its classes, when it applies, the components, and an axis table: *Both sides of a removed token*, *Trivia in a gap* (none, `/* */`, `/** */`, a directive, plus the end-of-line `//` of FC-021), *Parents of the handled node*, *Documentation-comment ownership*, *Tokens that touch once elastic trivia is removed*, *Picking the last element* (at least three elements). Also the refuse-at-repeat rule, which defers to `findings.md`, *Architecture findings* | Done-when 1 |
| `squad/roles/skeptic.md` | Question 5: apply every matrix whose condition holds and list its cells. Question 2: raise sibling and principle questions first, marked `shape` | Done-when 1, 2 |
| `squad/roles/test-implementer.md` | Test-matrix bullet: cover every cell of an applying matrix, also cells the skeptic did not list; at least three elements for a positional pick | Done-when 1 |
| `squad/roles/spec-author.md` | New `## Before the full draft`: a shape question that is an output question is handed over alone with the new verdict `shape question`. Step 8 now says how to check each example (one fixture file per input and output; `apply-fix.sh` status and diff, or `format.sh` twice) and states what `apply-fix.sh` does not check. New handover section `## Examples checked` | Done-when 2, 3 |
| `squad/maintainer.md` | Batching: a shape question is asked at once, as the first batch, with its neighbours. Escalation 1 now says "at the batching points" | Done-when 2 |
| `squad/lead.md` | New verdict row `Spec author: shape question`. Section 5 has a new first batch before the full draft | Done-when 2 |

### Tests run
`scripts/test.sh --configuration Debug --project architecture` gave `Passed! - Failed: 0, Passed: 259`. No test reads these files beyond the link scan.

### Issue goals departed from
- **Refuse-at-repeat.** `findings.md`, *Architecture findings*, already states this rule. The catalog states it for a rare class that returns in a cell an earlier enumeration did not name, and leaves the decision to `findings.md`. That keeps the rule's single home, so the two cannot drift apart.
- **"Compile every example … and name how."** No repository script compiles a fixture input beyond parsing. `apply-fix.sh` checks that an input parses and that a fix result compiles. The step names the commands that exist and makes the spec author mark an unbuilt example as "parsed only", so the test implementer's test compiles it. A compile-only script would be new tooling (see Follow-up candidates).
- **The skeptic raising shape questions before the full draft.** In the behavior-change lane the skeptic runs after the spec author, and the issue does not change role order. So only the spec author hands over before its draft. The skeptic marks such questions `shape` for the next batch.

## Whole run

### Character counts
| File | Before (cfedb74) | After (dbdaf74) |
|---|---|---|
| `AGENTS.md` | 41,422 | 10,958 |
| `squad/README.md` (core) | 31,781 | 10,127 (target about a third: 10,594) |

New files at dbdaf74: `sdd/policy.md` 10,821 · `sdd/asking-the-maintainer.md` 4,895 · `sdd/formatter-architecture.md` 17,250 · `squad/lanes.md` 3,677 · `squad/maintainer.md` 8,121 · `squad/findings.md` 6,636 · `squad/coverage-first.md` 942 · `squad/repairs.md` 1,293 · `squad/several-issues.md` 2,707.

### Policy owners
`git grep -n "AGENTS.md\`, \*"` over everything except `sdd/work`, `squad/notes`, and `sdd/changes` finds nothing; every reference to a moved section names its new file. Each moved section has one home: the line comparisons above found no copy left behind, and `OwnershipMapHasOneHome` passes.

### Production diff size
`git diff --shortstat cfedb74 HEAD -- src` prints nothing. No type is added.

### Lane check
`scripts/lane-check.sh tooling --head HEAD` gave `LANE CHECK: confirmed — claimed tooling, diff needs tooling`.

### Deleted special cases
_N/A._

### Disputed tests or scope
- **Scope.** About 40 files changed, all Markdown. They are the issues' own "links and required reads", including 13 specs under `sdd/specs/` and four `.claude/commands/` files that cited moved sections.

### Architecture findings
_None._

### Follow-up candidates
- **A script that compiles a fixture and prints its compiler errors**, for example an `apply-fix.sh` mode. The spec author could then check that an example of an unbuilt change compiles before handover, as #2008 asks. Named in this handover (#2008).
- The test implementer's candidate (a size test for `AGENTS.md` and the squad core) still stands. Lead decision 2 drops it.
