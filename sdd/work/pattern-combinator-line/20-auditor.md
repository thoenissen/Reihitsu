Role: auditor
Commit: e04d4f070fd706e4a8bf7bdd4e7a133712e0f271
Verdict: findings

## Scope

Head e04d4f0, base `origin/main` d50842a (confirmed with `git ls-remote`, merged: it is the merge base). Full audit of the whole diff, the run's first. During the audit the branch gained 164b46d, the spec checker's handover only. The prompt carried no intended fix, suspected cause, or hoped-for verdict.

Executed in two worktrees outside the repository (head and `main`), now deleted:

- 1600 generated files, one statement each: chains behind `is`, in labels, arms, tuples, `for` headers, lambdas, interpolations, queries, catch filters, collections, long lines for the wrap by width; random line breaks, and comments and directives in 300 of them. `format.sh` of head and of `main` gives byte-identical output on all of them. The formatted files hold no RH5309 diagnostic (LF and CRLF; the 28 exceptions are files the formatter refuses and leaves unchanged).
- `apply-fix.sh RH5309` on the same files, LF and CRLF: every offered fix converges, no invalid result, no line-ending drift. The generator wrote simple tested expressions only, which is where finding 1 was missed.
- Hand-written fixtures for findings 1 and 3, and a cost measurement for finding 2.

## Findings

| # | Severity | Location | Failure class | Repeats | Scope relation | What goes wrong | Suggested change |
|---|---|---|---|---|---|---|---|
| 1 | high | `RH5309…CodeFixProvider.StandsBelowTestedExpression`; RH5309-008 | FC-007, FC-044, FC-003 | – | same requirement (RH5309-006, RH5309-002, SHARED-FIX-002, SHARED-FIX-007) | The fix is offered, writes the combinators outside the column of the `is`, and the diagnostic stays for good, when the tested expression stands on one line but the formatter lays it out over several. See below | Refuse the class by a cheap check on the cause (the tested expression holds code the formatter always spreads), in RH5309-008 and in the guard, not a list of the cells below; or read the column of the computed result. Tests on both sides of the boundary |
| 2 | medium | `RH5309…Analyzer.OnBinaryPattern`, the call of `JoinedConstructScopeUtilities.IsInJoinedConstruct` | FC-046 | – | PR-introduced | The walk to the enclosing statement runs once per outermost wrapped chain. In one condition with n wrapped chains (`x is 0⏎or 1⏎\|\| x is 0⏎or 1 …`, which nests to the left) the check is quadratic. See below | Ask the question only when it decides something (no line break next to a combinator, and a multi-line pattern next to one), and share the answer between the chains of one expression or bound the walk; add this axis, sibling chains in one condition, to the cost tests |
| 3 | medium | RH5309-006; `RH5309…CodeFixTests` | FC-003, FC-034 | – | same requirement | No requirement example, change-doc pair, or test shows the fix for a chain whose first pattern opens a multi-line brace or parenthesis on the line of the `is`, the usual style of code not yet formatted (`p is {⏎A: 1⏎} or null`). The result follows from FMT-INDENT-026 but does not look like the formatter's layout. See below | Spec example, change-doc pair, and tests for the brace and for the parenthesis, so that the output is a recorded decision; or withhold the fix for the parenthesis if the lead judges it rare |

### Finding 1 — counterexample and members

```csharp
var a = y switch { 1 => 2, _ => 3 } is 1 or
    2;
```
becomes, and stays reported in every further application (`no-progress`, LF and CRLF):
```csharp
var a = y switch { 1 => 2, _ => 3 } is 1
          or 2;
```

The `is` stands in column 44 and the `or` in column 18. The formatter would put the `}` and with it the `is` on a later line; the chain is laid out from that `is`, and only the chain is written back. Fix All leaves the diagnostic too. RH5309-008 withholds the fix only when the document already has the `is` below the start of the tested expression, which is not the cause.

- Axis: what the one-line tested expression holds. Fail: an object initializer (also in parentheses, as an argument, empty, target-typed), a collection or dictionary initializer, an anonymous object, a `with` initializer, a `switch` expression (also inside a lambda), a lambda or an anonymous method with a block body (also in a call chain), a query, a conditional nested in a conditional (with and without parentheses).
- Hold: names, calls, call chains, casts, `as`, `??`, a throw expression, element and conditional access, `default`, a postfix operator, array initializers in one and two dimensions, collection expressions of plain elements, an interpolated string, a simple conditional, an expression-bodied lambda, a tuple, a parenthesized `is`, unusual spacing.
- Axis: the kind of misplacement. A combinator that ends its line and one that starts its line in a wrong column fail alike.
- Axis: where the chain takes its column. Only a chain that is itself the pattern of the `is` can fail; a chain in parentheses, in a label, or in an arm does not read that column.

The tests pin RH5309-008 only for an `is` already below (withheld) and for a plain call on one line (offered).

### Finding 2 — measurement

With the run's own cost harness (bound 20, linear growth gives 8): 300 and 2400 chains, ratio 24.3; 600 and 4800 chains, ratio 33.1. With the call replaced by a constant the same test passes. The absolute time is small (about 16 ms per check at 2400 chains). The six existing cost tests vary the length and the nesting of one chain only, where the call runs once.

### Finding 3 — outputs

```csharp
var a = p is {
    A: 1,
    B: 2
} or null;

var b = x is (1
              or 2) or
    4;
```
becomes
```csharp
var a = p is {
                  A: 1,
                  B: 2
              }
              or null;

var b = x is (
                     1
                     or 2
              )
              or 4;
```

The closing delimiter stands under the `is`; the content of the brace is laid out from the `is`, that of the parenthesis from the `(`, so in `b` the `)` is three columns left of its `(` and the content seven columns right of the `)`. Formatting the document afterwards moves the opening delimiter to a line of its own under the `is`, and in `b` the content too. FMT-INDENT-026 (delimiters that start a line in the anchor column, the content four columns right of the opening parenthesis), together with the kept first token (FMT-PIPE-017, FMT-PIPE-018) and RH5309-006 (the line break behind the `is` stays), gives exactly this output, so I do not report it as undecided. The maintainer's reason for formatting the patterns, that a moved brace must not leave its content out of line, was given on examples that do not show it. Members: brace without a type, parenthesis, and a brace on a line of its own outside the column of the `is` behave so; a typed pattern, a `not`, a list and a positional pattern, a label, an arm, and a slice come out in line.

## Guard scope

| Decision | Inspected span | Counterpart predicate | Agreement | Verdict |
|---|---|---|---|---|
| The chain is wrapped (`PatternChainUtilities`) | the gaps next to each combinator, and every operand that is no binary pattern | the former private `IsWrappedChain` with its rightmost and leftmost leaves | same set of operands | ok |
| A delimiter pair spans several lines: the analyzer compares lines, the formatter reads trivia and token text | from the opening to the closing delimiter, comments and multi-line literals included in both | `LineBreakTriviaUtilities.SpansMultipleLines` | same answer, also for a raw or verbatim string and a comment inside the pattern | ok |
| The combinator stands alone rightly (`StartsOwnLineBehindCombinator`) | first token of the right pattern and the chain's label fact | `StartsOwnLine` in the formatter | the slice condition cannot hold behind a combinator; the label condition is the chain's | ok |
| A comment or directive behind the combinator removes that exception | the gap behind the combinator | FMT-UNSUP-017 | same gap | ok |
| On one line (`AreSeparatedByEndOfLine`) | the two gaps next to the combinator | SHARED-COMMENT-012 | same gaps in the analyzer and in "wrapped" | ok |
| The chain stands in a joined construct (`IsInJoinedConstruct`) | ancestors up to the first braces, statement, or member | `WidthConstructSurroundings.Of` | same for a pattern; differs for a lambda's block in a tuple (see Hints) | ok |
| The fix is withheld below the start of the tested expression | the first token of the tested expression and the `is`, in the document | the line and column the formatter gives the `is` in the context | narrower than the decision | finding 1 |
| `FindUnsupportedSyntax(chain, contextNode)` | the pair passed to the formatter | the same pair | equal | ok |

## Policy ownership

| Policy | Owners found by rg | Verdict |
|---|---|---|
| Chain and its two causes (FMT-BREAK-017) | `PatternChainUtilities` alone (`IsMultiLineDelimitedPattern`, `NextToCombinator`) | ok |
| Delimiter on its own line, `case` and slice conditions (FMT-BREAK-022) | `PatternLineStartUtilities` in Core alone; the formatter's file is deleted | ok |
| What belongs to a joined construct | `JoinedConstructScopeUtilities`; `WidthConstructSurroundings` reads its predicates on its own top-down walk, which also carries facts the shared type does not hold | ok |
| Line start and column behind a comment | `CommentPositionUtilities.StartsLineInColumn`, reused | ok |
| Column of the `is` | the analyzer: the document; the fix: the indentation phase's layout of the context; RH5309-008's guard predicts when the two agree | finding 1 |

## Assertion adequacy

| Test | Invariant | Falsifying observation | Helper | Verdict |
|---|---|---|---|---|
| `…AnalyzerTests` (all) | exactly the marked combinators are reported | an extra, missing, or moved diagnostic | `Verify`, `VerifyNoCodeFixIsOffered` | ok |
| `…CodeFixTests` | exact output in one application, LF and CRLF | another text, or a second iteration | `VerifyFixAllInOneIterationWithEndOfLine` | strong, but no row for the members of findings 1 and 3 |
| `…CodeFixTests.SpecExampleFixLeavesTheParenthesesAroundTheChain`, `FixJoinsALoneCombinatorBehindAComment…` | exact output | another text | `VerifyCodeFixWithEndOfLine` | ok |
| `…WithheldFixTests` | each diagnostic is reported and gets no action | an action for any of them | `VerifyNoCodeFixIsOffered` | ok; RH5309-008 is tested at one of its causes only (finding 1) |
| `…FormatterTests` | formatter output is free of RH5309 (SHARED-DIAG-010) | a diagnostic on the output, or changed text | `VerifyFormatter`, `FormatterPass` | ok |
| `…AnalysisCostTests` | the check grows linearly | a ratio over 20 | `LinearCostVerifier` at 300 and 2400 | sound for the length and nesting of one chain; the number of chains in one expression is missing (finding 2) |

Visible output: every other expected value follows a recorded maintainer answer, an answered pattern recorded in the change doc, or an unchanged requirement. The rule page's Description, title, and message are the accepted texts.

## Failure classes dismissed

- FC-001, FC-002, FC-005: guards traced above; comments, directives, and disabled text are all covered behind a combinator.
- FC-004, FC-019, FC-020, FC-021: 300 fixtures with trivia in the gaps; nothing dropped or moved, the formatter refuses the unsafe gaps, and SHARED-FIX-017 covers comments that share a changed line.
- FC-006, FC-022, FC-026: only whitespace between tokens changes; strings pinned; all fix results compile.
- FC-008: Fix All in document order; nested chains and two chains on one line converge.
- FC-009, FC-043: the guard gets the formatter's own pair; finding 1 changes the document, and no fixture offered a fix without effect.
- FC-010, FC-011, FC-012, FC-032: formatter output identical to `main` on 1600 inputs.
- FC-013, FC-014: no diagnostic on formatted output; the formatter owns the layout.
- FC-015: one owner each, above.
- FC-016, FC-027: parents and nesting covered by tests and the generated inputs.
- FC-017, FC-033, FC-034, FC-035: see *Assertion adequacy*; expected values come from the spec.
- FC-018, FC-023, FC-024, FC-025, FC-029, FC-036, FC-045: no name, member, key/value pair, or type is read or changed.
- FC-028, FC-041: the case-label and joined-construct facts are captured from the document; fixed arms, labels, and tuples give the expected output.
- FC-030: only the chain is written back.
- FC-031: changed comments and summaries describe the new code; no `TODO`, commented-out code, or tracker number.
- FC-037: not claimed. FC-038, FC-039, FC-040, FC-042: no shape is declared, and no guard serves one only.

Scope: no edit outside the run. Special cases: `StandsBelowTestedExpression` is a refusal, as `sdd/policy.md` asks; no machinery in the fix or the formatter. Code quality: nothing beyond the findings.

## Architecture findings

The column of the `is` has two sources (finding 1): the analyzer measures it in the document, and the fix takes it from the indentation phase's layout of a context whose tested expression is not written back. RH5309-008's guard predicts when the two agree and reads only the document for it. It is the structure the skeptic reported and decision 3 refused; the refusal covers the cells found then, not the cause. The input is the `switch` expression under finding 1. Refusing the class by its cause stays enough; no structural change is needed.

## Hints

- `IsInJoinedConstruct` answers no for the block of a lambda inside a tuple when that block itself is the formatting target; `WidthConstructSurroundings.IsInTuple`, which decided the fact on `main`, and the wording of FMT-PIPE-024 ("no block … between the root and that … tuple") answer yes. Without effect today: everything between the braces of a block is laid out as anywhere else, whatever the fact says.

## Follow-up candidates

- None new. The lead's third candidate (RH5302 reports `||` in `a /* x⏎y */ || b`) lies next to the register entry `squad/deferred/rh5302-rh5308-operator-behind-multiline-comment-tail.md`, which its last sighting calls settled; check the two together.
