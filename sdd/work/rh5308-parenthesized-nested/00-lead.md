# Lead — RH5308 parenthesized nested conditional

- **Issue:** thoenissen/Reihitsu#2135, `agent-filed` (goals are proposals). The premise is about a diagnostic, which is visible output.
- **Slug:** `rh5308-parenthesized-nested`; branch `claude/wizardly-pasteur-rkyr2r`; PR thoenissen/Reihitsu#2471 (draft).
- **Intake check:** goal does not hold on `main` (9d4b0ff). `scripts/apply-fix.sh RH5308` on the issue's input, under LF and CRLF: only `w` (no parentheses) is reported and fixed. Not reported: `v` (`? (b ? 1 : 2)`), `t` (`: (b ? 2 : 3)`), doubled parentheses, and `(b ? 1 : 2) + 1` as a branch. `scripts/format.sh` spreads `v`, `t`, the doubled form, and `a ? (b ? 1 : 2) : 3` on one line; it keeps `(b ? 1 : 2) + 1`.
- **Accepted change docs:** `2026-12/parenthesized-conditionals-and-case-patterns.md` leaves the report expressly to a change of its own, so the goal contradicts none. `2026-12/layout-fix-parts-keep-their-code.md`, question 7, holds an answer on RH5308's fix and a conditional in parentheses.
- **Lane:** behavior-change — the shapes a rule reports change, and the issue names an output question. All roles run; none is skipped.
- **Maintainer clarifications:** none. Both issue comments carry the agent footer; they are proposals.

## Maintainer answers

Questions as worded in `01-spec-author.md`, *Output questions*.

- **Question 1: A.** A branch that is a one-line conditional in parentheses, one pair or several, at any depth of nesting, is reported inside a conditional that spans several lines, and the fix spreads it. A conditional that is only a piece of the branch, and a conditional written on one line as a whole, stay unreported.
- **Question 2: A.** One diagnostic for the whole conditional, on the first misplaced operator, and one fix that lays out all of it, the parts in parentheses included; it is offered in a tuple and in a `for` header too. This replaces the earlier decision that the outer fix keeps the part in parentheses on one line (`2026-12/layout-fix-parts-keep-their-code.md`, change 7).
- **Rule page, last sentence of *Description*: C**, the skeptic's text (option A in `03-skeptic.md`): "A conditional that fits on a single line is not reported, unless it is a branch of a conditional that spans multiple lines, with or without parentheses around it."

## Decisions taken

| # | Stage | Question | Decision | Why | Why nothing visible is in question | Commit |
|---|---|---|---|---|---|---|
| 1 | Spec author | Spec author's follow-up: continue or fresh | Fresh | Context growth 86k with a cold cache | Process only | – |
| 2 | Spec author, skeptic | The fix asks the formatter about the outermost conditional, so every shape the formatter refuses anywhere in it withholds the fix for a diagnostic inside the parentheses, where `main` offers one: a comment behind an outer operator (`? /* note */ 1`) as well as `i + /* n */ i` in the outer condition or a branch | Withheld for the whole class, stated by its cause | Follows answer 2A: the form with parentheses behaves exactly like the one without, whose fix is withheld for these inputs on `main` | Covered by an answered pattern (2A); listed in the PR with *Before* and *After* | 33172ad, 9c9b6dc |
| 3 | Skeptic | A fix for an operator inside the parentheses now also lays out the outer conditional: it joins `s⏎.Length` in another branch and writes a blank line above a comment above the outer `?` | As the fix gives it; the change doc lists it | Follows answer 2A: one fix lays out the whole conditional, and the form without parentheses gives the same output on `main` | Covered by an answered pattern (2A); listed in the PR with *Before* and *After* | 9c9b6dc |
| 4 | Skeptic | Architecture finding: the analyzer, the code fix, and the formatter's `TernaryLineBreakRewriter` would each decide what a nested conditional is (FC-015) | Change the structure in this run: the decision gets one owner in an existing type of `Reihitsu.Core`, which all three use; no new type, well under 100 lines; the formatter's output does not change | The change would otherwise add private copies of a decision whose drift the issue reports, and all three are components the run changes or their counterparts | Internal; the outputs are fixed by the specs, and the formatter's stay as they are | f403255 |
| 5 | Skeptic | Its recommendation on the remaining internal choices (3, 4, 5) | Accepted | No text or behavior changes | Nothing changes | – |
| 6 | Implementer | The two new methods of `SyntaxNodeUtilities` have no direct test | The test implementer adds direct ones before the cleaner | Core tests cover the shared assembly directly (`AGENTS.md`) | Tests only | eb2e55d |
| 7 | Publish | `origin/main` moved to 1ff316b after the audit: it renames an enum in the method of the RH5308 fix this run deletes (a conflict) and makes more rules a warning in the Release build | Merge; the implementer resolves the conflict, the cleaner runs on the merged tree; whether to audit again is decided on what the two change | The conflict sits in a file the implementer owns; the build must be warning-free under the new rules | A merge, no output changes | pending |

## Follow-up candidates

None yet.

## State

- Done: spec author, full draft (`02-spec-author.md`, 33172ad); skeptic (`03-skeptic.md`): the change can proceed.
- Amended (`04-spec-author.md`, 9c9b6dc). Rule page answered: C. No output question is open.
- Answer written, change doc `Accepted` (`05-spec-author.md`, ba70b2d). Tests written (`06-test-implementer.md`, 7d8692a): 77 of 261 `~RH5308` tests fail as intended. Implemented (`07-implementer.md`, f403255), focused tests green. Direct Core tests added (`08-test-implementer.md`, eb2e55d). Cleaned (`09-cleaner.md`, 9c86133). Merged `origin/main` ffdb18c as 45ac431 without a conflict; Release build and `~RH5308` and architecture tests green on it. Spec checker: consistent (`10-spec-checker.md`). Audit: pass, no findings, audited SHA 4bb9f51d02a669b397cf1413d92869f6dfc54da8 (`11-auditor.md`). No follow-up candidates, so no issue manager. Validator: pass on 6b25e81 (`12-validator.md`). The run's note is drafted in `/tmp/note.md`. Next: merge 1ff316b (row 7), cleaner, then publish.
