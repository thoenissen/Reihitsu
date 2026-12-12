# Lead — rh5107-fix-through-formatter

- Issue: thoenissen/Reihitsu#1758 — RH5107: the code fix lays out through the formatter instead of a hand-written text edit. `agent-filed` (goals are proposals). Labels: analyzer, maintenance. No comments, so no maintainer clarifications.
- Branch: `claude/stoic-albattani-zmphp4` (session-designated). Draft PR: thoenissen/Reihitsu#2255.
- Slug: `rh5107-fix-through-formatter`.

## Intake check

The goal is a property of the code fix's implementation (lay out through `ReihitsuFormatter`, no own column computation). Read on `main` at 268afcf: the provider still computes `anchorColumn` from the first parameter's position and replaces the comma's line prefix with spaces (`src/Reihitsu.Analyzer.CodeFixes/Rules/Layout/RH5107CommaMustBeOnSameLineAsPreviousParameterCodeFixProvider.cs:88-90`). The goal does not hold yet; the run goes on. Whether any input today gives a fix result that differs from whole-document formatting is not checked by a script here; the skeptic checks the premise.

## Lane

**Behavior change** (widened from bug fix, decision 1; issue's `Lane:` line agrees). Reason: an architecture defect in production code — an analyzer's code fix and the formatter's line-break phase own the same decision (`squad/findings.md`, *Architecture findings*); the intended result changes no visible output, so no change doc is expected. If the delegation changes a fix output, that is an output question and the lane widens to behavior change.

Roles: spec author (clarification only: RH5107-003/-004 describe the hand-written edit and the withheld class) → skeptic (premise check) → test implementer (reproduction / equivalence tests) → implementer → cleaner → spec checker → auditor → validator. Issue manager before publishing if there are follow-up candidates.

## Maintainer answers

- Batch 1, Q1 (shape, `01-spec-author.md` Q1, inputs a, b, c, d, h; aligned case and code inside a parameter unchanged): maintainer chose **A** — the fix lays out the whole parameter list through the formatter, as the RH5109 fix does; inputs a, b, c, d, h get the formatter's layout.
- Batch 1, Q2: maintainer chose **A** — a comment or directive anywhere in the parameter list withholds the fix (as RH5109 does); a comment right behind the comma stays withheld (RH5107-004).

## Decisions taken

| # | Stage | Question | Decision | Why | Why nothing visible is in question | Commit |
|---|---|---|---|---|---|---|
| 1 | after batch 1 | Change doc and lane | Write a change doc; widen the lane to behavior change (adds skeptic on the spec diff and full spec-author pass) | RH5107-003's output changes for inputs a, b, c, d, h | Outputs decided by maintainer answers Q1/Q2 | |
| 2 | after batch 1 | Rule page | Leave `documentation/rules/RH5107.md` unchanged unless the spec author finds it states the changed output | Spec author's recommendation | Nothing on the page changes | |
| 3 | after batch 1 | Continue or fresh spec author | Fresh agent | First agent ~74k tokens, cache cold | — | |
| 4 | after 02-spec-author | Change-doc items 6–9 (one application fixes every comma; type/name line break joined; multi-line parameter moves as one piece; blank line before a comma removed) | Covered by answered pattern Q1-A | Q1-A's reason: the fix lays out the whole list as the formatter / RH5109 fix does — gives exactly one output for each | Decided by maintainer answer Q1 (pattern) | 920df59 |
| 5 | after 02-spec-author | Items 10–11 (comment starting the line after the comma, spec examples T/V, now withholds; comment/directive elsewhere in the list withholds) | Covered by answered pattern Q2-A | Q2-A: a comment or directive anywhere in the list withholds the fix | Decided by maintainer answer Q2 (pattern) | 920df59 |
| 6 | after 02-spec-author | Items 12–13 (tab before a line of a multi-line parameter withholds; syntax error in document withholds) | Not in question | Unchanged shared requirements SHARED-FIX-013 / SHARED-FIX-011 demand them; rare input class | Unchanged requirement demands the output | 920df59 |
| 7 | after 02-spec-author | Rule page How-to-fix text | Accept the change (overrides decision 2) | Old text described the removed comma-line edit and the old alignment rule | Text follows Q1-A | 920df59 |

## Follow-up candidates

- RH5105, RH5106, RH5108 fixes are hand-written text edits on the same parameter list (duplicate layout decision with the formatter); divergence unchecked — `01-spec-author.md`.

## State

- Last step finished: spec author handed over `shape question` (01-spec-author.md, commit 04acb53).
- 02-spec-author: change doc written (920df59). Batch before the test implementer: every visible output change is covered by Q1/Q2 or an unchanged requirement — no stop unless the skeptic raises new ones.
- Next: skeptic on the spec diff; then accept change doc, spec author sets Status: Accepted.
