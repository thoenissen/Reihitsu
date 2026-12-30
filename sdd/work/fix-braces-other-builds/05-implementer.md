Role: implementer
Commit: 58a05a5543ca711bb02ae2e4f371eca9efcde077
Verdict: test disputed

## Changes
| File | What changed | Requirement |
|---|---|---|
| `src/Reihitsu.Core/SyntaxTriviaUtilities.cs` | New `CouldBracesChangeAnotherBuild`, the owner of the shared decision (decision 5); `StartsConditionalGroup` and `EndsInContinuableStatement` moved here from the formatter | FMT-STRUCT-003, SHARED-BRACE-004 |
| `src/Reihitsu.Analyzer.CodeFixes/Base/StatementBracesCodeFixProviderBase.cs` | `TryCreateChanges` refuses where the owner says so | SHARED-BRACE-004 |
| `src/Reihitsu.Formatter/Pipeline/StructuralTransforms/Rewriter/ControlFlowBraceTransform.cs` | `CanWrap` calls the owner; its three private checks are gone. The `while (…) ;` condition stays here, because it concerns no fix | FMT-STRUCT-003 |
| `src/Reihitsu.Formatter/ReihitsuFormatter.cs`, `Utilities/ReihitsuFormatterHelpers.cs` | `StartsConditionalGroup` is read from Core | FMT-STRUCT-003 |

The formatter still passes `FormattingContext.IsRootFollowedByIfDirective` for a body that ends its root; the fixes pass `false`, because in a whole document a token always follows the body.

## Policy owners
`rg -n "TryStatementSyntax|IfDirectiveTriviaSyntax|IfStatementSyntax \{ Else: null" src` and `rg -n "StartsConditionalGroup|CouldBracesChangeAnotherBuild|ContainsConditionalCompilationBoundary" src`:

- Which body next to a conditional directive gets no braces, and which body ends in a statement that can be continued: `SyntaxTriviaUtilities` only.
- Whether an `#if` stands in front of a token: `SyntaxTriviaUtilities.StartsConditionalGroup` only.

## Production diff size
` 5 files changed, 76 insertions(+), 71 deletions(-)`. No new type; two new public members of `SyntaxTriviaUtilities`, one of them moved.

## Deleted special cases
_N/A._

## Tests run
All with `scripts/test.sh --configuration Debug`:

- Before the change, `--project analyzer --filter "FullyQualifiedName~RH5405|FullyQualifiedName~RH5406|FullyQualifiedName~RH5407|FullyQualifiedName~RH7107"`: 85 failed, 312 passed, 397 total, as handed over.
- After it, the same command: 2 failed, 395 passed, 397 total. Both failures are the disputed test, under LF and CRLF.
- `--project formatter --filter "FullyQualifiedName~EmbeddedStatement|FullyQualifiedName~DirectivePreservation|FullyQualifiedName~ControlFlowBrace|FullyQualifiedName~FollowedByIfDirective|TestCategory=FMT-STRUCT-001|TestCategory=FMT-STRUCT-003"`: 112 passed, 0 failed.
- `--project core --filter "FullyQualifiedName~SyntaxTriviaUtilities"`: 93 passed, 0 failed.
- `--project architecture`: 368 passed, 0 failed.

## Disputed tests or scope
- **Disputed test:** `RH5406BracesMustNotBeOmittedFromMultiLineChildStatementsConditionalDirectiveTests.FixIsOfferedInFrontOfTheElifAndTheEndIfDirectiveOfTheOwnGroup`. It was a green guard, so it was never seen to fail.
  - It asserts that the first body (`while (a) if (b) M(a, a);` in `#if !X … #elif Y … #endif`) gets the fix.
  - The second `#if !X` group of the same source stands directly behind that `#endif`, with no code between them. SHARED-BRACE-004: every body in front of its own group's later directive keeps the fix "unless a further `#if` stands behind that group's `#endif`, still in front of the next token". FMT-STRUCT-003: "an `#if` behind the `#endif` of such a group counts." The body ends in an `if` without `else`, so the fix has to be withheld.
  - `NoFixIsOfferedWhereAFurtherGroupStartsBehindTheOwnGroup` asserts the opposite for the same shape, so no code passes both without reading what the groups contain. The formatter, run on the disputed source, also leaves the first body unbraced and braces the second.
  - What the test means to show survives with a statement such as `M(a, b);` between the two groups, in the source and in the expected text. That variant was not run.
- **Scope, for information:** the two public members in `Reihitsu.Core`, which decision 5 asks for. `CouldBracesChangeAnotherBuild` has no direct Core test; the fix and formatter tests reach it from both callers.

## Architecture findings
_None._ The finding of `01-spec-author.md` is resolved by decision 5.

## Follow-up candidates
_None._
