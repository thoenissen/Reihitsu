Role: test implementer
Commit: dfef600
Verdict: tests written

## Tests
| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `TriviaFreeCommandMeasurementTests.ExecuteAsyncRemovesCommentsBeforeFormatting`, new row `"using System;\n/** <summary>Note</summary> */\nusing System.IO;\n"` | none (tool; no requirement). It covers the fourth arm of the comment-kind predicate the change replaces (FC-003: each arm of a moved condition) | `RunAsync` over a `TemporaryDirectoryFixture` | pass (it passes on the unchanged code, and it must still pass after the change) |

The existing rows of the same test already pin the other three kinds: `// Note` on its own line and at the end of a line (`SingleLineCommentTrivia`), `/* Note */` on its own line and `int/* c */x` between tokens (`MultiLineCommentTrivia`), and `/// <summary>…` (`SingleLineDocumentationCommentTrivia`). No row covered `/** */` (`MultiLineDocumentationCommentTrivia`). The command parses with `CSharpParseOptions.Default` (DocumentationMode.Parse), so `/** */` is parsed as documentation trivia. The row would catch a missing arm: `TriviaFreeMinifier` rebuilds the trivia-free form from tokens only, so a comment that is not removed stays in the formatted written output A, is absent from B, and fails the file.

No other test changed. The issue's "existing tooling tests still pass unchanged" still holds: the new row only adds a case and changes no existing assertion.

## Not covered, and why
- Behavior of `SyntaxTriviaUtilities.IsCommentTrivia` itself: Core tests and its many callers in the analyzer and formatter already cover it. The run does not change it.
- Region-directive removal, `EndsWithOwnLineBreak`, and the line handling in `RemoveAt`: the change does not touch them. `ExecuteAsyncRemovesRegionsOfAFileWithoutOtherDirectivesAndMeasuresIt` and the rows above pin them already.
- CRLF, formatter, and code-fix matrices: they do not apply. This is tool-internal code with no visible surface, and the change replaces a predicate with one of identical truth table.

## Commands
SQUAD_ROLE=test-implementer REIHITSU_TIMING_LOG=/home/user/Reihitsu/sdd/work/tooling-comment-trivia-helper/timing.log scripts/test.sh --project tooling --filter "FullyQualifiedName~Reihitsu.Tooling.Test.Unit.TriviaFreeCommand"
(65 passed on dfef600; `scripts/test.sh --project architecture` 331 passed)

## Follow-up candidates
_None._
