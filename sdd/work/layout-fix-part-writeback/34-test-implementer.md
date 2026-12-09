Role: test implementer
Commit: the commit that adds this handover (tests and handover together), on top of 16aeaeb2
Verdict: tests written

Architecture finding A″: `00-lead.md` decision 35 and auditor 32 finding #8 (failing members, holding members, fixtures under `/tmp/au32`). Expected values come from FMT-PIPE-035 *Joins inside a part* as it stands on this head: a line break the rule moves across a single token "MUST stay", with `b +⏎a` and `a ?⏎b :⏎c` as examples, and *Blank lines between parts*. The spec author is adding the precedence statement in parallel, and these expected values do not depend on its wording. My prompt carried a summary of the decision, the auditor's findings, and the spec outcome. It carried no intended fix or suspected cause beyond what decision 35 records, and I used none. Production code is unchanged.

## Tests
All tests are in `tests/Reihitsu.Analyzer.Test/Formatting/RH5403StatementMustNotBeOnSingleLineAnalyzerTests.cs`, run under LF and CRLF.

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `FixKeepsTheLineBreaksBehindBinaryOperatorsWithAMultiTokenOperandBetweenThemInAStatement`: `s.Length +⏎s.Length +⏎c` (`/tmp/au32/cond/b.cs`) | RH5403-003, FMT-PIPE-035 | `VerifyCodeFixWithEndOfLine` | **Fails** on both endings. Head: `s.Length⏎+ s.Length⏎+ c;` with each `+` aligned under `s`, then a blank line. Spec: the statement as written, and no blank line in front of `return  r;` |
| `FixKeepsTheLineBreaksBehindPatternCombinatorsWithAMultiTokenPatternBetweenThemInAStatement`: `o is int or⏎System.String or⏎long` (`cond2/f.cs`) | RH5403-003, FMT-PIPE-035 | same | **Fails** on both endings. Head: `o is int⏎or System.String⏎or long;`, then a blank line. Spec: as written |
| `FixKeepsTheLineBreaksInFrontOfLeadingCommasWithAMultiTokenArgumentBetweenThemInAStatement`: `F(s.Length⏎, s.Length⏎, c)` (`cond/d.cs`) | RH5403-003, FMT-PIPE-035 | same | **Fails** on both endings. Head: `F(s.Length,⏎s.Length,⏎c);`, then a blank line. Spec: as written |
| `FixKeepsTheLineBreaksBehindTheTokensOfAConditionalWithAMultiTokenBranchBetweenThemInAStatement`: `a ?⏎s.Length :⏎c` (`cond/a.cs`) | RH5403-003, FMT-PIPE-035 | same | **Fails** on both endings. Head: `a⏎? s.Length⏎: c;`, then a blank line. Spec: as written |
| `FixLaysOutAStatementWhoseLineBreakBehindANullForgivingConditionalAccessLinkMovesAsTheFormatterDoes`: `.FirstOrDefault()!?.⏎ToString()` under `#nullable enable` (`/tmp/au32/nfc/a.cs`) | RH5403-003, FMT-PIPE-035 | same | Passes. The statement is laid out as the other mode lays it out (`l!.Where(…)⏎.FirstOrDefault()⏎!?.ToString();`), then a blank line, and `return  r;` keeps its code (decisions 31, 34) |

**Where the `!?.` value comes from.** The statement layout is not taken from the fix under test. `scripts/format.sh` on a copy of the fixture, which is whole-document formatting and does not use the part path, writes the same three lines and the blank line (`/tmp/ti34/fmt/a.cs`). `scripts/apply-fix.sh RH5403 /tmp/ti34/nfc` on head gives the same result on LF and CRLF, converging in 1 iteration.

**Both sides of the moved condition (FC-003)**, now that a single-token move on either side decides:
- **Single-token move on both sides:** already pinned by `FixKeepsTheLineBreaksBehindTheOperatorsOfAConditionalInAStatement` (`a ?⏎b :⏎c`) and `FixKeepsTheLineBreaksBehindABinaryOperatorAndAPatternCombinatorInAStatement`.
- **Single-token move on one side, multi-token run on the other:** the four new tests. The binary, combinator, and conditional tests put the single-token move on the earlier side and the multi-token run on the later side for the first removed break. The leading-comma test puts the multi-token run on the earlier side for the second removed break.
- **No single-token move, gained break two or more tokens away:** the existing `?.` and `!.` tests (`FixLaysOutAStatementWhoseLineBreakBehindAConditionalAccessLinkMovesAsTheFormatterDoes` and `…NullForgivingLinkMoves…`) still pin the refusal and pass on head. `!?.` (three tokens) is now pinned too.
- **The holding `.` move:** `FixKeepsTheLineBreakBehindTheDotOfAChainLinkInAStatement` passes.

## Not covered, and why
- **The RH5101 conditional member** (`/tmp/au32/r5101`), and the other layout rules on the same path (RH5102, RH5303–RH5305, RH5308, RH5404, RH5417). Every one of them reaches the removed-break decision through `FormatAroundPartsAsync` → `KeptParts.MarkJoinedGaps`, as handover 28 already noted. The RH5403 conditional test covers this arm, and the auditor reports RH5308 on that RH5101 input, so it is rare.
- **A multi-token run with no further move behind it** (`a ?⏎c :⏎s.Length`, `cond2/h.cs`). Every removed break there has single-token moves on both sides, which is the cell the existing conditional test already pins.
- **Trivia in the gap (FC-004, FC-019–FC-021).** The decision reads only where line breaks were removed and gained. The comment and directive cells of the part path are pinned by the existing RH5403 tests (comment lines, `#pragma`, column-0 directives, disabled text), and this change does not touch them.
- **Fix All, convergence, idempotency (FC-007, FC-008, FC-010).** `VerifyCodeFixWithEndOfLine` re-analyzes the fixed state, and the class's `GetFixAllScenario` covers Fix All. None of these fixtures has two co-occurring diagnostics.
- **Existing tests that assert a changed output.** No existing test asserts the round-3 fallback for a multi-token run between two moved breaks, because the auditor found none. I searched the layout test classes for `+⏎`, `or⏎`, and `?⏎…:⏎` fixtures. The only matches are the single-token tests listed above, and they stay unchanged.

## Commands
```shell
scripts/test.sh --configuration Debug --project analyzer --filter "FullyQualifiedName~RH5403StatementMustNotBeOnSingleLineAnalyzerTests"
```
Result on 16aeaeb2 plus these tests: Failed 8, Passed 90. The 8 failures are the 4 new keep tests on LF and CRLF, and each fails on exactly the difference above: the part is laid out as on `main` and the fallback's blank line is inserted. Every other RH5403 test passes, including the `?.`, `!.`, `!?.`, and `.` tests.

## Follow-up candidates
_None._
