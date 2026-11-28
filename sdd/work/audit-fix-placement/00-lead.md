# Lead — audit-fix-placement

- Issue: thoenissen/Reihitsu#1589 — `agent-filed` (goals are proposals). Labels: analyzer, maintenance, agent-filed. Milestone 1.6.0.
- Slug: `audit-fix-placement`
- Branch: `claude/squad-1589-qmwsl8` (session-designated)
- Draft PR: #2003
- Base at claim: origin/main `c33770023bcb67d6b37f35254db21ef259c8de87`

## Lane

`bug-fix`. The issue asks for an audit of existing code fixes against an unchanged requirement (SHARED-FIX-003: placement condition and directive-pair split), withholding a fix where it is violated. Withholding to meet an unchanged requirement is a bug fix; if every audited fix holds, the diff is tests only, which a bug-fix claim also covers.

Roles: skeptic (premise and reachability, which fixes and input classes the audit covers), test implementer (reproductions / characterization tests per fix), implementer, cleaner, spec checker, auditor, validator. Spec author runs only for a clarification. Issue manager before publishing if follow-up candidates exist.

## Maintainer clarifications

- Issue comments (maintainer): the run waits for #1971 (narrowed directive guard of the RH72xx using fixes) and #1990 (RH2001 anonymous-member fix case). Both merged into main before the claim (PRs #1996, #1997), so the audit sees them.

## Maintainer answers

1. RH7201–RH7207, a comment directly above the block's first using (no directive in front), reorder moves that using away: **B** — keep today's output; the comment stays on top as the file header (consistent with the 2026-11-28 answer for the case with `#nullable enable` in front). SHARED-FIX-003 gets a clarifying sentence; no test changes (existing `CodeFixKeepsNamespaceIndentationBelowAHeader` tests pin it).
2. Escalation 10, RH5406/RH5407 and formatter, a conditional (or region) group starting inside an unbraced body and ending behind it: **A** — not declared unsupported; the fix is withheld (diagnostic stays) and the formatter leaves the `if` as written.

## Decisions taken

| # | Stage | Question | Decision | Why | Why nothing visible is in question | Commit |
|---|---|---|---|---|---|---|
| 1 | skeptic | Guard precision for the new brace-split guards | Skeptic option A: withhold when the braced span holds a `#pragma warning`/`#nullable`/`#line` directive while a same-kind directive stands outside it; for statement braces also an unbalanced conditional or region directive | Cheap kind-and-position check, no pragma-pair modelling (FC-044); keeps the existing lone-disable tests | Withholding a fix for a rare class (AGENTS.md, Code-fix coverage) | |
| 2 | skeptic | Where the expression-body guard lives | Fix side only (`ExpressionBodyToBlockCodeFixProviderBase` registration), not `BlocksRewrite` | `BlocksRewrite` also drives reporting (SHARED-BODY-001) and the formatter (FMT-STRUCT-007) | Diagnostics and formatter output stay unchanged | |
| 3 | skeptic | RH7310: comment directly above an empty region whose `#endregion` is directly followed by code | Withhold the fix (skeptic option 2) | SHARED-FIX-003's reason (the comment would describe other code) applies; rare class; cheap check | Withholding for a rare class | |
| 4 | skeptic | Architecture finding FC-005: each brace-adding fix guards its own subset of directive kinds | One shared Core check ("a directive inside the span with a same-kind or partner directive outside it") used by RH3202–RH3208 and RH5405–RH5407 (and the formatter guard of decision 5); RH7004 left as is | Two or three consumers; avoids a second statement of the rule; small, no new public surface beyond a helper method | Internal structure | |
| 5 | skeptic | Formatter `ControlFlowBraceTransform` braces an if/else body holding a conditional group that ends behind the body (other build loses `}`) | Adjacent fix: leave the construct as written (guard), with a regression test | Defect against unchanged FMT-STRUCT-024 / FMT-PIPE-003; few lines; counterpart of the statement-brace fix; lane stays bug-fix | Brings the formatter back to unchanged requirements; leaving a construct as written for a rare class | |
| 6 | skeptic | Issue goals (agent-filed) | Drop RH3204 (wraps nothing); "Done when" read under Coverage first (existing tests count; no test for unreachable RH5405); out-of-scope families as listed in 01-skeptic.md | Evidence in 01-skeptic.md | No visible output involved | |
| 7 | skeptic | SHARED-BRACE-003 sentence "a directive between two lines of a body … does not withhold the fix" contradicts SHARED-FIX-003 | Spec author clarification: narrow it to directives whose effect does not cross a new brace | Two requirements contradict; SHARED-FIX-003 is the principle the issue enforces | Withholding for a rare class; spec wording internal | |
| 8 | spec author | Spec author's choices (02-spec-author.md): over-broad same-kind guard stated as a decision; `#line` covers every form; RH7310 comment case only in RH7310-005, SHARED-FIX-003 not widened; FMT-STRUCT-003 covers only the conditional case | Accepted as written | Matches decisions 1, 3, 5 and answer 2A; a pragma/nullable split by the formatter's if-braces changes no compiled meaning and stays out of scope | Withholding for rare classes; spec wording internal | f5a9de8 |
| 9 | test implementer | RH7310-005: does a `}` directly below `#endregion` withhold the fix? | Yes, the literal reading; test `NoFixIsOfferedForACommentAboveTheRegionWhenTheClosingBraceFollowsTheEndRegionDirectly` stays; the test implementer's follow-up candidate for it is dropped | Requirement text says so; cheap check; withholding for a rare class is safe | Withholding for a rare class | 036847b |
| 10 | implementer | Architecture finding: Core already has `SyntaxTriviaUtilities.SplitsDirectivePair` (used by RH7004), which implements SHARED-FIX-003's split definition by pairing; the run added a second rule (`ContainsDirectiveWithPartnerOutside`, kind comparison) for RH3202–RH3208 and RH5405–RH5407 | Change the structure in this run: every brace-adding fix of the run uses `SplitsDirectivePair`; the kind comparison and `ContainsDirectiveWithPartnerOutside` go; SHARED-BRACE-003 and SHARED-BODY-005 state the withheld case by pointing at SHARED-FIX-003's definition instead of a kind rule. Supersedes decision 1. The formatter guard keeps FMT-STRUCT-003's scope (conditional groups only). Routed spec author → test implementer → implementer | The narrow fix added a second statement of one rule (README, Architecture findings); the existing helper already serves a caller and needs no modelling beyond what is in main | The `…UnrelatedPragmaWarningStandsOutsideIt` inputs return to main's output (fix offered); every other case is withholding for a rare class | cd43f0b, 6b89375, e4f2707 |
| 11 | implementer | 3 Fix All tests mark the remaining diagnostic in the fixed source but do not enable markup for the fixed state | Test configuration repair (MarkupMode.Allow for FixedState/BatchFixedState, existing RH8309 pattern); expected text unchanged | The assertion's intended output is unchanged; only the harness setting is wrong | Expected outputs unchanged | 6b89375 |
| 12 | auditor | Audit #1 (RH7310 guard reads the source line below `#endregion`, but the removal also drops blank lines in front of a closing brace, so blank-then-`}` is fixed while `}`-direct is withheld) | Reverse decision 9: a comment that ends up directly above a closing brace keeps the fix. RH7310-005 withholds only when the code the comment would end up above is not a closing brace; blank-then-`}` and `}`-direct both keep the fix; `NoFixIsOfferedForACommentAboveTheRegionWhenTheClosingBraceFollowsTheEndRegionDirectly` flips; a blank-then-`}` test is added. Repair round 1: spec author → test implementer → implementer | A comment above `}` describes no other code (SHARED-FIX-003's reason does not apply); one answer for one output; narrower refusal | Both inputs keep the fix as on main | 823be9a, 6a743a7, b139002 |
| 13 | auditor | Audit #2 (dead fallback for a missing `;` in `BracesWouldSplitDirectivePair`) | Remove the dead branch (implementer, same round) | Documents with syntax errors never reach the provider | Internal | b139002 |

## Follow-up candidates

- RH7310-004 wording may not cover a comment directly above the region (fix keeps the blank line below `#endregion`); wording only — 02-spec-author.md

## State

- Skeptic done: `01-skeptic.md` (commit 2a95077). Verdict: proceed narrower + output question.
- Answers received: 1B, 2A.
- Spec author done (f5a9de8); lane check confirmed bug-fix (docs only so far).
- Test implementer done (036847b): reproduced; 37 analyzer + 4 formatter tests fail on head; `#line` (numeric and span forms) is reported and reproduced.
- Implementer done (8dc1854, badf5d7): 38/41 pass; 3 disputed (decision 11); architecture finding (decision 10).
- Spec author follow-up done (cd43f0b, 05-spec-author.md); its internal choices accepted (SHARED-FIX-003 unchanged; no #line example).
- Test implementer follow-up done (6b89375); spec Uses-row repair (bb0e790); implementer follow-up done (e4f2707, 07f0c54): all tests pass; production +135/-10 in 7 files, no new type.
- Cleaner clean (2a00b3c); spec checker consistent, no findings (37cc845); merged origin/main 76f7166 (no conflict), Release build green.
- Audit 1 (a345aee, base 76f7166): findings #1 medium, #2 low → repair round 1 (decisions 12, 13).
- Repair round 1: spec author 823be9a, tests 6a743a7, implementer b139002 (all tests pass).
- Cleaner clean (2c55952); spec checker consistent (36762c3); audit 2 (repair only) passes at a868e33. **Audited SHA: 36762c3** (base 76f7166). Hint (nested array initializer region) not acted on: region inside a member is FMT-UNSUP-023 rare.
- Next: validator → lane check → (issue manager for follow-ups) → note, delete sdd/work → trigger commit → PR.
