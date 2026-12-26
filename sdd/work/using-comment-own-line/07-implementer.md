Role: implementer
Commit: 54d6ced
Verdict: tests pass

The 103 red cases of `06` were seen red (56 formatter, 47 analyzer) and are green now. No test was changed.

## Changes
| File | What changed | Requirement |
|---|---|---|
| `src/Reihitsu.Formatter/Pipeline/UsingDirectives/Rewriter/UsingDirectiveOrderingRewriter.cs` | New `StartLineOfFirstComment`: decides from the last trivia in front of the first position whether that text ends its line; if not, and a comment leads the new first directive, it writes the line break and the kept blank line and makes the comment's whitespace the scope's indentation | FMT-USING-013, FMT-USING-011, SHARED-USING-010 |
| same | New `OrganizeScope`: organizes one scope and gives the line break to the token in front of the block, replacing the whitespace there; the three `Visit` methods use it | FMT-USING-013, FMT-PIPE-030, FMT-CLEAN-010 |
| `src/Reihitsu.Formatter/Pipeline/UsingDirectives/UsingDirectiveOrderingPhase.cs` | The phase's `OrganizeScope` calls the rewriter's `OrganizeScope` on the scope instead of visiting it and taking over only the directives | FMT-PIPE-030 |
| `src/Reihitsu.Formatter/Pipeline/UsingDirectives/Utilities/UsingLeadingTriviaBuilder.cs` | New `GetFirstLineIndentation` over the existing private helper; parameter text | FMT-USING-011 |
| `src/Reihitsu.Formatter/Pipeline/UsingDirectives/Utilities/UsingTrailingTriviaBuilder.cs` | `StripTrailingLayoutTrivia` is public now and moved up; body unchanged | FMT-CLEAN-010 |
| `src/Reihitsu.Formatter/ReihitsuFormatter.cs` | XML summary only | FMT-PIPE-030 |

A side effect of the phase change: the entry point no longer visits namespaces nested in the scope, whose result it dropped before.

## Policy owners
- What leads a directive, and the blank line above it: `rg "IsLedByComment|HasBlankLineAbove" src`; owner `UsingDirectiveOrderingUtilities`, reused.
- Whether a trivia ends its line: `SyntaxTriviaUtilities.EndsLine`, reused. `rg "StartsLineAtLeadingTriviaIndex\(" src` finds `TokenGapAnalysis`, which reads a token's own leading trivia; the text here is the rebuilt prefix, which no token holds yet, so it does not fit.
- Removing whitespace at the end of trivia: `rg "StripTrailing(Layout)?Trivia|TrimTrailing\w*\(" src`; reused `UsingTrailingTriviaBuilder`. `DeclarationModifierUtilities` and `BlankLineCodeFixUtilities` hold private helpers of their own, untouched.
- Which text trails the brace: `KeptDocumentationComments.Settle` gives it to the brace's trailing trivia before the rewriter runs, so the check below `{` is the token kind and an empty header.

## Production diff size
 5 files changed, 144 insertions(+), 52 deletions(-). No new type.

## Deleted special cases
_N/A._

## Tests run
All in Debug.
- `scripts/test.sh --project formatter --filter "FullyQualifiedName~Using|FullyQualifiedName~HeaderElement|FullyQualifiedName~DocumentationComment"`: 2561 passed, 0 failed (the 60 new cases included)
- `scripts/test.sh --project analyzer --filter "FullyQualifiedName~RH720|FullyQualifiedName~UsingDirective|FullyQualifiedName~RH5114"`: 604 passed, 0 failed (the 54 new cases included)
- `scripts/test.sh --project architecture`: 368 passed, 0 failed
- `scripts/build.sh --configuration Debug`: 0 warnings, 0 errors
- By hand, beyond the tests: `scripts/format.sh` with `{   /** h */`, with a `/* h1 ... h2 */` over two lines behind `{` and a nested namespace on one line, and with a further `/* w */ using System.IO;` in the block; `scripts/apply-fix.sh RH7207` on the last one, LF and CRLF. The comment starts its line in each, without a blank line below the brace.

## Disputed tests or scope
_None._

## Architecture findings
_None._

## Follow-up candidates
_None._
