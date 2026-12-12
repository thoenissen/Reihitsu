Role: skeptic
Commit: b0dd509500ee3b586b8806a58e07bae2a8c18b96
Verdict: output question

The prompt carried no intended fix, suspected cause, or hoped-for verdict. This handover works from the issue, `00-lead.md`, the specs, and the code.

## Premise

The issue is real, and it is wider than the issue says.

- **Caller.** The RH3005 code fix (`src/Reihitsu.Analyzer.CodeFixes/Rules/Clarity/RH3005UseReadableConditionsCodeFixProvider.cs`) is offered in the IDE, both as a single fix and through `DocumentOrderFixAllProvider`. It reaches every reported comparison whose operand spans several lines. The CLI does not run code fixes, and the formatter has no RH3005 counterpart, because operand order is not something the formatter judges.
- **Mechanism in the code.** `BuildSwappedExpression` rebuilds the comparison as `Right.WithoutTrivia() + " " + op + " " + Left.WithoutTrivia()`. `ApplyCodeFixAsync` swaps that node in with `ReplaceNode`, and no formatter entry point runs. `WithoutTrivia` removes only the outer trivia of each operand, so an operand's inner line breaks and the whitespace in front of its later lines stay as written.
- **Requirement.** SHARED-FIX-007 is unchanged: "The code a fix changes MUST be laid out as the formatter lays it out, in one application, so that formatting the result changes nothing in that code." RH3005 has a code fix, so the requirement applies to it without being listed under `Uses`.
- **Not a regression.** `git log` of the provider shows only #2151 and #2199. The issue claims no regression, and multi-line operands were never handled.

### How the cells were checked

1. I wrote each cell below as a fixture under `/tmp/sk3005/fx` and `/tmp/sk3005/fx2`. All 31 compile (`scripts/compile-fixture.sh`: `23 compiled, 0 with errors` and `8 compiled, 0 with errors`).
2. I formatted the first set with `scripts/format.sh`, so the fix started from the formatter's own layout. Formatting changed only things outside the comparison (expression bodies, the final newline), plus two comparisons whose input was not in the formatter's layout (A02 and C01), which it re-laid. The second set (`fx2`) was used as written.
3. I ran `scripts/apply-fix.sh RH3005` over both sets. All 62 arms ended `fixed`. The LF and CRLF diffs are identical in every cell.
4. I applied the LF diff to get each fixed file and ran `scripts/format.sh` on a copy of it. Any line that formatting changes is a SHARED-FIX-007 violation.

### The reported case (A01)

Input:

```csharp
class C
{
    int _a;

    int Get(int a, int b)
    {
        return a + b;
    }

    void M(int x)
    {
        var b7 = 1 < Get(x,
                         _a);
    }
}
```

The fix gives:

```csharp
        var b7 = Get(x,
                         _a) > 1;
```

`scripts/format.sh` on that result moves `_a) > 1;` to column 21:

```csharp
        var b7 = Get(x,
                     _a) > 1;
```

`scripts/apply-fix.sh --diagnostics-only RH5203` on the fixed file reports `A01_args_aligned.cs(13,26)-(13,28): RH5203: Multi-line arguments should be aligned.` under LF and CRLF. It reports `no-diagnostic` on the input.

## Mechanism and candidates

**Mechanism.** The RH3005 fix moves the first token of each operand to a new column but writes every later line of the operand at its old column:

- the right operand moves to where the comparison started;
- the left operand moves behind the mirrored operator, on the right operand's last line.

So every later line whose column the formatter takes from a token of the moved operand is off by that operand's shift. A later line inside the text of a verbatim string, or of an interpolated string that is not raw, is not measured from a token. It keeps its column, which is correct.

**Dispatch.** The analyzer and the fix handle `BinaryExpressionSyntax` of the six kinds in `GetMirroredKinds`. Either operand can be any `ExpressionSyntax`. A left operand is reported only when it is constant-like (RH3005-001): a literal, a raw or verbatim string, `default`, a constant-valued expression such as a parenthesized `const` sum, a `const` field, or a `static readonly` field.

**Candidates.** These are the `ExpressionSyntax` kinds that can span lines with a later line laid out from one of their tokens:

- `InvocationExpressionSyntax` and `ElementAccessExpressionSyntax` with aligned arguments;
- a `MemberAccessExpressionSyntax` chain;
- `ParenthesizedLambdaExpressionSyntax`, `SimpleLambdaExpressionSyntax`, and `AnonymousMethodExpressionSyntax` with a block body;
- `ArrayCreationExpressionSyntax`, `ImplicitArrayCreationExpressionSyntax`, `ObjectCreationExpressionSyntax`, and `AnonymousObjectCreationExpressionSyntax` with an initializer;
- `CollectionExpressionSyntax`, `SwitchExpressionSyntax`, `ConditionalExpressionSyntax`, `BinaryExpressionSyntax`, and `ParenthesizedExpressionSyntax`;
- `QueryExpressionSyntax`, `WithExpressionSyntax`, and `TupleExpressionSyntax`;
- `LiteralExpressionSyntax` for a raw string, and `InterpolatedStringExpressionSyntax` for raw, verbatim, and regular strings.

All of them go through the same rebuild, so the candidate kind is not a decision axis of the fix. The matrix below covers one cell for each layout mechanism the formatter applies.

## Breaking inputs

Failure classes that reach the change:

- **FC-016**: sibling shapes, here the other operand and other anchored constructs.
- **FC-027**: the multi-line form.
- **FC-022**: raw, verbatim, and interpolated strings inside a moved operand.
- **FC-003**: shift left versus shift right, and no-break versus break between the operands.
- **FC-004, FC-019, FC-021**: the fix removes the gap between the operands. Interior comments and directives already withhold the fix (RH3005-006), and existing tests pin that: `VerifyCommentInsideTheComparisonWithholdsTheCodeFix` and `CommentBeforeTheOperatorIsReportedWithoutACodeFix`.
- **FC-008**: Fix All with two cells in one document, and nested cells.
- **FC-030**: formatting more than the comparison.
- **FC-044**: see question 10 under *Internal choices*.
- **FC-017**: LF and CRLF.

Matrices for every change that apply:

- *Both sides of a removed token* and *Trivia in a gap*, for the operator the fix replaces. Their comment and directive cells are pinned by the existing tests above. The line-break cells are C01, C02, C03, and G01.
- *Parents of the handled node*. The fix keeps the comparison's first token where it is in every parent, so the parent is no axis of the mechanism. A01, E01, C04, and D02 cover an equals-value clause, a `return`, a condition behind `&&` on a later line, and an argument.
- *Tokens that touch once elastic trivia is removed*. Its cells are pinned today by the swap tests. #2254 owns the elastic marker on the operator token.

**Class matrix.** The axes:

- the operand that moves (right, left, both);
- what lays out the operand's later line;
- the gap between the operands;
- the shift direction;
- the operator length;
- a tab;
- single fix or Fix All;
- LF or CRLF.

Every "fails" means formatting the fixed result moves the named lines, under LF and CRLF alike. "Holds" means formatting changes nothing in the comparison.

| Cell | Operand / what lays out the later line | Result today | Existing test |
|---|---|---|---|
| A01 | right; aligned arguments, `1 < Get(x,⏎_a)` | fails: `_a)` stays in column 25, formatter puts it in 21 | none found |
| A02 | right; non-canonical indented arguments; the formatter first aligns them, then same as A01 | fails | none found |
| A03 | right; chain, `0 < _list.Where(...)⏎.Count()` | fails: `.Count()` stays in 25, formatter puts it in 21 | none found |
| A04 | right; lambda block body, `0 < Run(() =>⏎{ ... })` | fails: braces and body stay 4 columns right | none found |
| A05 | right; array initializer `new[]⏎{ 1, 2 }.Length` | fails: braces and elements 4 columns right | none found |
| A06 | right; binary continuation, `0 < x⏎+ y` | fails: `+ y` stays in 20, formatter puts it in 16 | none found |
| A07 | right; conditional in parentheses, `0 < (c⏎? 1⏎: 2)` | fails: `?` and `:` lines 4 columns right | none found |
| A08 | right; switch expression | fails: braces and arms 4 columns right | none found |
| A09 | right; verbatim string argument, then an aligned argument | fails: `_a)` 4 columns right. The verbatim text line `    second",` keeps its column, which is correct and must stay so | none found |
| A10 | right; raw string argument, `0 < Len("""⏎abc⏎""")` | fails: content and closing quotes stay 4 columns right of the opening quotes, and the formatter moves them under the quotes | none found |
| A11 | right; verbatim interpolated string `$@"…{x}⏎…"`, then an aligned argument | fails: `_a)` 4 columns right. The string text line keeps its column, which is correct | none found |
| A12 | right; collection expression `[⏎1,⏎2⏎]` | fails: elements and `]` 4 columns right | none found |
| A13 | right; object initializer `new P⏎{ X = 1 }.X` | fails: braces and member 4 columns right | none found |
| B01 | left; constant `(Max⏎+ Two) < x` moves right | fails: the fix writes `x > (Max` / `+ Two);` with `+ Two` in column 17, and the formatter puts it in 21 | none found |
| B02 | left; raw string constant `"""⏎abc⏎""" == s` moves right | fails: content and closing quotes stay in 16, and the formatter puts them in 21 | none found |
| B03 | left; verbatim string constant `@"first⏎  second" == s` | holds: the text line keeps its column | none found |
| C01 | right; break after the operator in the input (`1 <⏎Get(x,⏎_a)`). The formatter's layout of the input is C02 | fails as C02 | none found |
| C02 | right; break before the operator, `1⏎< Get(x,⏎_a)` | fails: the fix joins the operands onto one line (`var b7 = Get(x,`) and leaves `_a) > 1;` in column 23, which the formatter puts in 21 | none found |
| C03 | single-line operands with a break before the operator, `1⏎< x` | holds: the fix writes `x > 1` on one line, which formatting keeps | none found |
| C04 | right; comparison behind `c⏎&&` in an `if` condition | fails: `_a))` in 23, formatter puts it in 19 | none found |
| D01 | both; `(Max⏎+ Two) < Get(x,⏎_a)` | fails: both later lines are off. The fix writes `_a) > (Max` / `+ Two);`, which the formatter writes with `_a)` in 20 and `+ Two)` in 27 | none found |
| D02 | nested; `true == Get(1 < Num(x,⏎_a),⏎_a)`, two iterations | fails: both later lines are off | none found |
| E01 | right; in `return`, `const` field on the left, `Max < Get(x,⏎_a)` | fails: `_a)` in 25, formatter puts it in 19 | none found |
| G01 | right; non-canonical break after the operator with the operand indented less, so the shift is **to the right**: `1 <⏎    Get(x,⏎        _a)` | fails: `_a)` stays in 16, formatter puts it in 21 | none found |
| H01 | right; tab in front of the statement's line | fails: the later line keeps its tab-plus-spaces whitespace, and formatting replaces the tab and re-aligns | none found |
| H02 | right; tabs in front of the later line, `⇥⇥⇥⇥⇥⇥ _a);` | fails: the line is kept as written | none found |
| I01 | two comparisons in one document, operators `<` and `==` (shift 4 and 5) | fails: both `_a)` lines off. This cell doubles as the multi-line Fix All scenario | none found |
| J01 | right; interpolated raw string with a hole spanning lines, `$"""⏎a {x⏎+ 1}⏎"""` | fails: content, hole, and closing lines 4 columns right | none found |
| F01 | right; single line with non-canonical spacing inside, `0 < Get( x,_a )` | today `Get( x,_a ) > 0`, and formatting writes `Get(x, _a)`. **Cell of the output question** | none found |
| F02 | right; single line with a block lambda, `0 < Run(() => { return 1; })` | today the lambda stays on one line, and formatting expands it over four lines. **Cell of the output question** | none found |
| F03 | right; non-canonical indented arguments (`Get(⏎    x,⏎    _a)`) | today keeps the indented arguments; formatting aligns them (`Get(x,⏎_a)`). Output depends on the output question | none found |

Under the recommended option A, H02 is withheld (see *Refuse option*).

No existing test covers any multi-line operand. Every comparison in `tests/Reihitsu.Analyzer.Test/Clarity/RH3005UseReadableConditionsAnalyzerTests.cs` is written on one line, so every cell above needs a test. Per the *Done when* item, the A01 and I01 cells also need a Fix All case, and D02 needs one as the multi-line nested case of `FixAllSwapsAComparisonNestedInTheOperandOfAnotherInTheSameApplication`.

## Surfaces

| Surface | Must change / must stay / not involved |
|---|---|
| RH3005 code fix (`RH3005UseReadableConditionsCodeFixProvider`) | must change |
| Fix All (`DocumentOrderFixAllProvider`, which registers each fix through the base's gated `RegisterCodeFixesAsync`) | must stay; covered by tests (I01, D02) |
| RH3005 analyzer | must stay |
| `Reihitsu.Formatter` (`FormatNodeInDocumentAsync`, with its layout-only mode FMT-PIPE-035) | must stay; used, not changed |
| `ReihitsuCodeFixProviderBase.FormatsThroughFormatter` | must change for RH3005 if the fix formats: SHARED-FIX-011 then withholds every RH3005 fix in a document with a syntax error, also on single-line comparisons that are offered today. An unchanged requirement demands this, but it is a visible change, so name it in the PR's review notes |
| `Reihitsu.Core` | not involved |
| Spec `sdd/specs/analyzer/RH3005.md` | must change only under option A: it names the comparison as the construct and its two operands as the parts (SHARED-FIX-013) and adds a multi-line example. Under B, no spec change is needed beyond an example |
| `sdd/specs/shared/code-fixes.md` | must stay |
| Rule page `documentation/rules/RH3005.md` | not involved |
| Tests | must change: the matrix above |

## Refuse option

**Withhold the fix when an operand spans several lines.** The guard is cheap: the operand's first and last token stand on different lines. It costs one condition and a sentence in RH3005's spec.

The requested change costs:

- **Option A**: route the swap through `FormatNodeInDocumentAsync` in its existing layout-only mode, and name the construct and parts in the spec;
- **Option B**: route the whole comparison through `FormatNodeInDocumentAsync`.

Both use an existing entry point, need no new type and no new mechanism, and add a few dozen production lines at most.

The class is not rare in my judgement. A constant on the left of a multi-line call, a LINQ chain, an initializer, or a raw string is ordinary code for an author who writes Yoda conditions, and no other Reihitsu rule reports it. Withholding would therefore withhold a fix for code people commonly write, which is the maintainer's question (escalation 9 wording, `sdd/policy.md` *Code-fix coverage*). I recommend against refusing.

Withholding a narrower class is cheap and local:

- H02 (a tab in front of a later line of a moving operand): SHARED-FIX-013 already withholds a fix for this if option A is taken. RH5601 reports the tab, so the class is rare.

**Declaring a shape unsupported is no option here.** The formatter has no special case for multi-line comparison operands, so a declared shape would delete nothing (`sdd/policy.md`: "A shape that deletes nothing is not declared"), and it would refuse ordinary code.

Simpler options:

- **No new guard helper.** `SyntaxNodeUtilities.InteriorContainsCommentOrDirective` already does the comment and directive part.
- **No narrower fix.** Fixing only argument alignment (the issue's RH5203 framing) would leave cells A03 through J01 failing.

## Output questions

**1 · RH3005 · Use readable conditions — what the fix does to the code inside the swapped operands**

Both options give the same result for every multi-line cell above whose input is already in the formatter's layout, for example A01:

```csharp
var b7 = Get(x,
             _a) > 1;
```

They differ where the operand's own code is not in the formatter's layout.

Input:

```csharp
var b1 = 0 < Get( x,_a );
var b2 = 0 < Run(() => { return 1; });
```

Before (`main`):

```csharp
var b1 = Get( x,_a ) > 0;
var b2 = Run(() => { return 1; }) > 0;
```

After, A (recommended). Each operand keeps its own code and moves as one piece, and only the columns of its later lines follow it:

```csharp
var b1 = Get( x,_a ) > 0;
var b2 = Run(() => { return 1; }) > 0;
```

After, B. The whole swapped comparison is formatted:

```csharp
var b1 = Get(x, _a) > 0;
var b2 = Run(() =>
             {
                 return 1;
             }) > 0;
```

Why A: the diagnostic is about which side the constant stands on, not about the code inside the operands, so the fix should not rewrite that code. Formatting the document still corrects it.

Evidence for B: `scripts/format.sh` on the fixed F01 and F02 files rewrites exactly those lines, as shown, with `b2` from F02 written at its own indentation. These are the cells F01 and F02 above. Option B also changes today's output for single-line comparisons, which existing tests may pin. The test implementer should not lock F01, F02, or F03 until the maintainer answers.

## Internal choices

- **Question 10: a fix that computes columns predicts a phase.** A fix that shifts each operand's later lines by the shift it computes for the first line would predict `IndentationPhase`'s columns (FC-044, FMT-PIPE-001). It would also have to rebuild SHARED-FIX-007's moved-line classification: verbatim and non-raw interpolated text lines keep their column, and raw-string lines move with their opening quotes (A09, A10, A11, J01, B02, B03). Recommendation: read the phases' result through `FormatNodeInDocumentAsync`, in its layout-only mode under option A and its ordinary mode under B. This changes no visible output where the prediction would be right, and avoids every cell where it would be wrong.
- **Joining the line break between the operands (C01, C02, C03).** Today the fix drops a line break between the operands and the operator, and formatting keeps the joined line, so SHARED-FIX-007 holds for that gap. Recommendation: keep the join, and pin it with C02 and C03 so a reroute through the formatter does not silently change it.
- **Syntax-error documents.** See *Surfaces*. Once the fix formats, SHARED-FIX-011 withholds it in a document with a syntax error, also for single-line comparisons. `FormatsThroughFormatter` is set per provider, so the gate cannot be limited to multi-line operands without changing the base. Recommendation: accept, since SHARED-FIX-011 demands it, and name it in the PR's review notes.

## Issue goals

- **"Required output" names only the continuation line of the right operand.** Widen it to the whole class: every later line of either operand, as SHARED-FIX-007 already demands (B01, B02, D01, A03 through J01). This changes visible output only where SHARED-FIX-007 already requires it.
- **"Done when: … leaves no RH5203 diagnostic"** checks one instance. RH5203 covers only argument lists; the chain, initializer, lambda, raw-string, and left-operand cells raise other layout diagnostics or none at all. Replace it with the issue's own second criterion: formatting the result changes nothing in the swapped comparison, under LF and CRLF, single fix and Fix All. This changes no visible output.
- **The issue's alternative reading, "SHARED-FIX-007 may not cover swapped operands"**, can be dropped. The fix replaces the comparison node, so the requirement covers it. The open reading is the one in *Output questions*, which the issue does not see.

## Architecture findings

None for this run. The fix does not share a decision with another component and does not predict one: it lays out nothing. Question 10 under *Internal choices* names the prediction to avoid.

## Follow-up candidates

**The same class in other fixes.** At least three other code fixes, which do not use the formatter, change the width of the text in front of a multi-line node on its first line without re-laying the node's later lines. Observed with `scripts/apply-fix.sh` on `main` at this commit, identically under LF and CRLF:

- RH3105, on `var v = this.Get(x,⏎                 _a);`, writes `var v = Get(x,` and leaves `_a);` in column 25, 5 columns right of `x`.
- RH3001, on `var v = !(Get(x,⏎              _a) == 1);`, writes `var v = (Get(x,` / `_a) == 1) == false;` with `_a` 1 column right of `x`.
- RH3002, on `return (Get(x,⏎            _a));`, writes `return Get(x,` / `_a);` with `_a` 1 column right of `x`.

These are SHARED-FIX-007 bugs of those rules. A sweep of the fixes that use no formatter entry point (`RH3101`, `RH3104`, `RH3106`, `RH3204`, `RH3006`, and the rest of that list) would likely find more members. One `agent-filed` bug-fix issue for the class, naming the three observed members, is the natural follow-up. It is not an architecture finding of this run, because it does not reach the RH3005 change.
