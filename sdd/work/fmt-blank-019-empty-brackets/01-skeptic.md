Role: skeptic
Commit: d0d702eae145be4c348705fb8dd653394414b330
Verdict: proceed narrower

One test for the collection expression, and no spec or production change. The lead's intake check was verified as a claim; it holds.

## Premise

- **The reported contradiction is stale.** FMT-BLANK-019 (`sdd/specs/formatter/blank-lines.md`) says a blank line behind the opening bracket is kept "unless it is also directly before the closing one, as in a construct with no element such as `P(⏎⏎)` or `[⏎⏎]`, where it is removed". The issue was created 2026-11-16; the change doc that treats the clause with no element (`sdd/changes/2026-11/positional-pattern-close-blank.md`) records a decision of 2026-11-22. The clone is grafted at 74577ea, so `git log` cannot show the commit that added the sentence.
- **The behavior holds and is reachable** through the CLI and whole-document formatting. `scripts/compile-fixture.sh` compiles this input:

```csharp
class C
{
    int[] F = [

    ];

    bool M(int[] arr)
    {
        return arr is [

        ];
    }
}
```

`scripts/format.sh <dir>` writes the following, and a second run formats 0 files:

```csharp
class C
{
    int[] F = [
              ];

    bool M(int[] arr)
    {
        return arr is [
                      ];
    }
}
```

- **The test gap is real for one construct only.** A multi-line `rg` for `[`, blank lines, `]` over `tests/`, and one for the escaped `[\n\n` form, find a single test of brackets with no element and no comment: `SpecExampleRemovesBlankLineInConstructWithNoElement`, tagged FMT-BLANK-019, which covers the list pattern. It passes. No test covers the collection expression.

## Mechanism and candidates

_N/A_ — no bug. The code that decides the cell, for the test implementer:

- `BraceBlankLinePolicy.IsClosingTokenOfPatternOrCollectionExpression`: `CloseBracketToken` whose parent is `CollectionExpressionSyntax` or `ListPatternSyntax`. The two kinds are separate members of that check, so the list-pattern test does not pin the collection expression.
- `BlankLineTokenCleanupRewriter.RemoveBlankLinesDirectlyBeforeToken`: the run is collapsed unless a non-region directive or disabled text stands in the gap, or the previous token opens content and the gap holds a comment. The tests with an element never have an opening token in front of the `]`, so they do not reach the second condition; the empty cell does.

## Breaking inputs

None fails. No matrix of `failure-classes.md` applies, because no code changes. FC-010, FC-016, FC-027, and FC-017 are the classes that reach the test. All rows were run with `scripts/format.sh` twice; the second pass changed nothing, and LF and CRLF copies gave the same text.

| Input | Output | Pinned by |
|---|---|---|
| Collection expression `[⏎⏎]`, one blank line | removed | none found — **to cover** |
| List pattern `[⏎⏎]` | removed | `SpecExampleRemovesBlankLineInConstructWithNoElement` |
| Collection expression with two blank lines | removed | none found; the same collapse call as one blank line, optional |
| Other contexts: local, argument, nested element, expression body converted to a block; pattern behind `not`, nested, with a designation, in a `case` label, in a switch arm | removed | none found; the check reads only the token and its parent, so no test is needed |
| `[ // trailing⏎⏎]`, both constructs | removed | none found; outside the issue (a comment), optional |
| `[⏎⏎#pragma …⏎⏎]` and `[⏎⏎#if FOO … #endif⏎⏎]`, collection expression | blank line above the directive kept, the one below removed (FMT-BLANK-009) | with an element: `RemovesOnlyBlankLineBelowDirectiveBeforeClosingBracket`; outside the issue |
| `[⏎⏎// c⏎]`, both constructs | kept | `AuthorsBlankLineBehindOpeningBracketOfEmptyCollectionExpressionIsKept`, `AuthorsBlankLineBehindOpeningBracketOfEmptyListPatternIsKept` |
| `[⏎⏎/* c */ ]`, both constructs | removed (FMT-BLANK-018) | `BlankLineBehindOpeningBracketIsRemovedAboveCommentGluedToClosingBracket` |

The new test needs exact output, both line endings, and a second pass; `AssertRuleResult(input, expected)` checks all three.

## Surfaces

| Surface | Must change / must stay / not involved |
|---|---|
| Formatter tests | must change: one test for the collection expression, tagged FMT-BLANK-019 |
| `BlankLinePhase`, `BraceBlankLinePolicy` | must stay |
| FMT-BLANK-019 and its examples | must stay |
| Analyzer, code fixes, Fix All, rule pages | not involved: no analyzer or code-fix file that handles these node kinds deals with blank lines |
| `Reihitsu.Core`, CLI | not involved |

## Refuse option

No fix to withhold and no construct to leave as written: the behavior exists at no extra cost. Declaring `[⏎⏎]` unsupported would delete no special case, so it is not an option. The simplest alternative is no change at all, closing the issue as already held; one short test is worth more, because the collection-expression member is unpinned.

## Output questions

_None._

## Internal choices

- **A new test, or the collection expression added to the existing spec-example test.** That test mirrors the spec example, so extending it means extending the spec too. Recommendation: a new focused test, spec unchanged.

## Issue goals

- "FMT-BLANK-019 states one outcome for `[⏎⏎]`": already met on `main`; drop the spec edit. No visible output changes.
- "The 'kept' sentence then applies only where a comment or element stands behind the opening bracket": drop this wording. It is wrong for a comment glued to the closing bracket, `[⏎⏎/* c */ ]`, where the blank line is removed (FMT-BLANK-018). The present wording is the better one. No visible output changes.
- "A test covers both constructs": keep. The list pattern half is met; the collection expression half is the run's work.
- Lane `docs` in the issue: does not fit, because only a test changes.

With the test in place the issue's purpose is met, so `Closes` is right.

## Architecture findings

_None._

## Follow-up candidates

- **FMT-BLANK-019 and FMT-BLANK-008 disagree about a blank line between an opening bracket and a property pattern.** FMT-BLANK-019 says the blank line behind the opening token is kept unless it is directly before the closing one; FMT-BLANK-008 removes the blank lines directly before every opening brace. The code follows FMT-BLANK-008, and `BlankLineBehindOpeningParenthesisIsRemovedDirectlyBeforePropertyPatternWithoutComment` pins that for the parenthesis. Damages no user code; no corpus hit in `src/`, and Scruffy was not available to check. Not part of the issue.

  Input (compiles):

  ```csharp
  class C
  {
      bool M(string[] a)
      {
          return a is [

              { Length: 0 },
              _
          ];
      }
  }
  ```

  Before (`main`): the blank line is removed. With `"x"` instead of `{ Length: 0 }`, it is kept.

  After, A (recommended): as today; FMT-BLANK-019 gains the exception for an opening brace.

  ```csharp
  class C
  {
      bool M(string[] a)
      {
          return a is [
                          { Length: 0 },
                          _
                      ];
      }
  }
  ```

  After, B: the author's blank line is kept.

  ```csharp
  class C
  {
      bool M(string[] a)
      {
          return a is [

                          { Length: 0 },
                          _
                      ];
      }
  }
  ```

  Why A: no blank line stands in front of an opening brace anywhere else in an expression.
