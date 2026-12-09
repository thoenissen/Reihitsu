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

(none yet)

## Decisions taken

| # | Stage | Question | Decision | Why | Why nothing visible is in question | Commit |
|---|---|---|---|---|---|---|
| 1 | Intake | Lane | tests | Both remaining goals already hold on `main` and lack spec text and tagged tests | No output changes; specs describe existing output | claim |
| 2 | Intake | Issue items 1 and 2 (standalone block, lone `\r`) | Out of the run | Superseded by RH5025-005 / already on `main`, per the issue's own update | Nothing changes | — |

## Follow-up candidates

(none yet)

## Next step

Spawn spec author (01).
