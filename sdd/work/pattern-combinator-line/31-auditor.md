Role: auditor
Commit: b80623c779a4fb33fe0d3c28d556198c0c9bbe7b
Verdict: pass

## Scope

Head b80623c, base `origin/main` d50842a (confirmed with `git ls-remote` at the start and at the end; it is the merge base). Repair delta against cc0b07e, after the final round. The delta changes RH5309-006, RH5309-008, and `Uses` in the spec, the change doc, and three test files; nothing under `src/`. The branch gained 353fa4d during the audit, which changes `sdd/work/` only. The prompt carried no intended fix, suspected cause, or hoped-for verdict. The scope did not grow: the spec text changes only what decisions 19 and 20 name, and no output changes. `scripts/lane-check.sh behavior-change`: confirmed.

Executed in a worktree outside the repository, now deleted:

- The two changed cost tests on the head and on two analyzers that are quadratic on a new tree (below).
- A temporary test that runs the analyzer on both large tuple inputs (9600) with an exception handler and then replays the calls: 9600 and 9601 calls, no diagnostic, no exception.
- `scripts/apply-fix.sh RH5309` on 19 fixtures, all of which compile, under LF and CRLF: 8 withheld, 11 fixed in one application.

Earlier findings:

| # | Status | Evidence |
|---|---|---|
| 1 | closed | No production code changed since the audit that closed it |
| 2 | closed | As 1; its test now guards it (finding 5) |
| 3 | closed | As 1; the spec sentence about the delimiters is corrected and two more kinds of first pattern are pinned |
| 4 | closed | RH5309-008 and the change doc name the layout of the `is` expression by itself as the cause, and the query in an interpolated string as its effect. Withheld: that query in a regular and a raw string, in a string inside a tuple, outside a string, in a tuple, in a `for` header; a `switch` expression in a tuple and in a `for` header. Offered: a call in an interpolated string, and a parenthesized chain behind the query there, as the spec says |
| 5 | closed | Both tuple cost tests measure each analysis on a new tree and fail on the analyzers that are quadratic there (*Assertion adequacy*) |
| 6 | closed | Both texts limit "reported again" to a chain that stays wrapped, and give the reason for a joined chain: one condition decides without an exception |

## Findings

_N/A — no finding._

## Guard scope

_N/A — the delta adds or changes no predicate, guard, or exemption. The text of RH5309-008 now agrees with `KeepsColumnOfIs`: the `is` expression as written, and its layout as a detached node (`FormatNode`)._

## Policy ownership
| Policy | Owners found by rg | Verdict |
|---|---|---|
| Columns of the lines behind the chain's first token | RH5309-006 refers to FMT-PIPE-017 and no longer restates the formatter's columns per delimiter; no other text repeats the removed statement | ok |
| A new tree per measured analysis | `AnalysisCostVerifier`, which the two tests call | ok |

`Uses` of the spec and the requirement IDs its text refers to are the same set.

## Assertion adequacy
| Test | Invariant | Falsifying observation | Helper | Verdict |
|---|---|---|---|---|
| `…AnalysisCostTests.ChainsNextToMultiLinePatternsInOneConditionInATuple…` | the search for the tuple is linear in the number of chains | ratio over 20 | `AssertNodeAnalysisGrowsLinearlyAsync`. Head: passes. Analyzer A, which keeps the answer of the chain only: fails, 34.2. Analyzer B, which also looks only the chain up: fails | ok |
| `…AnalysisCostTests.ChainsNestedInParenthesesInATuple…` | the same for the depth | ratio over 20 | the same. Head: passes. A passes, because each chain stops at the one around it and the input stays linear; B fails | ok |
| `…WithheldFixTests.SpecExampleQueryInAnInterpolatedString…` | the diagnostic is reported and gets no action | an action | `VerifyNoCodeFixIsOffered`, LF and CRLF; the source is that of the spec example | ok |
| `…CodeFixTests.FixPlacesAClosingDelimiter…`, 2 rows | exact output in one application | other text, a second iteration | `VerifyFixOfAStatement`, LF and CRLF | ok |

Ratios, the lower of processor time and wall clock: on the head 2.8 to 6.9 over both tests and both line endings, one run; under B 34.8 and 47.6, one per test, not attributed to a test because the output was sorted.

Visible output: the two new expected texts follow from RH5309-006 and FMT-PIPE-017, and the withheld fix from decision 19, which the change doc records. No expected value is undecided.

## Failure classes dismissed

- FC-001 to FC-003, FC-016, FC-027, FC-044: no guard changed; the fixtures above cover both sides of the boundary the new text states.
- FC-004 to FC-014, FC-018 to FC-026, FC-029, FC-030, FC-032, FC-036, FC-038 to FC-043, FC-045: no compiled behavior of a shipped assembly changes.
- FC-015: see *Policy ownership*.
- FC-017, FC-046: see *Assertion adequacy*. The other six cost tests of the rule have a line break next to a combinator, stand on one line, or have no multi-line pattern next to a combinator, so the analyzer does not ask its table for them, and replaying the calls on one tree is right there.
- FC-028: the divergence of the detached layout is what RH5309-008 now states.
- FC-031: the summaries of the cost test class, the new constant, and the new helper describe the new code; no `TODO`, commented-out code, or tracker number.
- FC-033 to FC-035: the source of the query test equals the spec example; the expected texts of the other rows follow from the layout requirements, and the fixtures with an `int[]` and a tuple give the same layout.
- FC-037: not claimed; the delta changes tests.

## Architecture findings

_None._

## Hints

- Change doc, *The fix is withheld when the `is` would not keep its column*: the sentence "The fix is therefore also withheld for a chain in a `for` header or a tuple, which it would write on one line" means only such a tested expression, which the paragraph's first sentence names. Read alone, it sounds as if every chain there got no fix. RH5309-008 is clear.
- `AnalysisCostVerifier` does not show an exception of the analyzer, so an analyzer that threw only on the large tuple inputs would pass the two tests. `28-test-implementer.md` states this. It does not happen today (checked above), and the other callers of the shared helper that expect no diagnostic have the same limit.

## Follow-up candidates

_None._
