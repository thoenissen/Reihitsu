Role: implementer
Commit: 8000a8249b88
Verdict: test disputed

All 46 new tests pass. One existing test (two data rows) contradicts SHARED-FIX-021.

## Changes
| File | What changed | Requirement |
|---|---|---|
| `src/Reihitsu.Analyzer.CodeFixes/Base/ReihitsuCodeFixProviderBase.cs` | New `StandsNextToSkippedText` looks at the one trivia list that holds a trivia. `GetDiagnosticsOutsideKeptDirectiveLinesAsync` is now `GetDiagnosticsWithFixablePositionAsync` and also leaves out a diagnostic at such a position. Both the registration and `CreateFixAllProvider` already called it, so single fixes, the batch and document-order Fix All, and the Fix All that registers nothing follow from one place | SHARED-FIX-021 |
| `src/Reihitsu.Analyzer.CodeFixes/Rules/Organization/RH7303DoNotPlaceRegionsWithinElementsCodeFixProvider.cs` | `GetRemovableRegions` leaves out a pair when either directive stands next to such text, before the look that threw. The other regions of the document keep their fix (decision 6) | SHARED-FIX-021 |

The casing Fix All does not ask: its diagnostics stand on tokens. The class summary says so.

## Policy owners
`rg -n "HoldsSkippedText|SkippedTokensTrivia" src`:

- The fix-withholding decision by reported position: `ReihitsuCodeFixProviderBase.StandsNextToSkippedText`, the only owner.
- Looks for other gaps, unchanged: `HeaderElementGapUtilities`, `TargetAttributePlacementCodeFixProviderBase`, `UsingDirectiveOrderingSafety` (the cleanup `00-lead.md` lists), `RH3001NotOperatorShouldNotBeUsedCodeFixProvider`, `CommentBlockLines`, and the formatter's `PrecheckPhase.SkippedText`.

## Production diff size
2 files changed, 49 insertions(+), 21 deletions(-). No new type, no new public member.

## Deleted special cases
_N/A._

## Tests run
All with `--configuration Debug`.

- Before the change, `--project analyzer --filter "FullyQualifiedName~NextToSkippedTextTests"`: 39 failed, 7 passed, as handed over. After it: 46 passed.
- `--project analyzer`, 26 `FullyQualifiedName~` terms (the rules of the class, RH3202, RH7203, RH7207, RH5113, RH5119, RH5513, RH4101, RH4115, and the shared checks): 3808 passed, 2 failed, both rows of the disputed test.
- `--project analyzer`, `FullyQualifiedName~` `RH50`, `RH56`, `RH60`, `RH73`, `RH83`, `RH84`, `RH820`: 6909 passed.
- `--project architecture`: 375 passed.
- `--project cost`, run alone, `FullyQualifiedName~` `RH8401`, `RH5104`, `RH3201`, `RH8205`, `CommentOnChangedLine`, `RegionDirectivePlacement`: 47 passed.

## Disputed tests or scope
`RH3201DirectiveBehindCommentTests.DirectiveThatIsAnErrorAlreadyDoesNotDecideAboutTheFix` (`tests/Reihitsu.Analyzer.Test/Clarity/RH3201DirectiveBehindCommentTests.cs`, LF and CRLF, tagged RH3201-010).

- **Asserts:** the fixes of its two comments are `[true, false]`. Actual now: `[false, false]`.
- **Input at the first comment:**

  ```csharp
  a++; #pragma warning disable CS0618
  //
  #pragma warning disable CS0618
  a++;
  ```

- **Why they disagree:** the parser skips the first `#pragma ...`, which stands behind code (CS1040), and keeps it as `SkippedTokensTrivia` in the trailing trivia of the `;`. The reported `//` lies in that same list (checked by parsing the input). SHARED-FIX-021 then withholds the fix, whether or not there is an error, and applies in addition to every requirement that offers a fix.
- **RH3201-010** does not demand the fix either: its second paragraph permits withholding where a directive stands between the same two tokens.

The test implementer's search did not find it because no name or comment mentions the text. To keep its point (an existing directive error elsewhere does not decide), the erroneous directive can stand in the trivia of another token than the reported comment.

Scope: none beyond the named components.

## Architecture findings
_None_ beyond `01-skeptic.md`.

## Follow-up candidates
_None._
