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
| 3 | Skeptic | User-defined binary operator with an expression-tree candidate binds differently after the rewrite (silent run-time change or CS9342) | Withhold the fix where the binary operator the compiler bound is user-defined, read from the bound operator method, not by modelling overload resolution (FC-044); stated as a clause of RH3004-012 | Rare input class; refuse by its cause | Withholding for a rare class keeps today's output (no fix) | pending |
| 4 | Skeptic | RH3004-012 `Why:` claims non-cast/binary parents never regroup; false for null-forgiving `!` | Spec author corrects the sentence whatever the `!` answer is | Spec text is internal | Spec wording only | pending |
| 5 | Skeptic | Tags of `ParenthesizedCastOperandAndCompoundAssignmentValueAreFixed`, `ConditionalBranchIsFixed` | Retag RH3004-012 alongside RH3004-003, no new tests for those cells | Coverage first | Tests only | pending |
| 6 | Lead | Output batch asked before the skeptic-caused amendment is written | Ask now; one spec-author pass afterwards writes the amendment and the answers | The amendment changes no shown output; saves a second spec-author pass | Process order only | — |

## Follow-up candidates

- From 02-skeptic: an anonymous method passed as an argument where the overloads include an `Expression<...>` parameter (`N(Func<int>)` + `N(Expression<Func<int>>)` → invalid result; `N(Delegate)` + `N(Expression<Func<int>>)` → silent overload change). Pre-existing on main, SHARED-FIX-003; constructor/indexer arguments likely too.

## Worklist / next step

- Spec author done (01, aae74b2). Skeptic done (02, 3e33a50, output question on `!`). Output batch 1 sent to maintainer (cast/binary pair; comment placement; `!`). Answers received (1A, 2A, 3A). Next: fresh spec author for amendment (decisions 3, 4, answers) + Status Accepted; then test implementer.
