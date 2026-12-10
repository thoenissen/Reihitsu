# Lead — rh5109-fix-follows-formatter

- Issue: thoenissen/Reihitsu#2150 — RH5109-003: the fix lays out a parameter list wrapped only inside a parameter, while the formatter joins it. Label `agent-filed` (goals are proposals). Milestone 1.8.0.
- Branch: `claude/compassionate-darwin-r6vb2v` (session-designated). Draft PR: thoenissen/Reihitsu#2197.
- Slug: `rh5109-fix-follows-formatter`.
- Lane: **behavior-change**. Reason: the issue asks to change a code-fix result that an unchanged spec requirement (RH5109-003) records as today's behavior; that is a visible output change and needs a change doc.
- Roles: spec author → skeptic → test implementer → implementer → cleaner → spec checker → auditor → validator; issue manager before publishing if follow-up candidates exist. None skipped.

## Intake check

`scripts/apply-fix.sh RH5109` on the issue's input (LF and CRLF): the fix keeps the wrap inside the first parameter and puts every parameter on its own line (`fixed (1 action(s), 2 iteration(s))`), exactly as the issue reports. The goal does not hold yet; the run goes on.

## Clarifications

- The only issue comment (triage, 2026-12-07) is under the maintainer's account but carries the agent footer, so by `sdd/policy.md`, *Issue intake*, it is agent text, not a maintainer clarification. It says the issue was given milestone 1.8.0 as a run of its own, with the note that the code-fix layout should follow the formatter. The issue's options A/B are therefore still an open output question for the maintainer.

## Maintainer answers

- Output question 1 (RH5109 fix result for a parameter that spans lines; inputs P, Q, N, O in `01-spec-author.md`): the maintainer chose **A** — the fix lays out the list the way the formatter does; each parameter keeps its own code apart from the formatter's joins, and a parameter that spans lines moves as one piece (as RH5102 does). P, Q, N go onto one line; in O the later line moves with the parameter.
- Output question 2 (RH5109 rule page, `How to fix it`; auditor finding #1): the maintainer chose **A** — the sentence reads: "Either keep all parameters on one line or put each parameter on its own line. The code fix puts each parameter on its own line. When the only line breaks inside the parameters are ones that formatting removes, for example between a parameter's type and its name, the code fix removes them and keeps the list on one line instead." The change doc's *What* bullet and case 11 must match.

## Decisions taken

| # | Stage | Question | Decision | Why | Why nothing visible is in question | Commit |
|---|---|---|---|---|---|---|
| 1 | spec author 02 | The O block of option A shown in question 1 put the moved `2` in the wrong column; under the chosen rule (a multi-line parameter moves as one piece) it shifts with `int b` | Covered by the answered pattern 1A: the answer's reason gives exactly one column; spec examples use the corrected shift; tell the maintainer with the next batch and list in the PR | The rule the maintainer chose admits one output | Decided by answer 1A | 0662db9 |
| 2 | skeptic 03 | Further joins inside a parameter (`ref⏎`, `int⏎[]`, `int⏎?`, `System⏎.Int32`, `global::⏎`, `nameof(⏎K)`, `-⏎1`, `(long)⏎1`, `[A]⏎[B]` → `[A] [B]`, union case-type list) | Covered by answered pattern 1A (the fix lays out as the formatter does; parts keep their code apart from the joins); change doc lists them, *What* bullet stated as examples, not a complete list | Answer 1A's reason gives one output each | Decided by answer 1A | |
| 3 | skeptic 03 | A blank line behind a comma between parameters is kept (formatter keeps it; today's fix drops it) | Covered by answered pattern 1A; listed in the change doc | The formatter keeps it, the answer follows the formatter | Decided by answer 1A | |
| 4 | skeptic 03 | Fix no longer offered when the document has a syntax error | Accept: SHARED-FIX-011, an unchanged requirement, demands it for every fix that formats through the formatter (RH5102 already does); list in change doc and PR Review notes | Unchanged requirement decides it | Unchanged requirement SHARED-FIX-011 | |
| 5 | skeptic 03 | RH5109-003 wording names only FMT-BREAK-012 joins | Accept skeptic's rewording: every join inside a part (FMT-PIPE-035), with examples | Internal spec wording | Spec wording | |
| 6 | skeptic 03 | RH5109 rule page says the fix applies the one-per-line form | Spec author updates the RH5109 page in this run (the normal-case description of what the fix does changes to "one line or one per line") | Page would misdescribe the fix | The new text follows answer 1A | |
| 7 | skeptic 03 | Fix All provider (suspected SHARED-FIX-002 break with nested lambda parameter lists), unsupported-syntax check on the formatted node, layout-only-mode test for a parameter list | Test implementer writes a Fix All test on a nested list and a layout-only-mode test for a parameter list; a failing Fix All test is an adjacent fix in this run (same provider); the unsupported-syntax check is accepted as the skeptic recommends | Same component, small, gets a test | Unchanged requirements (SHARED-FIX-002, SHARED-FIX-010) decide | |

## Follow-up candidates

- The RH5102 rule page says the fix "applies the one-per-line form", which does not describe the one-line result (03-skeptic).
- RH5102-003 uses the same narrowing join wording that RH5109-003 had (03-skeptic).
- Pull the cost-measuring code shared by the three `*CostTests` classes in `tests/Reihitsu.Analyzer.Test` into one test base (09-auditor).

## Progress

- Claimed; intake done.
- Spec author 01: `shape question` (797483d). Output question 1 (boundary P/Q/N/O, options A/B/C) sent to the maintainer as the run's first batch. Answer: 1A.
- Spec author 02: full draft, change doc Draft (0662db9). Lane check: confirmed behavior-change. Visible output changes 1-6 in the change doc; spec author treats all as covered by 1A — lead to check before the test implementer. - Skeptic 03: proceed (56c21c8); decisions 2-7. No output question open: every visible change is covered by 1A or by SHARED-FIX-011. - Spec author 04: amendment done, change doc Accepted (5ab33e8); rule page `How to fix it` reworded (decision 6). PR Review notes must mention: `[A]⏎[B]` gives `[A] [B]` (formatter gives `[A, B]`), the O column correction, the syntax-error withholding, the tab withholding (rare class), and the new rule-page sentence. - Test implementer 05: tests written (7282ebe); 35 RH5109 results fail on unchanged code. Fix All test confirms the SHARED-FIX-002 break on `main` (BatchFixer) — adjacent fix in this run per decision 7. - Implementer 06: tests pass (a39185c); one production file; Fix All → DocumentOrderFixAllProvider (adjacent fix, decision 7). - Cleaner 07: clean (9c448ad), Release build 0 warnings. - Spec checker 08: consistent, no findings (2352aee). Merged origin/main 7257263 (unrelated RH5114 change) as 3227e11. - Build green on 8c98448. Auditor 09 (audited SHA 8c98448, main 7257263): findings — #1 high, undecided output: the rule page's new `How to fix it` sentence states the wrong condition (also in change doc *What* and case 11). Code holds. Output question 2 (rule page text) sent to the maintainer at once; answer 2A. Repair round 1. - Spec author 10 (repair round 1): rule page + change doc carry answer 2A (c3c95e8). Text-only proof against 8c98448: PASS (no compiled change), so the cleaner is skipped (nothing to format or build). - Spec checker 11: consistent. Auditor 12: pass, finding #1 closed. **Audited SHA: 99f94ce29beb515e00f9e50f7fb07e111ed85000.** Validator 13 running. Next: issue manager (3 follow-up candidates), note, delete sdd/work, trigger commit, PR.
