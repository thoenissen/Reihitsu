Role: test implementer
Commit: 002f585
Verdict: tests written

My prompt named the issue, the slug, the lane, and the handovers to read; it carried no intended fix or suspected cause.

All tests are in `tests/Reihitsu.Analyzer.Test/Formatting/RH5419ExpressionStyleGetOnlyIndexersShouldBeSingleLinedAnalyzerTests.cs` (A) and `tests/Reihitsu.Analyzer.Test/Formatter/Formatting/RH5419ExpressionStyleGetOnlyIndexersShouldBeSingleLinedFormatterTests.cs` (F). Every analyzer test runs under LF and CRLF (`DataRow("\n")`, `DataRow("\r\n")`).

## Tests
| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| A `VerifySpecificationExampleOfParametersThatSpanLinesWithholdTheFix` (spec example: binary wrap — the issue's input —, tuple type, attribute list, conditional) | RH5419-004; FC-003 | `VerifyNoCodeFixIsOffered` | fails: a fix is offered |
| A `VerifyFixIsWithheldForAParameterThatSpansLinesInEveryPositionOfTheList` (only, first, middle, last with all parameters on the `[` line and a wrapped arrow — skeptic s01, f1, s24, s25) | RH5419-004; FC-003 | `VerifyNoCodeFixIsOffered` | fails: a fix is offered |
| A `VerifyFixIsWithheldForAParameterThatSpansLinesThroughOtherLineBreaksTheFormatterKeeps` (leading operator s22, parenthesized s02, `checked` s19, attribute argument list s03) | RH5419-004; FC-016 | `VerifyNoCodeFixIsOffered` | fails: a fix is offered |
| A `VerifySpecificationExampleLineBreakInsideAParameterThatTheFormatterJoinsDoesNotWithholdTheFix` (`byte⏎.MaxValue`, `uint⏎a`) | RH5419-003, RH5419-004; FC-003, FC-007 | `VerifyEachCodeFixWithEndOfLine` | passes (unchanged behavior) |
| A `VerifyFixJoinsFurtherLineBreaksInsideAParameterThatTheFormatterJoins` (`=⏎1`, `[A]⏎[B]` merged to `[A, B]`, `in⏎int`) | RH5419-003, RH5419-004; FC-003, FC-007 | `VerifyEachCodeFixWithEndOfLine` | passes (unchanged behavior) |
| A `VerifySpecificationExampleBlockCommentInsideAListTheFormatterPutsOnOneLineDoesNotWithholdTheFix` (d1, d8, e1) | RH5419-003, RH5419-004; FC-003, FC-007, FC-021 | `VerifyEachCodeFixWithEndOfLine` | fails: no fix offered, source unchanged |
| A `VerifyFixIsOfferedForABlockCommentInsideAWrappedListWhoseLineBreaksTheFormatterAllRemoves` (c6, d3, e4, d5, e3) | RH5419-004; FC-019, FC-021, FC-007 | `VerifyEachCodeFixWithEndOfLine` | fails: no fix offered |
| A `VerifyFixIsOfferedForADocumentationCommentInsideAWrappedListTheFormatterPutsOnOneLine` (`long a /** c */, long b⏎]`) | RH5419-004; FC-019 (`/** */` member) | `VerifyCodeFixWithEndOfLine` | fails: no fix offered |
| A `VerifyFixIsWithheldForADocumentationCommentInsideAWrappedListTheFormatterKeepsOnSeveralLines` (`[⏎int a, /** c */ int b]`; the formatter puts the comment on a line of its own) | RH5419-004; FC-019 | `VerifyNoCodeFixIsOffered` | passes (withheld today too) |
| A `VerifySpecificationExampleBlockCommentNextToALineBreakTheFormatterKeepsWithholdsTheFix` | RH5419-004; FC-003 | `VerifyNoCodeFixIsOffered` | passes (withheld today too) |
| A `VerifyFixAllLeavesTheIndexersWithAParameterThatSpansLines` (two spanning indexers left reported; plain wrap, comment class, member access fixed; one Fix All iteration) | RH5419-003, RH5419-004; FC-008 | `Verify` with `MarkupMode.Allow` on fixed and batch-fixed state, `NumberOfFixAllIterations = 1` | fails: the spanning indexer is joined |
| F `VerifyFormatterPutsAWrappedParameterListWithABlockCommentOnOneLineWhereItRemovesEveryLineBreak` (the comment-class spec example through the formatter: same text as the fix's expected result, diagnostic cleared, stable, LF and CRLF) | RH5419-004; FC-013, FC-028 | `FormatterTestsBase.VerifyFormatter(source, fixedSource, …)` | passes (formatter unchanged) |

Observed at 002f585 (`scripts/test.sh --project analyzer --filter "FullyQualifiedName~RH5419ExpressionStyleGetOnlyIndexersShouldBeSingleLined"`): 141 total, 14 failed — exactly the seven "fails" rows above, each under LF and CRLF. Reasons checked in the log: the three withheld-spanning tests fail on `Expected collection to be empty` (a code action is registered); the three comment-class offered tests fail in "Iterative code fix application" with the source left as written; the Fix All test fails with `int this[int a, int b = 1 + 2] => a;` where the expected keeps the indexer as written. Every passing row passes on the unchanged tree.

Expected values: the spec examples of RH5419-004 and the change doc. For the skeptic's cells that are not spec examples (c6, d3, e4, d5, e3, the `/** */` cells, the further offered neighbours), the expected output is the formatter's output for the same input (RH5419-003: the fix formats as the formatter formats; the formatter is not changed by this run), taken from `scripts/format.sh --force` at 002f585, run twice (stable). The F test checks that equality for the spec example on the formatter side.

## Existing tests that assert a changed output
`rg` over `tests/` for `RH5419` finds only files A and F. Every `VerifyNoCodeFixIsOffered` source in A that holds a comment inside a wrapped list was checked against the new boundary; none is a comment-class member (each keeps a line break the formatter keeps):
- `VerifyFixIsWithheldForABlockCommentInsideAParameterListOnSeveralLines` — line breaks between parameters; stays withheld, left unchanged.
- `VerifyFixIsWithheldForACommentAtEitherEndOfAParameterListOnSeveralLines` — line comments, and `short a⏎/* c */ ]` (comment in the gap with the line break, FMT-BREAK-001); stays withheld, left unchanged.
- `VerifyMultiLineBlockCommentInsideTheParameterListIsReportedWithoutAFix`, `VerifyFixIsWithheldForADirectiveOrDisabledTextInsideTheParameterList`, `VerifySpecificationExampleOfWithheldFixes`, `VerifyFixAllLeavesTheIndexersWhoseFixIsWithheld` — stay withheld; left unchanged.
No existing test asserts the fix joining a parameter that spans lines (`rg "1 \+|\(int X|\? *$"` in A before my change). No existing test was changed.

## Not covered, and why
- Directive and disabled text inside the list (`#pragma`, `#region`, `#if false`, `#if DEBUG … #else`): pinned withheld by `VerifyFixIsWithheldForADirectiveOrDisabledTextInsideTheParameterList`, `VerifySpecificationExampleOfWithheldFixes`, `VerifyFixAllLeavesTheIndexersWhoseFixIsWithheld`.
- End-of-line `//` comment on a joined line and own-line comments inside the list: pinned withheld by `VerifySpecificationExampleOfWithheldFixes` (`byte a, // note`) and `VerifyFixIsWithheldForACommentAtEitherEndOfAParameterListOnSeveralLines`.
- A block comment in a list on one line, and in front of the `[`: pinned offered by `VerifySpecificationExampleOfBlockCommentsThatDoNotWithholdTheFix`.
- Comments in front of or behind `=>`, behind a parameter's `=`, behind a binary operator (skeptic c8, d9, t5): refused as unsupported; pinned by `VerifyFixIsWithheldForACommentOrDirectiveInFrontOfTheArrow`/`…BehindTheArrow` and the FMT-UNSUP tests; the change adds no condition there.
- Multi-line literal inside a parameter (s23): pinned withheld by the raw-string member of `VerifySpecificationExampleOfWithheldFixes`.
- Further spanning kinds (s18 string concatenation, s10 `int[⏎]`, s17 interpolation hole): same cause (a line break the formatter keeps inside a parameter) as the binary-wrap members covered; one member per distinct formatter decision was taken (binary trailing/leading, parenthesized, `checked`, conditional, tuple, attribute list, attribute arguments).
- Further offered neighbours (s07 generic, s08 qualified name, s09 nullable, s11–s14, s20, s29, s30): the skeptic's sweep shows the fix result equals the formatter output today and after; one member per owner requirement (FMT-BREAK-015, -016, -019, -027, -041) is pinned, which is the skeptic's list.
- Documentation mode (`Parse`/`Diagnose`/`None`) for the `/** */` cells: the change adds no condition on the mode, the fix measures and applies on the same document and parse options, and the formatter's mode-dependent placement is pinned by `IndexerParameterListJoinTests.DocumentationComment*` (FMT-BREAK-058). Tested in the harness default mode only.
- Parents of the handled node: pinned by `VerifyFixPutsIndexersOfAStructAndAnInterfaceOnOneLine`, `VerifyFixPutsAnIndexerOfANestedTypeOnOneLine`, `VerifyFixPutsAnExplicitInterfaceImplementationOnOneLine`.
- FC-028 (detached measure vs document apply): every offered and withheld test above runs the real code-fix path; no separate test.
- FC-031 (stale XML summaries of `ApplyCodeFixAsync`, `JoinParameterList`, `HoldsCommentDirectiveOrDisabledTextInWrappedParameterList`, `FormatsOnOneLineKeepingBlankLines`, and the inline comment in `RegisterCodeFixesCoreAsync`): not testable; for the implementer and the auditor.
- Not applicable: FC-018 (no rename), FC-022/FC-023 beyond the pinned raw string, FC-036, FC-038–FC-043 (no shape declared unsupported), FC-045, FC-046 (the change removes a walk and adds none), FC-010–FC-012/FC-014 (no formatter change; idempotency of the formatter output is checked by the F test's second pass), matrices *Both sides of a removed token*, *Documentation-comment ownership*, *Tokens that touch once elastic trivia is removed*, *Picking the last element*, *Converted type*, *What stands in front of an anchor token*, *A directive in the span an ordering fix moves* (the skeptic's reasons, `02-skeptic.md`, hold: no token is removed, moved, or built).

## Commands
```shell
scripts/test.sh --project analyzer --filter "FullyQualifiedName~RH5419ExpressionStyleGetOnlyIndexersShouldBeSingleLined"
```

## Follow-up candidates
_None._
