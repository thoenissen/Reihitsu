# Lead state — pragma-blank-line-placement

| | |
|---|---|
| Issue | thoenissen/Reihitsu#2363 — `agent-filed` (goals are proposals) |
| Branch | `claude/wizardly-maxwell-0g9sq6` (designated by the session) |
| Draft PR | #2495 |
| Lane | behavior-change — the issue names an output question on formatter output |
| Roles run | spec author, skeptic, test implementer, implementer, cleaner, spec checker, auditor, validator; issue manager when there are candidates marked `issue` |
| Roles skipped | none |

Intake check: the issue's input run through `scripts/format.sh` on `main` (0aabc44) keeps every gap as written (only the final line break changes). The goal — a decided placement — does not hold yet; the run goes on.

Maintainer clarifications: none on the issue (no comments).

## Maintainer answers

_None yet._ Earlier answers that stand until changed are in `sdd/changes/2026-12/blank-lines-members-types.md`, *Which cases follow from it* (`#if`/`#endif` placement; comment behind a directive; "as written for now" for a directive directly above a member).

## Decisions taken

| # | Stage | Question | Decision | Why | Why nothing visible is in question | Commit |
|---|---|---|---|---|---|---|

## Follow-up candidates

_None yet._

## Status

Last step: spec author handed over `shape question` (01-spec-author.md). First batch asked in the chat on 2026-12-25: questions 1–5 as in the handover, with the same labels, plus question 6 from the lead (only with 1B): a documentation comment above `#pragma warning restore` directly above its member — A: unchanged from `main`, blank line above the comment only; B: also a blank line behind the `restore`. Waiting for the answers. Next: record them, then continue or respawn the spec author for the full draft.
