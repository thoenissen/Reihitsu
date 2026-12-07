Role: test implementer
Commit: 7f81509
Verdict: #2060: tests written (repair round 1, decision 14); #2061: nothing to do

The prompt named the worklist (decision 14) and carried no intended fix, suspected cause, or hoped-for verdict. Expected values come from the spec text of commit 648abe3: the RH5109-003 example and its `Why:` paragraph, the RH5102-003 inline shapes, and FMT-BREAK-061's indexer sentence with the change doc's new indexer section. The one value no spec example states, the alignment column of the wrapped indexer list in the other-side test, is the column FMT-BREAK-020 and the change doc's `Before` give (under the opening bracket's first parameter).

## thoenissen/Reihitsu#2060

### Tests

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `MemberAccessInsideListElementTests.SpecExampleIndexerParameterListThatACommentKeepsFromBeingJoinedIsOneLine` (`int this[int a = K⏎.V, /* c */ int b = 0] => a;` → one line) | FMT-BREAK-061 | `AssertRuleResult` (LF, CRLF, second pass, phase stability) | Pass on head; fails on `main` 1bdd5c1 with the change doc's `Before` |
| `MemberAccessInsideListElementTests.LineBreakBetweenIndexerParametersThatACommentKeepsFromBeingJoinedKeepsOneParameterPerLine` (`/* c */⏎int b = 0` → `int this[int a = K.V, /* c */⏎             int b = 0]`) — other side of the condition (FC-003), comment in the gap | FMT-BREAK-061 | `AssertRuleResult` | Pass on head and on `main` |
| `RH5102ArgumentsShouldBeOnSingleOrSeparateLinesAnalyzerTests.VerifyFixPutsListWrappedOnlyInFrontOfAnAssignmentOperatorOnOneLine` (`M(x⏎+= 1, y, y)` → `M(x += 1, y, y)`), `\n` and `\r\n` rows | RH5102-003 | `VerifyCodeFixWithEndOfLine` | Pass on head and on `main` (already so for FMT-BREAK-047, as the change doc says) |
| `RH5102ArgumentsShouldBeOnSingleOrSeparateLinesAnalyzerTests.VerifyFixPutsListWrappedOnlyInFrontOfAMemberAccessOnOneLine` (`M(e⏎.B, y, y)` → `M(e.B, y, y)`), `\n` and `\r\n` rows | RH5102-003 | `VerifyCodeFixWithEndOfLine` | Pass on head; fails on `main` (fixed-state mismatch, both line endings) |
| `RH5109ParametersMustBeOnSameLineOrSeparateLinesAnalyzerTests.VerifyListWrappedOnlyInsideAParameterKeepsTheWrapAndGetsOneParameterPerLine` (the `P`/`Q` example; two diagnostics in one document), `\n` and `\r\n` rows. It asserts the fix result of the example, the formatter's one-line output for the input that the example's last sentence states, and the `Why:` sentence that formatting the fix result joins the wrap inside the parameter and keeps one parameter per line | RH5109-003 | `VerifyEachCodeFixWithEndOfLine` (diagnostics, Fix All via the verifier, each fix applied in turn, exact text with line endings) plus `Format` / `Assert.AreEqual` | Pass on head; on `main` the fix part passes (fix unchanged, decision 11) and the formatter assertion fails, since `main` gives one parameter per line |

Each test was watched on head and, copied into a temporary worktree at `main` 1bdd5c1 (removed afterwards), on `main`. The three that fail there fail on exactly the difference the change doc records. The two that pass there are the parts the change doc records as unchanged: the FMT-BREAK-047 RH5102 shape and the other side of the indexer condition. All of these are characterizations of today's output that the spec now states (decision 14), so each passes on head.

### Not covered, and why

- RH5109-003's FMT-BREAK-015 member (`void P(int⏎a, int b, int c)`): the `Why:` names it only as a third cause, and no example shows it. 10-spec-author checked it by running it. The P/Q test pins the divergence mechanism, which is the fix's own layout with no join inside a parameter, through the same call site (`RH5109ParametersMustBeOnSameLineOrSeparateLinesCodeFixProvider` rebuilds the span from parameter text for every parameter). So I added no third row. If the lead wants it pinned, it is a one-method addition.
- Indexer list with an end-of-line comment between the parameters: FMT-BREAK-020's indexer example (`long a, // a⏎long b`) is already pinned in `IndexerParameterListJoinTests` (FMT-BREAK-058 tests), and the new block-comment other-side test covers the FMT-BREAK-061 condition. A directive in that gap: RH5035 reports it, and FMT-BREAK-058 is blocked the same way as by a comment, so no new behavior arises.
- Fix All for RH5102: each class's `GetFixAllScenario` already covers it, and the two new shapes add no co-occurrence behavior. The RH5109 test has two diagnostics, and the verifier runs Fix All on them.
- Failure classes: FC-003 is covered by the indexer pair and by the RH5102 `+=` row, which shows the other join. FC-033 is covered by LF/CRLF on every test. FC-035 holds because the expected values come from the spec text, not from patched code. No production code changed, so the rest of the catalog is as 05-test-implementer and 09-auditor recorded it.

### Commands

```shell
scripts/test.sh --project formatter --filter "FullyQualifiedName~MemberAccessInsideListElementTests"
scripts/test.sh --project analyzer --filter "FullyQualifiedName~RH5102ArgumentsShouldBeOnSingleOrSeparateLinesAnalyzerTests.VerifyFixPutsListWrappedOnly|FullyQualifiedName~RH5109ParametersMustBeOnSameLineOrSeparateLinesAnalyzerTests.VerifyListWrappedOnlyInsideAParameter"
```

Results on head: formatter 53/53 for the class. The RH5102 and RH5109 classes ran in full, 152/152. Architecture tests: 282/282.

### Follow-up candidates

_None._

## thoenissen/Reihitsu#2061

Nothing to do. FMT-BREAK-022 states answer B, the tests from 05-test-implementer are in place, and the audit passed it.
