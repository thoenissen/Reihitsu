Role: test implementer
Commit: <filled by the commit below; see `git log -1 -- sdd/work/core-dead-public-members/02-test-implementer.md`>
Verdict: tests written

My prompt carried no intended fix, no suspected cause, and no hoped-for verdict, so I had nothing to set aside. No production code is touched. Every test below runs against the unchanged production code and passes; after the implementer removes the members, the tree compiles only because the tests of the removed members are gone.

## Tests

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `SyntaxTriviaUtilitiesTests.EndsWithLineBreakRecognizesTriviaThatCarryTheirLineBreak` (8 rows: `///` ended by `\n`, `\r\n`, lone `\r` → true; unterminated `///` at end of file → false; `#pragma` ended by `\n` → true, at end of file → false; `//` → false; `/** */` → false) | — (live-helper coverage, decision 1) | `GetFirstTrivia` + `SyntaxTriviaUtilities.EndsWithLineBreak` | pass |
| `SyntaxTriviaUtilitiesTests.EndsWithLineBreakReturnsFalseForEmptyDocumentationCommentTrivia` | — (keeps the empty-text case only `HasCommentDirectlyAboveReturnsFalseForEmptyDocumentationCommentTrivia` reached) | direct call | pass |
| `FluentChainTests.FirstInvokedLinkIndexMatchesThePrefixExemption` (the 9 rows of the removed `HasPrefixMatchesTheExemption`, now asserting the exact index: 1 for the five prefix rows, 0 for the four others) | — (decision 3) | `CreateChain` | pass |
| `FluentChainTests.CreateSplitsPrefixAndChainPart` (dropped `Assert.IsTrue(chain.HasPrefix)`; its `FirstInvokedLinkIndex == 1` assertion already pins it) | — | `CreateChain` | pass |
| `FluentChainTests.CreateReportsCallLessChain` (replaced `Assert.IsFalse(chain.HasPrefix)` with `Assert.AreEqual(-1, chain.FirstInvokedLinkIndex)`) | — | `CreateChain` | pass |

Removed:

- `tests/Reihitsu.Core.Test/SyntaxTriviaUtilitiesTests.cs`: the 17 `HasCommentDirectlyAbove*` tests and the private helper `GetTokenAt`, used only by them. `GetRoot` and `GetFirstTrivia` stay in use; the `System` using stays (`StringComparison`).
- `tests/Reihitsu.Core.Test/TokenGapAnalysisTests.cs`: the `#region OfLeadingTrivia` block with its 2 tests. `GetFirstClassToken` stays (used by the `StartsLineAtLeadingTriviaIndex` tests).
- `tests/Reihitsu.Core.Test/FluentChainTests.cs`: every `HasPrefix` reference (rewritten as above).

`CountLineTerminators`, `GetLineIndentationTrivia`, `IsAdjacentToNonFormattableLine`, and `SpanContainsComment` have no tests: a whole-word `rg` over `tests/` finds none, so nothing is removed for them. After this commit, `rg -nw "HasPrefix|HasCommentDirectlyAbove|OfLeadingTrivia|GetTokenAt|CountLineTerminators|GetLineIndentationTrivia|IsAdjacentToNonFormattableLine|SpanContainsComment" tests/` finds nothing.

## Scenarios (bug fix)

_N/A._ A dead-code removal: no failing behavior to reproduce (00-lead, *Lane*).

## Not covered, and why

- **What the removed `HasCommentDirectlyAbove` tests pinned beyond `EndsWithLineBreak`** (blank-line adjacency, comment beside the token, directive breaking the scan, parentless tokens): the combined decision of the removed method only; no production copy of it exists (01-skeptic, *Breaking inputs*). Dropped with it.
- **`OfLeadingTrivia` tests**: both assertions are pinned through the same path by `TokenGapAnalysisTests.BetweenBlankLineCountReturnsZeroForCommentOnlyGap` and `TokenGapAnalysisTests.OfTriviaRangeBlankLineCountReturnsOneForOneBlankLine` (01-skeptic). No new test.
- **`IsCallLess` / prefix boundaries**: `CreateReportsCallLessChain` pins `IsCallLess`; the rewritten data rows pin the `> 0` boundary of the removed `HasPrefix` on both sides, and the exact-index assertion is stronger than the boolean (FC-017 not weakened).
- **Failure classes**: FC-036 (references through `nameof`, reflection, strings) and FC-031 (stale comments) are checked by the skeptic's whole-word search and need no test; the formatter, code-fix, line-ending-layout, and Fix All matrices do not apply — no formatter phase, analyzer, or code fix changes. Line endings appear in the `EndsWithLineBreak` rows because the helper's result depends on the terminator.
- **Architecture test for dead Core members**: decision 2, not in this run.

## Commands

```shell
SQUAD_ROLE=test-implementer REIHITSU_TIMING_LOG=/home/user/Reihitsu/sdd/work/core-dead-public-members/timing.log scripts/test.sh --project core --filter "FullyQualifiedName~Reihitsu.Core.Test.SyntaxTriviaUtilitiesTests|FullyQualifiedName~Reihitsu.Core.Test.TokenGapAnalysisTests|FullyQualifiedName~Reihitsu.Core.Test.FluentChainTests"
SQUAD_ROLE=test-implementer REIHITSU_TIMING_LOG=/home/user/Reihitsu/sdd/work/core-dead-public-members/timing.log scripts/test.sh --project architecture
```

Results on the unchanged production code: 189 passed (the three classes; the new and rewritten tests are 18 of them), architecture 331 passed.

## Follow-up candidates

_None._ (The skeptic's candidates are recorded in 00-lead.)

No memory notes were used; nothing in this handover comes from memory.
