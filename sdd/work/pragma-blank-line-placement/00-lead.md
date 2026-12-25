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

First batch, answered 2026-12-25 "as recommended" to `1B, 2A, 3A, 4A, 5A, 6A` (inputs and outputs of 1 to 5 in 01-spec-author.md):

- **1B** — in all four gaps: a blank line in front of a directive that switches something for the code below, behind one that restores it, like `#if`/`#endif`; between a restoring directive and a switching one below it. Shown to the maintainer as holding under every option: authored blank lines are kept, and one on the other side does not replace the missing one; two neighbouring fields of one kind, and a switch section behind an unbraced `break;`, get no blank line next to a directive.
- **2A** — restoring directives, complete list: `#pragma warning restore`, `#nullable restore`, `#line default`. Every other directive goes with the code below (`#nullable enable`, `#line hidden` included), never depending on a directive elsewhere in the file.
- **3A** — `#warning` (and `#error`) goes with the member below.
- **4A** — a comment, a documentation comment, or an `#if` directly behind a `disable`: a blank line on both sides of the `disable`. Behind a `restore` followed by a comment: only the one between them, as today.
- **5A** — a `restore` behind an `#endif` stays with the code above: none between them, one behind the `restore`; an authored blank line between them is kept. A `disable` there stays as today.
- **6A** — a documentation comment or an ordinary own-line `//` comment above a `restore` (or a `disable`) directly above the member: only the blank line above the comment, none behind the directive. Input: `}`, `/// <summary>` … `/// </summary>`, `#pragma warning restore CA1822`, `void O()`; output: a blank line above the comment, nothing else, as on `main`.

6A overrides the internal choice in 01-spec-author.md that a comment above a `restore` also gives a blank line behind the `restore`.

Second batch, answered 2026-12-25 "as recommended" to `7A, 8A, 9A` (inputs and outputs in 02-spec-author.md for 7, in 03-skeptic.md for 7 input 3, 8, and 9):

- **7A** — a comment keeps all directives below it together, up to the next comment, `#if`, or `#endif`; no blank line behind a `restore` there; as on `main`. Holds for documentation comments and in all four gaps.
- **8A** — a directive next to a whole `#if` group behind the using block stays with the using block as the group does; directly behind `namespace N;`, everything below the group stays with the code behind it. No blank line inside; a comment directly below a directive next to such a group stays with the directive.
- **9A** — behind the head of a file-scoped namespace, a comment (or an `#if`) below a directive that itself has a comment above it gets its blank line, as in the other three gaps; with a `restore` in place of the `disable` too.

Earlier answers that stand until changed are in `sdd/changes/2026-12/blank-lines-members-types.md`, *Which cases follow from it* (`#if`/`#endif` placement; comment behind a directive; "as written for now" for a directive directly above a member).

## Decisions taken

| # | Stage | Question | Decision | Why | Why nothing visible is in question | Commit |
|---|---|---|---|---|---|---|
| 1 | Skeptic | State *Below a comment* by its cause (03, internal choice 1) | Yes, when 7 is answered A; on B the spec author restates the draft's list by its cause | a list of shapes misses members | wording; same outputs as the answers | ef441b8 |
| 2 | Skeptic | Only active directives end or start a line (03, internal choice 2) | Yes | inactive directives are disabled text in effect | nothing is inserted there today either | ef441b8 |
| 3 | Skeptic | Define a whole conditional group by its `#if` and `#endif` standing in the gap (03, internal choice 3) | Yes | a cheap check on the cause | no output depends on it beyond question 9's answer | ef441b8 |
| 4 | Spec author | Reading of 8A for a directive on the outer side of a group (04, cases 17 and 19) | Accepted: 8A covers the inner side; the outer side follows 4A and 5A | the question tied its comment cases to "as today", where the outer side already has the blank line below the directive | covered by answers 4A, 5A, 8A; list it in the PR | ef441b8 |
| 5 | Spec author | Accept the change doc | Accepted | every visible change is answered or listed as following an answer (04, table of 24 cases, which goes into the PR's Review notes) | all decided by 1B to 9A | ef441b8 |
| 6 | Implementer | Two rows of `LineThatEndsAtALineBreakKeepsOneLineBreakInFrontOfTheSemicolon` (06) assert no blank line in front of a `#warning` / `#pragma warning disable` between two classes | The rows are wrong; the test implementer updates them | answers 1B and 3A give one output | decided by 1B and 3A | 51ebeaa |
| 7 | Auditor | Finding 1 (10): the blank-line phase is quadratic in a gap of alternating restoring and switching directives | Repair round 1, although other phases are quadratic there on `main` too | PR-introduced, and a small repair | cost only | 73bd4d6 |
| 8 | Auditor | Hints (10): FMT-BLANK-026 does not name FMT-BLANK-011's blank line in front of a group behind the using block; three old test names | Both repaired in round 1 | cheap, and the spec stays exact | wording; today's output is unchanged and FMT-BLANK-011 demands it | f22b7bb, 86cf108 |
| 9 | Auditor | Hint (16): the new sentence says the blank line above a comment "is not one of these" also where no group follows | Left as written | FMT-BLANK-011 and FMT-BLANK-026 ask for the same blank line there | same output either way | |

## Follow-up candidates

- `register` — the whole-CLI cost of a gap of alternating restoring and switching directives (10-auditor.md, *Follow-up candidates*): no damage, no corpus hit; a sighting in `squad/deferred/many-separate-comments-in-one-gap-cost.md`.

## Status

Audited SHA: c3766ae (pass, 16-auditor.md, after repair round 1). Next: validator (17), then publish; no candidate is marked `issue`, so no issue manager.
