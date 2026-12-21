Role: test implementer
Commit: 7cec5219afc4703b91eb8e82aef8884c77eebf44
Verdict: tests written

Existing behavior: the test passes on the unchanged production code, as the role file asks. It was therefore never seen red; no mutation of the production code was run.

## Tests

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `ClosingBracketBlankLineTests.RemovesBlankLineBetweenBracketsOfCollectionExpressionWithNoElement` | FMT-BLANK-019 | `AssertRuleResult(input, expected)`: exact output, LF and CRLF, second pass, each phase alone (FC-010, FC-017) | passes |

The expected text is derived from the specs: FMT-BLANK-019 removes the blank line, FMT-INDENT-025 puts the closing bracket that starts a line in the column of the opening one.

## Scenarios (bug fix)

_N/A_ — no bug fix.

## Not covered, and why

- List pattern and positional pattern clause with no element: pinned by `PositionalPatternClosingParenthesisBlankLineTests.SpecExampleRemovesBlankLineInConstructWithNoElement`.
- Two blank lines, and other contexts of either construct: `rg 'RemoveBlankLinesDirectlyBeforeToken|IsClosingTokenOfPatternOrCollectionExpression' src -g '*.cs'` shows one call site of the collapse (`BlankLineTokenCleanupRewriter`), and the predicate reads only the token's kind and its direct parent. No condition depends on the number of blank lines or on the construct's context.
- Comment on its own line, or glued to the closing bracket: pinned by the tests `01-skeptic.md` names in `FirstCommentBehindOpeningTokenTests`.
- Trailing comment behind `[`, and directives between empty brackets: outside the issue, and no condition for them changes. The directive case with an element is pinned by `RemovesOnlyBlankLineBelowDirectiveBeforeClosingBracket`.
- Matrices of `failure-classes.md`: none applies, because no production code changes.

## Commands

```shell
scripts/test.sh --project formatter --filter "FullyQualifiedName~BlankLines.ClosingBracketBlankLineTests|FullyQualifiedName~SpecExampleRemovesBlankLineInConstructWithNoElement"
scripts/test.sh --project architecture
```

Results: 8 of 8 and 331 of 331 passed. `scripts/format.sh` on the test file formatted 0 of 1 files.

## Follow-up candidates

_None._
