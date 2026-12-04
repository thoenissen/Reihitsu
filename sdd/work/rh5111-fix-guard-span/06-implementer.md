Role: implementer
Commit: (this commit; see `git log -1 -- sdd/work/rh5111-fix-guard-span/06-implementer.md`)
Verdict: test disputed

The prompt carried no intended fix, suspected cause, or hoped-for verdict. On 85ee664 the RH5111 filter ran 254 tests: 45 failed and 209 passed, as 05-test-implementer.md says. With the change, 250 pass. The other 4 are two tests, each under LF and CRLF, and I dispute them below.

## Changes
| File | What changed | Requirement |
|---|---|---|
| `src/Reihitsu.Analyzer.CodeFixes/Rules/Layout/RH5111AssignmentsMustHaveProperLineBreaksCodeFixProvider.cs` | `ContainsJoinBlockingTrivia` no longer inspects the whole formatting node. It now inspects only the gap in front of the `=`: the trailing trivia of `equalsToken.GetPreviousToken()` and the leading trivia of the `=`. It uses the shared `SyntaxTriviaUtilities.ContainsUnjoinableTrivia`, which covers comments, documentation comments, directives, and disabled text. A new private `GetEqualsToken` returns the `=`, or the operator token, for each of the five construct kinds. The gap behind the `=` and every other position are left to `FindUnsupportedSyntax` on the context node, which is unchanged. The XML summary is rewritten for the new scope (FC-031). | RH5111-005 |

## Policy owners
- `rg "ContainsUnjoinableTrivia|IsDirectiveOrDisabledTextTrivia|HoldsCommentOrDirective|DisabledTextTrivia" src --glob '*.cs'`
  - The owner of "comment, directive, or excluded code blocks a join over a trivia list" is `SyntaxTriviaUtilities.ContainsUnjoinableTrivia` in Reihitsu.Core, which the formatter's join guard `LineBreakTriviaUtilities` uses. The fix now reuses it.
  - Private copies of the same predicate already exist in `ModifierOrderingUtilities.HoldsCommentOrDirective` and `ModifierOrderingCodeFixProviderBase`. They are outside this run, and I did not change them.
  - My first draft had its own private copy. I removed it before committing.
- `rg "GetPreviousToken|EqualsToken" src/Reihitsu.Analyzer/Rules/Layout/RH5111*.cs`
  - The analyzer picks the same `=` per kind (`OperatorToken`, `Initializer.EqualsToken`, `Default.EqualsToken`, `EqualsValue.EqualsToken`).
  - The analyzer's `CheckAssignment` takes the token as a parameter and does not expose a selector, so the fix maps the same tokens with a five-arm switch.

## Production diff size
`git diff --shortstat origin/main...HEAD -- src`: 1 file changed, 31 insertions(+), 8 deletions(-). No new type and no new public member.

## Deleted special cases
_N/A._ No shape is declared unsupported (answer 3A).

## Tests run
- `scripts/test.sh --configuration Debug --project analyzer --filter "FullyQualifiedName~RH5111"`: Failed 4, Passed 250, Total 254. The 4 are the disputed tests below.
- `scripts/test.sh --configuration Debug --project analyzer`: Failed 4, Passed 13542, Total 13546. The same 4 tests.
- `scripts/test.sh --configuration Debug --project architecture`: Passed 282.

## Disputed tests or scope

The two tests below expect the first token of the declarator to be re-indented. RH5111-004 and FMT-PIPE-017/018 require that token to keep its column. The input aligns `i` with `int` (column 13) and `s` with `var` (column 15). The expected output moves them to column 12, which is the `format.sh` whole-document layout. 05-test-implementer.md says it took these expected values from `format.sh`.

- `RH5111AssignmentsMustHaveProperLineBreaksFixGuardTests.VerifyPragmaInFrontOfTheDeclaratorOfAForStatementDoesNotWithholdTheFix` (LF, CRLF)
  - Asserts: `for (int⏎#pragma …⏎            i = 0; …`, with `i` at column 12. The input has `i` at column 13.
  - The fix gives: `             i = 0; i < 1; i++)`. `i` stays at column 13, and the `=` and the value are joined.
- `RH5111AssignmentsMustHaveProperLineBreaksFixGuardTests.VerifyPragmaInFrontOfTheDeclaratorOfAUsingStatementDoesNotWithholdTheFix` (LF, CRLF)
  - Asserts: `s = new System.IO.MemoryStream())`, with `s` at column 12. The input has `s` at column 15.
  - The fix gives: `s` stays at column 15, with `= new System.IO.MemoryStream())` joined.
- **What the spec says.**
  - RH5111-004, second paragraph: "For an enum member, a parameter, or a variable declarator, the fix MUST keep the construct's first token on its line and in its column in the document … This holds for a construct that starts a later line of … its declaration, also where formatting the document would put it in another column."
  - FMT-PIPE-017/018: the target's first token keeps its column.
  - SHARED-FIX-006 (*Formatting*, *Leading trivia*): the whitespace in front of the formatted node's first token stays as it is.
- **Why they disagree.** The declarator is the formatting node, and `i` and `s` are its first tokens. `FormatNodeInDocumentWithContextAsync` writes the leading trivia back unchanged, as its spec requires. Only re-indentation separates the fix's output from the expected text. The join itself, which is what RH5111-005 concerns, is correct.
- **Suggested repair (test implementer's call).** Either keep the input columns in the expected output, or move the input's declarator to column 12 so that the two layouts agree. The sibling tests `VerifyPragmaBetweenTypeAndNameOfALocalDeclarationDoesNotWithholdTheFix` and `VerifyPragmaInFrontOfASecondDeclaratorDoesNotWithholdTheFix` already use the second approach and pass.

## Architecture findings
_None._

## Follow-up candidates
_None._
