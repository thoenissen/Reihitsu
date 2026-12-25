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

Earlier answers that stand until changed are in `sdd/changes/2026-12/blank-lines-members-types.md`, *Which cases follow from it* (`#if`/`#endif` placement; comment behind a directive; "as written for now" for a directive directly above a member).

## Decisions taken

| # | Stage | Question | Decision | Why | Why nothing visible is in question | Commit |
|---|---|---|---|---|---|---|
| 1 | Skeptic | State *Below a comment* by its cause (03, internal choice 1) | Yes, when 7 is answered A; on B the spec author restates the draft's list by its cause | a list of shapes misses members | wording; same outputs as the answers | |
| 2 | Skeptic | Only active directives end or start a line (03, internal choice 2) | Yes | inactive directives are disabled text in effect | nothing is inserted there today either | |
| 3 | Skeptic | Define a whole conditional group by its `#if` and `#endif` standing in the gap (03, internal choice 3) | Yes | a cheap check on the cause | no output depends on it beyond question 9's answer | |

## Follow-up candidates

_None yet._

## Status

Last step: skeptic (03-skeptic.md). Second batch asked in the chat on 2026-12-25: 7 (extended by input 3), 8, 9, labels as in 02 and 03. Waiting. Next: record the answers, spec author amends (also decisions 1 to 3), then the test implementer.
