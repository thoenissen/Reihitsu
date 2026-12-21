Role: skeptic
Commit: 0a4a25d
Verdict: proceed

The behavior the diff states is what the code does, for every input tried. Two wording points of SHARED-FIX-008 are wrong or too wide and should be corrected before the tests (*Internal choices* 1 and 2). No visible output is in question.

## Premise

Real as a spec gap, not as a defect. `LineEndingUtilities` decides the behavior: the detection and the normalization read only end-of-line trivia and documentation newline tokens, so disabled text is neither counted nor rewritten; `HoldsOtherLineBreak` reads the lines of the text, so it does count a break inside disabled text. The issue's own case is reached through the RH4106 fix, the spec's through RH5403 and RH5406.

How it was run: `scripts/apply-fix.sh <rule> <dir>` in a throwaway worktree of the commit above, since removed, with two edits to `Reihitsu.Tooling` only: the `[LF]` arm runs the fixture as written, the `[CRLF]` arm runs it with LF and CRLF exchanged, and the runner prints the final text. Results below hold in both arms. Fixtures that got a fix compile (`scripts/compile-fixture.sh`).

- RH5403 and RH5406 results of the spec examples equal the spec's second blocks byte for byte; RH5406 with the one foreign break is reported and `no-fix-offered`.
- RH4106 on the `#if NEVER` / `return 0;` example: fixed, the break behind `return 0;` stays.

## Mechanism and candidates

_N/A_ (no bug).

The list "a literal, the text of a comment other than a documentation comment, disabled text" is complete: these are the token and trivia texts that can hold a line break and that `GetLineBreakTrivia` and `GetLineBreakTokens` do not return. It is not an open-ended list of found shapes.

## Breaking inputs

None breaks the requirement. Classes that reach it: FC-017 and FC-033 (a harness that writes one line ending into the whole fixture, as `VerifyCodeFixWithEndOfLine` does, hides every case below), FC-020, FC-003.

Notation: `¶` ends a line with the foreign line ending; every other line has the document's own. Run each in both directions.

| Input | Observed | Existing test |
|---|---|---|
| RH5403 spec example (disabled text above a part of the statement) | disabled lines keep theirs, the breaks behind `#endif` and `M(a, b);` get the document's | none found; `FixKeepsTheColumnsOfDirectivesInColumnZeroAndOfDisabledTextInsideAStatementThatMoves` uses one line ending |
| RH5406 spec example, with and without the foreign break | withheld / offered | none found for disabled text; `NoFixIsOfferedForALineFeedInsideAVerbatimStringOfTheBodyInACarriageReturnLineFeedDocument` is the literal's counterpart |
| RH4106, `return 0;¶` in an excluded branch | fixed, break kept | none found; `FixLeavesAnExcludedBranchThatDoesNotNameTheFieldUnchanged` uses one line ending |
| Detection: `if (a) { M(a); }` (RH5403) in front of `#if NEVER`, 20 lines `M(a);¶`, `#endif` | the code keeps the document's line ending although the foreign one outnumbers it; 20 breaks kept | none found: `LineEndingUtilitiesTests` holds no disabled text |
| Nested directives (block 1) | the five disabled lines, the empty one included, keep theirs; every directive line, also those between two pieces of disabled text, gets the document's | none found |
| RH7107, balanced pair in the crossed accessor (block 2), with and without the foreign break | withheld / offered | none found; `NoCodeFixWhenTheCrossedAccessorHoldsALineBreakOtherThanTheDocumentsLineEnding` holds no disabled text |

Block 1 (RH5403, compiles):

```csharp
class C
{
    void M(bool a, bool b)
    {
        if (a) { M(b, a); }
        else
        {
#if NEVER
#region R¶
            // c¶
¶
            M(a, a);¶
#pragma warning disable CS0618¶
#if X¶
            M(b, b);¶
#else¶
            M(a, a);¶
#endif¶
#endregion¶
#endif
            M(a, b);
        }
    }
}
```

Block 2 (RH7107, compiles; `¶` absent in the offered arm):

```csharp
class C
{
    private int _a;

    int P
    {
        set
        {
#if NEVER
            _a = 1;¶
#endif
            _a = value;
        }
        get
        {
            return _a;
        }
    }
}
```

Besides the brace fixes (RH5405, RH5406, RH5407, one shared base), the accessor moves (RH7107, RH7108, one shared helper) are the only fixes of the second paragraph where a foreign break inside disabled text decides the outcome; one test per group is enough. The others are withheld for the conditional directive anyway, also with one line ending, so a test on them would pin nothing about SHARED-FIX-008: member moves (SHARED-ORDER-008), RH7004 (observed: `no-fix-offered` in both cases), RH7309 (RH7309-005), and RH3004 (its directive check).

Tried and holding, no test asked for: an `#elif` branch with a `///` comment and an unclosed `/*` in the disabled text; disabled text inside a multi-line argument list that RH5403 moves; RH3202, RH5303, RH5302, RH5201, RH5404, RH5601, RH5405, and RH5604 with disabled text that holds an empty line.

## Surfaces

| Surface | Must change / must stay / not involved |
|---|---|
| Spec SHARED-FIX-008 | must change (two wordings, below) |
| Tests | must change (the table above) |
| Analyzer, code fix, Fix All, `Reihitsu.Core` | must stay |
| Formatter phase, FMT-PIPE-007, FMT-EOL | must stay |
| Rule pages | not involved |

## Refuse option

Not applicable: nothing is built. The simpler option, naming disabled text in the two lists only, without the two sentences on which break belongs to which line, would leave the nested-directive case undecided; keep them.

## Output questions

_None._

## Internal choices

1. **`Why:` states something false.** "Disabled text is code of another build that the fix does not read" contradicts SHARED-FIX-003 (fifth condition) and SHARED-FIX-009, which describe fixes that read excluded text, and the code: `ExcludedCodeUtilities.HasExcludedCodeOccurrenceAsync` reads it for the casing renames, RH4106 among them, the very fix the example cites. Recommendation: "Disabled text is code of another build, which the fix does not work out (SHARED-FIX-009): a line break in it can lie inside a string literal there, ..." No visible effect.
2. **The sentence on a directive's line break has no scope.** "it is a line break of the code, so it counts and gets the detected line ending like any other" reads as if every directive line were normalized. It is only in the code the fix changes: RH4106 on a document with `#if NEVER¶` and `#endif¶` leaves both foreign breaks, and so does RH3202 for a group above the reported method and RH5405 for a group behind the body. Recommendation: "... it counts, and in the code the fix changes it gets the detected line ending, like any other." No visible effect.
3. **Main example RH5403 with RH4106 as a sentence** (lead's decision 1): agreed; the RH4106 case is outside the changed code, so it alone would not decide the requirement.
4. **SHARED-BRACE-003, RH7004, RH7309 left as they are** (decision 3): agreed; "holds a line break other than" already covers disabled text, and the code matches.
5. **A line that starts with a directive inside a string of an excluded branch** (`M(@"x¶`, `#pragma y¶`, `z", b);` under `#if NEVER`): Roslyn reads it as a directive, so its break is normalized while the string's other breaks stay, observed with RH5403. The diff gives this output, FMT-EOL-002 does the same, and SHARED-FIX-012 records a string that only an excluded branch opens as a decided gap whose fixes stay offered. A line such as `# y` there does not compile (CS1024). Recommendation: no change and no test.

## Issue goals

Item 12 is the only open one. Of "Done when", "the three texts are in the specs" is satisfied for items 8 (RH5111-005) and 10 (SHARED-FIX-007) already; nothing to do for them. "A characterization test is added" is needed, since no test was found that mixes line endings around disabled text in a fix. The issue's lane "docs/spec" is outdated by that test, as the lead decided. None changes visible output.

## Architecture findings

_None._

## Follow-up candidates

_None._
