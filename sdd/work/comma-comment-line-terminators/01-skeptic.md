Role: skeptic
Commit: 212694e0ea7f9bda90f56aa76de96d9330c818dd
Verdict: proceed

`⏎` below stands for the terminator under test, one of LF, CRLF, CR, U+2028, U+2029, U+0085.

## Premise

Real. The reported inputs were formatted with `scripts/format.sh <dir> --force`, one file per terminator.

- **Callers.** The CLI and whole-document formatting reach it (`ReihitsuFormatter` → `PrecheckPhase` → `FindTriviaInFrontOfComma` → `FindTriviaInGap` → `VisitGapTrivia`, `src/Reihitsu.Formatter/Pipeline/Precheck/PrecheckPhase.cs:608-623`). A code fix reaches it too: RH3202 calls `FindUnsupportedSyntax` (`RH3202ExpressionStyleMethodsShouldNotBeUsedCodeFixProvider.cs:84`).
- **CLI, observed.** `M(a // c⏎, b);` is refused with LF, CRLF, and CR. With U+2028, U+2029, and U+0085 it becomes `M(a // c,` / `b);`.
- **Code fix, observed** (`scripts/apply-fix.sh RH3202 <dir>`). For

  ```csharp
  class C
  {
      int M(int a, int b) => N(a⏎#pragma warning disable CS1⏎        , b);
  }
  ```

  LF gives `no-fix-offered`. U+2028 and U+0085 give `invalid-result`: the fix is offered and writes `return N(a#pragma warning disable CS1` / `,` / `b);`. The same method with `N(a // c⏎        , b)` or `N(a⏎        /* c */, b)` gives `no-fix-offered` under every terminator, so it is no reproduction of the code-fix path.
- **Severity holds and is wider than reported.** 27 of the fixtures below are formatted instead of refused under U+2028, and 16 of them end as a file with syntax errors: the second pass reports `Skipped 16 file(s) with syntax errors`, and `scripts/compile-fixture.sh` reports syntax errors for the same 16. U+2029 behaves as U+2028 and U+0085 do, and a directive in the gap loses the line break in front of it. `F((x // c⏎, y) => 1);` becomes `F((x // c,` / `y) => 1);`, which still parses but as one parameter `y` of type `x`. Nine more come out parsable but refused by the second pass, which breaks FMT-PIPE-004.
- **No regression claim.** The issue makes none, and the history in this clone shows none.

Unchanged requirements decide the output, so nothing visible is in question:

- FMT-UNSUP-009: the comma "stands on a later line of the text", and "every line break in the text" in the gap counts.
- FMT-PIPE-020: a document gets the same output as its copy with normalized line breaks, for every terminator of FMT-EOL-001, which lists all five. The LF copy is refused.

## Mechanism and candidates

Mechanism: a gap in front of a comma that holds a comment, directive, or disabled text is accepted instead of refused exactly when every line terminator in the gap's trivia text is U+0085, U+2028, or U+2029, because the gap's line-break test knows only `\n` and `\r`.

- Dispatch: every `SyntaxKind.CommaToken` of `node.DescendantTokens()`. The list kind plays no part in the decision; it only decides how later phases damage the text.
- Roslyn breaks lines at the same five characters as `LineEndingUtilities.IsLineTerminator`. Observed: with each of them the text behind `// c⏎` is code, `#if`/`#pragma`/`#region` lines end there, and disabled text is split there.

## Breaking inputs

Failure classes: FC-002, FC-003, FC-004, FC-005, FC-015, FC-016, FC-019, FC-020, FC-021, FC-033, FC-034, FC-041, FC-043. FC-033 applies to fixtures: a fixture with any LF or CR in the gap passes today. The terminator in the gap has to be the only kind there; the rest of the file may be LF.

**Class: terminator × trivia in the gap** (matrix *Trivia in a gap*), input `M(...)` inside a method. All were run. `fails` means formatted instead of refused.

| Gap | LF, CRLF, CR | U+2028, U+2029, U+0085 |
|---|---|---|
| `a // c⏎, b` | refused | fails, comma in the comment |
| `a⏎/// c⏎, b` | refused | fails |
| `a⏎/* c */, b` | refused | fails (formatted, parsable) |
| `a⏎#pragma warning disable CS1⏎, b` | refused | fails, `a#pragma` |
| `a⏎#if true⏎, b⏎#endif⏎` | refused | fails, `a#if true` |
| `a⏎#if X⏎, c⏎#else⏎, b⏎#endif⏎` (disabled text) | refused | fails, `a#if X` |
| `a /* c⏎ d */, b` and `a /** c⏎ d */, b` | refused, FMT-UNSUP-009's reason | refused, but with FMT-UNSUP-026's reason |
| `a⏎#region r⏎, b);⏎#endregion` | refused, FMT-UNSUP-009's reason | refused, but with FMT-UNSUP-023's reason |
| `typeof(Dictionary<⏎// c⏎,>)` | refused, FMT-UNSUP-009's reason | refused, but with FMT-UNSUP-018's reason |
| `(int A // c⏎, int B) t = default;` | refused, FMT-UNSUP-009's reason | refused, but with FMT-UNSUP-004's reason |
| `int x = 1 // c⏎, y = 2;` | refused, FMT-UNSUP-004's reason | holds: same reason |

The four rows with another reason fail as well: the CLI message differs from the one FMT-UNSUP-009 and the precedence in FMT-UNSUP-001 give. Their expected reason is `a comment or directive between a list element and the comma behind it`.

**List kinds**, each with `// c⏎` in front of the comma; refused under LF, CRLF, and CR:

- Fail into a file that does not parse (U+2028): argument, parameter, array initializer, collection expression, object initializer, anonymous object, base list, attribute argument, enum member, positional pattern, property pattern, switch arm. The other four of the 16 are a second argument position and the `#pragma`, `#if true`, and `#if X` rows above.
- Fail, and are formatted into text that still parses, the lambda with one parameter fewer: type parameter, type argument, constraint, attribute list, `for` incrementors, element access, tuple, and lambda parameters, and the trailing comma of an enum (`A // c⏎,`).

**Other side, holds today and must stay** (same output for all six terminators): `M(a /* c */, b);⏎`, `M(a⏎, b);`, `M(a, // c⏎b);`, and `M(@"x⏎y" /* c */, b);`, where the terminator stands in the element's literal and not in the gap.

**Coverage.** `UnsupportedListSeparatorCommentTests` pins the list kinds, trivia kinds, documentation modes, builds, and both sides with `\n` only. Found for other terminators in front of a comma: none. Needed, since the list kind does not enter the decision:

1. `// c⏎,` for all five terminators (reproduction), the pattern being `UnsupportedCommentClosingLineCodeTests.EveryLineTerminatorInTheCommentCounts`;
2. the terminator in each other place the gap holds it: in front of a `/* c */`, inside a `/* */`, around a directive, around disabled text, and around an omitted type argument — for U+0085, U+2028, and U+2029, with reason and location;
3. the issue's other lists: array initializer, parameter list, enum;
4. the boundary: `/* c */` on the element's line, with the terminator inside the element's literal;
5. the RH3202 `#pragma` input above: fix withheld.

## Surfaces
| Surface | Must change / must stay / not involved |
|---|---|
| Formatter, precheck (`VisitGapTrivia`) | Must change |
| Formatter, other precheck shapes and phases | Must stay. No other `\n`/`\r` comparison exists in `src/Reihitsu.Formatter`; the others use `LineEndingUtilities`, `TokenGapAnalysis`, or end-of-line trivia |
| `Reihitsu.Core` | Must stay; `LineEndingUtilities.ContainsLineTerminator` already makes the decision |
| CLI | Output changes through the formatter only; no code |
| Code fixes | No code change; those that ask `FindUnsupportedSyntax` are withheld for the shape as for LF |
| Fix All, analyzers, rule pages | Not involved |
| Specs, change doc | Must stay; the output is already specified |
| Tests | Must change (formatter; one code-fix test) |

## Refuse option

The requested change is the refusal: one condition, no new type, no new mechanism. The class is rare, and damage to user code still has to be repaired (`sdd/policy.md`, *Special cases do not grow the source*). No new unsupported shape is needed, because FMT-UNSUP-009 already declares this one. Simpler option: _None._ The existing helper is the smallest change.

## Output questions

_None._ The issue leaves "the exact output" open, and FMT-UNSUP-009 and FMT-PIPE-020 give exactly one: refused, file unchanged, FMT-UNSUP-009's reason (FMT-UNSUP-004's in front of a declarator comma).

## Question tables

_N/A._

## Internal choices

- **Name the five terminators in FMT-UNSUP-009, as FMT-UNSUP-026 does, or leave the spec as it is.** Recommendation: leave it. "Every line break in the text" and FMT-PIPE-020 already decide it, and a second list could drift from FMT-EOL-001. Visible output differs under the alternative: no, it is wording only.

## Issue goals

None dropped. The title names U+2028 and U+0085; U+2029 belongs to the same class, and the directive and wrong-reason rows above are fixed by the same condition.

## Architecture findings

The cause is a private copy of a shared helper (FC-015): `VisitGapTrivia` tests for a line break itself, next to `LineEndingUtilities.ContainsLineTerminator`, the one predicate every component that scans text for line breaks is documented to use. The input `M(a // c<U+2028>, b);` shows them disagreeing. Using the helper removes the copy, so no structural change remains in the formatter.

## Follow-up candidates

Further private copies of the predicate, outside the formatter. None damages user code. `no corpus hit`: no C# file under `src/` holds one of the three characters; `thoenissen/Scruffy` was not available here and not searched.

- **RH3201 code fix**, `IsFollowedDirectlyByCode` (`RH3201CommentsMustContainTextCodeFixProvider.cs:116`). For `M(a, b); /* */⏎        M(b, a);`, LF gives `M(a, b);`; U+2028 and U+0085 give `M(a, b); ` with the space kept at the end of the line.
- **RH5401 and RH5419 code fixes**, `AttributeListCodeFixUtilities.StandsOnOneLineKeepingBlankLines` (`:53`, `'\n'` only). For `string P` / `=> @"x⏎y";`, LF gives no RH5401 fix; U+2028 and U+0085 give a fix that writes `string P => @"x⏎y";`, still on two lines. RH5419 was not run.
- **RH5603**, `IsLineBreakCharacter` (`RH5603FileMustNotEndWithANewlineAnalyzer.cs:47`). A file that ends in U+2028 is not reported, and with LF it is. RH5603-001 names only `\n`, `\r\n`, or a mix.
- **RH2109**, `StartsLine` (`RH2109RazorCodeBlocksShouldNotBeUsedAnalyzer.cs:118`): read, not run.

The same facts as a cleanup entry: the copies above, plus `CommentPositionUtilities.cs:48` (RH5038's span on a `///` comment was the same for LF and U+2028) and `FormattingTextAnalysisUtilities.cs:330` (no difference: its next condition covers every other character).
