Role: implementer
Commit: bf272b8
Verdict: tests pass

## Changes
| File | What changed | Requirement |
|---|---|---|
| `src/Reihitsu.Analyzer.CodeFixes/Rules/Clarity/RH3103UseShorthandForNullableTypesCodeFixProvider.cs` | The directive check and the comment check of `CanApplyCodeFix` and `ContainsUnsupportedComment` read only the trivia inside the replaced name (new private `GetTriviaInsideName`) | RH3103-004, RH3103-005, SHARED-FIX-006 |
| the same file | A parsed documentation comment that documents nothing, in front of the name, withholds the fix (new private `IsParsedDocumentationOfNothing`); in the documentation mode `None` it does not | RH3103-005, SHARED-COMMENT-001 |

What the fix writes is unchanged. The summaries of both changed methods describe the new code.

## Policy owners
- "Documents nothing": `rg -n "IsDocumentationOfNothing" src` finds one owner, `DocumentingCommentUtilities.IsDocumentationOfNothing` in `Reihitsu.Core`; reused. It gives its verdict in every documentation mode, so the provider asks `SyntaxTriviaUtilities.IsDocumentationCommentTrivia` first.
- Comment, directive, and disabled-text kinds: `SyntaxTriviaUtilities.IsCommentTrivia` and `IsDirectiveOrDisabledTextTrivia`, reused.

## Production diff size
 1 file changed, 40 insertions(+), 15 deletions(-). No new type and no new public member.

## Deleted special cases
_N/A._

## Tests run
- Before the change, `scripts/test.sh --configuration Debug --project analyzer --filter "FullyQualifiedName~RH3103"`: Failed 79, Passed 150, Total 229, the counts the test implementer's handover states.
- After the change, the same command: Failed 0, Passed 229, Total 229.
- `scripts/test.sh --configuration Debug --project architecture`: Failed 0, Passed 375, Total 375.
- `scripts/apply-fix.sh RH3103` on a fixture outside the repository, LF and CRLF, with parents the tests do not cover and a comment line above each type (method return type, parameter behind `ref`, cast, `foreach` variable, `default`): all fixed, every comment line as written.

## Disputed tests or scope
Adjacent-fix candidate, not changed, and no test covers it: a `/* */` comment that starts the line of the `<`, inside an interpolated string that spans lines:

```csharp
{F(() => {
    Nullable
    /* c */ <int> a = 1; return a.Value; })}
```

The fix is offered and writes `/* c */ int? a` (run with `scripts/apply-fix.sh`, after the change only). RH3103-005 withholds the fix for a comment outside the angle brackets. `ContainsUnsupportedComment` compares with the type argument list's `FullSpan`, which includes the leading trivia of the `<`; the code before this change made the same comparison, so by reading, the behavior is older than this run. Size: `FullSpan` to `Span` in one line, plus a test. The comment is kept and the result compiles; no corpus hit in `src/` (`thoenissen/Scruffy` not searched).

## Architecture findings
_None._

## Follow-up candidates
_None._ The find above is listed as an adjacent-fix candidate.
