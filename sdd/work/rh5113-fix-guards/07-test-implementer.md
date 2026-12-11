Role: test implementer
Commit: e560cfb (pre-implementer harness check), tests added on c22c17d
Verdict: tests written

I worked from `00-lead.md` (*Decisions taken*, rows 7 and 8), `05-test-implementer.md`, `06-implementer.md`, and SHARED-ATTR-025 in `sdd/specs/shared/attribute-targets.md`. My prompt carried no intended fix or suspected cause.

## Finding about the example input

The example `[A(1l), B]` (CS0078) from `06-implementer.md` does not show the difference. On this Roslyn version the parser reports no diagnostic on that list: CS0078 comes from the compiler, not from the syntax tree. I probed the syntax-tree diagnostics with a throwaway test (deleted). `[A(1l), B]` and `[foo: A, B]` show nothing. `[A(1 is int switch { _ => 0 }), B]` shows **CS8848, a parser warning on a node inside the list**. It is the input the tests use. The implementer's conclusion still holds, with this input: the old `HoldsSyntaxError` withheld the split fix for it, and the shared predicate offers it.

## Tests
| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `RH5514MethodAttributeListsMustFollowShapeRulesAnalyzerTests.SplitFixIsOfferedForAListThatHoldsAParserWarningButNoSyntaxError`, 4 cases: CS8848 in the first attribute, and in the last attribute of a `method:`-specified list; LF and CRLF | SHARED-ATTR-025 | `Verify` with `CompilerDiagnostics.None` (the argument is not constant), then raw `ApplyCodeFixAsync`; the fixture asserts CS8848 is on the list and no error is | pass on HEAD; fail on e560cfb (the code-fix stage finds no fix offered) |
| `SyntaxNodeUtilitiesTests.InteriorContainsSyntaxErrorReturnsFalseForCleanNode` | none (internal predicate) | direct call | pass |
| `SyntaxNodeUtilitiesTests.InteriorContainsSyntaxErrorReportsMissingToken` (`]` missing, asserted) | none | direct call | pass |
| `SyntaxNodeUtilitiesTests.InteriorContainsSyntaxErrorReportsSkippedTokenInside` (`[Serializable, Obsolete ) ]`) | none | direct call | pass |
| `SyntaxNodeUtilitiesTests.InteriorContainsSyntaxErrorReportsErrorInNestedNode` (`[Obsolete(1 +), …]`) | none | direct call | pass |
| `SyntaxNodeUtilitiesTests.InteriorContainsSyntaxErrorIgnoresErrorInTrailingTrivia` (skipped `)` behind `]`; asserts that the error is on the list's trivia) | none; FC-003 (both sides of the trivia strip) | direct call | pass |
| `SyntaxNodeUtilitiesTests.InteriorContainsSyntaxErrorIgnoresErrorInLeadingTrivia` (merge-conflict marker above a field; asserts that the error is on the field's trivia) | none; FC-003 | direct call | pass |
| `SyntaxNodeUtilitiesTests.InteriorContainsSyntaxErrorIgnoresWarningInside` (CS8848 asserted on the list) | none; FC-003 (the severity condition) | direct call | pass |

## Not covered, and why
- RH5506 (class lists) and the other split-fix rules: they reach the same guard in `TargetAttributeListShapeCodeFixProviderBase`, the only caller of `InteriorContainsSyntaxError` among the attribute fixes (`rg -n "InteriorContainsSyntaxError" src`). One rule's test covers it.
- A warning from a comment or directive inside the list: SHARED-ATTR-019 withholds such a list before this guard runs (06-implementer.md). The behavior is unchanged.
- RH5113's use of the predicate: already pinned by the tests in `05-test-implementer.md`.

## Commands
```shell
scripts/test.sh --project analyzer --filter "FullyQualifiedName~RH5514MethodAttributeListsMustFollowShapeRulesAnalyzerTests.SplitFixIsOfferedForAListThatHoldsAParserWarningButNoSyntaxError"
scripts/test.sh --project core --filter "FullyQualifiedName~SyntaxNodeUtilitiesTests.InteriorContainsSyntaxError"
```
On HEAD: all 153 RH5514 tests pass, all 123 `SyntaxNodeUtilitiesTests` pass, and the architecture tests pass 282/282.

## Follow-up candidates
_None._
