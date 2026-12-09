# Lead — thoenissen/Reihitsu#1081

- Issue: thoenissen/Reihitsu#1081 — `agent-filed` (goals are proposals). Milestone 1.8.0.
- Slug: `sibling-braces-unicode-eol`
- Branch: `claude/great-galileo-tc9s40` (session-designated); draft PR thoenissen/Reihitsu#2184.
- Lane: **tests** (specs and tests for existing behavior).

## Issue, as it stands

The issue body (an agent summary of a 2026-10-18 maintainer answer) asked for two clarifications with no production change. Its later update and agent comments narrow it:

- Item 1, standalone block: superseded by RH5025-005 — not part of this run.
- Item 2, lone `\r` in FMT-PIPE-007: already stated on `main` — not part of this run.
- Remaining goal A: RH5025 reports the blank line above an opening brace that starts a sibling of the element above it — an initializer element (`{ "a", 1 },` blank line `{ "b", 2 }`), a switch-expression arm whose pattern starts with `{` (`{ Length: 0 } => 0,` blank line `{ Length: 1 } => 1`), and a braced switch section (`case 1:` blank line `{`). RH5025-001 lists only braces that continue the code above; state the sibling braces, and adjust the rule page if it only speaks of a declaration and its brace. The region shape (blank line below `#region`) is not part of this issue (RH5025-007 already covers it).
- Remaining goal B: the formatter's line-ending detection counts U+0085, U+2028 and U+2029 as `\n` (an issue comment: a file with three U+2028 and one `\r\n` comes out all `\n`). State it in FMT-PIPE-007.
- Done when: both behaviors are in the specs and covered by tests tagged with requirement IDs.

## Intake check (against `main` 09320fb)

- Goal A: `scripts/apply-fix.sh --diagnostics-only RH5025` on a fixture with all three sibling shapes — all three blank lines reported (LF and CRLF). The behavior holds; RH5025-001's text does not state it. Existing test `VerifyBlankLineBelowCommentAboveInitializerElementIsReported` (RH5025-007) touches the initializer-element shape below a comment only.
- Goal B: `scripts/format.sh` on `class C<U+2028>{<U+2028>void M(){}<U+2028>int x;\r\n}` and the same with U+0085 — every line break of the result is `\n`. The behavior holds; FMT-PIPE-007 says "a line break of a single character, such as a lone `\r`, MUST count as `\n`", without naming the Unicode terminators; no FMT-PIPE-007 test found that pins Unicode terminators in detection.
- Result: requested behavior holds, not pinned → tests lane (`coverage-first.md`). PR keeps `Closes #1081`.

## Roles

Run: spec author (spec text, rule page) → skeptic (spec against the code) → test implementer → cleaner → spec checker → validator. Skipped by the lane: implementer, auditor.

## Maintainer answers

- Output question 1 (RH5025 rule page text: A new text covering list elements that begin with a brace / B page unchanged): **A** — the spec author's page text of 80cd77e stays.

## Decisions taken

| # | Stage | Question | Decision | Why | Why nothing visible is in question | Commit |
|---|---|---|---|---|---|---|
| 1 | Intake | Lane | tests | Both remaining goals already hold on `main` and lack spec text and tagged tests | No output changes; specs describe existing output | claim |
| 2 | Intake | Issue items 1 and 2 (standalone block, lone `\r`) | Out of the run | Superseded by RH5025-005 / already on `main`, per the issue's own update | Nothing changes | — |
| 3 | Spec author | Sibling braces as a new RH5025-008 instead of widening RH5025-001 | Accept | Its reason differs from "continues the code above" | Spec structure is internal; diagnostics unchanged | 80cd77e |
| 4 | Spec author | RH5025-008 also names list-pattern and positional-pattern subpatterns that begin with a property pattern | Accept as the answered pattern of #1059 Q2 reading A (a blank line above a brace that starts a sibling stays reported) | The answer's reason gives one output for these siblings: reported, which is what `main` does | Matches today's output; no diagnostic changes | 80cd77e |
| 5 | Spec author | FMT-PIPE-007 changed in place, no new requirement | Accept | Same requirement, the Unicode terminators are instances of "a line break of a single character" | Output unchanged | 80cd77e |
| 6 | Spec author | Rule page RH5025 text widened | **Withdrawn after skeptic (02):** no maintainer answer covers the page, and `blank-line-sole-owner.md` kept the page as is → output question 1 | — | — | — |

| 7 | Skeptic | RH5025-008 leaves the first list element undecided | Drop the "follows an earlier element" condition so the spec states today's output (first element reported too, RH5022 reports the same line) | Matches `main` and the double report RH5025-005 already accepts for the first block statement | Today's output, unchanged | pending |
| 8 | Skeptic | RH5025-001's list reads as complete but eight more shapes are reported | Make the list open ("such as") | Spec wording; states today's output without enumerating | Diagnostics unchanged | pending |
| 9 | Skeptic | SHARED-FIX-008 names only a lone `\r` | Leave it | Outside the run's goals; not wrong | Nothing changes | — |
| 10 | Skeptic | Intake claimed no FMT-PIPE-007 test pins Unicode terminators | Corrected: the all-one-terminator sentence is pinned; only the mixed and tie cells need tests | Skeptic 02 named the two existing tests | — | — |

## Follow-up candidates

(none yet)

## Next step

Skeptic done (02, 1eb4c51). Output question 1 answered A. Next: spec author follow-up (decisions 7, 8, the answer, nothing else), then test implementer with cells from 02.
