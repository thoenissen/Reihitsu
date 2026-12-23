Role: auditor
Commit: 413e0bc84396eaf3578bbd71fc4c83a883b50827
Verdict: findings

No prompt or handover carried an intended fix, a suspected cause, or a hoped-for verdict that I used.

## Scope

Full audit of `1787428759e21d75d77a30710c2475bdc3072d56...413e0bc84396eaf3578bbd71fc4c83a883b50827`. The checkout is the head SHA, `git ls-remote origin refs/heads/main` returns the base SHA, it is merged, and the diff is what the handovers describe.

Runs outside the tests, against a build of `main` and of the head:

- `scripts/format.sh --force`, twice, on 9036 files (23 brace contexts x 18 comment shapes x 0 to 2 blank lines x 8 kinds of content below, LF and part of it CRLF): the second pass changes nothing. Head and `main` differ in blank lines alone, in 1633 files. RH5020 to RH5024, RH5030 to RH5032, and RH8301 to RH8303 report nothing on the head's output; on `main`'s output, the head's RH5022 reports 1633 lines.
- RH5022 on 7380 of these inputs against an expected line computed from the text: no mismatch. RH5031 reports no directive on the line directly below the brace's line. `Parse` and `None` agree on RH5022 and RH5031 for every input that parses.
- `scripts/apply-fix.sh RH5022` on 782 of these inputs, LF and CRLF: 1472 fixed in one application, 92 without a diagnostic, nothing else. The shape of finding 1 is not among them; it was run on its own.

## Findings

| # | Severity | Location | Failure class | Repeats | Scope relation | What goes wrong | Suggested change |
|---|---|---|---|---|---|---|---|
| 1 | high | `TokenGapAnalysis.TryFindOpeningBraceLineEnd`, through all its readers | FC-006, FC-020 | – | PR-introduced | Behind `{ /** a */ /* b */ /// c`, the blank line in front of a directive is needed: without it the result does not compile (CS1040). The RH5022 fix, the formatter, and the RH7310 fix now delete it. Example and class below | Refuse this class with a cheap check in the one owner: when the brace's line is ended by a `///` documentation comment and an ordinary delimited comment stands in front of it in the same leading-trivia list, the brace does not end its line. Every reader then leaves the line as written |
| 2 | medium | `FormattingTextAnalysisUtilities.GetOpeningBraceLineEndIndices`, `root.FindToken(token.FullSpan.End)` | FC-046 | – | PR-introduced | For every opening brace whose own trivia does not end the line, the next token is searched from the root, so the cost is the number of such braces times the nesting depth: quadratic where the replaced code was linear. Numbers below. RH5022, RH5031, and RH5032 each run it on every file | Take the next token from the `DescendantTokens` walk that is running anyway (remember the brace, decide at the next token that has width), and add a test of the `Cost` category for a long call chain |
| 3 | low | `FormattingTextAnalysisUtilities.GetOpeningBraceLineEndIndices` | FC-002 | – | PR-introduced | A brace the parser inserted (`IsMissing`) counts as an opening brace, and comments now count as part of its line. While `class C⏎// note⏎⏎int x; }` is being typed, RH5022 reports the blank line below the own-line comment; `main` does not. Same for `namespace N⏎// note⏎⏎class C { }` and for a `/* */` comment. On `main` the missing brace is reported only when blank lines alone follow it (`class C⏎⏎⏎int x; }`) | Skip a missing brace (`token.IsMissing`) |

### Finding 1 — example and class

The lexer accepts a directive only when nothing but white space stands in front of it on its line. An ordinary `/* */` comment in a token's leading trivia clears that state and a `///` comment behind it, which holds its own line break, does not restore it; the blank line does. Input, compiles:

```csharp
class C
{ /** a */ /* b */ /// c

    #region R

    int _x;

    #endregion // R
}
```

`scripts/apply-fix.sh RH5022` gives `invalid-result`, LF and CRLF:

```csharp
class C
{ /** a */ /* b */ /// c
    #region R

    int _x;

    #endregion // R
}
```

`error CS1040: Preprocessor directives must appear as the first non-whitespace character on a line`, and CS1028 on the `#endregion`. On `main`, RH5022 does not report the input.

Axes: comments behind the brace, what follows the blank line, surface.

| Surface | Fails | Holds |
|---|---|---|
| RH5022 fix (new) | `/** a */ /* b */ /// c`, also with either delimited comment spanning lines, in front of `#region`, `#endregion`, `#if`, `#pragma`, `#nullable` | the same comments in front of code; `/* b */ /// c`, `/** a */ /// c`, `/** a */ /* b */` in front of every directive |
| Formatter (new) | the same comments in front of `#region` in a body without members, where the `///` comment stays on the brace's line; 0 of these files broke on `main` | in front of `#region`, `#endregion`, `#if`, `#pragma`, `#nullable` in a type with a member, because the `///` comment moves to its own line first |
| RH7310 fix (new) | `{ /** a⏎b */ /* c */ /// d` and `{ /** a */ /* b⏎c */ /// d`, a blank line, an empty region, a blank line, `#pragma`: `invalid-result`; `main` gives a valid result. The RH7303 fix calls the same helper; not run | a comment that does not end in `///` |
| RH7310 fix (also on `main`) | the same with all comments on one line | – |

The shape is rare, so the refusal is all it needs. Two points for the lead:

- With the suggested check RH5022 stays silent there and the formatter's output stays clean. Withholding only the rewrites instead would leave a diagnostic on the formatter's own output (SHARED-DIAG-010). SHARED-BLANK-010 says "comments, of any kind", so it needs the exception and an example.
- Below such a brace the formatter still removes the blank line in front of `#if` or `#pragma` in a body without members, through `RemoveBlankLinesAfterLeadingDocumentationComments`, as on `main` (see `Follow-up candidates`).

### Finding 2 — measurement

`GetOpeningBraceLineEndIndices` against `GetLineIndicesEndingWithToken` on `main`, Release, best of three, tree already built; every input parses without an error:

| Input | n | `main` | head |
|---|---|---|---|
| call chain, `.F(new C { })` per line | 500 / 1000 / 2000 | 0.3 / 0.5 / 0.9 ms | 3.2 / 11.5 / 46.3 ms |
| `$"{a}"` joined by `+`, one per line | 2000 / 4000 / 8000 | 4.3 / 7.8 / 14.7 ms | 7.7 / 27.4 / 117.5 ms |
| `else if (a == 1) { a++; }` per line | 100 / 200 / 400 | 0.1 / 0.2 / 0.3 ms | 0.4 / 1.3 / 4.6 ms |
| nested blocks, one per line | 100 / 200 / 400 | 0.0 / 0.1 / 0.1 ms | 0.4 / 1.3 / 4.9 ms |

Holds: `$"{a}"` joined by `+` on one line (quadratic on `main` too, same time), and many flat members (80000 properties: 34 ms, now 47 ms, linear).

## Guard scope

| Decision | Inspected span | Counterpart predicate | Agreement | Verdict |
|---|---|---|---|---|
| Does the brace end its line, and where does the line below start (`TryFindOpeningBraceLineEnd`) | the brace's trailing and the next token's leading trivia, up to the first line break outside a delimited comment | line form `GetOpeningBraceLineEndIndices` | same function; the next token is found by position in the analyzer and is the visited token in the formatter, the same one in every input that parses | the span leaves out whether the line behind the break starts with a directive that needs the break: finding 1; a missing brace: finding 3 |
| Remove the blank lines below the brace (`RemoveBlankLinesBelowOpeningBrace`) | the run of line breaks and white space from the line below | RH5022 with `EnumerateFollowingBlankLines` | agree on all inputs run | ok, except finding 1 |
| Exempt a region directive (`BlankLineEditor.IsMissingRequiredBlankLineBeforeRegionDirective`) | the directive's line start equals the line below the brace | `RegionDirectiveBlankLineUtilities.IsMissingRequiredBlankLineBefore` over line indices (RH5031 and its fix) | agree, also for two `///` lines, where the index is `-1` and the line form names the first line | ok |
| Blank line left by a removal (`IsBlankLineLeftOverByRemoval`) | the line in front of the run is a brace-line end | RH5022 | agree | ok, except finding 1 |

## Policy ownership

| Policy | Owners found by rg | Verdict |
|---|---|---|
| Which line lies directly below an opening brace | `TokenGapAnalysis.TryFindOpeningBraceLineEnd`; its line form in `FormattingTextAnalysisUtilities`; no private copy left (`GetLineIndicesEndingWithToken`, `IsLastTokenOfLine`, `HasTrailingComment`: no hit in `src/`) | one owner |
| Blank line in front of a region directive | `RegionDirectiveBlankLineUtilities.IsMissingRequiredBlankLineBefore` | one owner |
| Blank line behind a documentation comment in front of a region directive: removed by one rewriter, inserted by another | `BlankLineTokenCleanupRewriter`, `BlankLineRegionDirectiveRewriter` | known, deferred register (`doc-comment-region-gap-two-rewriters.md`); unchanged, both now read the same brace decision |

## Assertion adequacy

| Test | Invariant | Falsifying observation | Helper | Verdict |
|---|---|---|---|---|
| RH5022 `VerifyBlankLineBelowCommentBehindBraceIsReportedAndDeleted`, `…WhateverFollows`, `…RegionDirective…`, run, white space, kinds of brace, `GetFixAllScenario` | the line is reported once and goes in one application | a missing or second diagnostic, another text, a second iteration | `VerifyCodeFixWithEndOfLine`, `VerifyFixAllInOneIterationWithEndOfLine`, LF and CRLF | adequate; none holds the shape of finding 1, which needs a test in front of a directive |
| RH5022 not-reported and documentation-mode tests | the boundary: code behind the comment, own-line comment, second `///` line, in three modes | a diagnostic | `Verify` | adequate for code that parses; finding 3 needs one input with a missing brace |
| RH5031 tests | exempt directly below the brace, not below an own-line comment or code | a diagnostic on, or none off, the directive | `Verify`, Fix All helper | adequate |
| RH7303, RH7310, RH5404, RH5301, RH8302 tests | the fix's text, with the other side of each boundary | another text | exact text; RH8302 diagnostics only, which is its claim | adequate |
| `CommentBehindOpeningBraceTests`, `RegionDirectlyAfterOpeningBraceTests`, `BlankLineRegionTests`, the four formatter parity tests | output, stability, and rule silence | another text, a change in the second pass, a diagnostic | `AssertRuleResult`, `VerifyFormatter` | adequate |
| cost of the shared decision | linear in depth | time growing with the square | none exists | missing: finding 2 |

Every changed expected value of a visible surface is decided by answer 1, 1A, or 2C, by a recorded answered pattern (decisions 5 and 7), or by an unchanged requirement (SHARED-FIX-007, FMT-BLANK-007). No rule page changed; the RH5022 and RH5031 pages stay correct.

## Failure classes dismissed

- FC-001, FC-003, FC-012, FC-013, FC-021, FC-027: constructed on both sides of the boundary in the runs under `Scope`; no counterexample besides findings 1 and 3.
- FC-004, FC-005, FC-019: no comment, directive, or disabled text is dropped or moved; head and `main` output differ in blank lines alone.
- FC-007, FC-008, FC-009: 1472 fixes converge in one application; Fix All is tested; the fix always deletes a line.
- FC-010, FC-011: the second pass is a no-op under LF and CRLF; no loop added.
- FC-015, FC-016: the private copies are gone (`Policy ownership`).
- FC-017, FC-033 to FC-035: exact texts from the specs; the reported shape itself is tested, LF and CRLF.
- FC-022, FC-026: only tokens are read; a brace in a string, comment, or disabled code is tested; several braces on one line give one index.
- FC-023 to FC-025, FC-029, FC-036, FC-045, FC-018: no identifier, member kind, rename, or type is read.
- FC-028: the brace in front of a node-level target is read from the document's tree; the existing node test keeps its value.
- FC-030: the RH5022 fix edits only the run; RH5404 keeps a nested type as written, tested.
- FC-014, FC-038 to FC-043: no new rule and no unsupported shape.
- FC-031: the summaries and comments of every changed member describe the new code.
- FC-032: the cleaner's results are from the last compiled commit.
- FC-037: the change is compiled behavior.
- FC-044: no result of another component is predicted.

Checks 7 to 9 and 11: no further finding. No tracker number, no `TODO`, no edit outside the run's scope, no special case for a rare class.

## Architecture findings

_None._ The three findings are local to the one owner the run built.

## Hints

- RH5032 computes the brace-line ends without reading them, as before; finding 2 makes that wasted work more expensive in deep code.

## Follow-up candidates

- The formatter breaks code when it removes the blank line between `/* b */ /// c` and a directive that is not a region directive, in a body where the `///` comment does not move. On `main` as well, unchanged by the run, also without a brace on the line. It damages user code: the output does not compile (CS1040). No corpus file searched for or named; the shape is rare. `BlankLineTokenCleanupRewriter.RemoveBlankLinesAfterDocumentationComment` removes it; it is the class of finding 1 in the counterpart that owns blank lines behind a documentation comment, so the lead may take the same cheap check in as an adjacent fix. Input:

  ```csharp
  class C
  {
      void M(int a)
      {
          a++;

          /* b */ /// c

  #if X
          a--;
  #endif
      }
  }
  ```

  Output, does not compile:

  ```csharp
          /* b */ /// c
  #if X
          a--;
  #endif
  ```
