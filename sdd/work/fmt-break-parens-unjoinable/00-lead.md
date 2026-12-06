# Lead — fmt-break-parens-unjoinable

- Issue: thoenissen/Reihitsu#1442 — `agent-filed` (goals are proposals). Labels: enhancement, formatter. Milestone 1.7.0.
- Slug: `fmt-break-parens-unjoinable`
- Branch: `claude/exciting-volta-trncos` (session-designated). Draft PR: thoenissen/Reihitsu#2132.
- Base at claim: `47eb0e4`.
- Lane: **behavior change** — the issue requests changed formatter line-break behavior (items 15, 17, 18) and names a change doc for FMT-BREAK-018/-022/-024/-025.
- Roles: spec author → skeptic → test implementer → implementer → cleaner → spec checker → auditor → validator; issue manager before publishing if there are follow-up candidates. None skipped.

## Context (no maintainer clarifications)

Both issue comments carry the agent footer, so they are agent text, not maintainer clarifications. Summary:
- A comment notes item 18 (parenthesized `case` pattern: `case` alone, `(` on the next line) is still observed on the current formatter.
- A coordinator comment (2026-12-04) planned item 15 to be done with #1830 (linking this issue with `Refs`), and items 17 and 18 in a run of their own that closes this issue. #1830 was closed by #2121, which does not reference #1442; #2121 says a list with a comment, directive, or disabled text between the declaration and its `{` keeps today's output and FMT-BREAK-024 leaves that case undecided. #2116 joins a declaration's type and name and head keywords; #2126 restated which line breaks count for FMT-BREAK-022. Whether item 15 is still open on `main`, wholly or partly, is for the spec author and skeptic to establish on `main` as it is now.

## Maintainer answers

- Batch 1, Q1 (item 15, comment/directive/disabled text in front of an accessor list's `{`): **C** — declare that shape unsupported, in a change of its own (escalation 10). Not built in this run: it becomes a follow-up carrying the answer; this run leaves item 15's open shape at today's output.
- Batch 1, Q2 (item 17, which conditionals count as nested): **A** — only a branch that is itself a conditional, with or without parentheses; a conditional inside an operand or argument (`(b ? 1 : 2) + 1`, `N(b ? 1 : 2)`), the condition, and a lambda body do not count.

## Decisions taken

| # | Stage | Question | Decision | Why | Why nothing visible is in question | Commit |
|---|---|---|---|---|---|---|
| 1 | Spec author | Item 15's scope: re-ask the wrapped-declaration shape (`public⏎int B`)? | No; scope is the trivia gap before `{` only | Already shipped on `main` and decided by the maintainer's #1830 answer | Output on `main` unchanged for that shape | 4c2f781 |
| 2 | Spec author | Item 18 needs an output question? | No; round 9 item 18 (b) decides it, reusing FMT-BREAK-022's existing `case`-introduction condition for `(` | One reading only | Decided by an earlier maintainer decision | 4c2f781 |
| 4 | After batch 1 | Link of #1442 after answer 1C moves item 15's remaining shape to a change of its own | `Closes #1442`; item 15's remainder is a follow-up issue | Coordinator plan: the items 17/18 run closes the issue; the wrapped-declaration half of item 15 already ships | Maintainer chose C | — |
| 5 | After batch 1 | Spec author 01 continue or fresh | Fresh | Context growth ~107k, cache cold | Internal | — |
| 6 | Skeptic | #2127's two-pass defect, which item 17 newly exposes for the parenthesized form (safety rail: idempotency) | Repair in this run as an adjacent fix over #2127's whole class (argument, parameter, attribute-argument lists, complex element initializer, collection expression), same component (`LineBreakPhase`); escalation 9 if the implementer finds it needs >~100 production lines or a new type; avoid a second statement of the nested rule in the list rewriters (FC-015) | The run must not ship an idempotency break; the defect is in the phase the run changes; required layout already demanded by FMT-PIPE-004/FMT-BREAK-013/-022 | Target layout is today's second-pass output, demanded by unchanged requirements | — |
| 7 | Skeptic | Batch 2 before the test implementer | No batch: item 17's outputs are covered by answer 2A, item 18's by round 9 item 18 (b) (maintainer accepted all round-9 recommendations, #912, 2026-10-22), the `case not (` content column by unchanged FMT-INDENT-026, the list layouts by unchanged FMT-BREAK-013/-022 | Nothing visible is in question | Each output is demanded by an unchanged requirement or covered by an answer | — |
| 8 | Skeptic | Change doc gaps; RH5308-001 wording | Spec author amends: list the RH5205 fix result and its class (fixes formatting a node holding a switch statement), the list layouts tied to #2127, `(a ? (b ? x : y) : z) ? 1 : 2`, a parenthesized conditional inside a bare stair; correct "no code fix formats a `case` label"; take the one-clause RH5308-001 wording (today's behavior) | Completeness of the change doc | Text only; outputs covered as in 7 | — |
| 9 | Skeptic | Follow-up candidate 2 (`/** */` before `:` gets a blank line) | Dropped | Rare input class (a documentation comment inside an expression) | Not changed | — |
| 10 | Implementer | `PropertyPatternsWithoutAWrapperKeepTheirAnchors` expects `case⏎(` joined to `case (`; FMT-BREAK-022 (changed per round 9 item 18 (b)) and the change doc keep `(` on the line it is written on, and `CaseLabelParenthesizedPatternLayoutTests.SpecExample…StaysOnItsLine` asserts that | The test is wrong; the test implementer corrects it (input or expectation) so it agrees with FMT-BREAK-022, keeping the test's purpose | Spec and the other test agree | Output covered by the round 9 answer | — |
| 11 | Audit 1 | Tuple/array-initializer follow-up candidate from 05 | Dropped | Already decided: Non-goals of `line-breaks.md` and FMT-BREAK-046; switch arms tracked in #956 | Not changed | — |
| 12 | Audit 1 | Classification of the four findings | All PR-introduced / same requirement; one repair round | Tests and docs of this run's change | Outputs already demanded by unchanged requirements or answer 2A | — |
| 13 | After publish | `main` moved with #2133, which changes the RH5308 spec, FMT text in line-breaks.md, and RH5308 tests — the same area as this run's RH5308-001 clarification and item 17 | Merge main, owners resolve keeping both sides, cleaner, validator, and a re-audit of the merge (not CI alone) | #2133's new RH5308 tests may assert outputs for nested conditionals that item 17 changes | Both sides' requirements kept; a conflict between them would be an output question | — |
| 14 | After merge audit | `main` moved to 157172e (#2131, keyword spacing) after the merge audit; only conflict is the `Uses` row of line-breaks.md | Merge; spec author keeps both entries; cleaner; validator; no further audit, rely on CI | Independent entries only; #2131 touches no code this run changes (auditor 25) | Both sides kept | — |
| 3 | Spec author | Requirement IDs in the change doc | Use the real IDs (FMT-BREAK-018, -022, -024/-025), not the issue's crossed mapping | Issue mapping is wrong | Internal | 4c2f781 |

## Follow-up candidates

- RH5308 does not report a parenthesized nested conditional left on one line inside a wrapped conditional (`a⏎? (b ? 1 : 2)⏎: 3`); behavior change of RH5308 (P11, the rule's own gap). Carries the output question in `03-skeptic.md`, *Follow-up candidates* 1 (A recommended: report at the inner `?`, fix spreads it). Source: 03-skeptic.md.
- Declare unsupported: a comment, directive, or disabled text between the token in front of an accessor list's `{` and the `{` (properties and indexers, initializer included), as a change of its own — carries the maintainer's answer 1C of this run, with the Q1 input/outputs from `01-spec-author.md`. Source: maintainer answer, batch 1.

## Audited SHA

8964209 (audit 1, 10-auditor.md: 2 medium, 2 low findings)
674a320 (audit 2, 15-auditor.md: 1 low finding)
**510cd65 (audit 3, 18-auditor.md: pass) — the audited SHA.**

## Open worklist / next step

- Spec author (01) handed over `shape question` at 4c2f781: item 15 partly open (only trivia between the token before `{` and `{`); item 17 open; item 18 open and decided by round 9 item 18 (b) — no question.
- First batch answered: 1C, 2A.
- Spec author (02) at c41eb83: change doc `sdd/changes/2026-12/parenthesized-conditionals-and-case-patterns.md` (Draft); FMT-BREAK-018/-022 changed, -017/-041/FMT-PIPE-024 text, FMT-INDENT-020 clarified, FMT-INDENT-026 example. Lane check confirmed behavior-change. Offers a batch-2 question on the indentation inside `case not (`/`case 5⏎or (` (A keep FMT-INDENT-026, recommended). Notes `[a ? (b ? 1 : 2) : 3, 4]` reached its layout only on a second pass in its throwaway build — needs an idempotency test.
- Skeptic (03) at 12d4534: proceed; premise holds for 17 and 18; item 17 exposes #2127 (one-line nested conditional inside argument/parameter/attribute-argument list, complex element initializer, collection expression needs two passes) — the parenthesized form, stable today, would join that two-pass path. Change doc gaps listed. No new output question.
- Batch 2: not needed (decision 7).
- Spec author (04) at 846b1ab: amendment done, change doc Accepted, RH5308-001 clarified; decision 6 needs no spec text (FMT-BREAK-013/-022, FMT-PIPE-004 demand it).
- Test implementer (05) at ffa2f97: 3 new regression files + code-fix and node tests; 54 runs fail on head (expected), architecture passes.
- Implementer (06) at 3842ad1/e0bf296: 4 production files, +91/-30, no new type; all tests pass except one disputed test.
- Test implementer (07) at dc6b938: disputed test fixed (no-change assertion); formatter suite 8834 passed.
- Cleaner (08) at 2bbd2b3: clean. Spec checker (09) at 8964209: consistent, no findings. main not moved (47eb0e4); build green.
- Auditor (10) at 5a27226 on 8964209: findings. Repair round 1 worklist:
  1. (medium, same requirement) test the #2127-class accessor-attribute container, bare and parenthesized (`int Q { get; [A(T ? F ? 1 : 2 : 3)] set; }`) → test implementer.
  2. (medium, FC-017) make `ParenthesizedNestedConditionalInATupleAndAnArrayInitializerIsSpreadAndStable` and `CommentsInsideTheParenthesesOfASpreadNestedConditionalAreKept` exact → test implementer.
  3. (low) change doc: add the accessor-list cell and the tuple / array-initializer / one-line switch-arm cells → spec author.
  4. (low, comment) stale remark in `ContinuationJoinRewriter` class comment → cleaner.
- Repair round 1 done: 11 test impl (a8d81c4), 12 spec author (3bd87c1), 13 cleaner (ac4ed4d), 14 spec checker (674a320, consistent).
- Auditor (15) at 718da02 on 674a320: findings 1–4 closed; new finding 5 (low, PR-introduced): unused `using System;`/`using System.Linq;` in `ParenthesizedNestedConditionalLayoutTests.cs`. Hint: long comment line in `ContinuationJoinRewriter.cs`.
- Repair round 2 done: cleaner (16) 9ad7568, spec checker (17) 510cd65 consistent, auditor (18) 8f26133 pass. Two repair rounds used.
- Validator (19) pass; issue manager (20): #2135, #2136. Published PR #2132 at 40a70c7 (Closes #1442, #2127); run note `squad/notes/2026-12-06-fmt-break-parens-unjoinable.md`. CI build-and-test on 40a70c7: success.
- After publishing: `main` moved to daee5b5 (#2133, "RH5308 spec: a one-line conditional is not reported, also with a nested conditional"), conflicting in `sdd/specs/analyzer/RH5308.md`, `sdd/specs/formatter/line-breaks.md`, and `tests/Reihitsu.Analyzer.Test/Formatting/RH5308ConditionalExpressionsShouldBeFormattedCorrectlyAnalyzerTests.cs`; #2133 also adds RH5308 formatter tests. Decision 13.
- Merge flow: spec author (21) resolves the two spec conflicts in the in-progress merge; test implementer (22) resolves the test conflict, checks #2133's new tests against this run's change, and commits the merge; cleaner (23); validator (24); auditor on the merge (25). Then delete sdd/work, push with a final commit without [skip ci].
- Done: 21 spec author, 22 test impl (merge 756fc8c), 23 cleaner clean, 24 issue manager (comment on #2135). 25 auditor: state mismatch (main moved to 157172e, #2131) but merge audit of 756fc8c sound; finding 6 (low, comment only): summary of `VerifyOperatorThatDoesNotStartItsLineIsReported` contradicts RH5308-001.
- Next (decision 14): merge 157172e; spec author (26) resolves the `Uses` row of line-breaks.md; cleaner (27) fixes finding 6 (text-only proof) and formats; validator (28); rely on CI for #2131's overlap. Then note update, delete sdd/work, final push.
