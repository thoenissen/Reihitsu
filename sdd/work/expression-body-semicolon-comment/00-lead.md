# Lead: expression-body-semicolon-comment

| | |
|---|---|
| Issues | thoenissen/Reihitsu#2107 (`agent-filed`: goals are proposals) |
| Branch, PR | `claude/admiring-carson-7x56vy`, thoenissen/Reihitsu#2455 (draft) |
| Lane | tests (claimed as behavior-change until output question 1 was answered) |
| Reason | The issue names an output question; a run that ends without a change doc is narrowed to the lane the lane check names |
| Roles | all roles of the lane; spec author, skeptic, test implementer, cleaner, spec checker, validator; implementer and auditor skipped, because no production path changes |

## Intake check

Run through `scripts/format.sh` on `main` (dedcf31): `int Get() => 42; // why` becomes a block with `} // why`, as the issue states. The same placement holds for `/* why */`, `/* a */ // b`, a block comment over two lines, a `void` body, a constructor, and an expression on the line behind the arrow.

The issue's goal does not hold yet: FMT-STRUCT-006 says a comment behind the removed semicolon is carried "into the block", while FMT-STRUCT-026 says the trailing trivia of the `;` moves to the created `}`. Existing tests and `sdd/changes/2026-10/phase-tree-round-trip.md` (`Decisions`) also concern the placement.

No maintainer comment on the issue.

## Maintainer answers

| Question | Answer |
|---|---|
| Output question 1 (01-spec-author.md): where does a comment behind the `;` of an expression body that becomes a block go? | "as recommended": A. The comment stays behind the created closing brace, as today, for every member that becomes a block |

## Decisions taken

| # | Stage | Question | Decision | Why | Why nothing visible is in question | Commit |
|---|---|---|---|---|---|---|
| 1 | Spec author | Which lane after answer A? | Narrow the claim from behavior-change to tests: specs and tests for existing behavior; implementer and auditor do not run | The output stays as on `main`, so there is no change doc and no production path | The maintainer chose today's output | - |
| 2 | Skeptic | Take the three rewordings of 03-skeptic.md? | Yes, all three, to the spec author | The skeptic showed inputs where the sentences are untrue | Wording only; the output on `main` stays | - |
| 3 | Spec author | Accept the narrower FMT-STRUCT-026 bullet of 04-spec-author.md instead of a plain "such as"? | Yes | A plain "such as" would be untrue for the removed type semicolon | Wording only; the output on `main` stays | - |
| 4 | Validator | Run the default set as one command? | No: per project, two streams at a time, architecture and tooling alone at the end, every project and test of the default set included | The session asks for slow suites to run in independent parts side by side | How the tests run, not what they check | - |

## Follow-up candidates

_None yet._

## State

Last step: spec checker, consistent (07). Next: validator (08), then publish.
