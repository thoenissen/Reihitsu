Role: spec author
Commit: aa1188c6
Verdict: change doc written

Repair round 2, decisions 26 and 27. My prompt named the two visible output changes to list and held no suspected cause or hoped-for verdict. Statements were derived from the change doc, FMT-PIPE-035 and SHARED-FIX-013 as amended by 18, and measurements. No build ran in the main tree. "Before" was measured in a temporary worktree of `origin/main` (179e7fbb, newer than the f487f27d the doc's earlier entries name). "After" was measured in a temporary worktree of HEAD aa1188c6, which holds the implementer's committed code. Both worktrees were under `/tmp/sa22` and have been removed. The main tree has an uncommitted `//MUT` edit in `KeptPartLayout.cs`, which is the test implementer's mutation and not in the measured tree.

## Changed requirements
None. The specs were not edited. Change doc `sdd/changes/2026-12/layout-fix-parts-keep-their-code.md`, which stays Accepted:
- New *Visible output changes* entry **13**, "Every rule whose parts hold a raw string literal · a raw string whose lines do not stand under its opening quotes" (decision 27):
  - the RH5102 input `M(1, """⏎    a⏎    """)`, with its before (col 10, FMT-RAW-001 alignment) and after (col 9, shift −3);
  - a sentence for the RH5403 statement with shift 0 (`text` and `"""` keep their columns, where before they were aligned under the opening quotes).
- New entry **14**, "Every rule whose parts span lines · a directive line inside a part" (decision 26):
  - the tab-indented `#pragma` inside the RH5403 `if (b)` statement, before (column 0, tab dropped) and after (tab and column kept, fix offered);
  - a sentence for the same line indented with four spaces (before column 0, after column 4).
- *Decisions*, *Cases decided by an answered pattern*: two bullets that tie changes 13 and 14 to the answer on later lines (1A).
- No existing entry showed either case. Change 3 covers only a raw string aligned under its quotes, and no entry held a directive.

## Examples for the tests
- Change 13: RH5102 `FixLaysOutARawStringLiteralArgumentAsTheFormatterDoes`, re-expected at column 9 (decision 27). The shift-0 RH5403 case is the FMT-PIPE-035 example already listed in 18.
- Change 14: the existing RH5403 test `FixIsOfferedForATabInFrontOfADirectiveLineInsideAStatementThatMovesAndKeepsTheTab` uses the same input and output. The space-indented variant (column 4 kept) has no test I know of; the test implementer may add one.

## Examples checked
Fixtures were under `/tmp/sa22/fx`. Each output below was the same under LF and CRLF.

| Change | Rule and command | `origin/main` 179e7fbb | HEAD aa1188c6 |
|---|---|---|---|
| 13 | RH5102 `scripts/apply-fix.sh` | `fixed`, lines at col 10 | `fixed`, lines at col 9, matches the block |
| 13, shift-0 sentence | RH5403 `scripts/apply-fix.sh` | `text`/`"""` moved from 16 to 20 | kept at 16 |
| 14, tab | RH5403 `scripts/apply-fix.sh` | `fixed`, `#pragma` at col 0 | `fixed`, tab kept, matches the block |
| 14, space variant | RH5403 `scripts/apply-fix.sh` | col 0 | col 4 kept |

- `scripts/compile-fixture.sh` on the inputs and every before/after output of 13 and 14 (6 files): all compile.

## Output questions
_None._ Both cases follow recorded decisions 26 and 27, which apply the pattern of answer 1A.

## Internal choices
- I added the space-indented directive to entry 14 as a sentence. It is the same visible change: before, a directive inside a part went to column 0; now it keeps its column. The doc had not listed it, and the alternative was to leave it out because the lead's prompt named only the tab case.
- Entries 13 and 14 each state that they were measured, because the doc's intro says the "after" outputs were derived and not measured.

## Follow-up candidates
_None._
