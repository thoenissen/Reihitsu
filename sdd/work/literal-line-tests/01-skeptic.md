Role: skeptic
Commit: 0b950d182ed0f2a29e6f8776e3c51d7a07c43780
Verdict: proceed narrower

My prompt carried no intended fix, suspected cause, or hoped-for verdict, so I had nothing to set aside.

## Premise

The behavior already holds. What remains is a test gap, and it is smaller than the issue says.

- **Reachability.** `FormattingTextAnalysisUtilities.GetNonFormattableLineIndices` (`src/Reihitsu.Core/FormattingTextAnalysisUtilities.cs:89`) is called from the syntax-tree actions of RH5023, RH6004, RH8301, RH8302, and RH8303. Each of these rules walks the text line by line and skips every line in the returned set. RH5204 calls `GetStringLineIndices` directly. So any user document that holds a multi-line UTF-8 or interpolated literal reaches the helper through these analyzers.
- **The decision does not depend on content.** `GetStringLineIndices` (line 62) switches on node type. For a `LiteralExpressionSyntax` of kind `StringLiteralExpression` or `Utf8StringLiteralExpression` (`IsTrackedStringLiteral`), and for an `InterpolatedStringExpressionSyntax`, it adds every line that the node's `Span` touches (`AddIntersectingLineIndices`). It never reads the text of a line. Whether a content line starts with `///`, holds only white space, or is empty therefore cannot change the helper's result. That only matters to the consumers, which read the lines.
- **Observed.** I compiled the fixture below with `scripts/compile-fixture.sh /tmp/skeptic-1330/fx`: `2 compiled, 0 with errors`. I then ran `scripts/apply-fix.sh --diagnostics-only <id> /tmp/skeptic-1330/fx` for RH8301, RH8302, RH8303, RH5023, and RH6004:
  - `Literals.cs` gave `no-diagnostic` under LF and CRLF for all five rules.
  - Positive controls: `Control.cs` gave RH8301 `(4,5)-(4,8)`, RH8303 `(4,5)-(4,8)`, RH5023 `(7,1)-(8,1)`, and RH6004 `(11,1)-(11,9)` and `(12,1)-(12,9)`, under LF and CRLF.
  - RH8302 control: `/tmp/skeptic-1330/fx2/Control2.cs` gave `(4,1)-(5,1)` under LF and CRLF.
  - This extends the lead's intake check to verbatim UTF-8 (`@"..."u8`), interpolated verbatim strings, and RH6004.

`/tmp/skeptic-1330/fx/Literals.cs` (line 10 is four spaces; line 11 is empty; the raw and interpolated literals have the same whitespace-only/empty pair at their indentation):

```csharp
using System;

internal class Sample
{
    public static void Test(int value)
    {
        ReadOnlySpan<byte> verbatimUtf8 = @"first
///no space
///  two spaces
    

    #if DEBUG
last"u8;
        ReadOnlySpan<byte> rawUtf8 = """
            first
            ///no space
            ///  two spaces
                

                #if DEBUG
            last
            """u8;
        var interpolatedRaw = $"""
            first {value}
            ///no space
            ///  two spaces
                

                #if DEBUG
            last
            """;
        var interpolatedVerbatim = $@"first {value}
///no space
///  two spaces
    

    #if DEBUG
last";
        Console.WriteLine(verbatimUtf8.Length + rawUtf8.Length + interpolatedRaw.Length + interpolatedVerbatim.Length);
    }
}
```

`/tmp/skeptic-1330/fx/Control.cs`:

```csharp
internal class Control
{
    public int A;
    ///<summary>B</summary>
    public int B;


    public int C;
    public static void M()
    {
        #if DEBUG
        #endif
    }
}
```

`/tmp/skeptic-1330/fx2/Control2.cs`:

```csharp
internal class Control2
{
    /// <summary>B</summary>

    public int B;
}
```

The fixtures have been deleted.

**Spec.** No spec has to change. SHARED-DIAG-003 already names "regular, verbatim, raw, or UTF-8" string literals and the text of interpolated strings, "even an empty" line included. RH5023-002, RH8301-002, and RH8302-002 exempt "a line inside a string literal", and RH5023-002 also lists interpolated strings. The behavior matches these requirements. Nothing looks wrong, and no requirement restates shared behavior in a way this run has to touch.

## Mechanism and candidates

_N/A._ This is not a bug.

The candidate set comes from the dispatch in `GetStringLineIndices`, crossed with the token kinds Roslyn gives each branch:

| Branch (defining type / kind) | Form | Multi-line possible |
|---|---|---|
| `LiteralExpressionSyntax` / `StringLiteralExpression` | `StringLiteralToken` regular; verbatim `@"`; `SingleLineRawStringLiteralToken`; `MultiLineRawStringLiteralToken` | verbatim, multi-line raw |
| `LiteralExpressionSyntax` / `Utf8StringLiteralExpression` | `Utf8StringLiteralToken` regular `"..."u8`; verbatim `@"..."u8`; `Utf8SingleLineRawStringLiteralToken`; `Utf8MultiLineRawStringLiteralToken` | verbatim u8, multi-line raw u8 |
| `InterpolatedStringExpressionSyntax` | `$"`, `$@"`/`@$"`, `$"""` single-line, `$"""`/`$$"""` multi-line | `$@"`, multi-line raw; `$"` only through line breaks inside a hole |

No interpolated UTF-8 form exists: `$"..."u8` is not C#. Character and numeric literals are single-line and are not tracked.

## Breaking inputs

Failure classes that can reach a tests-only change:

- **FC-033 / FC-017 (LF only).** The consumers' line mapping runs on `SourceText` lines, so CRLF has to be shown too. For the helper, a CRLF variant of a multi-line case is cheap.
- **FC-035.** The existing helper test computes its expected set with `GetIntersectingLineIndices`, a copy of the production `AddIntersectingLineIndices`, applied to each initializer's `FullSpan`. It cannot falsify the line mapping, only the branch selection. New assertions should state literal index sets.

None of the *Matrices for every change* applies: nothing removes a token, no gap is touched, and no new node type is handled. No defect was found, so I enumerated no defect class.

**Candidate inputs at helper level** (`GetStringLineIndices` / `GetNonFormattableLineIndices`; the axes are branch × multi-line):

| Cell | Existing pin |
|---|---|
| regular `"..."` | `FormattingTextAnalysisUtilitiesTests.GetStringLineIndicesReturnsLinesForAllSupportedStringVariants` |
| verbatim multi-line `@"` | same test |
| raw single-line / multi-line | same test |
| regular `"..."u8` (single-line; pins the `Utf8StringLiteralExpression` branch) | same test |
| **verbatim multi-line `@"..."u8`** | none found |
| **raw multi-line `"""..."""u8`** (the issue's named gap) | none found |
| raw single-line `"""..."""u8` | none found. Its branch is pinned by `"..."u8` and it is single-line, so it adds nothing. I would not cover it. |
| `$"`, `$@"` multi-line, `$"""` single-line, `$$"""` multi-line | same test |
| `$"""` multi-line with one `$` | helper: none. Rule level: RH5023 `VerifyBlankLinesInsideInterpolatedStringsAreNotReported`. It is the same branch and the same span mapping as the pinned `$$"""`. |
| `GetNonFormattableLineIndices` called directly with a literal | none found in `Reihitsu.Core.Test`. Its string part is `GetStringLineIndices`' result, unchanged (line 91). |

The two bold cells are the only cells where the `Utf8StringLiteralExpression` branch meets a multi-line span, and no test pins them. Every other cell is pinned or is a product of pinned axes.

**Candidate inputs at rule level** (content-sensitive; the axes are consumer × content). The rules do not tell literal kinds apart; they only consult the helper's set. So the content axis is pinned once a rule test shows a literal line being skipped:

| Consumer / content | Existing pin |
|---|---|
| RH8301 / `///` content line | `RH8301...Tests.VerifyRawStringsDoNotProduceDiagnostics` (raw) |
| RH5023 / empty and whitespace-only lines | `RH5023...Tests.VerifyRawStringsDoNotProduceDiagnostics`, `VerifyVerbatimStringsDoNotProduceDiagnostics`, `VerifyBlankLinesInsideInterpolatedStringsAreNotReported` (`$"""` and `$@"`), `VerifyEmptyLinesInsideRawStringAndBlockCommentAreNotReported` (+ CRLF variant) |
| RH8302 / `///` followed by blank content | `RH8302...Tests.VerifyRawStringContentDoesNotProduceDiagnostics` |
| RH6004 / `#` content line | `RH6004...Tests.VerifyRawStringContentDoesNotProduceDiagnostics`, `VerifyVerbatimStringContentAndNestedInactiveDirectivesDoNotProduceDiagnostics` |
| RH8303 / `///` content line | none found for a literal. The skip comes from the same set and the same `continue` pattern; I observed `no-diagnostic` above. |

## Surfaces

| Surface | Must change / must stay / not involved |
|---|---|
| `Reihitsu.Core` `FormattingTextAnalysisUtilities` | must stay (no production change) |
| `Reihitsu.Core.Test` `FormattingTextAnalysisUtilitiesTests` | must change: add the two uncovered UTF-8 multi-line cells |
| Analyzers RH5023, RH6004, RH8301, RH8302, RH8303, RH5204 | must stay |
| Analyzer tests | not involved (the content axis is already pinned; see above) |
| Code fixes, Fix All | not involved |
| Formatter | not involved (it does not call this helper) |
| Specs (`shared/diagnostics.md` SHARED-DIAG-003, RH5023/RH8301/RH8302) | must stay; new tests may carry `[Requirement("SHARED-DIAG-003")]` (Core tests already use the attribute) |
| Rule docs | not involved |

## Refuse option

Withholding a fix, leaving a construct as written, or declaring a shape unsupported do not apply: nothing is rewritten and nothing is refused.

The refuse option is **no change, and close the issue with `Refs #1330`**:
- The `Utf8StringLiteralExpression` branch is pinned (single-line `u8`), the multi-line span mapping is pinned for four forms, and the content axis is pinned at rule level.
- The issue's own inventory comment calls the remainder low value and says closing is acceptable.
- The issue is parked in Backlog.

The requested change costs no production lines. The narrow version costs one small Core test, or two more variables in the existing test. Multi-line UTF-8 literals are rare in real code.

**Simpler option, which I recommend:** add only the two uncovered cells (verbatim multi-line `@"..."u8` and multi-line raw `"""..."""u8`) at helper level, asserting a literal set of line indices, with a CRLF variant. This is cheap and closes the issue's named gap.

## Output questions

_None._ Nothing visible changes. The tests pin output that SHARED-DIAG-003 already demands.

## Internal choices

1. **Where the UTF-8 cells go.**
   - (a) Add `verbatimUtf8` and `rawUtf8` variables to `GetStringLineIndicesReturnsLinesForAllSupportedStringVariants`. This is smallest, but it inherits that test's derived expectation (FC-035).
   - (b) Write a new focused test that asserts literal index sets.
   - Recommend (b). The consequence is test structure only.
2. **Helper method under test.** The consumers call `GetNonFormattableLineIndices`, so asserting through it tests what they use. Its literal part is `GetStringLineIndices` unchanged, so either method pins the same decision. Recommend `GetNonFormattableLineIndices` with a source that holds no comment or directive, so the expected set is exactly the literal lines.

## Issue goals

- **"Cover a multi-line literal whose content lines start with `///` or contain only white space" at helper level: change.** The helper never reads line content (Premise), so the `///` and white-space framing adds nothing to a helper assertion. At rule level that content is already pinned (Breaking inputs). Keep the literal kinds and drop the content requirement as a goal. Fixture content may still include such lines. No visible output changes.
- **"Each literal kind above has a test": narrow.** Interpolated raw strings (multi-line `$$"""`, single-line `$"""`) and the UTF-8 branch (single-line `u8`) are already pinned by `GetStringLineIndicesReturnsLinesForAllSupportedStringVariants`. Only the multi-line UTF-8 forms (verbatim and raw) remain. No visible output changes.
- **"Where it is cheap, through one rule that uses it": drop.** Every consumer's content-skip is pinned for at least one literal kind, and the rules do not tell kinds apart. No visible output changes.
- **"The tests pass on `main` without production changes": keep.** The observed `no-diagnostic` results support it.
- **"If a line is treated as formattable, file it as a bug": moot.** None was found.

## Architecture findings

_None._

Note for the test implementer, not a finding of the run: the existing test helper `GetIntersectingLineIndices` in `FormattingTextAnalysisUtilitiesTests` duplicates the production `AddIntersectingLineIndices`, which is the FC-035 shape. This does not make it necessary to change that test.

## Follow-up candidates

_None new._

Lines inside an interpolation hole are exempted with the whole interpolated string, while SHARED-DIAG-003 calls a hole's expression code. This is already kept in the deferred register as `squad/deferred/blank-lines-inside-interpolation-hole.md`, and I add nothing to it.
