Role: test implementer
Commit: 5390d57d
Verdict: tests written

This round carries out decision 21, which settles auditor 33's finding 7. It is not a repair round. Expected values come from `sdd/specs/analyzer/RH3002.md` as of 24eddccc: RH3002-013, its example lines `i` and `l`, and the RH3002-001 and RH3002-002 outcomes the requirement hands back for the escaped spelling. My prompt carried no intended fix or hoped-for verdict.

Escapes: every `\u0077ith` in this handover and in the test files is the six-character Unicode escape of `w`, backslash included, followed by `ith`. In the Deep file, the C# regular strings hold it as `\\u0077ith`. The test edits and this handover were written by a Python script that builds the backslash from `chr(92)`. After `scripts/format.sh`, `grep -o '.u0077'` shows a backslash before all 16 occurrences in D and all 12 in S, and no plain `with` replaced any of them.

## Tests

D = `RH3002StatementMustNotUseUnnecessaryParenthesesDelimitedPositionTests` (`Verify`: compiled, with fix, re-analysis). S = `RH3002StatementMustNotUseUnnecessaryParenthesesDeepStatementTests` (`AssertReportedPairsAsync`: exact spans in document order, `[DataRow(2)]` and `[DataRow(100000)]`). Both files are in `tests/Reihitsu.Analyzer.Test/Clarity/`.

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| D `ParenthesesThatKeepAnElementFromBecomingAWithElementAreNotReported` (spec example, changed). Line `i` is now `[{|RH3002:(\u0077ith(5))|}]`, fixed to `[\u0077ith(5)]`. New line `l` is `[{|RH3002:(\u0077ith(5))|}.ToString()]`, fixed to `[\u0077ith(5).ToString()]`. The summary no longer groups the escaped spelling with the exact one. | RH3002-013, RH3002-001, RH3002-002 (tags unchanged) | `Verify` | fails on head: 5 of 7 diagnostics |
| D `PairAroundAWithInvocationWrittenWithAUnicodeEscapeAtTheStartOfAnElementIsReportedAndFixed`, renamed from `…IsNotReported`, assertion reversed. Every case is at the start of an element: the element `a` `[(\u0077ith(5))]`, the receiver `b` `[(\u0077ith(5)).ToString()]`, the left operand `d` `[(\u0077ith(5)) + 1]`, a pair around the receiver `e` `[((\u0077ith(5)).ToString())]`, a pair around the operand `f` `[((\u0077ith(5)) + 1)]`, and the nested pair `g` `[((\u0077ith(5)))]`. All 9 pairs are reported, and the fix gives `[\u0077ith(5)]`, `[\u0077ith(5).ToString()]`, and `[\u0077ith(5) + 1]`. This mirrors the existing `@with` test. | RH3002-013, RH3002-001, RH3002-002 (001 and 002 added) | `Verify` | fails on head: 3 of 9 (only the inner pairs of e, f, g) |
| S `PairAroundAWithInvocationWrittenWithAUnicodeEscapeAtTheStartOfAnElementIsReportedAtAnyDepth`, renamed from `…IsNotReportedAtAnyDepth`. The input is `F([(\u0077ith(5)), (\u0077ith(5)).ToString(), (\u0077ith(5)) + 1, ((\u0077ith(5)).ToString()), ((\u0077ith(5)) + 1)])`. Expected are all 7 pairs, in document order: element, receiver, operand, outer and inner of the receiver pair, outer and inner of the operand pair. | RH3002-013, RH3002-001, RH3002-002 (001 and 002 added) | `AssertReportedPairsAsync` | fails on head, both rows: only the 2 inner pairs reported |

Watched failures, run on head 44a0248a: the 4 test cases above fail. In each one, the only missing diagnostics are the pairs whose content starts with the escaped spelling at the start of an element, which is finding 7's difference. No failure is a compile error or a fix mismatch. The other 572 RH3002 cases pass.

Existing tests checked: `rg u0077 tests/` finds the escaped spelling only in D and S. Every hit is one of the three tests above, and all three now follow the spec. None of `…AnalysisCostTests`, `…ReceiverTests`, and the other RH3002 files uses it. The `@with` tests (D `PairAroundAVerbatimWithInvocation…`, S `PairAroundAVerbatimWithInvocation…AtAnyDepth`) and the plain-`with` tests already assert the spec's output, so I did not change them.

## Scenarios (bug fix)

Not a bug-fix run.

## Not covered, and why

- **The escaped spelling with a generic argument (`[(\u0077ith<int>(5))]`):** the guard checks the next token for `(`, and the plain generic `with<int>(5)` case is the one auditor 33 lists as holding. No requirement names it, so I wrote no new test.
- **Other escapes (`\U00000077ith`, partial escapes such as `w\u0069th`):** they reach the same written-text comparison as the escape tested here. RH3002-013 compares written text, so any spelling other than exact `with` arrives at the same branch. The tested escape is the spec's example. One call site does not prove the point here, because the check is a condition inside a method, so this is a judgment and not a static proof. I left the other escapes out because the spec names only `\u0077ith`.
- **Line endings, comments, and directives in the gap; formatter, rename, trivia, and unsupported-shape classes:** the reasons in handovers 12, 19, and 25 still hold. This change only flips the keep decision for one token spelling.
- **FC-046 (cost):** the 100 000-term row of S covers the deep statement. No new cost shape.

## Commands

```shell
scripts/test.sh --project analyzer --filter "FullyQualifiedName~Reihitsu.Analyzer.Test.Clarity.RH3002"
scripts/test.sh --project analyzer --filter "FullyQualifiedName~UnicodeEscape|FullyQualifiedName~ParenthesesThatKeepAnElementFromBecomingAWithElementAreNotReported"
```

## Follow-up candidates

_None._
