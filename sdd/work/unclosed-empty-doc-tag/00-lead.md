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
| 1 | Spec author | Withhold also where the unclosed tag takes no text along (`<T /` with nothing behind it), wider than the issue's wording? | Yes; the missing closing token alone decides | A refusal by its cause; a cheap check | Withholding a fix for a rare input class (`sdd/policy.md`, *Code-fix coverage*) | d997b3c |
| 2 | Spec author | Take in the missing `>` of an end tag (`<T>text</T the file`), which the issue does not name? | Yes | Same cause, same loss, same three fixes, same guard | As above; SHARED-FIX-003 demands it | d997b3c |
| 3 | Spec author | Change doc? | No; a clarification | The code is brought back to SHARED-FIX-003 | No intended behavior changes | d997b3c |
| 4 | Skeptic | Boundary of SHARED-DOC-029 (`02-skeptic.md`, *Internal choices*, 1): missing token alone, or missing token or skipped text in one of the element's own tags? | 1a: the parser repaired one of the element's own tags (missing token or skipped text); supersedes the wording of decision 1 | The draft still loses text when a `>` stands later in the prose; the tree cannot separate lossy from harmless repairs | SHARED-FIX-003 demands it where text is lost; otherwise a rare input class | 3b244cf |
| 5 | Skeptic | Add the example with a later `>` | Yes | A test pins it | As above | 3b244cf |
| 6 | Skeptic | Drop the issue's qualifier "and would take text with it" | Yes | The tree cannot decide it | Rare input class | 3b244cf |
| 7 | Skeptic | RH8309 defect as an adjacent fix? | No, a follow-up | It needs a boundary of its own | Not changed here | - |
| 8 | Implementer | Take in the adjacent fix: an unclosed start tag that is the last thing in a `/** */` comment (`/** <summary>S</summary><returns>*/`) still gets a fix (`05-implementer.md`)? | Yes | A defect in the helper the run changes, about two lines, gets tests | SHARED-DOC-017, unchanged in this point, forbids the fix | eb58b0b |
| 9 | Spec checker | After repair round 1 (one stray ID in a non-goal, Markdown only): cleaner again? spec checker and auditor one after another? | No cleaner; spec re-check and audit run side by side | No C# changed; both only read the tree | Text of a spec, no output | 6da6374 |

## Follow-up candidates

- RH8309 fix joins a declaration to a comment when an attribute quote is not closed (`01-spec-author.md`) — `issue`: damages user code (result does not compile).

## State

Done: spec author (d997b3c). skeptic (bb27254, proceed with 1a). spec amendment (3b244cf). test implementer (f9bc7c3, reproduced). implementer (5422062, tests pass). adjacent fix (tests 7732041, code eb58b0b, tests pass). cleaner (cefbd09, build green), spec checker (1 finding), repair round 1 (6da6374). spec re-check (consistent), audit pass (audited SHA 2e48239). Next: validator and issue manager, then publish.
