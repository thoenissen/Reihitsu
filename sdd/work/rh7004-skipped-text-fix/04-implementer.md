Role: implementer
Commit: 332784f
Verdict: test disputed

## Changes
| File | What changed | Requirement |
|---|---|---|
| `src/Reihitsu.Analyzer.CodeFixes/Rules/Organization/RH7004UsingDeclarationsShouldNotBeUsedCodeFixProvider.cs` | `TryCreateChanges` refuses when `usingDeclaration.DescendantTrivia()` holds a `SkippedTokensTrivia`; its summary names the refusal | RH7004-009, SHARED-FIX-003 |

`DescendantTrivia()` does not descend into structured trivia, so a malformed `cref` and the words on a directive's line do not count. Registration and application both call `TryCreateChanges`, so Fix All follows.

## Policy owners
`rg -n "SkippedTokensTrivia|ContainsSkippedText" src`. What counts as skipped text is defined by FMT-UNSUP-027; the code that looks for it:

- `PrecheckPhase.FindSkippedText` (private, formatter): the same look at a whole node. Its public route, `FindUnsupportedSyntax`, also refuses every other unsupported shape.
- `HeaderElementGapUtilities.HoldsSkippedText`, `TargetAttributePlacementCodeFixProviderBase.HoldsSkippedText`, the RH3001 code fix (inline), `UsingDirectiveOrderingSafety` (inline), `ReihitsuCodeFixProviderBase.StandsNextToSkippedText`: a gap, a token, or one trivia list, none a whole node.
- `UsingDirectiveOrderingSafety` and `DocumentationCommentCodeFixUtilities`: `ContainsSkippedText`, which also counts a malformed `cref`, so it does not fit RH7004-009.
- `CommentBlockLines` reads the structure of the trivia for another purpose.

No owner answers for a whole node without more, so the check is one inline condition.

## Production diff size
1 file changed, 3 insertions(+). No new type.

## Deleted special cases
_N/A._

## Tests run
- `scripts/test.sh --configuration Debug --project analyzer --filter "FullyQualifiedName~RH7004UsingDeclarationsShouldNotBeUsed"`, before the change: failed 19, passed 214, the 19 the handover names. After it: failed 2, passed 231 (both disputed below).
- `scripts/test.sh --configuration Debug --project architecture`: passed 375.
- `scripts/format.sh --check` on the changed file: 0 of 1 need formatting.

## Disputed tests or scope
`FixAllCorrectsOnlyTheDeclarationBehindTheSkippedText` (LF and CRLF) in `RH7004UsingDeclarationsShouldNotBeUsedSkippedTextTests`. The expected text is right; the helper cannot verify it.

- **What the spec says:** RH7004-009, Fix All example: the first declaration holds the text and gets no fix, the second is corrected.
- **What the test does:** it calls `VerifyFixAllKeepsWithheldDiagnosticsWithEndOfLine` with `singleFixCount` 1. After the Roslyn verification, the helper applies the single fixes to the raw text through `ApplyCodeFixAsync`, which takes only the first fixable diagnostic in document order.
- **Why they disagree:** that first diagnostic is the one RH7004-009 withholds, so the helper throws `No code fix action was registered for the diagnostic.` (`AnalyzerTestsBase{TAnalyzer,TCodeFix}.cs`, line 293). To pass, the test would need a fix for the withheld declaration. The helper fits only sources whose first diagnostics in document order are the fixable ones, as in `FixAllCorrectsOnlyTheDeclarationInFrontOfTheOneWithTheSkippedText`, which passes.
- **What already holds:** the exception comes from line 293, behind the helper's `Verify` call, so the single and Fix All iterations of the Roslyn verifier gave the expected text. `scripts/apply-fix.sh RH7004` on the test's source also prints the expected change under LF and CRLF: only the second declaration is rewritten, and the run ends `no-fix-offered` for the first.

The scope did not grow.

## Architecture findings
_None._ The inline condition is a further place for the cleanup entry `squad/deferred/skipped-text-look-copies.md`.

## Follow-up candidates
_None._
