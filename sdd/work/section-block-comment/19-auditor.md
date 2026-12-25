Role: auditor
Commit: 8ccf8470cc723aa7dac2283d188fb2e4b0959712
Verdict: pass

## Scope

Repair delta against 614cedd (repair round 2). Head 8ccf847, base c0c1e29 (`git ls-remote` agrees, and it is the merge base). The delta outside `sdd/work/` is what `16` to `18` describe: one code comment in `LineBreakBlockRewriter.VisitSwitchSection`, and the four `; {` tests replaced by one stability test with 9 rows. The scope did not grow. `scripts/lane-check.sh behavior-change` confirms the lane. The prompt carried no intended fix, suspected cause, or hoped-for verdict.

`scripts/verify-text-only.sh --base 614cedd --head 8ccf8470` reports the `src/` file as text-only, 1453 tokens identical, so the evidence of `15-auditor.md` on the production code, the specs, and the change doc still applies.

Status of the previous findings:

| # | Status | Evidence |
|---|---|---|
| 1 | closed | No expected value with `; {` is left in the class; `; {` occurs only in the inputs of `BlockBehindAnEmptyStatementThatHoldsASectionBlockIsStableInTheSecondRun`, which asserts a fixed point (FMT-PIPE-004), as decision 13 settles it. The names and summaries no longer say that the brace stays |

The first hint of `15-auditor.md` (no comment says that the section has to be rebuilt) is settled by the new comment.

Run, in worktrees outside the repository (removed):

- **The comment and the tests, by mutation.** With the `NormalizeContainedBlock` call of `VisitSwitchSection` limited to sections whose brace moves, `SwitchSectionBlockBehindCommentTests` gives 9 failed, 32 passed. The 9 are exactly the 9 new rows, each with `Formatter is not idempotent under LF line endings`. The comment is therefore true of the current code, and the rows guard what it says.
- **Blocks around such a switch.** `scripts/format.sh --force`, two runs, branch and `main`: 224 fixtures from 16 places of the enclosing block (behind `;` in five forms, behind a label, `checked`, `unsafe`, `try`, `while`, lambda, local function, switch section, and others) and 7 contents, LF and CRLF. Every fixture that holds a section's block is stable in the second run. The 12 that are not stable hold no section's block (`if`, or a section without a block, behind `;`); the same 12 are unstable on `main`, and `00-lead.md` holds them as a follow-up candidate. Branch and `main` differ only in the fixtures with a comment that starts on the label's line and ends on the brace's line, the gap of FMT-BREAK-103.

`timing.log` holds two failed focused runs of this audit, both of the mutated worktree (the first did not compile). They are not failures of the branch.

## Findings
| # | Severity | Location | Failure class | Repeats | Scope relation | What goes wrong | Suggested change |
|---|---|---|---|---|---|---|---|

_None._

## Guard scope

_N/A — the repair changes no predicate, guard, or exemption; the tokens of the `src/` file are identical._

## Policy ownership

_N/A — the repair changes no policy; the owners are those of `15-auditor.md`._

## Assertion adequacy
| Test | Invariant | Falsifying observation | Helper | Verdict |
|---|---|---|---|---|
| `BlockBehindAnEmptyStatementThatHoldsASectionBlockIsStableInTheSecondRun`, 9 rows | FMT-PIPE-004: the first run's output is a fixed point | The second run or a single phase changes the output; seen for every row under the mutation above | `AssertSecondPassIsStable`: second run and every phase alone, LF and CRLF | adequate |

What the removed exact values pinned besides the undecided brace: the inner brace of FMT-BREAK-103 is still pinned by exact text in `LaidOutBlockBehindACommentTailStartsTheLineBelow`, `BlockIsPlacedWhateverItHoldsAndWhateverFollowsIt`, and `BlocksOfNestedSwitchesStartTheirLinesInOneRun`. An already laid out `; {` block that a change moves in the first run is no longer caught; that is the undecided output itself, as `16-test-implementer.md` states.

Check 10: the repair adds no expected visible value.

## Failure classes dismissed

- FC-017: table above; stability is the whole guarantee the test names, and its name and summary say so.
- FC-031: the new comment is confirmed by the mutation; the class and method summaries of the tests match the assertions.
- FC-010, FC-012: runs above. FC-032: the focused and architecture runs of `17` and `18` are on the final C# tree. FC-035: no expected text is left in the changed tests. FC-037: the shape of the `src/` change is proven by the script.
- Every other class, and every class matrix: the repair changes no production token, so the dismissals of `15-auditor.md` stand.

Checks 8, 9, 11, and 12 on the delta: no tracker number, no `TODO`, no edit outside the scope, no special case, no new structure.

## Architecture findings

_None._

## Hints

- Still open from `15-auditor.md`, and listed in `00-lead.md` as to be done: `squad/deferred/doc-comment-between-case-label-and-section-block.md` and the sighting of a section's block in `line-start-token-behind-multi-line-comment-tail.md` describe settled cases as open.

## Follow-up candidates

_None new._ `00-lead.md` holds the block behind `;`, with the pointer to the table of `15-auditor.md`. That table has to be copied into the register entry, because `sdd/work/` is deleted before the PR is published.
