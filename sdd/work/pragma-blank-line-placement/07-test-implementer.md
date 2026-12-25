Role: test implementer
Commit: 51ebeaa3ed3ddb044567c1e2cc087e74161fcee0
Verdict: tests written

The two disputed rows were wrong and are corrected; no other test in `tests/` pins the old output.

## Tests
| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `DeclarationClosingBraceSemicolonRemovalTests.LineThatEndsAtALineBreakKeepsOneLineBreakInFrontOfTheSemicolon`, rows *class behind a warning directive* and *class behind a pragma directive* | FMT-STRUCT-031, FMT-BLANK-021, FMT-BLANK-026 | `AssertRuleResult` | passes |

Derivation: `C` and `D` are two types, so FMT-BLANK-021 asks for a blank line in the gap. By FMT-BLANK-026 the `}` of `C`, as the last line of the code in front, ends what stands above it, and `#warning` and `#pragma warning disable` are switching directives, which start what stands below them: a separation point lies between the two and gets one blank line. The line below the directive is `class D`, neither a comment nor an `#if`, so the directive ends nothing and no blank line goes behind it. The formatter's output was not the source of the expected text.

The two tags FMT-BLANK-021 and FMT-BLANK-026 are new on this test, as on its sibling `PragmaBetweenClosingBraceAndSemicolonStaysAndTheSemicolonGoes`.

## Search for further rows
- A script read every string literal of `tests/**/*.cs` (raw, escaped, interpolated), except the three classes new in this run, and listed (a) each switching directive directly below a line that ends in `}` or `;` and each restoring one directly above code, and (b) each literal that is a directive on its own, as a `DataRow` value, constant, or argument would insert it into a template. A `git grep` for a directive built from `"#" +` or `#{...}` found none. No file under `tests/` other than `.cs` holds such a directive.
- Reading the list alone does not settle what a template yields, so every class that holds such a directive was run: all 152 of the formatter tests, and the 78 analyzer classes of the list with the classes built on the shared indexer, partial-member, and wrapped-head helpers. All pass, so none of them pins the old output.

## Not covered, and why
- No new test: the rows and the matrix in `05-test-implementer.md` cover the change.
- Not run: the CLI, Core, and self-hosting tests. The directives of the CLI sources stand at the top of the file, with no code in front; Core does not format; self-hosting is CI's.

## Commands
All in Debug, on the implementation of 0661eab.

- Formatter, the 152 classes in one filter: 8112 passed, 0 failed.
- Analyzer, the classes above in one filter: 6085 passed, 0 failed.
- `scripts/test.sh --project formatter --filter "FullyQualifiedName~DeclarationClosingBraceSemicolonRemovalTests"`, after the tags were added: passed.
- `scripts/test.sh --project architecture`: passed.

## Follow-up candidates
_None._
