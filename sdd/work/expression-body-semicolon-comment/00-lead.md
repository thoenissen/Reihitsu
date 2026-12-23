# Lead: expression-body-semicolon-comment

| | |
|---|---|
| Issues | thoenissen/Reihitsu#2107 (`agent-filed`: goals are proposals) |
| Branch, PR | `claude/admiring-carson-7x56vy`, thoenissen/Reihitsu#2455 (draft) |
| Lane | behavior-change |
| Reason | The issue names an output question; a run that ends without a change doc is narrowed to the lane the lane check names |
| Roles | all roles of the lane; none skipped so far |

## Intake check

Run through `scripts/format.sh` on `main` (dedcf31): `int Get() => 42; // why` becomes a block with `} // why`, as the issue states. The same placement holds for `/* why */`, `/* a */ // b`, a block comment over two lines, a `void` body, a constructor, and an expression on the line behind the arrow.

The issue's goal does not hold yet: FMT-STRUCT-006 says a comment behind the removed semicolon is carried "into the block", while FMT-STRUCT-026 says the trailing trivia of the `;` moves to the created `}`. Existing tests and `sdd/changes/2026-10/phase-tree-round-trip.md` (`Decisions`) also concern the placement.

No maintainer comment on the issue.

## Maintainer answers

_None yet._

## Decisions taken

| # | Stage | Question | Decision | Why | Why nothing visible is in question | Commit |
|---|---|---|---|---|---|---|

## Follow-up candidates

_None yet._

## State

Last step: spec author, `shape question` (01-spec-author.md). Waiting for the maintainer: output question 1, A (comment behind the closing brace, today) or B (comment on the statement line). Next: route the answer to the spec author (fresh; the first one is large) for the full draft. With A, no visible change and no change doc; narrow the lane after the diff exists.
