# Lead — RH3004 operand parentheses

- Issue: thoenissen/Reihitsu#1436 — `agent-filed` (goals are proposals). Milestone 1.8.0. No maintainer comments.
- Slug: `rh3004-operand-parentheses`
- Branch: `claude/focused-hypatia-d7xky1` (session-designated); draft PR thoenissen/Reihitsu#2189
- Base at claim: origin/main 2e9d7af
- Lane: **behavior change** — the issue asks the RH3004 fix to be offered (with parentheses) where RH3004-005 now withholds it: a requested change of a code-fix result, needing a change doc.
- Roles: spec author → skeptic → test implementer → implementer → cleaner → spec checker → auditor → validator (all run). Issue manager only if follow-up candidates exist.

## Intake check

`scripts/apply-fix.sh RH3004` over the issue's four examples on main 2e9d7af (fixture outside the repo):

- Goal 1 (`static`/`async` kept on the lambda): **already holds** — `static delegate (int x) { return x; }` → `static (int x) => x`. Specified by RH3004-003 (change doc `sdd/changes/2026-11/rh3004-keeps-static.md`, Accepted) and pinned by `tests/Reihitsu.Analyzer.Test/Clarity/RH3004UseLambdaSyntaxModifierTests.cs`. Not part of the run's work (see Decisions taken #1).
- Goal 2 (cast operand / binary operand wrapped in parentheses): **does not hold** — all three operand examples get no fix (RH3004-005 withholds). The run goes on for this goal.

## Maintainer answers

Batch 1 (before the test implementer), answered "as recommended":

1. Cast and binary operands (`+`, `??`, between two operators; expression and block bodies, `static` kept): **A** — the fix is offered and writes the lambda inside one pair of parentheses, as the change doc's entries 1–3 show. Positions already in parentheses, `=`/`+=` values, `?:` branches and arguments stay without a pair.
2. Comment between the operand and the operator (`delegate () { } /* c */ + q`): **A** — the comment stays behind the closing parenthesis: `(() => { }) /* c */ + q`.
3. Anonymous method followed by the null-forgiving `!`: **A** — the pair is added: `(() => s)!` and `(() => { })!` (today `() => s!`). The list of pair parents (cast, binary operator, null-forgiving `!`) was stated as complete.

## Decisions taken

| # | Stage | Question | Decision | Why | Why nothing visible is in question | Commit |
|---|---|---|---|---|---|---|
| 1 | Intake | Issue goal "keep `static`/`async`" already holds on main and tests pin it | Drop it from the run's work; PR states it already holds | `agent-filed` goal; the intake check shows it holds and is pinned | Output unchanged from main | — |
| 2 | Spec author | Retire RH3004-005 and add RH3004-012, or rewrite RH3004-005 in place | Retire and add (as drafted) | The requirement's meaning reverses; a new ID keeps old test tags from silently claiming the opposite behavior | Requirement IDs are internal | aae74b2 |
| 3 | Skeptic | User-defined binary operator with an expression-tree candidate binds differently after the rewrite (silent run-time change or CS9342) | Withhold the fix where the binary operator the compiler bound is user-defined, read from the bound operator method, not by modelling overload resolution (FC-044); stated as a clause of RH3004-012 | Rare input class; refuse by its cause | Withholding for a rare class keeps today's output (no fix) | 4dffea1 (spec) |
| 4 | Skeptic | RH3004-012 `Why:` claims non-cast/binary parents never regroup; false for null-forgiving `!` | Spec author corrects the sentence whatever the `!` answer is | Spec text is internal | Spec wording only | 4dffea1 |
| 5 | Skeptic | Tags of `ParenthesizedCastOperandAndCompoundAssignmentValueAreFixed`, `ConditionalBranchIsFixed` | Retag RH3004-012 alongside RH3004-003, no new tests for those cells | Coverage first | Tests only | pending |
| 6 | Lead | Output batch asked before the skeptic-caused amendment is written | Ask now; one spec-author pass afterwards writes the amendment and the answers | The amendment changes no shown output; saves a second spec-author pass | Process order only | — |
| 7 | Test implementer | `delegate () { return 1; } /* c */ + h` — comment behind `}` of a single-return anonymous method in an operand position: block body or expression body? | Answered pattern of answers 1A and 2A: `(() => 1) /* c */ + h` | 1A's reason: the output is what today's fix gives with the parentheses written by hand; 2A puts the comment behind the pair, between operand and operator. Today's fix on `(delegate () { return 1; }) /* c */ + h` gives `(() => 1) /* c */ + h` (apply-fix on 934da93's base, LF and CRLF) — one output | Decided by the answers' reasons (maintainer.md, answered pattern); listed in the PR's Review notes | 07540a5 (spec) |
| 8 | Implementer | User-defined operator only among `CandidateSymbols` (binary expression failed to bind) | Keep withholding | Unbound operator in code that does not compile; withholding is the safe side and keeps today's output | Keeps today's output (no fix) on non-compiling code | 4eb5a2f |
| 9 | Audit 1 | Finding #1: user-defined operator reached through parentheses or `!` (`d + (delegate…)`, `d + delegate…!`) rebinds to the `Expression` overload | Repair round 1: widen the RH3004-012 user-defined clause to walk up through parentheses and null-forgiving `!` before reading the bound operator; tests; code | Same requirement; refuse the rare class by its cause | Withholding for a rare class (maintainer.md) | e296c5a (spec) |
| 10 | Audit 1 | Findings #2 (summary, candidate-branch test gap) and #3 (SHARED-FIX-010 asked about the pair plus trivia instead of the lambda) | Repair round 1: implementer fixes summary and the node asked; test implementer adds the candidate-branch test | PR-introduced / same requirement | Internal; #3 changes no output today | b238943, 4ca7342, e8e84cd |
| 11 | Audit 1 | Spec checker cosmetic: three blank lines in change doc | Spec author fixes it in the repair round | Text only | Change doc text | e296c5a |
| 12 | Repair 1 | Change doc entry 6: four inputs main fixes (wrongly: rebinding or broken result) now get no fix — ask the maintainer? | No question; the PR names the withheld class under Review notes | maintainer.md: withholding a fix for a rare input class puts nothing in question | Rare class (user-defined operator with an Expression overload, operand behind `( )`/`!`) | e296c5a |
| 13 | Repair 1 | No test for finding #3 (old and new SHARED-FIX-010 question agree on every current input) | Accept without a test | No input can tell them apart today | Output unchanged | e8e84cd |
| 14 | Repair 1 | The walk through `( )`/`!` reuses `ValueTransparencyUtilities.GetOutermostTransparentWrapper` (SHARED-DIAG-005) while RH3004-012 states its own walk | Spec author makes RH3004-012 refer to the SHARED-DIAG-005 wrappers and adds it to `Uses`, so the rule is stated once | Avoid one rule stated in two places | Spec text only | 53891c5 |

## Follow-up candidates

- From 02-skeptic: an anonymous method passed as an argument where the overloads include an `Expression<...>` parameter (`N(Func<int>)` + `N(Expression<Func<int>>)` → invalid result; `N(Delegate)` + `N(Expression<Func<int>>)` → silent overload change). Pre-existing on main, SHARED-FIX-003; constructor/indexer arguments likely too. Extended by 04-test-implementer: `d += delegate () { return 1; }` with `operator +(D, Func<int>)` and `operator +(D, Expression<Func<int>>)` gives an invalid result on main (same cause). Extended by 10-auditor: `d + (b ? delegate () { return 1; } : null)` → `d + (b ? () => 1 : null)` fails with CS9342/CS0173 (same cause, on main).
- From 05-spec-author: RH3004-003 reads two ways outside operand positions when a comment stands behind the closing `}` of a single-return anonymous method — `N(delegate () { return 1; } /* c */);` today keeps a block body; other reading `N(() => 1 /* c */);`. After this run the result depends on the position. Open output question, carried by the follow-up (question in 05-spec-author.md).

## Worklist / next step

- Spec author done (01, aae74b2). Skeptic done (02, 3e33a50, output question on `!`). Output batch 1 sent to maintainer (cast/binary pair; comment placement; `!`). Answers received (1A, 2A, 3A). Spec amendment done (03, 4dffea1, change doc Accepted). Test implementer done (04, 934da93, 31 RH3004 tests fail as expected). Spec author 05 done (07540a5). Tests 06 done (b907510; operand class 27 fail as expected). Implementer done (07, 4eb5a2f; 258 RH3004, 14395 analyzer, 282 architecture pass in Debug). Cleaner done (08, 9ed90ea, clean). Spec checker done (09, d2c2524, consistent; cosmetic: three blank lines in change doc "Unchanged" — route to spec author with any auditor doc findings). Main merged: up to date. Auditor 1 done (10, c81ebc6, audited 3d294b5, findings #1 high, #3 medium, #2 low). Repair round 1 of 3: spec author (11, e296c5a done) → test implementer (12, b238943 done) → implementer (13, e8e84cd/5399ea7 done) → spec author (14, 53891c5 done) → cleaner (15, clean) → spec checker (16, 8e77a0d, consistent) → auditor (17) → validator (18) → cleaner (14) → spec checker (15) → auditor on repair only (16) → validator.
