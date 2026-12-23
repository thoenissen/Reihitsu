# Lead state: directive-final-line-break

- Issue: thoenissen/Reihitsu#1082, `agent-filed` (goals are proposals). Related: thoenissen/Reihitsu#1040 (Q1, Q3).
- Branch `claude/amazing-thompson-8v5wp5`, draft PR thoenissen/Reihitsu#2456.
- Lane: **behavior-change** — FMT-CLEAN-007 changes, so a change doc comes first. Roles: all; none skipped.

## Intake check

The goal does not hold on `main` (`dedcf31`). Fixtures run through `scripts/format.sh`, then `scripts/apply-fix.sh --diagnostics-only RH5603` on its output (LF and CRLF alike):

| Input's end | Formatted end | RH5603 on the formatted file |
|---|---|---|
| `#pragma warning restore CS1591⏎⏎` | keeps one `⏎` | reported |
| `#if NEVER⏎int ignored;⏎#endif⏎` | keeps `⏎` | reported |
| `#pragma warning restore CS1591 // end⏎` | keeps `⏎` | reported |
| `/// x⏎` | keeps `⏎` | reported |
| `/// x` (no final break) | none | not reported |
| `#if NEVER⏎#endif` (no final break) | none | not reported |
| only `#pragma warning disable CS1591⏎···` | `#pragma warning disable CS1591⏎` | reported |
| only `#pragma warning disable CS1591⏎⏎⏎` | `#pragma warning disable CS1591⏎` | reported |

## Issue text and comments

The issue and its comments state decisions attributed to the maintainer (2026-10-18, 2026-11-14), but the text is agent-written (`sdd/policy.md`, *Issue intake*), so the visible changes are confirmed as output questions. The comments add two cases to the issue: a file whose last content is a `///` comment, and a file without tokens besides directives, including one whose last line holds only whitespace.

## Maintainer answers

None yet.

## Decisions taken

| # | Stage | Question | Decision | Why | Why nothing visible is in question | Commit |
|---|---|---|---|---|---|---|

## Follow-up candidates

None yet.

## Next step

Spec author (`01-spec-author.md`).
