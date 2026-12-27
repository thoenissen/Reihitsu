# Run formatter-tag-casing

| | |
|---|---|
| Issue | thoenissen/Reihitsu#1355 — `agent-filed`; no comments |
| Slug | `formatter-tag-casing` |
| Branch | `claude/magical-faraday-jey7i6` (designated by the session) |
| Lane | behavior change: the issue asks for a changed formatter output, decided before the run |
| Roles | all; none skipped |

## Intake check

Run through `scripts/format.sh` on `main` (`09564af0`); each input is a member's whole comment. The goal does not hold yet.

| Input | Output on `main` |
|---|---|
| `/// <Summary>Text</Summary>` | three lines |
| `/// <summary>Text</summary>` | three lines |
| `/// <x:summary xmlns:x="urn:x">Text</x:summary>` | three lines |
| `/// <summary xmlns="urn:x">Text</summary>` | three lines |

FMT-DOC-008, FMT-DOC-017, and FMT-DOC-018 each state a case-insensitive comparison. thoenissen/Reihitsu#1356 is implemented on `main` as RH8205 (`sdd/changes/2026-12/documentation-tag-casing.md`).

## Maintainer answers

None in this run yet. The issue records an earlier decision: the formatter treats documentation tag names case-sensitively, as the compiler does.

## Decisions taken

| # | Stage | Question | Decision | Why | Why nothing visible is in question | Commit |
|---|---|---|---|---|---|---|

## Follow-up candidates

None yet.

## State

Next step: spec author.
