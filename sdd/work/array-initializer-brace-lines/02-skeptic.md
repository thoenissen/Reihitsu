Role: skeptic
Commit: cd65f561b4b66bb8fb9bd10839c7ba403ad2ee7b
Verdict: output question

The rule is sound and may proceed once the maintainer confirms it (escalation 5). Before the batch goes out, the spec author amends the points under *Spec amendments needed*, and the batch gets questions 6 and 7 below.

No prompt or handover carried an intended fix I had to ignore. I read the comment on the issue as an agent proposal, as `00-lead.md` does.

Fixtures lived in a temporary directory and are deleted; each one a result rests on is quoted. The rule is not built, so nothing here ran RH5310 itself: statements about its fix are read from the formatter's output or from the RH5303/RH5305 fixes, which use the same layout-only mode, and say so.

## Premise

- **Real.** The CLI rewrites the issue's two inputs as FMT-BREAK-046 states (`scripts/format.sh`; `ArrayInitializerBraceLineTests` pins it), and no rule reports them. Under P11 the array initializer is a construct of its own, so this is a new-rule candidate, not a gap of RH5303 or a defect. Widening RH5303 stays rejected: it puts every element on its own line, which FMT-BREAK-021/-046 do not do for arrays.
- **Rare in the corpus.** A rough text scan for array creations, `stackalloc`, and `T[] x = {`: `src/` has 20 array initializers, 3 on several lines, 0 the rule would report; `thoenissen/Scruffy` (0a4f3f0) has 45, 5, and 0. The rule serves only users who do not run the formatter. That weakens the case for it; it does not remove it. Question 1, option C, puts "no rule" to the maintainer, and that is the right place.
- **No conflict with the formatter (FC-013).** I formatted arrays under about 60 parents and shapes, twice. The second pass changed nothing, and no array in the output met a condition of RH5310-001 or -002. One exception is in *Breaking inputs* (Unicode line terminators).
- **FC-014 does not apply**: `LineBreakPhase` owns the decision (`ArrayInitializerBraceLineBreakRewriter`).

## Mechanism and candidates

_N/A._ (new rule)

## Spec amendments needed

1. **RH5310-006 states its boundary too wide.** It says a directive or comment on a line of its own "in the array MUST NOT by itself withhold the code fix". Three such lines do withhold it, because the formatter refuses the shape (SHARED-FIX-010, FMT-UNSUP-023, -017, -009). Shown with the RH5305 fix, `scripts/apply-fix.sh RH5305 <dir>`: `no-fix-offered` for each of

   ```csharp
   int[] a = [1,
   #region R
               2
   #endregion
           ];
   int[] b = [1,
               (int)
               // c
               y];
   int[] c = [1
               // c
               , 2];
   ```

   (one per file). The RH5303 fix is withheld as well for `#region` directly behind `{`, and `scripts/format.sh` refuses the same `#region` inside `new[] { 1, … };` ("a region directive inside a member"). The cause to state: the line withholds the fix only where the formatter refuses the shape; everywhere else it does not. `SHARED-FIX-010` belongs in `Uses`.
2. **RH5310-005 does not say what happens to a trailing comma.** The RH5303 fix removes it (`new List<int> { 1,⏎2, }` gives `2⏎}`; the same for `2⏎, }`), and the formatter removes it from an array: `new[] {⏎1, 2, }` gives `1, 2⏎}`. The fix formats the comma of the array itself, because it is no part (FMT-PIPE-035), so one output follows; state it with an example. A trailing comma inside a one-line row stays while the row is a part.
3. **A comment between two elements gets a blank line above it.** The formatter and the RH5303/RH5305 fixes write `1,⏎⏎// c⏎2` for `{ 1,⏎// c⏎2`, and a blank line in front of a comment above a row or above the closing brace. The unchanged FMT-PIPE-035 (*Blank lines between parts*) gives the phases this gap. RH5310-006 says only that the comment "keeps its line"; all its examples avoid the case. Add one.
4. **Empty array initializers have no example.** `new int[] {⏎}` is reported (first condition of RH5310-001), `int[] b = {⏎};` is not, and `int[,] d = { {⏎}, { } };` is reported four times (both `{`; the first row's `}`, because `{ }` shares its line; the last `}`). The formatter writes `new int[]⏎{⏎}` and leaves `= {⏎}`. RH5301 reports the same brace of `new List<int> {⏎}`, so the reading is consistent.
5. **The join in front of a brace inside a list element** is not in RH5310-005: `Use(1, new[]⏎{ (int)⏎1 }, 3)` becomes `Use(1, new[] { (int)1 }, 3)` in the formatter, while outside a list element the brace stays below `new[]`. Name it, or point to that part of FMT-BREAK-046.

Requirements stated by cause (question 12): RH5310-001 to -004 hold. "In a `for` header and in a tuple" in RH5310-005 is the joined-construct fact of FMT-PIPE-024, which it names. Only RH5310-006 (point 1) misses members.

## Breaking inputs

Classes that reach the change: FC-003, FC-004, FC-005, FC-007, FC-008, FC-009, FC-010, FC-013, FC-015, FC-019, FC-020, FC-021, FC-022, FC-026, FC-027, FC-030, FC-043, FC-046. No token is removed but the trailing comma (amendment 2).

No RH5310 test exists, so the existing test of every analyzer and fix cell is "none found". The formatter's side is pinned by `ArrayInitializerBraceLineTests` and `ArrayInitializerBraceInListElementTests`.

Construct and nesting (dispatch types: `ArrayCreationExpressionSyntax`, `ImplicitArrayCreationExpressionSyntax`, `StackAllocArrayCreationExpressionSyntax`, `ImplicitStackAllocArrayCreationExpressionSyntax`, and `InitializerExpressionSyntax` of kind `ArrayInitializerExpression` with an `EqualsValueClauseSyntax` or an array initializer as parent):

- each of the five owners; a declaration as a local, a field, and a property (`int[] P { get; } = { 1,⏎2 };`); two declarators with one initializer each (`int[] u = { 1,⏎2 }, v = { 3,⏎4 };`)
- one, two, and three levels of rows; a jagged array; rows inside a jagged element (`new[,] { { 1,⏎2 } }` in `int[][,]`)
- neighbours that must stay silent: object, collection, and complex element initializers, `with { … }`, anonymous objects, collection expressions

Parents of the creation — each stays multi-line in the formatter, so both surfaces agree: argument, attribute argument, `base(…)`, arrow body, lambda body, `return`, `yield return`, `throw`, member and indexer initializer, collection element, collection expression element, query clause, conditional branch, chain root, `foreach`, `while`, `if`, `do`, `using`, `lock`, `fixed`, `switch`, `catch … when`, `??`, `??=`, switch arm, cast, parentheses, bracketed index, range operand, statement behind a label, interpolation of `$"`, `$@"`, and `$"""`. Representative cells are enough: argument, arrow body, chain root, interpolation, and every one-line cell below.

One-line results: I confirm that the list in question 4 of `01-spec-author.md` is complete for the parents above. Cells: a cast, a chain link, `new⏎int[2]`, a tuple element, `-⏎1`, `y⏎++`, `M(⏎1, 2)`, `x =>⏎x`, each as the only line break in the array; a tuple; a `for` declaration, condition, and incrementor. Neighbours that stay multi-line: `y +⏎2`, `y > 1⏎? 1 : 2`, `M(1,⏎2)`, `default⏎(int)`, `typeof(⏎int)`, `(⏎y)`; in a tuple or `for` header, an element that is a verbatim string with a line break, one followed by `// c`, one behind a directive, and an array inside a lambda block.

Lines and elements:

- both sides of each condition: brace starts its line or not; first element starts its line or not; element behind a multi-line row on its line or the next, also behind a comma that starts the line (`}⏎, { 2 }`: reported); the same behind a multi-line array creation (not reported)
- only the line break between `{` and the first element, or between the last element and `}`; empty initializers (amendment 4)
- verbatim, interpolated, and raw string elements over several lines
- missing braces while typing (`new[] { 1,`): no exception; the formatter skips a missing brace

Trivia in a gap — in front of `{`, behind `{`, in front of `}`, behind a row's `}`, and behind its comma: none; `/* */`, `/** */`, and `//` on the line; each on a line of its own; `#pragma`; `#if … #endif` active and inactive, also around an element with a comma behind the last active one (the formatter and RH5303 keep that comma); `#region` (fix withheld); a comment that spans lines (reported, fix withheld). Also a comment between `=` and `{` (refused, FMT-UNSUP-020) and one in front of `=` or `new`.

**FC-013 and FC-015, a member that fails: Unicode line terminators.** `var a = new[] { @"a\u2028b" };` with the real character in the verbatim string. Roslyn's line table breaks there, so by RH5310-003 the closing brace stands on a later line and both braces are reported. `scripts/format.sh` leaves the array on one line, because the private `HoldsLineBreak` of `ArrayInitializerBraceLineBreakRewriter` tests only `\r` and `\n`. The diagnostic would stay for good. The collection expression `[@"a\u2028b"]` is laid out and RH5305 converges. Class: U+0085, U+2028, and U+2029 in the text of a string token that can span lines; `\r` and `\n` hold. FMT-BREAK-046 already demands "no line break … inside one of its tokens", and `LineEndingUtilities.IsLineTerminator` in `Reihitsu.Core` states the five terminators. I recommend the small adjacent fix in that helper (a few lines, no visible question, its own test).

Code fix: LF and CRLF; one application for all rows of one array; an outer and an inner array with reported braces (own fix each, one Fix All); two arrays on one line; code in front of and behind the construct unchanged; the head keeps its code (`new  int[ 3 ]`).

Interaction (FC-007): the RH5301 fix on `var e = new[] { new X { A = 1, B = 2 } };` writes `new[] { new X⏎{⏎A = 1,⏎B = 2⏎} };`, which RH5310 then reports on both braces. Today nothing is reported after that fix. The same already happens between RH5301 and RH5305 with `[new X { A = 1 }]` (run), so it is an accepted consequence, and the two fixes converge. Show it to the maintainer with question 1.

Cost (FC-046): a long list and deep rows, through the analyzer and the fix. Judging an initializer by the lines of its two braces reads no nested nodes.

## Surfaces

| Surface | Must change / must stay / not involved |
|---|---|
| Analyzer | Must change: new RH5310. RH5301, RH5303, RH5305, RH5111, RH5410 must stay |
| Code fix, Fix All | Must change: new provider through `ConstructPartsCodeFixUtilities.FormatAroundPartsAsync` |
| Formatter phase | Must stay, apart from the terminator check above |
| `Reihitsu.Core` | Not involved: `SyntaxTokenPositionUtilities.StartsLine` and `LineEndingUtilities.IsLineTerminator` exist |
| Rule doc, package README, resources, `.editorconfig`, `Reihitsu.sln` | Must change |
| CLI, Playground | Not involved |

## Refuse option

- **No rule.** P11 allows it, the formatter already writes the layout, and the corpus has no hit. It saves an analyzer, a code-fix provider, resources, a rule page, and their tests; no new mechanism is at stake. Question 1, option C.
- **Rule without a fix.** Not better: the fix reuses the existing layout-only mode, covers the construct comprehensively, and is itself refused only for rare shapes.
- **Unsupported shape.** None: no shape here costs a special case that a declaration would delete.

## Output questions

Questions 1 to 5 of `01-spec-author.md` are real output questions, and I support option A in each. Changes to them before they are asked:

- **1**: add `2,` instead of `2` in `d`, so the output shows the trailing comma removed. Say that an array creation inside another array is fixed by its own application ("the whole array" reads otherwise), and that the RH5301 fix on `new[] { new X { A = 1 } }` leaves two RH5310 reports.
- **2**: add the empty neighbours `new int[] {⏎}` (reported) and `int[] b = {⏎};` (not reported).
- **5**: add a comment between two elements, whose fix writes a blank line above it, and `#region`, for which no fix is offered under either option.

Questions 6 and 7 stood under `Internal choices` in `01-spec-author.md`; they change a diagnostic or a fix result, so they are output questions.

### 6 · RH5310 · Braces of multi-line array initializers should be on their own lines — two closing braces on one line

Input:
```csharp
int[,] a = {
               {
                   1, 2
               } };
```

Before (`main`): not reported.

After, A (recommended): only the last brace is reported.
```csharp
int[,] a = {
               {
                   1, 2
               } {|RH5310:}|};
```

After, B: both braces are reported.
```csharp
int[,] a = {
               {
                   1, 2
               {|RH5310:}|} {|RH5310:}|};
```

Neighbour, under A and B: in `}, { 3, 4 }` the row's `}` is reported, because the next row starts behind it.

The fix is the same under A and B.

Why A: the first brace already starts its line; moving the last one corrects the code.

### 7 · RH5310 · Braces of multi-line array initializers should be on their own lines — spacing inside a row on one line

Input:
```csharp
int[,] b = { {1,2}, {3,
                     4} };
```

Before (`main`): no RH5310; RH6009 and RH6010 report the missing spaces in `{1,2}`.

After, A (recommended): the fix moves `{1,2}` as written.
```csharp
int[,] b = {
               {1,2},
               {
                   3,
                   4
               }
           };
```

After, B: the fix also writes the spaces of the row, as the RH5303 fix does for `{1,2}` in a dictionary initializer.
```csharp
int[,] b = {
               { 1, 2 },
               {
                   3,
                   4
               }
           };
```

Why A: nothing is out of place in a row on one line, so the fix leaves its code alone, and the spacing rules report it.

## Internal choices

- **SHARED-FIX-019: name it**, against the draft. Otherwise the fix is offered for `int[] a =⏎// c⏎new[] { 1,⏎2 };`, whose comment RH5042 reports, while RH5305 withholds it for `int[] a =⏎// c⏎[1,⏎2];` (run: `no-fix-offered`). The input violates another rule and is rare by definition, so withholding needs no question; `MisplacedCommentUtilities.StandsBehindMisplacedComment` is the existing check. Offering it would need one.
- A brace or an element behind a comment that leads its line is not reported: decided by the unchanged SHARED-COMMENT-011. That the formatter moves a row's brace below such a comment is its own, intended work (P11).
- Disabled text keeps its column: decided by the unchanged FMT-PIPE-043 and FMT-PIPE-037.
- Columns as a non-goal: agreed; the issue asks for lines only. The formatter corrects columns (P11).

## Issue goals

- "Withheld next to a comment or directive": change it to "withheld where the fix changes the comment's line, or where the formatter refuses the shape". It changes visible output and is question 5.
- "Shares a line with an element" (issue), "with an element or another brace" (comment): neither names `new[] {`, although the issue's own example holds it; question 2 decides.
- "`RH5303` widened": drop it. Nothing visible depends on it once question 1 is answered.

## Architecture findings

_None._ `HoldsLineBreak` is a private copy of a decision that `LineEndingUtilities` owns; the adjacent fix above removes the disagreement.

## Follow-up candidates

- A new-rule or rule-gap candidate (P11): no rule I found reports a comma that starts a line in an array initializer (`1⏎, 2`; RH6002, RH5107, and RH5410 run, no diagnostic), although the formatter moves it (FMT-BREAK-038); RH5305 reports it for collection expressions. It damages no code; no corpus hit. By the follow-up filter it goes to the deferred register.
