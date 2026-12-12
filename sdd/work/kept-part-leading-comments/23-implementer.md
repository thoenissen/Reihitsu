Role: implementer
Commit: the commit that contains this handover (parent f419610)
Verdict: tests pass

This round is the structural change that `00-lead.md` row 21 decides, in answer to the architecture finding in `22-implementer.md`. The prompt said to put the rule in one shared predicate, and that a newly offered fix for the row-17 class must be reported, not tested away. I followed both.

## Changes
| File | What changed | Requirement |
|---|---|---|
| `src/Reihitsu.Core/SyntaxIndentationUtilities.cs` | New `public static bool LinesAboveStayWithPart(SyntaxToken partFirstToken, SyntaxToken targetFirstToken, SourceText text)` states the rule once: the part's first token is not the target's first token, it has lines above it (`TryGetLinesAbove`), and their `///` markers line up. `MarkersLineUp` and its two marker readers moved here from `KeptLinesAbove` without change, and are now `private` | FMT-PIPE-037, SHARED-FIX-013 |
| `src/Reihitsu.Formatter/Pipeline/Core/Utilities/KeptLinesAbove.cs` | Removed `MarkersLineUp`, `GetMarkers`, `GetExteriorMarkers`, and the now-unused `using System;`. The class summary now points to the shared predicate | FMT-PIPE-037 |
| `src/Reihitsu.Formatter/Pipeline/Core/Utilities/KeptParts.cs` | `Mark` calls `LinesAboveStayWithPart(partTokens[0], targetFirstToken, text)` instead of its own three conditions. Summary updated (FC-031) | FMT-PIPE-037 |
| `src/Reihitsu.Analyzer.CodeFixes/Core/ConstructPartsCodeFixUtilities.cs` | The tab guard calls `LinesAboveStayWithPart(partFirstToken, constructFirstToken, text)` before `HoldsTabInFrontOfMovingLineAbove`, so it withholds only for lines the formatter keeps. Summary updated | SHARED-FIX-013 *Withholding* |

Why Core and not `KeptLinesAbove`: `KeptLinesAbove` is used by `KeptParts`, which the phases use, so `CodeFixFormatterAccessTests` bans it for the code-fix assembly (it is not named `…Utilities`). Core already holds `TryGetLinesAbove` and `HoldsTabInFrontOfMovingLineAbove`, and `SyntaxIndentationUtilities` is a named owner in FMT-INDENT, as `KeptLinesAbove` is in FMT-PIPE. No spec or index row changes. No new type.

Not inside the predicate: the later refusal of a part whose lines above would land left of the target's line (`KeptParts.FailedLinesAbove`, FMT-PIPE-037). It depends on the column the phases write, so the guard cannot read it before formatting without predicting it, and it stays the formatter's. For that class the guard still withholds a tab-bearing line, as it did before.

## Behavior change: row-17 class
A tab in front of a moving line above a part whose `///` markers do not line up was withheld before this round (row 17: "withholding is the safe refusal"). It is now offered. The formatter lays those lines out, just as it does without a tab, and the tab is replaced. This is now consistent with SHARED-FIX-013, whose clause applies "where the lines above the parts stay with them", and FMT-PIPE-037 says such lines do not stay. **No existing test asserts the withholding.** All tests pass, and I changed no test. Measured with `scripts/apply-fix.sh RH5404 /tmp/row17/in`, input (`⇥` = tab):

```csharp
class K { int _b;
⇥  /// <summary>
      /// x
    /// </summary>
    int _a; }
```

output, LF and CRLF, 1 iteration:

```csharp
class K
{
    int _b;
    /// <summary>
    /// x
    /// </summary>
    int _a;
}
```

The lead should decide whether the test implementer pins this, for example as `FixIsOfferedForATabInFrontOfALineAboveAMemberWhoseDocumentationCommentMarkersDoNotLineUp`, and whether the spec author adds an example to SHARED-FIX-013.

## Policy owners
`rg -n "TryGetLinesAbove|MarkersLineUp|LinesAboveStayWithPart" src --type cs`:
- `SyntaxIndentationUtilities.LinesAboveStayWithPart` is the owner. `MarkersLineUp` is private to it. `TryGetLinesAbove` is also used by `HoldsTabInFrontOfMovingLineAbove` to get the span of the lines it reads.
- The consumers are `KeptParts.Mark` and `ConstructPartsCodeFixUtilities.HoldsTabInFrontOfALineOfAPart`. No other copy exists.

## Production diff size
- This round: 4 files changed, 127 insertions(+), 109 deletions(-). About 95 of those lines are the moved marker readers.
- `git diff --shortstat origin/main...HEAD -- src` with this round: 23 files changed, 789 insertions(+), 232 deletions(-).
- One new public member in Core: `LinesAboveStayWithPart`. Core is no public API (row 18). No new type.

## Deleted special cases
_N/A._

## Tests run
All runs were in Debug.
- `scripts/format.sh` over the changed files: `Formatted 0 of 4 file(s).`
- Build: 0 warnings, 0 errors.
- Focused, every guard caller's classes: `--project analyzer --filter "FullyQualifiedName~Reihitsu.Analyzer.Test.Clarity.RH3005|FullyQualifiedName~Reihitsu.Analyzer.Test.Formatting.RH53|FullyQualifiedName~Reihitsu.Analyzer.Test.Formatting.RH54|FullyQualifiedName~Reihitsu.Analyzer.Test.Formatting.RH51"`: `Passed! - Failed: 0, Passed: 3619, Total: 3619`.
- `--project analyzer`: `Passed! - Failed: 0, Passed: 16174, Total: 16174`.
- `--project formatter`: `Passed! - Failed: 0, Passed: 9334, Total: 9334`.
- `--project core`: `Passed! - Failed: 0, Passed: 1007, Total: 1007`.
- `--project cli`: `Passed! - Failed: 0, Passed: 482, Skipped: 1, Total: 483`.
- `--project architecture`: `Passed! - Failed: 0, Passed: 295, Total: 295`.

## Disputed tests or scope
- The row-17 class is now offered and is unpinned. See *Behavior change*. The lead routes it.
- One new public member in Core (`LinesAboveStayWithPart`). It was needed because the code-fix assembly may not reach `KeptLinesAbove`.

## Architecture findings
_None._ Row 21's finding is resolved: the rule is stated once.

## Follow-up candidates
_None._
