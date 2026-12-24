Role: spec checker
Commit: 64e1431
Verdict: findings

The prompt carried no intended fix, suspected cause, or verdict. Fourth pass, narrow scope: what the run's own diff changed since b81a4f0 (the merge of b2dd44e is main's text and was not re-checked). Nothing was built or tested. The outputs named below were read from the already built Release `Reihitsu.Cli` on fixtures outside the repository, LF only.

Both gaps of 33-spec-checker.md are closed: the blank-line join behind `{ /// x` is decided the other way now and pinned (`DocumentationCommentBelowTheOneBehindABraceTests`), and the `/* */`, `/** */`, and attribute-list cases have tests.

## Findings
| # | Check | Location | What does not match | Owner |
|---|---|---|---|---|
| 1 | 2 | Change doc entry 19 (*A header that stays at the top and the comment that leads the new first directive become one comment*) and *Only sorting joins or separates two `///` comments* (*Two comments that sorting puts in front of the same directive become one*) | Low. Both are unqualified. FMT-USING-010 and FMT-PIPE-021 say a header whose blank line the reorder keeps stays a comment of its own, also when the blank-line phase removes that line (`LeadStandsDirectlyBelowAHeaderThatLosesItsBlankLine`, helper rows). With `/// <summary>h`, blank line, `using Microsoft.Win32;`, `/// v</summary>`, `using System;` the first run does not lay the element out, against entry 19's *the first run now lays it out* | spec author |
| 2 | 2 | FMT-DOC-003 (*What belongs to the run is read on the source*, *every line below the run is placed like any other line*) against FMT-USING-010 (*they become one comment*) | Low. A header `/** a */ /// b` is a run behind code. `using Microsoft.Win32;`, then `/// w` in column 2 and `/// v` in column 6, then `using System;`: the output keeps `/// v` in column 6, as a later line of the joined run, although on the source it belongs to no run behind code. Without the `/** a */ /// b` header both lines are placed in column 0. FMT-DOC-003 names no exception for comments FMT-USING-010 joins. The tests of this header (formatter and RH7207) write `/// v` in column 0, so they do not tell the two apart | spec author |

## Checked
1. Findings 1. Otherwise ok: entry 19 has its decision, FMT-PIPE-021 is under `Affected requirements`, and its examples agree with the tests' inputs and outputs (class member names aside).
2. Findings 1 and 2. FMT-USING-010, FMT-PIPE-021, and FMT-DOC-003 otherwise agree with each other, with FMT-USING-007, FMT-BLANK-007, and `sdd/formatter-architecture.md`. The examples of FMT-DOC-003 (new pair) and FMT-USING-010 (four pairs) each have a test with the same input and output.
3. ok. The run adds no ID since b81a4f0; the ledger lines that differ are main's.
4. ok by reading; no spec header of the run's own changes names a new owner. FMT-DOC's `Uses` row gains FMT-BLANK-007, which its text cites.
5. ok. The run changes no page under `documentation/` since b81a4f0.
6. ok. The output question of 35-spec-author.md is decision 30, in no spec and no test; its class is under `Follow-up candidates`.
7. ok. No new requirement. Architecture tests not run here, as instructed; 41-cleaner.md: 368 passed, 0 failed.
8. ok. The tags of the new tests match the `Tests` tables of 36 and 39; FMT-USING-010, FMT-DOC-003, and FMT-PIPE-021 (35-spec-author.md, *Examples for the tests*) are each tagged on new tests.
9. ok. The diff holds only `sdd/work/doc-comments-behind-code/`.
