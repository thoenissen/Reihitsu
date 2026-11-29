# Lead — rh3002-shared-parse-check

- Issues (prompt order): thoenissen/Reihitsu#1603 (agent-filed), thoenissen/Reihitsu#877 (agent-filed). Both goals are proposals.
- Branch: `claude/upbeat-heisenberg-1wssgd` (session-designated). Draft PR: #2036.
- Slug: `rh3002-shared-parse-check`
- Lane: **bug fix**.
  - #1603: moves RH3002's private generic-name scan onto the shared `RewriteParseUtilities` check, settles the overlap with `TokenSeparationUtilities.WouldMergeIntoOneToken`, and bounds the recursion of `HaveSameTokensAndStructure`. Production paths, no visible output change intended, so no change doc: bug fix.
  - #877: RH3002 guards backed or replaced by an exact re-parse check (item 1), a per-tree decision cache (item 2), cancellation in the bound test helper (item 3), and fixture hygiene (item 4). Production and test paths, no visible output change intended (the issue forbids changing RH3002's ID, severity, message, or documentation unless required): bug fix.
  - Shared mechanism: the RH3002 decision "does removing this pair still parse the same", and who owns it.
- Roles run: skeptic → test implementer → implementer → cleaner → spec checker → auditor → validator. Spec author only on a clarification. Issue manager before publishing if follow-up candidates exist.
- Maintainer clarifications: triage comments on both issues carry the agent footer, so they are agent text, not maintainer clarifications. Their content: #1603 overlaps item 1 of #877; whichever runs first should cover or narrow the other. Both are in this run.

## Maintainer answers

(none yet)

## Decisions taken

| # | Stage | Question | Decision | Why | Why nothing visible is in question | Commit |
|---|---|---|---|---|---|---|
| 1 | skeptic | Architecture finding: RH3002 guards and `RewriteParseUtilities.ParsesAsWritten` both own "removal parses the same" (`for (await (task); ; )` disagrees) | Change the structure in this run: the shared re-parse backs the guards as a veto on every pair the guards would report; guards and private scanner stay for Fix All joint model and pair choice | Refusing in the fix alone leaves a diagnostic RH3002-004 / SHARED-DIAG-011 forbid, and a narrower guard is another parser model (FC-044); the veto reads the computed result | Only the `await`-first-for-initializer member changes, and unchanged RH3002-004, SHARED-DIAG-011, SHARED-FIX-003 demand it; 0 of 389 fixture pairs vetoed | |
| 2 | skeptic | What text the veto re-parses | The exact text the fix writes, from one replacement builder shared by veto and fix (no second owner of the replacement text, FC-015) | A bare removal would wrongly veto `return(value)` | Internal | |
| 3 | skeptic | Order and shape of the `HaveSameTokensAndStructure` bound | Bound it before or with the veto; answer exactly (iterative comparison preferred over a throwing stack guard) | The veto puts the comparison on the analyzer path, where a stack overflow kills the compiler/IDE | No output changes; a crash becomes an answer | |
| 4 | skeptic | #1603 goal "RH3002 holds no private copy" | Narrowed: the shared check decides the parse question as a veto; the scanner stays for Fix All and pair choice. `Closes #1603`, departure stated in the PR | Replacing the scanner would change which pair of two is reported (visible) | Narrowed goal changes nothing beyond spec-demanded output | |
| 5 | skeptic | `WouldMergeIntoOneToken` subsumed? | Not subsumed; stays as the spacing decision with its documented scope | It decides where a space goes; `ParsesAsWritten` only checks a result | Internal | |
| 6 | skeptic | #877 item 1 replace or back | Back (= decision 1); measured cost in the skeptic handover goes into the PR's Review notes | Replace changes pair choice (visible) | Backing vetoes 0 fixture pairs | |
| 7 | skeptic | #877 item 2 cache | Keep: one tree-scoped callback deciding every pair with a local map, no shared/static state | Shares nothing; 0/1120 decisions differ | Decision-preserving | |
| 8 | skeptic | #877 item 3 | Keep: linked `CancellationTokenSource` cancels on bound trip; limit (between callbacks) stated | Test-only | Test-only | |
| 9 | skeptic | #877 item 4 fixture hygiene | Dropped, except fixtures the run edits anyway; `Closes #877` with the departure stated | ~100 fixtures, no assertion gain, risk of breaking implicit-use members | Test-only | |
| 10 | skeptic | Follow-up candidate: RH3002-002 receiver list omits `typeof`/interpolated string | Dropped, no issue | Not a defect; the spec's list decides it | Nothing changes | |
| 11 | test implementer | `await ((task))` as first `for` initializer: which pair is reported | Inner reported, outermost stays, as `NestedParenthesesAroundAwaitOperandInFirstForInitializerKeepOnePair` asserts | RH3002-004 requires one stays and one is reported; RH3002-006's clause and its Why ("where the position needs the pair, keeping the outermost one") decide the outermost stays; the fixed text is identical either way | Decided by unchanged RH3002-004/-006; fix result is the same text under both readings | |
| 12 | implementer | Veto re-parses the pair alone or with the reported fixable pairs inside it; where the builder lives | With the inner reported pairs, innermost first; `CreateReplacement` and `IsFixable` moved to the analyzer as `internal static`, the fix calls them | Needed for decision 11; one owner of the replacement text, no new type, +137/-51 production | Fix text unchanged; all 281 RH3002 tests green | 5f66521 |
| 13 | auditor 06 | Finding 1: veto's `ReplaceNodes` throws `InsufficientExecutionStackException` for a pair at the deep end of a ~20000-term chain (AD0001, file loses all RH3002) | Repair round 1. Rare input class: refuse it in the veto — when the stack guard trips, the guards' decision stands for that pair (base output); the tree callback never throws | Rare class (code nobody commonly writes); keeping base output needs no modelling | Keeps `main`'s output for that class | |
| 14 | auditor 06 | Findings 2 (bound helper counts AD0001 as a diagnostic) and 3 (stale `decisions` comment) | Repair round 1: 2 to the test implementer, 3 to the implementer | PR-introduced | Test and comment only | |
| 15 | auditor 06 | Hints: pre-existing `ReplaceNode` stack throws in RH3001/3005/3101/3105/3002 fixes at ~20000 depth; guards treat vetoed inner pairs as removed (no disagreeing input found) | Dropped, no follow-up | The first serves only a rare input class (policy, *Code-fix coverage*); the second has no input showing a defect | Nothing changes | |
| 16 | auditor 11 | Veto cost on a single statement with thousands of reported pairs (5000 `F((a))` terms: 87.6 s head vs 1.7 s base) | Accept; state the cost model and these numbers in the PR's Review notes | Cost is reported pairs × member size, as decision 6 measured (~1-2 ms per diagnostic in realistic members); the input is rare and machine-generated in shape | Same diagnostics reported; only time differs | |

## Follow-up candidates

(none; the skeptic's one candidate dropped, decision 10)

## State

- Last step: test implementer 02 (fd9c0ac tests, 331b9b4 handover): #1603 reproduced (8 RH3002 failures, 3 Core deep tests crash the host until the bound lands).
- Implementer 03 (5f66521 code, cc73b7a handover): all tests green in Debug.
- Cleaner 04 (cd165ca): clean, Release 0 warnings.
- Spec checker 05 (2ccac68): consistent. origin/main not ahead; no open output questions.
- Auditor 06 (6dbf7fc) on audited head 8421c9b, base 9be4ad2: findings 1 (high), 2 (medium), 3 (low).
- Repair round 1 worklist: test implementer 07 (tests for finding 1 shapes; finding 2), then implementer 08 (finding 1 refusal; finding 3), cleaner 09, spec checker 10, auditor 11 on the repair only, then validator.
- Test implementer 07 (ea14f26, 9b32af0): 3 failing tests for finding 1, helper fixed.
- Implementer 08 (ae7a638, caf8ae1): findings 1 and 3 fixed, 284 RH3002 green.
- Cleaner 09 (87f529a): clean.
- Spec checker 10 (70a6e3c): consistent.
- Auditor 11 (3edaf18): pass. Audited SHA: b8ac9b0. Repair rounds used: 1.
- Next: validator 12, then publish.
