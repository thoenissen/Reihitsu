Role: implementer
Commit: (this commit; see `git log`)
Verdict: tests pass

I worked from `00-lead.md` (*Maintainer answers*, *Decisions taken*), the handovers 02, 04, and 05, the change doc `sdd/changes/2026-12/rh5113-fix-guards.md`, and `sdd/specs/analyzer/RH5113.md`. My prompt carried no intended fix, suspected cause, or hoped-for verdict.

On the unchanged production code the focused run failed 26 of 78 cases, as `05-test-implementer.md` states.

## Changes
| File | What changed | Requirement |
|---|---|---|
| `src/Reihitsu.Analyzer.CodeFixes/Rules/Layout/RH5113DeclarationSemicolonMustStayOnDeclarationLineCodeFixProvider.cs` | Dropped the `ReihitsuFormatter.FindUnsupportedSyntax(declarationNode)` condition and its comment, the `FormatsThroughFormatter => true` override and its remarks, and the now unused `using Reihitsu.Formatter;`. `CanApplyCodeFix` now takes the declaration and withholds the fix when `SyntaxNodeUtilities.InteriorContainsSyntaxError(declarationNode)` holds. Its summary describes the new guards (FC-031). The `GapContainsComment` check stays (lead decision 4). | RH5113-005, RH5113-006; RH5113-004 retired |
| `src/Reihitsu.Core/SyntaxNodeUtilities.cs` | New `public static bool InteriorContainsSyntaxError(SyntaxNode node)`: `node.ContainsDiagnostics` and, on the node with its leading and trailing trivia stripped, any diagnostic of severity `Error`. | RH5113-006, SHARED-ATTR-025 (lead decision 3: one shared owner) |
| `src/Reihitsu.Analyzer.CodeFixes/Base/TargetAttributeListShapeCodeFixProviderBase.cs` | Deleted the private `HoldsSyntaxError(AttributeListSyntax)`. The split-fix guard calls the shared predicate. | SHARED-ATTR-025 |

## Policy owners
`rg -n "ContainsDiagnostics|GetDiagnostics\(\)|HasSyntaxErrors|HoldsSyntaxError|InteriorContainsSyntaxError" src --glob '*.cs'`

- Node-scoped "holds a syntax error between its first and last token": `SyntaxNodeUtilities.InteriorContainsSyntaxError`, the only owner now. Its callers are RH5113 and `TargetAttributeListShapeCodeFixProviderBase`; the private copy there is gone.
- Tree-wide check (a different policy, SHARED-FIX-011 / FMT-PIPE-005): `ReihitsuFormatterHelpers.HasSyntaxErrors`, cached by `ReihitsuCodeFixProviderBase.HasSyntaxErrors`. Unchanged. `FixtureRunner.HasSyntaxErrors` is tooling.
- Gap-scoped checks (diagnostics that intersect a gap): RH3001, RH5011, RH5103, RH5114. These are different decisions over a gap rather than a node, so I did not touch them.
- `StringInterpolationUtilities` (`replacementNode.ContainsDiagnostics`) checks a rewrite result, not input. Unrelated.

## Production diff size
`git diff --shortstat origin/main...HEAD -- src`: 3 files changed, 35 insertions(+), 33 deletions(-). No new type. There is one new public member, in `Reihitsu.Core` (see below).

## Deleted special cases
_N/A._ The run declares no shape unsupported; it deletes a refusal.

## Tests run
- `scripts/test.sh --configuration Debug --project analyzer --filter "FullyQualifiedName~RH5113DeclarationSemicolonMustStayOnDeclarationLineAnalyzerTests"` before the change: `Failed!  - Failed: 26, Passed: 52, Total: 78`
- the same command after the change: `Passed!  - Failed: 0, Passed: 78, Total: 78`
- `scripts/test.sh --configuration Debug --project analyzer`: `Passed!  - Failed: 0, Passed: 14939, Total: 14939`
- `scripts/test.sh --configuration Debug --project core`: `Passed!  - Failed: 0, Passed: 1006, Total: 1006`
- `scripts/test.sh --configuration Debug --project architecture`: `Passed!  - Failed: 0, Passed: 282, Total: 282`
- `scripts/build.sh` (Release): 0 warnings, 0 errors

## Disputed tests or scope
- **New public member in `Reihitsu.Core`.** Sharing the predicate (lead decision 3) adds `SyntaxNodeUtilities.InteriorContainsSyntaxError`. I put it next to `InteriorContainsCommentOrDirective`, its trivia-scoped counterpart. No Core unit test covers it directly; the RH5113 and SHARED-ATTR-025 analyzer tests pin it through both callers.
- **Error-only now applies to the attribute split fix too.** The old private `HoldsSyntaxError` tested `ContainsDiagnostics`, which counts parser warnings. The shared predicate counts only errors (lead decision 2). For the split fix, the visible difference is limited:
  - A warning from a comment inside the list cannot surface, because SHARED-ATTR-019 (`InteriorContainsCommentOrDirective`) already withholds such a list.
  - The one difference I see is a lexer warning on a token inside the list, such as CS0078 for `[A(1l), B]`. The split fix was withheld there and is now offered.
  - SHARED-ATTR-025 states the condition as "a syntax error" the parser reports, so the new behavior fits its wording better than the old.
  - The full analyzer suite passes, so no test pinned the old behavior. No test pins the new one for the attribute fix either.
  - The lead decides whether this needs a test or a spec note.

## Architecture findings
_None._

## Follow-up candidates
_None._
