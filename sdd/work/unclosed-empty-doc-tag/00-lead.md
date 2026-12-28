# Lead

| | |
|---|---|
| Issues | thoenissen/Reihitsu#2529 (`agent-filed`; its goals are proposals) |
| Slug | `unclosed-empty-doc-tag` |
| Branch | `claude/zen-thompson-sw8xem` (designated by the session) |
| Pull request | #2530 (draft, the claim) |
| Lane | bug fix |

Lane reason: an observed-versus-expected difference against SHARED-FIX-003 in the code fixes of RH8204, RH8202, and RH8107.

Roles: spec author (clarification only), skeptic, test implementer, implementer, cleaner, spec checker, auditor, validator. None skipped.

## Intake check

`scripts/apply-fix.sh` on `main` (5a93487), LF and CRLF, status `fixed` in every arm:

| Rule | Input lines | Result |
|---|---|---|
| RH8204 | `/// Reads <placeholder / the file`, `/// and the folder` inside a multi-line `<summary>` | `/// Reads `; the text and the second line are gone |
| RH8202 | `/// <value / the file`, `/// and the folder`, `/// <remarks>Text</remarks>` on a method | the first two lines are gone |
| RH8107 | `/// <returns / the file`, `/// and the folder`, `/// <remarks>Text</remarks>` on a `void` method | the first two lines are gone |
| RH8204 | `/// Reads <placeholder/> the file` (well-formed) | `/// Reads  the file`; the text stays |

The bug shows in all three rules; the run goes on.

Relevant text: SHARED-DOC-017 (`sdd/specs/shared/element-documentation.md`) says an empty element needs no end tag and gives as its reason that it ends where it is written. For the inputs above, the element's span covers the text behind it.

The one comment on the issue is agent text (it places the run behind thoenissen/Reihitsu#1092, which is closed). No maintainer clarifications.

Run-wide instruction for every role: let slow commands finish sooner by running parts that do not depend on each other at the same time, without dropping a check.

## Maintainer answers

None.

## Decisions taken

| # | Stage | Question | Decision | Why | Why nothing visible is in question | Commit |
|---|---|---|---|---|---|---|

## Follow-up candidates

None.

## State

Next: spec author.
