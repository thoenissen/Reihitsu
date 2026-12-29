Role: skeptic
Commit: 9aa3522
Verdict: output question (questions 4 and 5 below, next to the spec author's 1 to 3); otherwise proceed, with the four wording repairs under `Internal choices`

No intended fix, cause, or hoped-for verdict was in the prompt.

"Prototype" below is a throwaway copy of the tree at 9aa3522 under `/tmp` whose two analyzers report as the drafted requirements state; its code fixes are those of `main`, so it does not withhold for SHARED-FIX-019. Expected values for tests come from the spec, not from it (FC-035).

## Premise

Real. All shapes are ordinary code that the CLI, an IDE fix, and Fix All reach.

- RH5305 compares only the brackets' columns and the elements' line numbers (`OnCollectionExpression`), so a column or a line shared with the *end* of an element is not seen. RH5306 returns early in `CanSafelyFormat`.
- Run on `main`: `[⏎1⏎, 2⏎]`, `[⏎1⏎/* end */ ]` with the comment out of column, and `[1,⏎// own⏎2]` as a list pattern are not reported; `[⏎1, 2⏎]` is.
- The goal is inside the rules' own construct, so P11 calls it the rules' gap. The severity (a gap, no damage) is right; the issue does not overstate it.
- The issue's goal for a comment contradicted answer 9 of `comment-that-documents-nothing.md`; the maintainer's answer 1 replaces that.

**Conflict with the formatter (FC-013): none found.** 39 one-statement fixtures were formatted, 37 accepted, and the prototype reports nothing in any of the 37 for either rule, under LF and CRLF. They hold: lists in interpolated strings (regular, verbatim, raw), arguments, conditional branches, casts, `??`, switch arms, `case` labels alone and with `and`/`or`, parentheses, queries, `foreach` headers, property patterns, object initializers, `with(…)`, spreads, slices, nested lists, `#if`/`#else` and `#pragma` inside, a comment starting the line of an element, of `[`, and of `]`, raw and verbatim strings, lambda, conditional, and initializer elements, long lines wrapped by width, and empty lists. A second format pass changed nothing.

**The prototype's fix for comments and directives in RH5306** (new ground, because the rule never reported them): `//`, `///`, `/** */`, `/* */` on own lines above an element and above `]`, an own-line comment of several lines, `#if`/`#else` with disabled text, and `#pragma` were kept and the result was clean and compiled. No fix was offered for a `#region` inside, a comment or directive in front of a comma on a later line or in front of a designation, a slice's `..` with a comment behind it, code behind the end of a comment of several lines, and a comment sharing a changed line. No safety rail is hit.

**Contradicted accepted text, not named by the change doc:** `sdd/changes/2026-11/assignment-and-arm-comment-unsupported.md` (line 611 ff.) states that the RH5305 fix *stays offered* for `int[] L { get; } =⏎// a⏎[1,⏎2];`. SHARED-FIX-019 withholds it. The maintainer's answer 2 covers the exact shape (`int[] f =⏎// in front⏎[1,⏎2]`), so nothing is in question, but see repair 3.

## Mechanism and candidates

_N/A_ (behavior change).

## Breaking inputs

Failure classes: FC-003, FC-004, FC-005, FC-007, FC-008, FC-013, FC-015, FC-016, FC-019, FC-020, FC-021, FC-022, FC-027, FC-030, FC-031, FC-035, FC-046.

Existing tests that pin the old behavior and have to be updated, not joined by new ones (names in the two analyzer test classes under `tests/Reihitsu.Analyzer.Test/Formatting/`):

| Test | Old value |
|---|---|
| RH5305 `VerifyClosingBracketBehindMisplacedLeadingCommentIsNotReported` | question 1 |
| RH5305 `VerifyFixIsOfferedForACollectionExpressionBehindACommentedPropertyInitializerEquals` (SHARED-FIX-010, FMT-UNSUP-003) | fix offered; SHARED-FIX-019 withholds it |
| RH5306 `VerifyClosingBracketBehindMisplacedLeadingCommentIsNotReported` | question 1 |
| RH5306 `ListPatternWithADelimitedDocumentationCommentInFrontOfAPatternIsNotReported`, `VerifyCommentInsideListPatternKeepsItFromBeingReported`, `SpecExampleListPatternWithACommentIsNotReported`, `VerifyMultiLineInnerPatternKeepsListPatternFromBeingReported` | not reported |
| RH5306 `ListPatternBelowADocumentationCommentBehindTheTokenInFrontIsReported`, `VerifyFixLaysOutListPatternBehindTrailingCommentOfPrecedingToken`, and its CRLF twin | fix offered for a comment behind `is` |

Candidate inputs. "None found" means no test of the two classes covers it. Every cell runs under LF and CRLF.

*Place of an element and of `]`, for both rules:*

| Input | Existing test |
|---|---|
| every element in one wrong column, brackets aligned; only the middle of three elements off | none found |
| an element one column left and one right of the place | none found (`VerifyWrappedClosingBracketOneColumnRightIsReported` does it for `]` only) |
| an element, and `]`, behind the last line of an element of several lines: an invocation, a raw string `"""…"""`, a verbatim string | none found |
| `⏎, 2`; `⏎, ]`; a comma alone on its line | none found; questions 3 and 5 |
| `]` behind an element in the column of `[`, and in another | first: none found |
| a comment starting the line in the right place with code in any column behind it; in the wrong place; two comments; `/* one */ 1, 2`, whose `2` is still reported | none found |
| `⏎/* x */ , ]` with the comment in the column of `[`: the comma is the exempt first token, so `]` is out of place; reported, no fix (observed) | none found |
| an element or `]` behind the end of a comment of several lines: reported, no fix | none found |
| `with(…)`, spread, and slice as the element out of place | RH5305 `WithElementCountsAsAnElement` for a shared line only |
| `[⏎]` with aligned brackets and with only a comment inside: not reported; brackets not aligned: reported | none found |

*RH5306, trivia in a gap* — each of `//`, `/* */`, `///`, `/** */`, `#if`/`#endif` with disabled text, and `#pragma`, in each of: behind `[`, above the first, above a middle, above `]`, behind an element, in front of `[` on its own line, and behind `]`. None found, apart from the tests above. Note for fixtures: a `#pragma warning disable` in front of `[` suppresses the diagnostic itself; use `restore`.

*Parents and nesting:* nested reported lists in one Fix All (RH5305 `VerifyFixAllCorrectsAReportedCollectionExpressionInsideAReportedCollectionExpressionInOneApplication` pins it; RH5306: none found); an inner pattern of several lines that holds a reported list; `and`/`or`/`not` around the list; a `case` label; an interpolation.

*SHARED-FIX-019, both sides of the boundary.* The rules' verdicts for a comment in front of `[`, observed with `scripts/apply-fix.sh --diagnostics-only` on one fixture with `// c⏎[1,⏎2]` behind each token:

| Token in front | Rules besides RH5104 | Fix |
|---|---|---|
| `is`, `??` | RH5049 | withheld |
| `=` of a variable, a property, an initializer member | RH5042 | withheld |
| `=>` of a member | RH5040 | withheld |
| `?`, `:` of a conditional | RH5045 | withheld |
| `(`, `,`, `v:` of an argument list, also a comment *behind the previous argument*, `N([1], // c⏎[1,⏎2])` | RH5038 | withheld |
| `[A(` | RH5038, RH5044 | withheld |
| `foreach (var i in (int[])` | RH5039 | withheld |
| `return`, a cast, `(` of parentheses, `,` of a tuple, `=>` of a lambda, `and`, `or`, `not`, `case`, `V:` of a subpattern, `{` or `,` of a switch expression or an outer list | none | offered |

For the last row, a comment on a line of its own (`return⏎// c⏎[…]`, `not⏎// c⏎[…]`) is reported by no rule at all. Answer 2 decides every row, `not` and `return` included. Two comments in the gap, one of them misplaced, withhold; a gap that also holds a directive is judged alike. Fix All corrects the others and leaves the withheld ones, also when a withheld list holds or stands in one that is corrected. The comment rules switched off changes nothing.

*Cost (FC-046):* a list with thousands of elements on lines of their own, all in place, and one with thousands on one line; the check must not read a line's text once per element.

## Surfaces

| Surface | Must change / must stay / not involved |
|---|---|
| RH5305, RH5306 analyzers | must change |
| RH5305, RH5306 code fixes, and their Fix All | must change (SHARED-FIX-019 only); the layout they write must stay |
| `CommentPositionAnalyzerBase`, `CommentRegionAnalyzerBase` and the 16 rules on them | what they report must stay; the fixes need their verdict |
| Formatter | must stay |
| `Reihitsu.Core` | not involved |
| Rule pages | changed; enough |
| Diagnostic and code-fix texts, CLI, Playground | not involved |

## Refuse option

- **Reporting:** the refuse option is to leave the shapes unreported. The maintainer has answered against it.
- **Withhold the fix for every comment in front of `[`:** the smallest guard, but it refuses the switch arm and the element, which answer 2 keeps. Not available.
- **Ask the formatter instead (is the gap in front of `[` a refused shape)?** Not equal: it does not refuse a comment in an argument list, which answer 2 withholds (RH5038).
- **Withhold the RH5306 fix whenever a directive stands inside:** cheap, but the fix handles it, and RH5305 offers it today. Not recommended.
- **Unsupported shape:** none to declare; no phase and no fix holds a special case for these shapes that a declaration would delete.

## Output questions

The spec author's questions 1, 2, and 3 stand; none is decided by an unchanged requirement or an answer. I support recommendation A in each. For question 2, the message should say that the same holds behind `not`, `and`, `or`, `case`, a cast, and a lambda's `=>`.

**4 · RH5305 · Collection expressions should be formatted correctly, and RH5306 · List patterns should be formatted correctly — a comment behind the closing bracket whose line the fix does not change**

Answer 1 calls the comment behind `]` invalid as well, and answer 2 withholds the fix only for one in front of `[`. The draft withholds the fix for `2] /* two */`, because the line changes, and offers it here; the change doc does not show this side.

Input:
```csharp
int[] a = [
              1, 2
          ] /* two */;
bool b = v is [
                  1, 2
              ] /* two */;
```

Before (`main`): `a` is reported by RH5305 and the fix is offered. `b` is not reported.

After, A (recommended): both are reported, and the fix is offered:
```csharp
int[] a = [
              1,
              2
          ] /* two */;
bool b = v is [
                  1,
                  2
              ] /* two */;
```

After, B: both are reported, and no fix is offered, as for a misplaced comment in front of `[`. RH5041 (Comments must not be placed inside a declarator list) reports both comments. Behind an argument, `N([⏎1, 2⏎] /* two */, 1)`, it is RH5038.

The other side of the boundary, `[1,⏎2] /* two */`, gives no fix under A and B.

Why A: the fix changes neither the comment nor its line, and the comment does not stand between the reader and the list.

Requirements: SHARED-FIX-017, SHARED-FIX-019, RH5305-004, RH5306-004. The specs are written on A.

**5 · RH5305 and RH5306 — a comma alone on its line**

This is the neighbour of question 3 with the same cause: a line break between an element and the comma behind it. I recommend asking it in this run, not as a follow-up: the issue is about the whole list, and under the draft `1⏎, 2` is reported while `1⏎,⏎2` is not.

Input:
```csharp
int[] a = [
              1
              ,
              2
          ];
int[] d = [
              1,
              2
              ,
          ];
```

Before (`main`): neither is reported by RH5305, nor is the same list pattern by RH5306.

After, A (recommended): both are reported, and the fix gives
```csharp
int[] a = [
              1,
              2
          ];
int[] d = [
              1,
              2,
          ];
```

After, B: neither is reported.

Why A: the formatter writes exactly this, and the comma belongs to the list the rules are about.

Under A, `1 // one⏎,⏎2` is reported without a fix, because the formatter refuses it.

## Internal choices

Wording repairs for the spec author; none changes an output:

1. **SHARED-FIX-019, the explanatory list of rules is incomplete.** RH5044 reports a comment in front of `[` too (`[A( // c⏎[1,⏎2])]`, observed). Recommended: drop the list; the cause stands without it.
2. **SHARED-FIX-019, `Why:` contradicts the requirement.** "A comment behind the end of the line above … says nothing about the construct" also describes `N([1], // c⏎[1,⏎2])`, whose fix the requirement withholds through RH5038. Recommended: say that such a comment is no obstacle *where no rule forbids its place*.
3. **The change doc should name the second statement it replaces:** the RH5305 paragraph of `assignment-and-arm-comment-unsupported.md` (see `Premise`), as it does for answer 9.
4. **If question 5 is answered A,** state RH5305-002 and RH5306-002 by the cause — a comma that does not stand on the line on which the element in front of it ends — not as "behind a comma" plus a second case.

Boundaries checked for lists: RH5305-001/-002 and RH5306-001/-002 are stated by cause ("any other code stands in front of it"; the enumeration explains). SHARED-FIX-019 is stated by cause.

Other choices:

- **Counting a comment rule that is switched off** (decision 3): agreed; SHARED-FIX-017 decides alike.
- **A comment on its own line in a wrong column is not reported:** agreed; it is no bracket and no element, RH5305 leaves it today, and P11 allows the formatter's move.
- **How the fixes learn the verdict:** see `Architecture findings`.

## Issue goals

- "No blank line before `///`": dropping it is right. The fix writes the blank line above `//` as well (observed), so the kinds are alike.
- "`v is // c⏎[…]` stays reported": holds; its fix goes away by answer 2, which the pull request should say.
- "RH5306 exempts … remove the guard": answered.
- FMT-INDENT-025 and FMT-BREAK-013 are named by the issue and need no change: neither mentions the rules.

No other goal to change.

## Architecture findings

**The verdict SHARED-FIX-019 needs has no accessible owner.** "Another rule forbids a comment here" is decided by the overrides of `IsMisplaced` and `TryGetRegion`, protected members of the rules on `CommentPositionAnalyzerBase` and `CommentRegionAnalyzerBase` in `Reihitsu.Analyzer`; the code fixes are in another assembly. A list of places, or of token kinds in front of `[`, in the fixes would be a second owner of the same decision that drifts (FC-015). Precedent for reading the rule's own verdict: `ReportedCommentLineUtilities` calls `RH5104CommentsMustBeOnTheirOwnLineAnalyzer.GetReportedCommentSpans`. If one list of the rules is needed, a rule added later has to be caught when it is missing from it. The lead decides the structure; it serves the issue's own answer, so I see no escalation 9.

## Follow-up candidates

1. **RH5303 and RH5301 — a misplaced comment in front of the reported construct.** The sibling fixes stay offered for the comment that now withholds the fixes of RH5305 and RH5306. Damages no user code; no corpus hit named; so the deferred register. Answer 2 names RH5305 and RH5306 only.

   Input:
   ```csharp
   a =
       // c
       new List<int> { 1,
                       2 };
   ```
   Before (`main`): reported by RH5303 (Collection initializer should be formatted correctly), and the fix is offered (observed). After, A (recommended): reported, no fix, as for RH5305. After, B: unchanged. Why A: one comment in one place gets one answer from all list fixes.

2. **RH5306 — a designation on the line below the closing bracket** (`v is [⏎1,⏎2⏎]⏎z`, laid out correctly otherwise). Not reported before or after this run; the formatter and the RH5306 fix write `] z`. Damages no user code; no corpus hit; deferred register. After, A: reported. After, B (recommended): unchanged. Why B: the brackets and the inner patterns, which the rule names, are in place, and P11 lets the formatter do more.
