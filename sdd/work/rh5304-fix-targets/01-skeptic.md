Role: skeptic
Commit: d161ee47552d5dab1e14a313e333eb6208ad814e
Verdict: proceed narrower (tests only; one goal of the issue changed, see *Issue goals*)

## Premise

- **The behavior holds and callers reach it.** The caller is the RH5304 code fix, single fix and Fix All. Sweep: `scripts/apply-fix.sh RH5304 <dir>` over 228 generated fixtures, LF and CRLF: `456 fixed, 0 no-fix-offered, 0 no-diagnostic, 0 not-converged, ... 0 invalid-result, 0 line-ending-drift`. All 228 inputs compile (`scripts/compile-fixture.sh`). LF and CRLF results are the same text.
- **The coverage gap is real, but not as the issue describes it.** `rg` over both RH5304 test classes (`tests/Reihitsu.Analyzer.Test/Formatting/` and `.../Formatter/Formatting/`):
  - Assignment statement: no fix test.
  - Expression body: one fix test, `FixLaysOutACommentAboveAnElementWithTheElements`, with a comment above an ordinary element and formatted surroundings.
  - Code around the assignment staying as written: only `VerifyFixLeavesTheOtherAssignmentsOfTheInitializerAsWritten`, which has a sibling `X=1` in a local declaration. No test covers an unformatted statement or expression body around the object creation, which RH5304-004 names.
- **The issue's reasoning is stale.** It says both providers choose their target with the same `TryGetFormatTarget` logic. That was true when the issue was filed (2026-10-26). At `8a264192`, RH5303 and RH5304 formatted the nearest `StatementSyntax or EqualsValueClauseSyntax or ArrowExpressionClauseSyntax`, so statement and expression body were separate branches. `4666dbbb` (thoenissen/Reihitsu#1760) removed that. Today RH5304 formats the reported assignment and RH5303 the object creation, and neither looks at what contains the creation. There are no "target kinds" left in the provider.
- **The file path in the issue is stale:** the test file is under `tests/`, not `src/`.

## Mechanism and candidates

_N/A._ No defect found. `TryGetFormatTarget` returns the first `AssignmentExpressionSyntax` ancestor whose parent is an `InitializerExpressionSyntax`. It has no dispatch on the container.

## Breaking inputs

None fails. What was run, each cell under LF and CRLF:

| Axis | Members run |
|---|---|
| Parent of the object creation | assignment statement (`a = `, `a.I = `, `a ??= `); local; field; property initializer; expression body of a property, an indexer, a method, and a local function; lambda body; `return`; `yield return`; argument; element of a collection initializer and of a collection expression; value in an object initializer; right side of `??`; switch arm; conditional branch; interpolation |
| Creation | `new C` and `new()` (not for local, `??`, and interpolation) |
| Assignment | split, wrapped braces, one-line complex elements; split before `=`, one-line braces; split, complex element behind `/* e */`; split, complex element behind the last line of a two-line comment; split, comment on the line above the complex element; not split, complex element measured from its comment (RH5304-002) |
| Nesting | a reported assignment inside a reported one; inside a clean one |

- The interpolation and nesting rows were single fixtures with one-line complex elements, not the full product.
- An attribute argument is not a reachable cell: the input does not compile (CS0182).
- Results compared with `scripts/format.sh` on the same inputs: 192 of 228 are the same text. The other 36 are the method, local-function, and switch-arm rows, where the formatter also turns the expression-bodied method or local function into a block body. The fix correctly does not (SHARED-FIX-006). Formatting those 36 fix results gives the formatter's text.
- A second formatter pass over all 228 changed nothing.

Failure classes that matter for the tests:

- **FC-017 (assertion weaker than the guarantee).** `VerifyCodeFixMatchesFormatter` compares the fix with formatting the whole document, so its surroundings must already be formatted. It then cannot tell a fix of the assignment from a fix of the whole statement or expression body. Evidence: RH5303's `...InAssignmentStatementIs...` and `...InExpressionBodyIs...` tests stand in the test file both at `8a264192` (wide target) and at `4666dbbb` (narrow target).
- **FC-030 (a fix formats more than its node).** This is the regression a container-specific test can catch, and only with unformatted surroundings.
- **Expression-bodied method fixtures.** Whole-document equality fails there for the reason above. A formatter comparison needs an expression-bodied **property**.

Not enumerated: the matrices *Trivia in a gap* and *Both sides of a removed token*. The run changes no production code, and the gaps inside the assignment do not depend on its container.

### Inputs to cover

**1. Assignment statement, surroundings unformatted.** Existing test: none found.

```csharp
using System.Collections.Generic;

class C
{
    Dictionary<int, int> D { get; } = new Dictionary<int, int>();

    int X { get; set; }

    void M(C a)
    {
        a=new C
          {
              X=1,
              D =
              {
                  /* e */ {
                      1,
                      2
                  }
              }
          };
    }
}
```

Observed from `scripts/apply-fix.sh RH5304`, `fixed (1 action(s), 1 iteration(s))` under LF and CRLF. Only the assignment changes:

```csharp
        a=new C
          {
              X=1,
              D = {
                      /* e */ {
                                  1,
                                  2
                              }
                  }
          };
```

**2. Expression body, surroundings unformatted.** Existing test: none found. Same class, with this member instead of `M`:

```csharp
    C P=>new C
         {
             X=1,
             D =
             {
                 /* e */ {
                     1,
                     2
                 }
             }
         };
```

Observed, `fixed (1 action(s), 1 iteration(s))` under LF and CRLF:

```csharp
    C P=>new C
         {
             X=1,
             D = {
                     /* e */ {
                                 1,
                                 2
                             }
                 }
         };
```

The formatter would write `a = new C`, `C P => new C`, and `X = 1` in these files. Both results follow from RH5304-004 (first token keeps its column, elements one level inside the brace, container as written) and SHARED-INIT-002 (complex element measured from its brace).

**Optional, only if the lead keeps the formatter comparison** (*Internal choices*). Formatted surroundings, comment of two lines. In both, the fix result was the same text as the `scripts/format.sh` output:

```csharp
    void M(C a)
    {
        a = new C
            {
                D =
                {
                    /* a
                       b */ {
                        1,
                        2
                    }
                }
            };
    }
```

```csharp
    C P => new C
           {
               D =
               {
                   /* a
                      b */ {
                       1,
                       2
                   }
               }
           };
```

The line `b */` keeps its column in the result while `/* a` moves. That is FMT-INDENT-007, not a defect.

Already pinned, no new test:

- layout behind a one-line or two-line comment in a local declaration: `VerifyComplexElementAlignedToTheLeadingCommentIsDetectedAndFixed`, `VerifyComplexElementBehindTheLastLineOfAMultiLineCommentIsDetectedAndFixedAsTheFormatterLaysItOut`;
- comment above the complex element: `VerifyComplexElementBelowAMultiLineCommentThatEndsAboveItsBraceIsFixed`;
- Fix All: `GetFixAllScenario`, `VerifyFixAllLaysOutAssignmentsOfTwoCreationsBehindTheLastLineOfAMultiLineComment`.

## Surfaces

| Surface | Must change / must stay / not involved |
|---|---|
| RH5304 analyzer test class (`tests/Reihitsu.Analyzer.Test/Formatting/`) | Must change: new tests |
| Analyzer, code fix, Fix All | Must stay |
| Formatter phases, `Reihitsu.Core` | Not involved |
| Specs | Must stay: RH5304-004 already names statement and expression body |
| Rule page | Not involved |

## Refuse option

- **Write no test** and report the issue as overtaken by thoenissen/Reihitsu#1760. Cost: none. It leaves the RH5304-004 clause about the statement and the expression body without a test. Not recommended: the gap is real, and two tests of the usual size close it with no production change.
- Withholding the fix or declaring a shape unsupported: not applicable, no input fails.

## Output questions

_None._ RH5304-004 decides every output above.

## Internal choices

1. **Two tests or four.** (a) Inputs 1 and 2 only, with exact expected text through `VerifyCodeFixWithEndOfLine`, LF and CRLF. (b) Additionally the two optional inputs through `VerifyCodeFixMatchesFormatter`, for parity with RH5303. Recommendation: (a). The tests of (b) would pass whichever container the fix formatted, and the layout behind a two-line comment is already pinned.
2. **More containers** (argument, `return`, lambda). Recommendation: no. The provider has no branch for them and the sweep found no difference.

## Issue goals

- **"Assert that the fix output equals the formatter's output": change** to exact expected text, with the code around the assignment unformatted and kept. Whole-document equality holds only where the surroundings are already formatted, and there it does not test the target. No visible output changes.
- **"Both target kinds are covered": keep**, read as the two containers RH5304-004 names, not as provider branches.
- **"Including a complex element behind a comment that leads its line": keep.** It is in both inputs.
- The issue's purpose is met with these changes, so `Closes` is appropriate.

## Architecture findings

_None._

## Follow-up candidates

_None._
