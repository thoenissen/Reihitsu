Role: test implementer
Commit: f3df081
Verdict: not reproduced

The issue's inputs give the one-line accessor list in pass 1 at this head, and a second pass changes nothing, under LF and CRLF. The new tests fail at a13a845 (the parent of 951046e) on exactly the difference the issue reports, so they would catch the defect if it came back. They stay as characterization tests. The prompt carried no intended fix, suspected cause, or hoped-for verdict.

## Tests

New formatter tests are in `tests/Reihitsu.Formatter.Test/Regression/LineBreaks/IndexerSignatureJoinedAfterAccessorListLayoutTests.cs`. `AssertRuleResult` asserts the exact output of one pass, then a second pass identical to it, and the per-phase stability check, under LF and CRLF.

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `InterfaceIndexerWithParameterAttributeListWrappedFromItsParameterGetsTheOneLineAccessorList` (F1) | FMT-BREAK-024, FMT-PIPE-004 | `AssertRuleResult(input, expected)` | pass |
| `AbstractIndexerWithParameterAttributeListWrappedFromItsParameterGetsTheOneLineAccessorList` (F2) | FMT-BREAK-024, FMT-PIPE-004 | `AssertRuleResult(input, expected)` | pass |
| `InterfaceIndexerWrappedBehindOpeningBracketAndParameterAttributeListGetsTheOneLineAccessorList` (F3) | FMT-BREAK-024, FMT-PIPE-004 | `AssertRuleResult(input, expected)` | pass |
| `InterfaceIndexerWrappedInFrontOfOpeningBracketAndBehindParameterAttributeListGetsTheOneLineAccessorList` (F4) | FMT-BREAK-024, FMT-PIPE-004 | `AssertRuleResult(input, expected)` | pass |
| `InterfaceIndexerWithWrappedPredefinedTypeMemberAccessDefaultValueGetsTheOneLineAccessorList` (F5) | FMT-BREAK-024, FMT-PIPE-004 | `AssertRuleResult(input, expected)` | pass |
| `InterfaceIndexerWithWrappedConstantMemberAccessDefaultValueGetsTheOneLineAccessorList` (F6) | FMT-BREAK-024, FMT-PIPE-004 | `AssertRuleResult(input, expected)` | pass |
| `ExpandedAccessorListOfInterfaceIndexerWithWrappedParameterAttributeListJoinsTheDeclarationLine` (H1) | FMT-BREAK-024, FMT-PIPE-004 | `AssertRuleResult(input, expected)` | pass |
| `AccessorListWithModifiedSetterOfAbstractIndexerWithWrappedParameterAttributeListJoinsTheDeclarationLine` (H4) | FMT-BREAK-024, FMT-PIPE-004 | `AssertRuleResult(input, expected)` | pass |
| `AccessorListStaysOnTheEndLineWhenACommentKeepsTheParameterAttributeListWrapped` (T1, `//`) | FMT-BREAK-024, FMT-PIPE-004; FC-019, FC-021 | `AssertRuleResult(input)` | pass |
| `AccessorListStaysOnTheEndLineWhenADirectiveKeepsTheParameterAttributeListWrapped` (T1, `#if`/`#else`/`#endif`) | FMT-BREAK-024, FMT-PIPE-004; FC-019, FC-020 | `AssertRuleResult(input)` | pass |
| `NestedInterfaceIndexerWithParameterAttributeListWrappedFromItsParameterGetsTheOneLineAccessorList` (F1 one nesting level deeper) | FMT-BREAK-024, FMT-PIPE-004; FC-016, FC-027 | `AssertRuleResult(input, expected)` | pass |
| `RH5523ParameterAttributesMustFollowPlacementRulesFormatterTests.VerifyFormatterFixesRuleViolationOnInterfaceIndexerParameterAndKeepsTheAccessorListOnOneLine` (F1 on the analyzer surface) | none; FC-013, FC-033 | `FormatterTestsBase<TAnalyzer>.VerifyFormatter(source, fixedSource, diagnostic)` | pass |

At a13a845, all 11 formatter tests failed. Each one gave `int this[...]⏎    {⏎        get;⏎    }` (and `get;⏎set;` or `get;⏎protected set;` for F2 and H4) in place of the one-line list. That is the pass-1 output the issue reports. I ran this in a detached worktree that held only the new test file, and removed it afterwards. 10 of them ran there; the nested test was written later, and it covers the same input shape.

## Scenarios (bug fix)

| Scenario | Line ending | Surface | Result | Observed vs expected |
|---|---|---|---|---|
| F1 to F6 (issue inputs) | LF, CRLF | formatter, whole document (`FormatSyntaxTree` via `AssertRuleResult`) | not reproduced | observed = expected: one-line list in pass 1, pass 2 unchanged |
| H1 (F1 with list written over several lines) | LF, CRLF | formatter | not reproduced | observed = expected |
| H4 (`get;⏎protected set;`) | LF, CRLF | formatter | not reproduced | observed = expected |
| T1 `//` and directive between `[A]` and the parameter | LF, CRLF | formatter | holds | wrap kept, list on the end line, unchanged |
| F1 nested one level deeper (interface inside a class) | LF, CRLF | formatter | not reproduced | observed = expected |
| F1 with the RH5523 diagnostic | LF, CRLF | analyzer ↔ formatter parity | not reproduced | the formatter clears RH5523, gives `int this[[First] int value] { get; }`, and a second pass is stable |
| Code-fix path | — | — | not run | the issue mentions no code fix or Fix All. RH5408 registers only `PropertyDeclaration`, so no indexer rule fix reaches the list |

## Not covered, and why

- H2 (wrapped binary or ternary default value with an accessor modifier): `WrappedDeclarationAccessorListLayoutTests.ListOfAnIndexerWithAWrappedBinaryDefaultValueStaysOnTheClosingBracketLine` already pins the binary case. The ternary case is a wrap the phase keeps, which the "declaration that stays over several lines" bullet of FMT-BREAK-024 covers, and existing tests in the same class pin that bullet. The skeptic did not ask for it.
- H3 (property initializer `int⏎.MaxValue`): properties are joined before `PropertyLayoutLineBreakRewriter` (skeptic, *Mechanism*). It is outside the issue's indexer shape, and the skeptic did not ask for it.
- T1 with `/* */`: the `//` and directive cells cover the comment and directive sides of the gap. No production change is made, so no guard moved (FC-003 has no boundary here).
- Comments or directives in front of `{`: pinned by `WrappedDeclarationAccessorListLayoutTests.ListBehind*InFrontOfTheOpeningBrace*`.
- Attributed accessor (G1, G2): FMT-BREAK-024 leaves it undecided, and #2059 tracks it. Out of scope.
- FC-004 to FC-009, FC-018, FC-022 to FC-026, FC-028 to FC-030, FC-036, FC-038 to FC-044: no code fix, no rename, no unsupported shape, no node-level entry point, no literal, and no production change are involved.
- I wrote the fixtures without the issue's `class AAttribute : Attribute { }` declarations. They only add unrelated layout: the empty class body becomes `;`, which first tripped F1. The formatter is syntactic, so the attribute's declaration does not change the indexer's shape.

## Commands

```shell
scripts/test.sh --project formatter --filter "FullyQualifiedName~Reihitsu.Formatter.Test.Regression.LineBreaks.IndexerSignatureJoinedAfterAccessorListLayoutTests"
scripts/test.sh --project analyzer --filter "FullyQualifiedName~Reihitsu.Analyzer.Test.Formatter.Formatting.RH5523ParameterAttributesMustFollowPlacementRulesFormatterTests"
scripts/test.sh --project architecture
```

All pass at this head; the architecture run passed 282 of 282.

## Follow-up candidates

_None._
