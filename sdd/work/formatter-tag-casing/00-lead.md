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
| 1 | Spec author | Does RH8305 join the change? | Yes, as an adjacent fix: `<x:summary xmlns:x="urn:x">` and `<summary xmlns="urn:x">` are no longer reported | Otherwise its fix would change nothing once the formatter keeps both | The maintainer decided "not reported" on thoenissen/Reihitsu#1310 Q1 | pending |
| 2 | Spec author | One or several change docs? | One, for the formatter, RH8305, and RH8307 | One decision | Text only | pending |

## Follow-up candidates

None yet.

## State

Four shape questions of `01-spec-author.md` were asked in the chat as the first batch. Waiting for the maintainer. Then: continue the spec author with the answers for the full draft.

To carry out at publishing: name the RH8305 part in the PR, since thoenissen/Reihitsu#1091 also tracks it.
