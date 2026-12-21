Role: skeptic
Commit: 7be1b32
Verdict: #2103: proceed; #2104: output question; #2108: output question

The prompt carried no intended fix, suspected cause, or hoped-for verdict. Every *Before* below is `scripts/format.sh` on 7be1b32 (no production code changed against `main` a3b5b25), on fixtures under `/tmp/sk/` (copies of the inputs in `/tmp/sk-orig/`), each formatted twice where stability is stated. No `scripts/build.sh` or `scripts/test.sh` run was needed.

## thoenissen/Reihitsu#2103

### Premise

Real. Caller: the CLI and whole-document formatting (any file holding the shape), and every code fix that formats a statement or a member holding it. `/tmp/sk/p1/premise.cs`: `yield⏎    return 1;` and `yield⏎    break;` stay as written. The issue is an output question the maintainer answered (1A, 2A, 3A); the recorded "maintainer decision" comment on the issue carries the agent footer and is agent text (`00-lead.md` already treats it so).

Neighbours probed (`/tmp/sk/p2/neighbours.cs`, `/tmp/sk/p9/u1.cs`), all kept as written today: `goto⏎    L;`, `using⏎    System;`, `case⏎    1:`, `default⏎    :`. `using Y⏎    = System.Text;` and `using Z =⏎    System.Text;` are joined today (`using Y = System.Text;`), so FMT-BREAK-070's statement that FMT-BREAK-016 joins the `=` behind an alias's name holds.

The using-ordering phase reorders directives that hold a line break (`/tmp/sk/p9/u1.cs`, `u2.cs`, `u3.cs`: `using⏎System;` moves in front of `using System.Text⏎;`, `using⏎Alpha = System;` in front of `using Zeta = …`, `global⏎using System;` to the top), so joining the head after that phase cannot make the second pass reorder (no FC-010 risk from the order of the two phases).

### Mechanism and candidates

_N/A_ (behavior change). Dispatch the joins key on: `YieldStatementSyntax` (`YieldKeyword`→`ReturnOrBreakKeyword`), `GotoStatementSyntax` of kind `GotoCaseStatement`/`GotoDefaultStatement` (`GotoKeyword`→`CaseOrDefaultKeyword`), `ExternAliasDirectiveSyntax` (`ExternKeyword`→`AliasKeyword`), `UsingDirectiveSyntax` (`GlobalKeyword`→`UsingKeyword`, `UsingKeyword`→`StaticKeyword`/`UnsafeKeyword`, `UsingKeyword` or `UnsafeKeyword`→`Alias.Name`).

FMT-BREAK-070's list checked against every statement and directive whose head is two tokens (question 12): the other heads are joined already (`await foreach`, `await using` by FMT-BREAK-041; `using var` by FMT-BREAK-066; `return ref` by FMT-BREAK-041; `ref readonly`, `scoped ref` by FMT-BREAK-066), are no keyword pair (`checked`/`unchecked`/`unsafe`/`fixed`/`lock`/`if`/`while` + block or `(`), or are named on the other side (`else⏎if`, decision 2) or as follow-ups (`case⏎1:`). The list is complete for its cause.

### Breaking inputs

Failure classes: FC-003, FC-004, FC-005, FC-010, FC-012, FC-017, FC-019, FC-020, FC-021, FC-027, FC-032, FC-038, FC-039, FC-040.

Matrix *Trivia in a gap* (every gap FMT-BREAK-070 joins; FMT-UNSUP-017 refuses all trivia kinds, on any line). Gaps: `yield`→`return`, `yield`→`break`, `goto`→`case`, `goto`→`default`, `extern`→`alias`, `global`→`using`, `using`→`static`, `using`→`unsafe`, `using`→alias name, `unsafe`→alias name. Trivia × line for each: none (joined, also across a blank line); `/* */` on one line (refused); `/* */` on a line of its own (refused); `/** */` (refused); `#if`/`#endif` with disabled text (refused); `#pragma` (refused); end-of-line `//` (refused). The test implementer may cover the trivia axis on a subset of gaps per row of FMT-UNSUP-017 only if one row's reason is shared; the two rows (statement heads, directive heads) each need every trivia member at least once. Existing pins: none found (`rg` for a keyword alone on a line in `tests/` finds only comments in RH5009/RH5019 tests).

Matrix *Parents of the handled node* (the statement or directive): `yield` in a method body, a local function, an accessor body, and an operator body; `goto case`/`goto default` in a switch section of a nested switch; a directive at the top of a file and inside a block-scoped namespace (`using⏎static` inside `namespace N { }`). Form: one line (unchanged) and split (joined). None found.

Further candidates, each with no existing pin found:

- FC-012/FC-003: a switch section whose only multi-line statement is `goto⏎case 2;` — not braced after the join (the switch-case brace phase runs after the line-break phase, so it reads the joined line); the boundary: a section with another multi-line statement keeps its braces.
- FC-003: `else⏎if` keeps its line break (other side); `goto⏎L;` and `using⏎System;` follow question 9's answer; `using⏎global::System;` (the `global` of an alias-qualified name is no directive keyword) follows question 9 too.
- FC-010: every cell under CRLF and a second pass.
- FC-032: whole default test run — no existing formatter or code-fix expectation holds a split head, so none should flip; the validator confirms.

### Surfaces

| Surface | Must change / must stay / not involved |
|---|---|
| Formatter `LineBreakPhase` (the join) | must change |
| Formatter `PrecheckPhase` / `JoinedGapUtilities.GetGap` (refused gaps and reasons) | must change |
| `SwitchCaseBracePhase` | must stay (reads the joined lines) |
| `UsingDirectiveOrderingPhase` | must stay |
| Analyzers | not involved (no rule reports a split head; RH5009/RH5019 are blank-line rules) |
| Code fixes | not involved in code; their results change where they format a node holding the gap (change doc) |
| CLI | not involved in code; new refusal reasons |
| Rule pages | not involved |
| `Reihitsu.Core` | not involved |

### Refuse option

Keep the split heads as written (issue option B): zero production lines, against one more gap kind per row in `JoinedGapUtilities`, two refusal reasons, and their tests. The class is rare: no corpus file holds a keyword alone on a line (`rg '^\s*(yield|goto|extern|global|using)\s*$' src` finds nothing). The maintainer chose the join (1A, 2A) and the declaration (3A), so the refuse option is decided against. Declaring a comment in these gaps unsupported was asked and answered (3A). _No simpler option:_ `JoinedGapUtilities.GetGap` is the existing helper that already decides joined gaps for the join and the precheck alike.

### Output questions

None of my own. On the spec author's open ones:

- **Question 9** — I recommend A. Without it, `using⏎X = …` is joined (2A) while `using⏎System;` keeps `using` alone at the end of its line, and `goto⏎L;` keeps `goto` alone while `goto⏎case 2;` joins: a boundary inside the same head that nothing in 2A's reason supports.
- **Question 10** — no objection to A.

### Internal choices

_None._

### Issue goals

- "Done when: a requirement under `sdd/specs/formatter/line-breaks.md`": stale path — the requirement lives in the area spec `formatter/line-breaks-joins.md` (FMT-BREAK-070). Adjust; no visible change.

### Architecture findings

_None._

### Follow-up candidates

- **A keyword split from its `(` or operand outside the run's pairs** (`/tmp/sk/p2/neighbours.cs`): `if⏎    (x > 0)`, `while⏎    (x > 0)`, `typeof⏎    (int)`, `default⏎    (int)`, and `ref⏎    xs[0]` (a `ref` expression) all stay as written today. Outside the run's issues (2A's list is complete). Damages no code; no corpus hit (`rg '^\s*(if|while|switch|typeof|default|ref)\s*$' src` finds none) → deferred register.
- `else⏎if` keeps `if` at the `else`'s column (FMT-BREAK-070's other-side example). Decision 2 keeps it; damages no code; no corpus hit → deferred register, if the lead wants it recorded at all.

## thoenissen/Reihitsu#2104

### Premise

Real. Caller: CLI and whole-document formatting; code fixes that format an expression holding a range (no rule reports these inputs, per the spec author). `/tmp/sk/p1/premise.cs`: `var r = 1⏎    ..⏎    2;` stays. More ranges kept today (`/tmp/sk/p4/ranges.cs`): `..⏎^1`, `F(1)⏎..⏎F(2)`, a range in a switch-expression arm `1⏎..⏎2`, `(i + 1)⏎..(j - 1)`, and a range as a collection-expression element `[1⏎..⏎2]`, which today explodes to `[⏎1⏎..⏎2⏎]`. The issue's claim "inside an index it is already joined" holds except behind a postfix operator: `ListElementInteriorJoinTests.RangeWrappedBehindAPostfixOperatorKeepsItsLineBreak` pins `values[start++⏎..end]`, `values[start--⏎..]`, `values[index!⏎..end]` as kept.

### Mechanism and candidates

_N/A_ (behavior change). Dispatch: `RangeExpressionSyntax` (`LeftOperand`, `OperatorToken`, `RightOperand`, either operand optional); `SpreadElementSyntax` (`OperatorToken`, `Expression`); `SlicePatternSyntax` (`DotDotToken`, optional `Pattern`).

### Breaking inputs

Failure classes: FC-003, FC-004, FC-005, FC-010, FC-012, FC-013, FC-017, FC-019, FC-020, FC-021, FC-027, FC-032, FC-039.

**A defect of the spec draft (FC-012, two requirements decide one gap): the first token of a slice pattern's pattern.** FMT-BREAK-072 joins the first token of a slice's pattern onto the `..`; FMT-BREAK-022 makes the opening brace of a wrapped property pattern without a type, and the opening parenthesis of a wrapped parenthesized pattern, start their own line — also inside a list pattern, where no `case` label introduces the pattern. FMT-BREAK-041 settles the same clash for `is` and `not` by deferring to FMT-BREAK-022; FMT-BREAK-072 states nothing. Class, enumerated by the token behind the `..` (from the pattern kinds a slice can hold):

| Pattern behind the slice's `..` | Wrapped (spans several lines) | FMT-BREAK-022 on its first token | Clash |
|---|---|---|---|
| property pattern without a type `{ … }` | yes | own line | **yes** |
| parenthesized pattern `( … )` | yes | own line | **yes** |
| positional pattern without a type `( …, … )` | yes | stays on the line of the token in front (FMT-BREAK-041/043) | no |
| list pattern `[ … ]` | yes | stays (as behind `is`) | no |
| typed recursive pattern `T { … }`, `var x`, constant, relational, `not …` | any | first token is no delimiter | no |
| any of them on one line | no | — | no |

For a spread element, no expression has a first token that a requirement starts on its own line (an anonymous object starts with `new`, a nested collection with `[`): no clash. The two failing members are the output question below. Today's output of both (`/tmp/sk/p3/lists.cs`, cells `d` and `e`, stable over two passes) puts the `{` or `(` at column 16, left of the list's own elements at column 25.

Matrix *Trivia in a gap* (FMT-UNSUP-017 refuses all trivia kinds next to a range's `..` and behind a spread's or a slice's `..`). Gaps: range left (`a␣..`), range right (`..␣b`), range with only a right operand (`..␣^1`), with only a left operand (`1..␣;`), spread (`..␣xs`), slice (`..␣var rest`). Trivia × line: none; `/* */` on one line; `/* */` on its own line; `/** */`; `#if`/`#endif` with disabled text; `#pragma`; end-of-line `//`. Other side (not refused): a comment in front of a spread's `..` behind the comma (`[1, /* c */ ..xs]`), inside an operand behind its first token (`(a /* c */ + b)..c`), behind the range (`a..b; // c`). Existing pins: FMT-UNSUP-011 tests do not refuse `1 /* c */ ..2` (it was the other side there); none found for the new rows.

Matrix *Parents of the handled node* (`RangeExpressionSyntax`): behind `=` of a local declaration; equals-value clause of a field; assignment; argument (joined today by FMT-BREAK-015 — must keep its output); element access, also behind a postfix `++`, `--`, `!` (flips the pinned test above); tuple element (joined today by FMT-BREAK-015); parenthesized; return statement; arrow expression of a member; lambda body; switch-expression arm (`/tmp/sk/p4/ranges.cs` cell `d`); collection-expression element (`[1⏎..⏎2]` — the list keeps its one-element-per-line layout, FMT-BREAK-022's "a line break the author wrote counts"); interpolation hole spanning lines. Nesting: a range whose operand holds an element access with a wrapped range (`xs[1⏎..2]⏎..⏎3`). Form: operand on one line; operand spanning several lines (`F(⏎1)⏎..⏎F(2)`, where the argument list joins first). `SpreadElementSyntax` / `SlicePatternSyntax`: top-level list, nested list (`[1, ..⏎[⏎2,⏎3⏎]]` — `..[` joined, the inner list exploded, as today's output of the joined input in `/tmp/sk/p5/joined.cs` shows), a slice in a `case` label's list pattern.

Further candidates:

- FC-003 boundaries: `xs[..]`, `_ => ..` (no gap); `[1, ..]` (slice without pattern, no gap); touching dots (`1⏎..⏎.5` and `[..⏎..5]` — one space, FMT-BREAK-031).
- FC-013: RH5305 on `[1, ..⏎xs]` (change doc lists the new fix result); RH5306 does not report the list-pattern cells.
- FC-010: CRLF and second pass for every cell.
- FC-032 / existing pins the run flips: `ListElementInteriorJoinTests.RangeWrappedBehindAPostfixOperatorKeepsItsLineBreak` (three rows; answered pattern of 4A, the lead must confirm it before the test changes).

### Surfaces

| Surface | Must change / must stay / not involved |
|---|---|
| Formatter `LineBreakPhase` (joins) | must change |
| Formatter `PrecheckPhase` / `JoinedGapUtilities` | must change |
| `ListElementInteriorJoinRewriter` (FMT-BREAK-015 cedes the range gaps) | must change, or must stay with the same output — the spec now names FMT-BREAK-071 the one owner inside a list element |
| `HorizontalSpacingPhase` (FMT-SPACE-040, FMT-SPACE-002) | must stay |
| RH5305 code fix | not involved in code; result changes (change doc) |
| Other analyzers | not involved (no layout or spacing rule reads a range, spread, or slice; `rg` finds only RH3002) |
| CLI, rule pages, `Reihitsu.Core` | not involved (CLI gains reasons) |

### Refuse option

Keep the `..` as written outside lists (issue option C): zero production lines against two new gap kinds and three refusal reasons. Rare: no corpus file wraps at a range's `..`; the corpus's five spreads (e.g. `src/Reihitsu.Playground/PlaygroundHighlighter.cs:469`, `src/Reihitsu.Tooling/FixtureRunner.cs:284`) are written on one line as `.. x`. Decided against by 4A and 5A. For the clash above, the refusal option is the cheap one: FMT-BREAK-022 keeps deciding, as it does behind `is` and `not` (option A below), which needs no new mechanism.

### Output questions

**1 · Formatter · a slice pattern whose pattern is a wrapped property pattern or parenthesized pattern** (`shape`; neighbours of question 5)

Input:
```csharp
class C
{
    void M(object o)
    {
        var d = o is [1, ..
            {
                Length: 2
            }];
        var e = o is [1, ..
            (
                not null)];
    }
}
```

Before (`main`), stable:
```csharp
class C
{
    void M(object o)
    {
        var d = o is [
                         1,
                         ..
                {
                    Length: 2
                }
                     ];
        var e = o is [
                         1,
                         ..
                (
                    not null
                )
                     ];
    }
}
```

After, A — the brace and the parenthesis keep their own line, as behind `is` and `not`: as before (the `..` stays alone on its line, the `{` and `(` at column 16).

After, B (recommended) — the pattern joins the `..`, as for every other pattern behind it; the shape below is derived from the requirements, not run (the spec author derives the columns):
```csharp
        var d = o is [
                         1,
                         .. {
                                Length: 2
                            }
                     ];
```
and `.. (` alike for `e`. Both sides of the boundary: a list pattern (`..[`), a positional pattern (`..(1, 2)`), and any pattern on one line join under either option; behind `is` and `not`, the brace keeps its own line under either option.

Why B: `..` alone on its line is the shape 5A removes, and the slice's pattern is one element with its `..`; B adds one exception to FMT-BREAK-022's brace rule, A adds a deferral to FMT-BREAK-072 like FMT-BREAK-041's.

### Internal choices

- **Spacing behind a spread's or a slice's `..` after the join.** The spec's outputs `..xs` and `..var rest` follow FMT-SPACE-002 (a pair no rule decides keeps the join's separator, none), so they are decided by unchanged requirements. Two facts the lead should weigh: question 5's *Why* said "`..var rest` without a space is today's output for that pattern written on one line", which holds only for input written without a space — `..  var r` and `..  xs` give `.. var r` and `.. xs` today (`/tmp/sk/p6/sp.cs`); and the open issue thoenissen/Reihitsu#2358 (milestone 1.9.0, `agent-filed`) proposes one space behind every spread's and slice's `..`, stating that the maintainer decided a spread keeps a space. If #2358 lands, the run's examples become `.. xs` and `.. var rest`. Recommend: keep the draft on FMT-SPACE-002 and name #2358 in the PR, rather than pulling it in.
- The comment next to a range's `..` inside an element access (`xs[i /* c */ ..j]`), the most common place of a range, was not shown in question 6; it follows 6A's statement ("next to a range's `..`, on any line") with one output, so I treat it as answered — the lead records it.

### Issue goals

- "Done when: a requirement under `sdd/specs/formatter/line-breaks.md`": stale path (FMT-BREAK-071/072 live in `line-breaks-joins.md`). Adjust; no visible change.
- The issue's framing "inside an index it is already joined" is incomplete (postfix-ended operands are kept today); the run changes that, per the answered pattern of 4A.

### Architecture findings

_None._

### Follow-up candidates

- If question 1 above is answered A: the `{` or `(` of a wrapped property or parenthesized pattern behind a slice's `..` stands at the statement's continuation column, left of the list's elements (`/tmp/sk/p3/lists.cs`, cell `d`: `{` at column 16, elements at 25). Damages no code; no corpus hit → deferred register. Under B the shape disappears.

## thoenissen/Reihitsu#2108

### Premise

Real. Caller: CLI and whole-document formatting; code fixes that format a member holding the `;` (RH5401, RH5419, RH5110 named in the change doc). `/tmp/sk/p1/premise.cs`: `using System⏎    ;`, `public abstract void M()⏎        ;`, `record R(int X)⏎    ;` stay. More, kept today (`/tmp/sk/p7/kept.cs`): `int this[int i]⏎    => i⏎    ;` gives `int this[int i] => i⏎        ;` (the arrow joins, the `;` does not). With a comment in front of the `;` on its own line (`/tmp/sk/p7/semi.cs`), the property-initializer `;` (`int Q { get; } = 5 // c⏎;`) and the delegate `;` stay below the comment today: the existing join refuses across a comment.

The issue's claim "a getter's `get⏎;` already is [joined]" holds only for an accessor list the formatter puts on one line (`/tmp/sk/p8/acc.cs`: `int W { get⏎; }` → `int W { get; }`, but `int U⏎{⏎[Obsolete] get⏎;⏎set;⏎}` keeps `get⏎;`).

### Mechanism and candidates

_N/A_ (behavior change). Dispatch (syntax types whose `SemicolonToken` ends a declaration or a directive): `UsingDirectiveSyntax`, `ExternAliasDirectiveSyntax`, `FileScopedNamespaceDeclarationSyntax`, `BaseFieldDeclarationSyntax` (field, event field), `DelegateDeclarationSyntax`, `PropertyDeclarationSyntax` (initializer or expression body), `IndexerDeclarationSyntax` (expression body), `BaseMethodDeclarationSyntax` (method, constructor, destructor, operator, conversion operator — no body, or an expression body the formatter keeps), `AccessorDeclarationSyntax` (no body or expression body), `TypeDeclarationSyntax` (class, struct, interface, record, record struct, union with `;`); excluded: `BaseTypeDeclarationSyntax`/`BaseNamespaceDeclarationSyntax` `;` behind `}` (FMT-STRUCT-031), `LocalFunctionStatementSyntax` (statement, FMT-BREAK-051), `EmptyStatementSyntax`. FMT-BREAK-009's list covers every member.

### Breaking inputs

Failure classes: FC-003, FC-004, FC-005, FC-010, FC-012, FC-013, FC-017, FC-019, FC-020, FC-021, FC-025, FC-027, FC-028, FC-032, FC-038, FC-039, FC-040, FC-041, FC-043.

Matrix *Trivia in a gap* (gap in front of each declaration's `;`; a comment refuses, a directive and disabled text stay supported and stop the join — FC-005 is the key class: a guard that refuses comments must not refuse directives). Trivia × line: none (joined, also across a blank line); `/* */` on one line (refused); `/* */` on its own line (refused); `/** */` (refused); `///` written behind code (refused, in both documentation modes — FC-040); end-of-line `//` (refused); `#if`/`#else`/`#endif` with disabled text (supported, `;` keeps its line below the group); `#pragma` pair (supported, same). One row per declaration kind of the dispatch list at least for "none", "end-of-line `//`", and "`#if` group"; property initializer and bodyless accessor follow question 11's answer.

Matrix *Parents of the handled node*: a member in a class, an interface, an abstract class, a partial class (`partial void O()⏎;`), a nested type (FC-039); a using directive at file level and inside a block-scoped namespace; an extern local function inside a lambda body (FC-039).

FC-038 (a phase writes the refused shape) — probed, holds today for every producer I found (`/tmp/sk/p10/fc38.cs`): the accessor conversion and the get-only conversion put a comment behind the new `;` (`int P => _v; /* c */`, `get => _v; /* s */`), and the empty-type conversion keeps the braces of `class D /* d */ { }` and `record E(int X) /* e */⏎{⏎}`, while `record F(int X)⏎{⏎} /* f */` becomes `record F(int X); /* f */`. Pin these as tests of the refused shape's other side (none found).

Further candidates, each with no existing pin found unless named:

- FC-012: the `;` behind a constraint clause (`void G<T>() where T : class⏎;` and `class D<T> : B⏎where T : class⏎;`) — the constraint layout breaks before `where` and must leave `class;` joined; RH5110's fix agrees (RH5110-003, FC-013).
- FC-012 / output question 2 below: the accessor `;` with an attribute on the accessor in a list the author wrote on one line.
- FC-025: a method, an operator, and a constructor whose expression body the formatter keeps — behind a directive it cannot carry (FMT-STRUCT-007) and an `async` method of an unknown task type (FMT-STRUCT-025) — with `;` on its own line (joined); `int this[int i]⏎=> i⏎;` (joined; RH5419's fix now offered).
- FC-027: the `;` behind a multi-line parameter list, a multi-line initializer value (`= new()⏎{⏎…⏎}⏎;`, joined today — must stay), a multi-line expression body (chain).
- FC-003 boundaries: an empty statement's `;`; `};` behind a type's closing brace (removed); `L:⏎;`.
- FC-028/FC-041/FC-043: RH5401 on `int Q⏎=> 2 /* c */;` (withheld; it asks `FindUnsupportedSyntax` on the property, the node it formats); a node-level input that holds the expression but not the `;` is not refused.
- FC-032 — existing tests whose expected value the run flips (the test implementer updates, not adds): `GetOnlyMemberExpressionBodyTests` (line 873, `get => _value /* c */;` converted), `RH3209GetOnlyPropertiesShouldUseAnExpressionBodyAnalyzerTests` (line 476, fix result), `UnsupportedExpressionBodyArrowCommentTests` and `UnsupportedExpressionBodyArrowLeadingCommentTests` (other side `int D => 1 /* c3 */;`), `DocumentationCommentRequirementTests` (line 84, `int A => 1 /// stray⏎;`), `StrandedDocumentationTokenSpacingTests` (lines 57, 84, and 203 — the last is the delegate `delegate void D()    /// stray⏎;` of FMT-SPACE-001's old example), and the RH5401/RH5419/RH5110 tests that pin "no fix" or a kept `;` below a clause. `LineBreakRequirementTests` holds the FMT-BREAK-009 test to extend.

### Surfaces

| Surface | Must change / must stay / not involved |
|---|---|
| Formatter `LineBreakPhase` (declaration `;` join) | must change |
| Formatter `PrecheckPhase` / `JoinedGapUtilities` | must change |
| Accessor-list layout (FMT-BREAK-024) | must stay for one-line lists; see output question 2 and the architecture finding |
| Structural transforms (FMT-STRUCT-004/005/009/014/017) | must stay (FC-038 probes hold) |
| RH5401, RH5419, RH5110 code fixes | not involved in code; results change (fix offered / `;` joined) |
| RH3209, RH3210 code fixes | not involved in code; withheld for a comment in front of the getter's `;` |
| RH5113 analyzer and fix | must stay (scope unchanged; P11) |
| RH5113 rule page | output question 3 |
| CLI | not involved in code; new refusal reason |
| `Reihitsu.Core` | not involved |

### Refuse option

Keep the `;` as written (issue option B): zero production lines against widening one join to about ten declaration kinds and one precheck row. Rare: no corpus file holds a `;` alone on a line (`rg -U '//[^\n]*\n\s*;\s*$' src` and `rg '\*/\s*;' src` find no declaration). Decided against by 7A; the comment declaration by 8A.

### Output questions

**2 · Formatter · the `;` of an attributed accessor, in a list written on one line** (`shape`; neighbour of question 7's answered pattern for accessors)

Input:
```csharp
using System;

class C
{
    int S { [Obsolete] get
        ; set; }
}
```

Before (`main`), stable — the line break in front of `;` makes the list span several lines:
```csharp
using System;

class C
{
    int S
    {
        [Obsolete]
        get
            ;
        set;
    }
}
```

After, A (recommended) — the joined line break no longer decides the layout, and the list stays on one line, as `int T { [Obsolete] get; set; }` does today:
```csharp
using System;

class C
{
    int S { [Obsolete] get; set; }
}
```

After, B — the line break still counts, and the list is laid out over several lines with `get;` joined:
```csharp
using System;

class C
{
    int S
    {
        [Obsolete]
        get;
        set;
    }
}
```

Both sides: without the attribute (`int W { get⏎; }`), the list is on one line under both options (today too); with the line break between `[Obsolete]` and `get` (`int U`), the list spans several lines under both options.

Why A: FMT-BREAK-024 records the maintainer's reason that a line break the phase joins no longer shows in the output and so does not decide the layout; the draft's FMT-BREAK-009 does not say whether its accessor join comes before that judgment.

**3 · Rule page · RH5113 Declaration semicolon must stay on the declaration line — the sentence on expression-bodied properties**

Input: `documentation/rules/RH5113.md`, line 14.

Before (`main`):
```text
An expression-bodied property is not covered. Its semicolon terminates the expression body rather than the declaration, and that body is allowed to wrap onto its own line, so the semicolon is left where you put it.
```

After, A (recommended):
```text
An expression-bodied property is not covered. Its semicolon terminates the expression body rather than the declaration.
```

After, B: unchanged (the spec author's draft).

Why A: after this run the formatter joins that `;`, so "allowed to wrap onto its own line … left where you put it" tells the user the opposite of what `reihitsu-format` writes. RH5113-001's *Why* carries the same clause; that is spec wording and the lead's.

On the spec author's open question 11: I recommend A. It states the refused gap by its cause — every `;` FMT-BREAK-009 joins, the fields' and event fields' left to FMT-UNSUP-004 — instead of the list that misses the two. Under B, FMT-BREAK-009's third condition ("a comment in the gap is refused …, so the join never meets one") becomes false for those two `;` and must say that the join stops at the comment, as today's output in `/tmp/sk/p7/semi.cs` shows.

### Internal choices

- **The property's, indexer's, and accessor's expression-body `;` with a comment (`int P => 1 /* c */;`, `get => _v /* c */;`).** Question 8's table did not show this row; its header covered "every row question 7 joins", which includes it, so 8A decides it (refused). It reverses an exemption FMT-UNSUP-017 recorded before ("refusing it would refuse files and delete nothing"), and it flips every test listed under FC-032 except the delegate row and the RH5401/RH5419/RH5110 ones, and the RH3209/RH3210 fix. I count it as decided; the lead may want to name it in the PR's review notes.

### Issue goals

- "Done when: a requirement under `sdd/specs/formatter/line-breaks.md`": stale path (FMT-BREAK-009 lives in `line-breaks-joins.md`). Adjust; no visible change.
- "including a comment or directive in front of the `;`": keep — covered by the trivia matrix above.

### Architecture findings

**Which `;` that ends a declaration is a joined gap — decided in three places.** After this change, the gap in front of a declaration's `;` is a gap of FMT-UNSUP-017's table, and `sdd/formatter-architecture.md` (precheck row) states that those gaps "are stated once in `JoinedGapUtilities.GetGap`, which the line-break phase's joins read as well, except for two" (the indexer's `[` and the parameter list's `(`). Today the declaration `;` is joined by `DeclarationSemicolonLineBreakRewriter`, which picks its declarations by its own `Visit…` overrides (field, event field, delegate, property with initializer) and does not read `GetGap`; the accessor `;` of a one-line list is joined by `AccessorListLayout.CollapseAccessorTokensToSingleLine`; and the precheck's `;` refusal is `JoinedGapUtilities.GetSemicolonGap`. The spec draft already shows the drift: FMT-BREAK-009 joins the property-initializer and bodyless-accessor `;`, FMT-UNSUP-017's new row leaves them out (question 11), and FMT-BREAK-009 and FMT-BREAK-024 both claim the accessor `;` of a one-line list. The architecture-doc sentence is unchanged in the diff, so after the change either the decision has one owner the joins and the precheck read, or that sentence names a third exception. The lead decides before tests are written.

### Follow-up candidates

- **RH5113's scope against its own construct.** RH5113 "reports the terminating semicolon of a member declaration" but only for a field, an event field, a delegate, and a property with an initializer; the formatter now also joins the `;` of a method, constructor, operator without a body, a type declared with `;`, a using directive, and an expression body's `;`. Under P11 the members that are member declarations are the rule's own gap (a behavior change of RH5113); directives and namespaces are a different construct (new-rule candidate). Damages no code; no corpus hit → deferred register.

## Whole run

- No build or test run; every fact above is a `scripts/format.sh` run on 7be1b32 with the fixture named.
- Open output questions from this handover: 1 (#2104, slice pattern's brace), 2 (#2108, attributed accessor's `;`), 3 (#2108, RH5113 rule page). All `shape`-level and batchable with the spec author's questions 9–11 before the test implementer.
- Answered patterns the lead should record or ask (from the spec author and from me): `using⏎unsafe` (2A), `xs[i++⏎..j]` / `i!⏎..j` (4A; flips a pinned test), the bodyless accessor's `;` in a multi-line list (7A), a comment next to a range's `..` inside an element access (6A), the property's/indexer's/accessor's expression-body `;` with a comment (8A).
- One architecture finding (#2108) for the lead before the test implementer.
