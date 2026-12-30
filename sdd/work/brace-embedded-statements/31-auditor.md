Role: auditor
Commit: e239f0f22f9082ef63e08d45fbd4f4e262a75700
Verdict: pass

## Scope
Repair delta against ea3dfd9d8fc9d093a88b2e87a8300e8d50231ec4 (repair round 2, decision 19, and the text repairs of `25a-spec-author.md`). `git ls-remote origin refs/heads/main` gives a28f32e819c3a01e88d4c496f328296c84ab5950, which is merged. Outside `sdd/work/` the delta is the three files the handovers name; `src/` and `scripts/` are byte-identical to the first audit, so its evidence on the production code stands. The scope did not grow, and no requirement text changed. `8c73020`, committed on top meanwhile, adds only `32-spec-checker.md`. The prompt carried no intended fix, cause, or hoped-for verdict.

Previous findings:

- **#1 — closed.** Unchanged since `26-auditor.md`.
- **#2 — closed.** Unchanged since `26-auditor.md`.
- **#3 — closed.** Unchanged since `26-auditor.md`.

## Findings
_None._

### What was checked
- **The new expected output is decided (check 10).** Batch 1, 2A and FMT-STRUCT-001 give the braces around the `;` of `while (b) ;`. The `;` behind them then follows a closing brace, so FMT-BLANK-005 asks for a blank line, and FMT-BREAK-006 names that case as the one where an empty statement starts its own line. `i++;` behind it starts its line without a blank line (FMT-BREAK-006). The label and the `for` parts are unchanged.
- **The code gives it.** The Release build of `src/Reihitsu.Cli` (built from 61a1a8f, after the test change) formats the input of the test to exactly its expected text, with LF and CRLF, and a second run changes nothing.
- **Neighbors of the shape.** In a second fixture, the same two `;` behind `if`, `for` (three in a row), a loop behind a label, `foreach` with the second `;` on its own line, `lock` in front of a block, a loop in a switch section, a comment between the two, an already braced loop, and a `#pragma` in front all follow the same requirements and are stable. With `#if X` … `#endif` directly in front of the `while`, the `;` stays unbraced and `;;` stays on its line (FMT-STRUCT-003, FMT-BREAK-006).
- **Other expected text from `main`.** The loop with an empty body in `sdd/changes/2026-12/attribute-list-in-front.md` and `sdd/specs/shared/attribute-targets.md` is analyzer input and the result of the RH5513 fix, which leaves the code in front of the list as written. It does not conflict with FMT-STRUCT-001.
- **Change doc text.** Each reworded sentence was read against FMT-STRUCT-003, FMT-BREAK-044, SHARED-BRACE-003, and RH3102-003: the sentence in front of item 1, items 2, 4 (both), 8, 9 (both), and 10, and the one in *A body stays unbraced where a directive can break its braces*. All hold, none widens the rule, and none changes an example. The five conditions of the decision still match FMT-STRUCT-003.
- **`Uses` row.** `FMT-SWITCH-001` is referenced by the FMT-BREAK-006 example that `main` added, and stands in sorted position.
- **Lane (check 9).** `scripts/lane-check.sh behavior-change`: `LANE CHECK: confirmed — claimed behavior-change, diff needs behavior-change`.

## Guard scope
_N/A — the delta changes no predicate, guard, or exemption._

## Policy ownership
_N/A — the delta changes no policy; the change doc repeats FMT-STRUCT-003, as a record._

## Assertion adequacy
| Test | Invariant | Falsifying observation | Helper | Verdict |
|---|---|---|---|---|
| `CodeBehindEmptyStatementTests.EmptyStatementThatEndsAnotherStatementKeepsItsNeighborsAsAnyOtherStatement` | behind a label's `;`, a further `;` stays on the line; behind a braced empty loop body, it starts its own line below a blank line; the statement behind either starts its line | a missing or additional brace, line break, or blank line; an unstable second pass; a difference between LF and CRLF | `AssertRuleResult`, exact output for both line endings | adequate; the expected value follows from the specs, and it failed with the old value (`27-validator.md`) |

## Failure classes dismissed
Every class not named here: no compiled production code changed, so it cannot reach the delta beyond what `26-auditor.md` records.

- FC-003 — both sides stand in the test: the `;` behind a label's `;` stays, the one behind the braces moves.
- FC-010, FC-012 — the second run of both fixtures changed nothing; the test runs LF and CRLF.
- FC-017 — exact output, see the table.
- FC-031 — the test's documentation comment describes the new output for both halves.
- FC-035 — the expected value follows from FMT-STRUCT-001, FMT-BLANK-005, and FMT-BREAK-006 without the code.
- FC-037 — text-only was not claimed for the test.

## Architecture findings
_None._

## Hints
_None new._ The two hints of `26-auditor.md` stand.

## Follow-up candidates
_None new._
