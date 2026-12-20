# Lead — switch-brace-dead-path

- Issue: thoenissen/Reihitsu#950 — `agent-filed` (goals are proposals). Labels: formatter, maintenance. Milestone 1.9.0.
- Branch: `claude/vibrant-babbage-ehqfwl` (session-designated). Draft PR: #2377. Base at claim: `fbb4eb8`.
- Lane: **bug fix**. Reason: the change removes production code (an unreachable brace-removal path and its guard), corrects two documentation comments, and changes formatter unit/regression tests; it requests no new or changed visible behavior, so no change doc is expected. The issue's own `Lane:` line also proposes bug fix.
- Roles run: skeptic (premise and reachability check), test implementer, implementer, cleaner, spec checker, auditor, validator. Skipped: spec author (bug-fix lane runs it only for a clarification; none is needed yet).

## Issue summary

1. `SwitchCaseBraceRewriter.RemoveBraces` and its guard `BraceTokensCarryCommentsOrDirectives` are claimed unreachable through the formatting pipeline (FMT-SWITCH-008); only three isolated unit tests reach them. Maintainer decision recorded on thoenissen/Reihitsu#919 (Q2): brace removal is not intended behavior; remove the path, the guard, the class-summary sentence about removing braces, and the three tests; brace removal stays a non-goal of `sdd/specs/formatter/switch-case-braces.md`.
2. `SwitchExpressionContributor`'s summary says switch-expression braces align to the `switch` keyword; the code, FMT-INDENT-027, and tests align them to the first token of the governing expression. Maintainer decision recorded on thoenissen/Reihitsu#921 (Q4): the code is right; correct the summary and rename the regression test `SwitchExpressionArmsRemainAlignedWithSwitchKeyword` to name the actual anchor.
- Done when: formatter output unchanged for every existing test input; FMT-SWITCH-008 and FMT-INDENT-027 unchanged.

## Intake check

- Part 1 (dead-path removal): no repository script runs this input — whether a code path is reachable is not a scriptable output. Not checked by script; the skeptic keeps the premise and reachability check. On `main` the path exists (`SwitchCaseBraceRewriter.cs`, `RemoveBraces`, guard, call in `BuildSection`), so the goal does not hold yet.
- Part 2 (text goal): read on `main` — `SwitchExpressionContributor` summary still names the `switch` keyword column; the test `SwitchExpressionArmsRemainAlignedWithSwitchKeyword` still exists. Goal does not hold yet.
- Note: the summary sentence "If all sections are single-line, braces are removed from all sections" stands in `SwitchCaseBracePhase.cs`, not in `SwitchCaseBraceRewriter`.

## Maintainer answers

(none yet)

## Decisions taken

| # | Stage | Question | Decision | Why | Why nothing visible is in question | Commit |
|---|---|---|---|---|---|---|

## Follow-up candidates

(none yet)

## Audited SHA

(none yet)

## Open worklist / next step

- Next: skeptic.
