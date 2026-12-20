# Lead — switch-brace-dead-path

- Issue: thoenissen/Reihitsu#950 — `agent-filed` (goals are proposals). Labels: formatter, maintenance. Milestone 1.9.0.
- Branch: `claude/vibrant-babbage-ehqfwl` (session-designated). Draft PR: #2377. Base at claim: `fbb4eb8`.
- Lane: **behavior change** (widened from bug fix, decision 5). Originally claimed: bug fix. Reason: the change removes production code (an unreachable brace-removal path and its guard), corrects two documentation comments, and changes formatter unit/regression tests; it requests no new or changed visible behavior, so no change doc is expected. The issue's own `Lane:` line also proposes bug fix.
- Roles run: skeptic (premise and reachability check), test implementer, implementer, cleaner, spec checker, auditor, validator. Skipped: spec author (bug-fix lane runs it only for a clarification; none is needed yet).

## Issue summary

1. `SwitchCaseBraceRewriter.RemoveBraces` and its guard `BraceTokensCarryCommentsOrDirectives` are claimed unreachable through the formatting pipeline (FMT-SWITCH-008); only three isolated unit tests reach them. Proposal cited by the issue from thoenissen/Reihitsu#919 (Q2; that comment carries the agent footer, so it is agent text, not a maintainer answer): brace removal is not intended behavior; remove the path, the guard, the class-summary sentence about removing braces, and the three tests; brace removal stays a non-goal of `sdd/specs/formatter/switch-case-braces.md`.
2. `SwitchExpressionContributor`'s summary says switch-expression braces align to the `switch` keyword; the code, FMT-INDENT-027, and tests align them to the first token of the governing expression. Proposal cited by the issue from thoenissen/Reihitsu#921 (Q4; agent text likewise): the code is right; correct the summary and rename the regression test `SwitchExpressionArmsRemainAlignedWithSwitchKeyword` to name the actual anchor.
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
| 1 | Skeptic | Adopt the issue's two goals although the cited decisions are agent text? | Yes, both parts | Skeptic confirmed part 1 unreachable through every caller (probe: only the three isolated unit tests reach it) and part 2's code matches FMT-INDENT-027 | The path is unreachable through the pipeline; part 2 is comment and test-name text | — |
| 2 | Skeptic | Who rewords the non-goal sentence in `sdd/specs/formatter/switch-case-braces.md` and drops `BraceTokensCarryCommentsOrDirectives` from `sdd/formatter-architecture.md`? | Run the spec author for this clarification (bug-fix lane allows it) | Spec and docs are the spec author's paths | Spec/doc text only; the non-goal stays | — |
| 3 | Skeptic | Characterization tests for shapes with no coverage (comment after `{`, empty block, pre-C# 11 interpolation)? | No new tests | The run changes no reachable output; `ExistingBlockIsKeptAndBracesTheOtherSections` covers FMT-SWITCH-008 through the pipeline; coverage-first | No output changes | — |
| 4 | Skeptic | Remove the extra stale comments (phase summary first line, rewriter class summary, `BuildSections` summary) and the helper `BraceTriviaCarriesCommentOrDirective` only the guard uses? | Yes, in scope | Same dead path; leaving them would be stale | Comments and dead code | — |
| 5 | Spec author / test implementer | Lane check: `sdd/formatter-architecture.md` is tooling; with the coming production removal and no change doc no lane admits the diff | Widen bug fix → behavior change; the spec author writes a change doc (no visible output changes) | The architecture-doc edit cannot leave the diff: `EveryGuardNameInOwnershipMapResolves` fails once the guard is removed and its name stays | The change doc lists no visible output change; output is unchanged through every caller (skeptic probe) | — |
| 6 | Spec author | Accept the change doc `sdd/changes/2026-12/switch-brace-dead-path.md`? | Accepted by the lead; status set to Accepted in a status-only follow-up before the spec checker | Skeptic ran before; no amendment pending; `Visible output changes`: none | No visible output change listed, so no output-question batch | — |

## Follow-up candidates

(none yet)

## Audited SHA

`a6c9b1d0ebd8bfb572e4c4929cdc0c9e31858014` (main `82ad10a` merged). Verdict: pass, text cleanup (finding #1: two summaries overclaim 'every'/'all' sections get braces).

## Open worklist / next step

- Skeptic done (01-skeptic.md, verdict proceed; no output questions, no follow-ups).
- Spec author done (02, spec/doc clarification). Test implementer done (03: three RemoveBraces tests replaced by `LeavesSingleLineBlockUnchangedWhenNoSectionIsMultiLine`, failing until removal; two tests renamed).
- Change doc written (3e86034), accepted (decision 6); output questions before test implementer: none.
- Implementer done (884468e), cleaner clean (fbda498), change doc Accepted (6891627).
- Spec checker consistent (1a5441e). Merged main 82ad10a. Auditor pass, text cleanup (6915a9d).
- Next: cleaner fixes the two comments; prove text-only against a6c9b1d; validator; publish.
