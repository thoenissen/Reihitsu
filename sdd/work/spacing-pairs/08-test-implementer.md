Role: test implementer
Commit: 8c6868f2f417ccf2d64b6e3b351e06b4d34c7650
Verdict: tests written

This is a repair round on decisions 5, 6, and 7 of `00-lead.md`. The tests run against 8c6868f, which holds the implementer's a478484 and the FMT-SPACE-040 amendment, 551cd02. The prompt named the changes the lead had decided. I checked each one against its spec text before writing it: FMT-SPACE-024's example, FMT-SPACE-041, and the amended FMT-SPACE-040. The prompt carried no suspected cause or hoped-for verdict.

## thoenissen/Reihitsu#1440

No change.

## thoenissen/Reihitsu#2179

### Tests

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `InitializerBraceSpacingTests.TokenBehindTheOpeningBraceGetsOneSpace`, row *Implicitly typed stackalloc* (changed, decision 5) | FMT-SPACE-037 | `AssertRuleResult` | passes |
| `RangeOperatorSpacingTests.SpecExampleSpreadOfARangeKeepsItsGap` (new; FMT-SPACE-040's second example, byte for byte) | FMT-SPACE-040 | `AssertRuleResult` | fails |
| `RangeOperatorSpacingTests.SpreadInFrontOfARangeKeepsItsGap` (new, 8 rows) | FMT-SPACE-040; FC-003, FC-016 | `AssertRuleResult` | 5 rows fail, 3 pass (see below) |
| `RangeOperatorSpacingTests.CommentBetweenASpreadAndARangeKeepsItsGap` (new) | FMT-SPACE-040, FMT-SPACE-013; FC-019 | `AssertRuleResult` | fails |
| `RangeOperatorSpacingTests.LineBreakBetweenASpreadAndARangeIsKept` (new) | FMT-SPACE-001; FC-019, FC-020 | `AssertRuleResult` | passes |

**Decision 5, the stackalloc row.** The row's input is unchanged, `stackalloc[] {1, 2}`. Its expected value is now `stackalloc [] { 1, 2 }`. The gap in front of `[` follows FMT-SPACE-024's unchanged example (`stackalloc[] { 1 }` → `stackalloc [] { 1 }`). The test summary now names FMT-SPACE-024 for that gap.

**The rows of `SpreadInFrontOfARangeKeepsItsGap`.** The rows cover both sides of the boundary. On one side, the token in front of the range's `..` is the spread's `..`, and the gap is kept as written, collapsed. On the other side, that token is the range's left operand, and the gap is removed.

| Row | Input → expected | Now |
|---|---|---|
| One space behind the spread stays | `[.. ..5]` → unchanged | fails |
| Run of spaces behind the spread collapses | `[..   ..n]` → `[.. ..n]` | fails |
| Tab behind the spread collapses | `[..<tab>.. n]` → `[.. ..n]` | fails |
| Index right operand | `[.. ..^1]` → unchanged | fails |
| Between other elements | `[1, ..  .. n, 2]` → `[1, .. ..n, 2]` | fails |
| Left operand in front of the range | `[.. 1 .. n]` → `[.. 1..n]` | passes |
| Spread written tight in front of a left operand | `[..1 .. n]` → `[..1..n]` | passes |
| Range without a right operand | `[.. 1 ..]` → `[.. 1..]` | passes |

Each row is wrapped next to a `GetEnumerator(this Range)` extension, the one from the spec example, so the input compiles.

**Every failing test fails for the right reason.** The six spacing-only cases fail with `CS8635 Unexpected character sequence '...'`: the current FMT-SPACE-040 writes `[....`, and the FMT-PIPE-021 parse-back check rejects it. The comment test fails only at the gap: it expects `[.. /* c */ ..n]` and the actual output is `[.. /* c */..n]`.

**Line break and directive (passes today).** The expected output is today's layout, written by the CLI on 8c6868f. Both `[..⏎..n]` and a `#if`/`#endif` between the two `..` keep their line breaks, and no gap is joined. So no joined gap can produce `....`.

## thoenissen/Reihitsu#2153

### Tests

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `VerbatimIdentifierKeywordSpacingTests.VerbatimStringLiteralBehindAKeywordKeepsItsGap` → `VerbatimStringLiteralBehindWhenGetsOneSpace` (changed, decision 6) | FMT-SPACE-031, FMT-SPACE-041 | `AssertRuleResult` | passes |

**Decision 6.** The test now expects `case string t when @"y" == t:`. It keeps FMT-SPACE-031, because it is still that rule's boundary (a literal is no identifier). It adds FMT-SPACE-041, which decides the gap.

The test had only the `when` case, so "the other keywords of that test" is empty and nothing else changed. Its old name and summary said the gap is kept, so both were rewritten.

## Whole run

### Not covered, and why

- **A range's `..` behind another range's `..`** (`arr[.. ..]`). It parses as a range inside a range, which does not compile, because a range is no `Index`. It is outside *Supported inputs* (07-spec-author.md, *Internal choices*).
- **A range's `..` behind a slice pattern's `..`.** It cannot occur: `arr is [.. ..5]` parses as a slice pattern inside a slice pattern (FMT-SPACE-040's own sentence). The existing `SpreadAndSlicePatternKeepTheirGap` covers the slice pattern's gap.
- **Second-pass idempotency and CRLF.** `AssertRuleResult` runs every case under LF and CRLF, with a second pass and per-phase checks.
- **Other failure classes.** These are unchanged from `05-test-implementer.md`, *Not covered*. The amendment narrows one condition of one rule and adds no code fix, join, or refusal.

### Commands

```shell
SQUAD_ROLE=test-implementer REIHITSU_TIMING_LOG=/home/user/Reihitsu/sdd/work/spacing-pairs/timing.log scripts/test.sh --project formatter --filter "FullyQualifiedName~RangeOperatorSpacingTests|FullyQualifiedName~InitializerBraceSpacingTests|FullyQualifiedName~VerbatimIdentifierKeywordSpacingTests"
SQUAD_ROLE=test-implementer REIHITSU_TIMING_LOG=/home/user/Reihitsu/sdd/work/spacing-pairs/timing.log scripts/test.sh --project architecture
```

Results on 8c6868f with these tests:

- **Formatter filter:** 71 cases, 7 failed and 64 passed. The 7 failures are the FMT-SPACE-040 cases listed above, and each fails at the gap between the spread's `..` and the range's `..`.
- **Architecture:** 311 of 311 passed.

`scripts/format.sh` changed none of the three test files.

### Follow-up candidates

_None._
