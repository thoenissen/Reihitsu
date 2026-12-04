# Lead notes — rh1002-builder-conversions

Branch: claude/fervent-rubin-hexc67. Draft PR: thoenissen/Reihitsu#2088.

## Issues
- thoenissen/Reihitsu#2030 — `agent-filed`. RH1002: `ToImmutableHashSet()` / `ToImmutableDictionary()` called on an immutable builder that keeps its own comparer are not reported.

## Lane
behavior-change (requested changed behavior of an existing rule; the issue says it touches RH1002-001 and needs a change doc). Roles: spec author, skeptic, test implementer, implementer, cleaner, spec checker, auditor, validator. None skipped.

## Maintainer answers
- Issue #2030 comment (maintainer decision, triage 2026-11-29): option A. Neither builder-conversion call is reported when the builder keeps its own comparer; the builder's creation (`CreateBuilder`) is where the comparer is judged. This covers the visible output change, so no output question is open for it. The issue's "today's output" was not confirmed by running; the skeptic/test implementer must confirm it.

## Decisions taken
| # | Stage | Question | Decision | Why | Why nothing visible is in question | Commit |
|---|---|---|---|---|---|---|

## Follow-up candidates

## State
Next step: spawn spec author.
