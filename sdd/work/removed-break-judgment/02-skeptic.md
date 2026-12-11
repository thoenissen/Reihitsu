Role: skeptic
Commit: ee466c5
Verdict: #2149: output question; #2146: proceed

My prompt carried no intended fix, suspected cause, or hoped-for verdict. I read the issues' goals as proposals because both issues are `agent-filed`. The two issue comments ("Triage 2026-12-07, decided by the maintainer") carry the agent footer. Under `sdd/policy.md`, *Issue intake*, that makes them agent text. The #2148 output they mention is still decided, because the merged change doc `sdd/changes/2026-12/attribute-join-list-unwrap.md` (PR #2167) records it.

Every fixture below was written to `/tmp/skeptic-rbj/`, compiled with `scripts/compile-fixture.sh` (all compile except `G3`, which needs `/unsafe` and is a parse-only fact), and formatted twice with `scripts/format.sh <dir>`, comparing the first and second pass. The failing fixtures were rerun under CRLF and gave the same result.

## thoenissen/Reihitsu#2149

### Premise

Part of the premise is stale and part is real.

- **Stale.** The issue was filed on 2026-12-07 at 13:31 UTC. It describes three judgments. Two of them have since been merged into one:
  - #2147 (0bbb05c, merged 2026-12-07 16:56 UTC) moved index lists from `IsMultiLineAfterAttributeFormatting` to `IsMultiLineAfterLaterJoins`.
  - #2167 (62dc348, 2026-12-08) reduced `HasElementSplitSignal` to `HasLeadingEndOfLine(first token) || IsMultiLineAfterLaterJoins(element)`.
  - On ee466c5, argument lists, attribute-argument lists, parameter lists, index lists, and indexer parameter lists all predict with `IsMultiLineAfterLaterJoins` (`LineBreakListRewriter.cs`, lines 368, 616, 838).
  - The issue's description of index lists ("`IsMultiLineAfterAttributeFormatting` ...") therefore no longer holds.
- **Real.** Two differences remain, and each has a failing class.
  - **D1.** Angle-bracket lists (`VisitTypeArgumentList`, `VisitTypeParameterList`, `VisitFunctionPointerParameterList`, through `CollapseDelimitedListToSingleLine`, line 495) still judge an element with `IsMultiLineAfterAttributeFormatting`, which leaves out the chain layout.
  - **D2.** `CanSafelyCollapseInteriorList` (index lists, indexer parameter lists, angle lists, lines 249–270) requires an element to be multi-line *as it entered the visit* and also after the later joins. `HasElementSplitSignal` (argument, attribute-argument, and parameter lists) asks only the second question.
- **Caller.** Whole-document formatting (CLI `reihitsu-format`) reaches both D1 and D2. So does every code fix whose formatted node contains such a list.

D1 is a type-parameter list whose element's attribute argument holds a member access the chain layout joins. It is not idempotent (FMT-PIPE-004) and breaks FMT-BREAK-014 (both texts) and FMT-BREAK-063. Fixture `/tmp/skeptic-rbj/orig/F1.cs`:

```csharp
using System;

class A : Attribute
{
    public A(int x)
    {
    }
}

class C<[A(int
    .MaxValue)] T,
    U>
{
    void M<[A(int
        .MaxValue)] V,
        W>()
    {
    }
}
```

First pass:

```csharp
class C<[A(int.MaxValue)] T,
        U>
{
    void M<[A(int.MaxValue)] V,
           W>()
```

The second pass changes it again, to `class C<[A(int.MaxValue)] T, U>` and `void M<[A(int.MaxValue)] V, W>()`.

D2 is an index-list element that holds the line break the phase writes behind a lambda's attribute list. Whether the list is joined then depends on which step removed another line break inside the element. This breaks FMT-BREAK-014 ("The one line break the phase writes that does not count is the one behind the attribute list of a lambda"; removed line breaks do not count) and the new FMT-BREAK-063 ("whichever requirement of this phase makes the join"). The output is stable but wrong. Fixture `/tmp/skeptic-rbj/h0/H1.cs`, body of `M(C m)`; `C` declares `int this[Func<int, int> f, int j]`, `int this[Func<int, int, int> f, int j]`, and `int N(int x)`; `class A : Attribute;`:

```csharp
_ = m[[A] (int x) => x,
    1];
_ = m[[A] (int x) => N(
    x),
    1];
_ = m[[A] (int x) => N(x
    ),
    1];
_ = m[[A] (int x) => x
    .GetHashCode(),
    1];
_ = m[[A] (int x, [A]
    int y) => x,
    1];
_ = m[[A] (int x) =>
    x,
    1];
```

First pass, which stays unchanged on the second pass:

```csharp
_ = m[[A]
      (int x) => x, 1];
_ = m[[A]
      (int x) => N(x),
      1];
_ = m[[A]
      (int x) => N(x), 1];
_ = m[[A]
      (int x) => x.GetHashCode(),
      1];
_ = m[[A]
      (int x, [A] int y) => x,
      1];
_ = m[[A]
      (int x) => x, 1];
```

Rows 2, 4, and 5 stay wrapped. Rows 1, 3, and 6 are joined. In rows 2 and 3 the element ends up as the same text, `(int x) => N(x)`.

### Mechanism and candidates

**Mechanism D1.** An angle-bracket list judges whether an element spans lines after attribute formatting only. So a line break that the chain layout removes later in the same pass counts on the first pass and not on the second.

**Mechanism D2.** An index list counts a line break the phase writes inside an element exactly when the element was multi-line on entry to `LineBreakListRewriter`. An element is multi-line on entry when a line break in it is removed only by:
- `LineBreakListRewriter` itself (a nested list's join),
- the attribute join, or
- the chain join.

Such a line break is not one that an earlier rewriter removed.

**Dispatch.** `LineBreakPhase.CreateRewriters` sets the order. `LineBreakListRewriter` runs 10th, so it sees the joins of rewriters 1–9.

Rewriters after it:
- `PropertyLayoutLineBreakRewriter`, `GenericConstraintLineBreakRewriter`, `DeclarationBraceLineBreakRewriter`, `MemberLineStartRewriter`: act on declarations. Inside a list element they are reachable only inside a lambda block, which already spans lines.
- `AttributeTargetFormattingRewriter`: joins and writes. Predicted.
- `BinaryOperatorLineBreakRewriter`, `TernaryLineBreakRewriter(false)`: move line breaks but never bring a multi-line node down to one line (`NormalizeBinaryOperatorPosition`, `NormalizePatternChain`, `NormalizeTernaryOperatorPosition` read).
- `ChainLineBreakRewriter`: joins and writes. Predicted.
- `SwitchCaseWhenLineBreakRewriter`: statements only.
- `ArrayInitializerBraceLineBreakRewriter`: writes only. Grep finds no collapse.

So only the attribute and chain rewriters remove a line break inside a list element after the list rewriter. Every list kind must predict both.

Element judges (`LineBreakListRewriter.cs`):

| List kind | Visitor | Judgment |
|---|---|---|
| argument, attribute-argument, parameter (and an indexer parameter list that is not joined) | `VisitArgumentList`, `VisitAttributeArgumentList`, `VisitParameterList`, `VisitBracketedParameterList` → `HasElementSplitSignal` | after later joins |
| index (`ElementAccessExpressionSyntax`, `ElementBindingExpressionSyntax`, `ImplicitElementAccessSyntax`) | `VisitBracketedArgumentList` → `CanSafelyCollapseBracketedArguments` | as written on entry **and** after later joins |
| indexer parameter list, the join | `VisitBracketedParameterList` | as written on entry **and** after later joins |
| type argument, type parameter, function-pointer parameter | `CollapseDelimitedListToSingleLine` | as written on entry **and** after attribute formatting only |

Other constructs FMT-BREAK-063 names, each with its judge and its order:
- Conditional expression: `TernaryLineBreakRewriter(false)`, 18th. Only rewriters that act inside blocks follow it.
- Array initializer: `ArrayInitializerBraceLineBreakRewriter`, last.
- Constraint clause: `GenericConstraintLineBreakRewriter`, 12th. Its constraints hold no attribute or expression, so the later attribute and chain joins cannot reach it.
- FMT-BREAK-022 constructs: judged before the joins, so for them the removed line break counts. Spot-checked: a parenthesized pattern `o is (>⏎1 or 2)`, a complex element initializer `{ { N⏎(i), 2 } }`, and a property pattern `C { P: >⏎1 }` each got one element per line on the first pass and were stable (`/tmp/skeptic-rbj/r`).

I found no join that breaks FMT-BREAK-063's "every join" principle in the spec itself. D1 and D2 are code defects against it.

### Breaking inputs

Failure classes: FC-010 (D1), FC-015 and FC-016 (one decision, three judges, sibling list kinds), FC-027 (D2 through a nested list), FC-019 and FC-021 (a comment in the removed gap), FC-028 (an index list as a node-level root), FC-046 (cost of the predictions).

**D1 class matrix.** Axes:
- Owner: class, struct, interface, record, record struct, delegate, method, local function, type argument list, function-pointer parameter list.
- Element: first or later.
- Line break between elements: present or absent.
- Gap: no trivia, or a comment.

| Cell | Fixture | Result |
|---|---|---|
| class, method, first element, wrapped between elements | F1 | **fails** (pass 2 joins) |
| delegate, local function | G1 | **fails** |
| method with the attribute list also on its own line (`[A(int⏎.MaxValue)]⏎V,⏎W`) | G1 `Q` | **fails** |
| struct, interface, record, record struct | S1 | **fails** |
| later element `class C5<T,⏎[A(int⏎.MaxValue)] U>` | K1 | **fails** |
| no line break between elements `class C4<[A(int⏎.MaxValue)] T, U>` | K1 | holds |
| `//` comment in front of `.MaxValue` | K1 `C6` | holds (`InteriorContainsCommentOrDirective` keeps the list) |
| nested attribute-argument join `<[A(⏎1)] T,⏎U>`, `<[A(1⏎)] T,⏎U>`, attribute join `<[A(1)]⏎T,⏎U>` | K1 | holds |
| type argument list, function-pointer parameter list | G2, G3 | no member: an element holds only a type, so neither an attribute nor a member-access expression can stand in it in compiling code. The type joins checked there (`int⏎[]`, `int⏎?`, `System⏎.String`, `global⏎::`, `int⏎*`) hold |

Coverage: none found. No test holds `<[A(...⏎.Member)] T,` in any form; `TypeParameterSplitAttributeListSinglePassTests` covers only the attribute join.

**D2 class matrix.** Axes:
- Where the removed line break stands, by its remover:
  - an earlier rewriter (`=>⏎x`);
  - the nested list's join behind `(` (FMT-BREAK-012);
  - a nested `)` (FMT-BREAK-059, removed before the list rewriter);
  - a chain join (FMT-BREAK-061);
  - a parameter's attribute join (FMT-BREAK-062).
- Where the phase-written line break stands: behind the lambda's attribute list in the element; inside a nested call that line break splits.
- Index parent: element access, conditional element access, implicit element access.

| Cell | Fixture | Result |
|---|---|---|
| `=>⏎x` | H1 row 6 | holds (pinned: `IndexListElementJudgedAsThePhaseLeavesItTests.LineBreakWrittenBehindALambdaAttributeListOfAJoinedElementLeavesTheIndexListJoined`) |
| `N(x⏎)` | H1 row 3 | holds (none found) |
| `N(⏎x)` | H1 row 2 | **fails** |
| `x⏎.GetHashCode()` | H1 row 4 | **fails** |
| `(int x, [A]⏎int y)` | H1 row 5 | **fails** |
| nested call split by the written line break, no removed line break: `m[N([A] (int x) => x, 1),⏎2]` → `m[N([A]⏎(int x) => x,⏎1), 2]` | Q1 row 4 | holds (pinned: `ListElementAttributeLayoutSinglePassTests.IndexerArgumentCallWithAttributedLambdaCollapsesIndexerInOnePass`) |
| the same with `N(⏎[A] ...` | Q1 row 5 | **fails**: `1),⏎2]` |
| conditional element access `m?[[A] (int x) => N(⏎x),⏎1]` | T1 | **fails**; `m?[[A] (int x) => N(x),⏎1]` holds |
| implicit element access `new C { [[A] (int x) => N(⏎x),⏎1] = 2 }` | T1 | **fails**; the variant without the line break holds |
| indexer parameter list, angle lists | — | no member: no lambda can stand there, and no other rewriter after the list rewriter writes a line break inside an element that is on one line |

Which output the failing D2 cells must have depends on the output question below.

**Matrices that apply** (`failure-classes.md`, *Matrices for every change*):
- *Trivia in a gap* applies to the removed gap that the judgment inspects. The cells are: none, `/* */`, `/** */`, `#if…#endif` with disabled text, `#pragma`, each on the same line, on its own line, and as an end-of-line `//` on the joined line. Existing coverage:
  - index lists: `IndexListElementJudgedAsThePhaseLeavesItTests` (block comment, end-of-line comment, and pragma in front of a chain link);
  - argument lists: `MemberAccessInsideListElementTests` (`BlockCommentOnTheFirstLinkLineKeepsListOneArgumentPerLine`, `DocumentationBlockCommentEndingTheRootLineKeepsListOneArgumentPerLine`, `PragmaDirectiveInFrontOfFirstLinkKeepsListOneArgumentPerLine`, `DisabledTextInFrontOfFirstLinkKeepsListOneArgumentPerLine`, `EndOfLineCommentBehindCommaKeepsListOneArgumentPerLine`);
  - angle lists: `WrappedAngleBracketListTests` (line comment, block comment, directive, disabled text).

  Not found: any comment or directive in the chain gap inside a type parameter's attribute argument (the D1 cells), and a `/** */` or `#if` in the D2 cells.
- *Cost on the analyzer path* applies if the change alters which predictions run per element. Code fixes reach this rewriter through `ReihitsuFormatter`. Axes: list length, and nesting depth of lists inside elements (each level re-runs the predictions on its elements). Existing: `LongExpressionCostTests.ArgumentListGrowsLinearly` and `ArgumentListsNestedAroundAnAttributedLambdaCostAboutAsMuchAsAroundAJoinedParameter`. None found for index-list depth, type-parameter-list length, or nested type-argument depth.
- *Both sides of a removed token*, *Parents of the handled node*, and the remaining matrices: not applicable (no token is removed, and no rule or code fix changes).

**Other candidate inputs.**
- The three FMT-BREAK-063 examples: none found carrying the tag. `RequirementCoverageTests` fails until one exists (01-spec-author.md).
- An index list as the node-level root (`RootConstruct.ElementAccessArguments`): `ReihitsuFormatterDetachedRootTests` (line 237, FMT-BREAK-014) pins one such case.

### Surfaces

| Surface | Must change / must stay / not involved |
|---|---|
| `LineBreakListRewriter` (formatter, line-break phase) | must change: D1, and D2 once the question is answered |
| `AttributeTargetFormattingRewriter`, `ChainLineBreakRewriter` | must stay: they are the predicted owners, and their own output does not change |
| Other rewriters of `LineBreakPhase`, phase order | not involved |
| `ReihitsuFormatter` node-level entry points | not involved: no entry point predicts anything here (question 10) |
| Analyzers | not involved. `scripts/apply-fix.sh --diagnostics-only RH5307` on both index-list outputs (`m[[A]⏎(int x) => N(x),⏎1]` and `…N(x), 1]`) reports nothing under LF or CRLF. No layout rule judges a wrapped type parameter list (RH5046 is about comments only) |
| Code fixes | not involved; they inherit the formatter's output |
| `Reihitsu.Core` | not involved: no helper there decides whether an element spans lines (`rg` found only formatter-local helpers) |
| Spec `line-breaks.md` | changed by the spec author; may change again with the answer below (FMT-BREAK-014's lambda exception, FMT-BREAK-013) |
| Rule pages, CLI | not involved |
| Tests | must change: the FMT-BREAK-063 examples, the D1 cells, and the D2 cells; under answer B, the pinned tests listed below |

### Refuse option

- **Refuse #2149's code goal.** Keep the three judges as they are, at a cost of 0 lines. D1 stays: the first pass leaves the list wrapped and the second joins it, which breaks FMT-PIPE-004 for every type-parameter owner. D2 stays as the inconsistent layout above. Both input classes are rare:
  - D1 needs an attribute with a wrapped member-access argument on a type parameter, in a type parameter list wrapped between elements;
  - D2 needs an attribute on a lambda inside an index.

  The requested change works inside one file, with predictors that already exist. D1 needs only that angle lists predict the same later joins as every other list kind. It adds no mechanism, so refusing D1 saves nothing. Leaving the type parameter list as written would itself need a new guard.
- **Refuse D2 under reading A.** Under A, the judgment needs the element after the later joins but without the line breaks the attribute formatter writes behind a lambda's list. Today no predictor separates the two: the same rewriter both joins and writes. If the implementer finds that this needs more than a cheap check, the class is rare and is refused (`sdd/policy.md`, *Special cases do not grow the source*). The refusal keeps today's wrapped layout for H1 rows 2, 4, 5 and Q1 row 5 and records that gap in FMT-BREAK-014. Under B or C, no refusal is needed: the "as written on entry" precondition goes away for index lists.
- **Declare a shape unsupported (escalation 10).** The shape would be an attribute list of a lambda expression anywhere from the `[` through the `]` of the bracketed argument list of an element access, a conditional element access, or an implicit element access, at any depth, with no exceptions.
  - It would delete FMT-BREAK-014's exception sentence ("the one line break the phase writes that does not count…") and the "as written on entry" precondition in `CanSafelyCollapseInteriorList` for index lists. The precondition serves no other cell found.
  - It would refuse files that hold, for example, `dict[[Attr] x => x]`. That is very rare, but it refuses whole files.
  - Recommendation: do not declare. Answer B or C deletes the same special case without refusing a file, and answer A keeps it at the size of one sentence and one precondition.
- **Narrower option.** Fix D1 only and leave the judges otherwise apart. Under answer A, with D2 refused, that is the whole code change. Under B or C, one judgment for every list kind costs about as much as D1.

### Output questions

**shape** — Within this run's issues, for three reasons:
- #2149 asks for one judgment for every list kind, and the only remaining difference between list kinds is whether the line break the formatter writes behind a lambda's attribute list counts. D2 shows that today's code does not apply even the current reading consistently.
- FMT-BREAK-014 can be read two ways for a call nested in the index that the written line break splits:
  - literally, only the line break behind the attribute list is exempt, and the commas the phase writes in the nested call count ("A line break the phase writes inside the element counts as well");
  - the pinned tests (`ListElementAttributeLayoutSinglePassTests.IndexerArgumentCallWithAttributedLambdaCollapsesIndexerInOnePass`) exempt those commas too.
- The test implementer needs the D2 cells' expected output.

The spec author's follow-up candidate is the same question, so I recommend asking it in the first batch, not filing it.

**1 · Formatter — a lambda with an attribute list inside a wrapped index**

Input:
```csharp
_ = m[[A] (int x) => x,
    1];
_ = m[[A] (int x) => N(
    x),
    1];
_ = m[N(
    [A] (int x) => x, 1),
    2];
_ = m[N([A] (int x) => x, 1)
    ];
_ = m[[A] (int x) => x, 1];
P([A] (int x) => x, 1);
```

Before (`main`):
```csharp
_ = m[[A]
      (int x) => x, 1];
_ = m[[A]
      (int x) => N(x),
      1];
_ = m[N([A]
        (int x) => x,
        1),
      2];
_ = m[N([A]
        (int x) => x,
        1)];
_ = m[[A]
      (int x) => x, 1];
P([A]
  (int x) => x,
  1);
```

After, A (recommended):
```csharp
_ = m[[A]
      (int x) => x, 1];
_ = m[[A]
      (int x) => N(x), 1];
_ = m[N([A]
        (int x) => x,
        1), 2];
_ = m[N([A]
        (int x) => x,
        1)];
_ = m[[A]
      (int x) => x, 1];
P([A]
  (int x) => x,
  1);
```

After, B:
```csharp
_ = m[[A]
      (int x) => x,
      1];
_ = m[[A]
      (int x) => N(x),
      1];
_ = m[N([A]
        (int x) => x,
        1),
      2];
_ = m[N([A]
        (int x) => x,
        1)
      ];
_ = m[[A]
      (int x) => x, 1];
P([A]
  (int x) => x,
  1);
```

After, C:
```csharp
_ = m[[A]
      (int x) => x, 1];
_ = m[[A]
      (int x) => N(x), 1];
_ = m[N([A]
        (int x) => x, 1), 2];
_ = m[N([A]
        (int x) => x, 1)];
_ = m[[A]
      (int x) => x, 1];
P([A]
  (int x) => x, 1);
```

Why A: it keeps every layout that is decided and pinned today. It changes only the wrapped indexes whose layout today depends on a line break the formatter removes anyway, and it never leaves a closing bracket alone on a line, as B does in the fourth statement.

Boundaries:
- The fifth statement: an index the author wrote on one line is never split, under every option.
- The fourth statement under B: an index that is not joined keeps its author's line breaks at its brackets. Observed today for kept line breaks: `m[a +⏎b, 2⏎]` keeps `]` on its own line (`/tmp/skeptic-rbj/v`).
- The literal reading of FMT-BREAK-014 gives A's output except in the third statement, where it gives B's.

The "Before" outputs come from fixtures (`/tmp/skeptic-rbj/q`, `/tmp/skeptic-rbj/h`, `/tmp/skeptic-rbj/v`). `N` takes `(Func<int, int>, int)` where it receives a lambda and `(int)` in the second statement. The "After" outputs are projected from today's outputs, not produced by a build; columns may differ.

### Internal choices

- Under A, the existing tests and the FMT-BREAK-014 example already pin the expected values, and only the D2 cells change. Under B (or C), these pinned values change and become decided by the answer:
  - `IndexListElementJudgedAsThePhaseLeavesItTests.SpecExampleElementIsJudgedAsThePhaseLeavesIt` (the `v` statement);
  - `…LineBreakWrittenBehindALambdaAttributeListOfAJoinedElementLeavesTheIndexListJoined`;
  - `ListElementAttributeLayoutSinglePassTests.IndexerLambdaAttributeOpeningLineKeepsCollapsedList`;
  - `…IndexerArgumentCallWithAttributedLambdaCollapsesIndexerInOnePass`;
  - `…IndexerArgumentCallWithAttributedLambdaJoinsClosingBracketInOnePass`;
  - `…IndexerArgumentCallWithAttributedLambdaJoinsOpeningBracketInOnePass`;
  - `…ImplicitElementAccessArgumentCallWithAttributedLambdaCollapsesInOnePass` (check each one's input; not all of them wrap the index).

  This is listed for the lead, not for the question.
- D1's expected output is decided by unchanged requirements: FMT-BREAK-014 joins a wrapped angle-bracket list unless an element spans lines, and FMT-PIPE-004 requires that the second pass changes nothing. Only the joined first pass meets both. Nothing visible is in question for D1.

### Issue goals

- "One method (or collaborator) answers whether a list element spans lines after the phase for every list kind." This prescribes a solution, and its description of today's code is stale (see Premise). I would change it to: every list kind counts the same line breaks inside an element (removed line breaks never, kept ones always), with at most the one difference the answer above leaves. The change alone puts nothing visible in question; the answer decides the rest.
- "Formatter output is unchanged except where an answered output question says otherwise." This cannot hold, because D1's first-pass output must change. Change it to "…except where an unchanged requirement or an answered output question demands otherwise". D1's change is demanded by FMT-BREAK-014 and FMT-PIPE-004, so this puts nothing visible in question beyond the output question above.
- The spec goal (one requirement, the others refer to it): met by the spec diff. Keep it.

### Architecture findings

**Shared decision.** Whether a list element spans lines once the line-break phase is done. Three call sites in `LineBreakListRewriter` decide it (`HasElementSplitSignal`, `CanSafelyCollapseInteriorList` with `IsMultiLineAfterLaterJoins`, and `CanSafelyCollapseInteriorList` with `IsMultiLineAfterAttributeFormatting`). They use two prediction sets and two combining rules ("after the joins" against "as written on entry and after the joins").

**How it fails.** The rewriter predicts `AttributeTargetFormattingRewriter` and `ChainLineBreakRewriter` by running them early on detached elements. The predictions drifted, which shows as D1 and D2. This is the run's own subject: a defect of #2149, within one component.

The lead decides between narrow repair and structure (`findings.md`). The structure stays inside `LineBreakListRewriter`.

### Follow-up candidates

The spec author's follow-up candidate (the lambda-attribute line break that counts in an argument list but not in an index list) is now the output question above. If the lead keeps it out of the run, the D2 cells must go with it, because they are the same decision.

## thoenissen/Reihitsu#2146

### Premise

Real. On 1fa7218 the count of a removed line break was restated in FMT-BREAK-012, 014, 018, 039, 040, 041, 046, 047, 053, 056, 058, 059, 061, and 062. FMT-BREAK-012 listed 015, 016/047, 020/061, 027/062, and 059, without 039–041, 045, 048–056, or the nested-list joins. The issue's own copy of that list (015, 016, 059 only) is stale, because #2147 and #2167 added 061 and 062 later.

FMT-BREAK-014's old list was "for example", so it was not strictly incomplete. It did lack FMT-BREAK-015, which the spec diff now names (`m[i:⏎1,⏎2]`).

Reachability: this is a spec change only. The code part ("decide whether the code should derive the judgment from one place") is #2149's and is covered there.

### Mechanism and candidates

_N/A._ This is a documentation premise.

On the spec diff: FMT-BREAK-063's principle "every join of this phase" holds for every rewriter of the phase, as read under #2149, *Mechanism and candidates*. The counterexamples D1 and D2 are code against an unchanged requirement, not the spec misdescribing a join. However, the spec author's statement that every statement matches today's output does not hold for the D1 and D2 cells:
- FMT-BREAK-063's index-list and angle-bracket-list clauses describe the intended behavior;
- `/tmp/skeptic-rbj/orig/F1.cs`, H1 rows 2, 4, 5, and Q1 row 5 differ from them today.

### Breaking inputs

See #2149. The new requirement's examples need a test tagged FMT-BREAK-063 (none found).

### Surfaces

| Surface | Must change / must stay / not involved |
|---|---|
| `sdd/specs/formatter/line-breaks.md` | changed (spec author); FMT-BREAK-014 may change again with the answer under #2149 |
| Code | not involved for this issue alone (see #2149) |
| Rule pages | not involved: no rule page states the count |

### Refuse option

Refusing means leaving the restated enumerations, at a cost of 0 lines, and they will drift again with the next join. The spec diff costs one requirement and pointer edits, and changes nothing visible. No simpler option.

### Output questions

_None._ The one question this run has is under #2149.

### Internal choices

_None_ beyond the spec author's, which I checked. FMT-BREAK-037's widened clause (`where T : I<⏎T>, new()` stays on one line) is consistent with the order: `GenericConstraintLineBreakRewriter` runs after `LineBreakListRewriter`.

### Issue goals

- "Lane: docs": superseded by the run's bug-fix lane, since #2149's code defects belong to the same decision.
- "Decide whether the code should derive the judgment from one place": answered by #2149's goal. Drop it here.
- Neither change affects visible output.

### Architecture findings

The rule stated in several places is what this issue fixes, and the spec diff removes it. _None_ remaining in the spec.

### Follow-up candidates

_None._
