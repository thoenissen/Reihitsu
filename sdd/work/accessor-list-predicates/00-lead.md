# Lead — accessor-list-predicates

- Issue: thoenissen/Reihitsu#2024 — `agent-filed` (goals are proposals)
- Slug: `accessor-list-predicates`
- Branch: `claude/practical-carson-fkfbhe` (session-designated)
- Draft PR: thoenissen/Reihitsu#2053
- Lane: **bug-fix** — the issue changes production paths (formatter, analyzer, code fix, Core) to give two duplicated predicates one owner each, with no visible output change intended; production paths without a change doc. The issue's own `Lane:` line agrees.
- Roles run: skeptic (premise check), test implementer, implementer, cleaner, spec checker, auditor, validator. Skipped: spec author — the bug-fix lane runs it only for a clarification; none is known at the start.
- Maintainer clarifications: none (the issue has no comments).

## Maintainer answers

None yet.

## Decisions taken

| # | Stage | Question | Decision | Why | Why nothing visible is in question | Commit |
|---|---|---|---|---|---|---|
| 1 | skeptic | Nothing to reproduce: the copies agree today. Escalation 4? | No escalation; stay in the bug-fix lane. The test implementer writes unit tests for each shared owner and tests that pin the two uncovered cells the skeptic lists, and the existing tests serve as characterization (same as run #2017) | The issue is structural; "not reproduced" covers a reported wrong output, and the issue reports none | Outputs are meant to stay byte-identical | 3618413 |
| 2 | skeptic | Architecture finding M1–M5: change the structure in this run, or fix narrowly? | Change the structure in this run. M1 and M2 are the issue itself. M3 (`GetSingleLineSignatureStartToken`), M4 ("the signature joins onto `{`"), M5 (`IsInitializerCollapsible`/`IsSemicolonGapCollapsible`) come in as adjacent fixes, as does the formatter re-checking M2 inside itself (`CanCollapseAutoAccessorListToSingleLine`, `CollapseAutoAccessorList`), together with the attribute-list loop in `CollapseAccessorTokensToSingleLine` that never runs. The RH5408 fix's `CanApplyCodeFix` asks the analyzer's one eligibility owner instead of restating it | They are in the same three files and in the same class, and removing them deletes lines. A narrow fix would leave copies of the very decision the issue is about. Escalation 9 applies if the work adds more than about 100 production lines | Every copy gives the same answer today; outputs stay byte-identical | 3618413 |
| 3 | skeptic | The missing-`{` guard: fold it into the shared predicate? | No. It stays in `ShouldNormalizeAccessorListBraces`, so no caller's answer changes | Folding it in would change the analyzer side's answer for a shape nobody has shown is reachable | No caller's answer changes | 3618413 |
| 4 | skeptic | Name of the composite | Name it for what it tests (an auto accessor list with no comment or directive inside), not "the formatter keeps the list on one line" | The formatter keeps a list on one line only when further conditions hold; a name that promises the layout would be a trap | Naming only | 3618413 |
| 5 | skeptic | Home of the shared answers | Core holds only what the formatter shares with the analyzers (M1, M2, M3 and M4 if the formatter's statement folds in). Decisions shared only by the RH5408 analyzer and its fix (M5, the eligibility as a whole) live as `internal static` members of the analyzer, which the fix calls | The fix already reaches analyzer internals for RH7304, RH7306 and RH6002 | Internal API only | 3618413 |
| 6 | skeptic | The goal "no remark says mirrors / must stay in step" | Applies to the three remarks about these predicates (`AccessorListLayout`, the RH5408 fix, `AttributeTargetUtilities`); other "mirrors" remarks stay as they are | Those remarks concern unrelated decisions | Comments only | 3618413 |
| 7 | test implementer | Remove the forwarding alias `LineBreakDetection.IsAutoPropertyAccessorList` (M6)? | Keep it; it is out of scope | It is already one statement that forwards to Core, and removing it would move existing tests for no gain | Internal only | ea19411 |
| 8 | implementer | The alias `LineBreakDetection.IsAutoPropertyAccessorList` lost its last production caller in this run | Overrides decision 7. Remove the alias. The test implementer first points the two `LineBreakDetectionTests` cases at the Core owner `SyntaxNodeUtilities.IsAutoPropertyAccessorList`, with their assertions unchanged; then the implementer deletes the alias | Production code this PR leaves without a caller is a cleanup the run causes | Internal only | bbef561, 1cf2d98 |
| 9 | implementer | `CanJoinSignatureOntoAccessorList` (M4) is a new public Core owner with no direct unit test | The test implementer adds direct Core unit tests for it, in the same spawn as decision 8 | Coverage-first is met indirectly, but a shared owner's own tests prove single ownership without relying on one consumer's pipeline (lesson of run #2017) | Tests only | bbef561 |
| 10 | auditor | Finding 1: the formatter test `SingleLineAutoPropertyWithCommentInsideAccessorAttributeListIsLaidOut` pins a layout FMT-BREAK-027 leaves unspecified | Repair round 1: the test implementer deletes the test, and asks no output question | The cell this run needs is covered by the Core unit tests of the shared check. The layout is follow-up candidate 2's open question and belongs there, not in a test of this run | Removing a test changes no output; the layout stays undecided, as on `main` | 438f381, 2e36199 |
| 11 | auditor | Finding 2: the summaries of `GetSignatureStartToken` and `CanJoinSignatureOntoAccessorList` promise event support | Repair round 1: the cleaner narrows both summaries to properties and indexers (doc comment only) | No caller passes an event | Comment only | 438f381, 2e36199 |
| 12 | auditor | Finding 3: the two repointed `IsAutoPropertyAccessorList` tests sit in the formatter test project | Repair round 1: the test implementer moves them to `SyntaxNodeUtilitiesTests` in Core, with assertions unchanged | A Core member's tests belong in the Core test project | Tests only | 438f381, 2e36199 |
| 13 | auditor (repair) | Finding 4 repeats the class of finding 2: a test summary promises that events are judged the same way | Treated by its cause, not by the single cell: the cleaner rewords the test summary to state what the test pins, and checks every comment and doc comment the PR adds or changes for a promise about events. The fix is comment-only and is proven with `scripts/verify-text-only.sh` against the audited SHA, so no repair round and no re-audit are needed (lead.md, section 7) | No component decides anything in a comment, and no caller passes an event, so this is not an architecture finding | Comment only | e970e6c |

## Follow-up candidates

1. RH5527/RH5530 and the formatter disagree about an accessor-attributed property whose initializer value wraps. The output question (recommended A: unchanged) is in `01-skeptic.md`, *Follow-up candidates* 1.
2. A commented accessor attribute list on a property the formatter lays out is reported by RH5530 after formatting, with no fix offered. This is FMT-BREAK-027's deliberately unspecified case. File it only if no issue for that case exists yet. Source: `01-skeptic.md`, *Follow-up candidates* 2.

## State

- Last step finished: cleaner (clean), spec checker (consistent, `07-spec-checker.md`). No output questions are open; main is merged in (no new commits).
- Audit 1 (`08-auditor.md`): findings 1–3. Repair round 1 of 3 is open: test implementer (findings 1 and 3), then the cleaner (finding 2 and formatting), then the spec checker, the auditor on the repair only, and the validator.
- Repair round 1: test implementer done (438f381), cleaner done (2e36199).
- Spec checker after round 1: consistent (`11-spec-checker.md`). Audit of the repair (`12-auditor.md`): pass, text cleanup; finding 4 (comment only).
- Decision 13 carried out (e970e6c, `13-cleaner.md`); TEXT-ONLY PROOF: PASS against b6b1b31.
- Validator: PASS on 30abfdc (`14-validator.md`). LANE CHECK: confirmed bug-fix on the head.
- Next step: issue manager for follow-up candidates 1 and 2, then the note, deleting sdd/work, the trigger commit, and the PR.
- Audited SHA: b6b1b31 (base e660290), passed with a comment finding (audit 1 was 3a00962, findings)
