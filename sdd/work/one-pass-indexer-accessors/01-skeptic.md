Role: skeptic
Commit: ffa2559
Verdict: do not make the change

The report was true when it was filed (2026-12-01) and no longer reproduces at the run's commit: #2121 (951046e, merged 2026-12-06) removed the cause. No production change is needed. The issue's inputs have no test yet, so the run's remaining work is characterization tests. A bug that does not reproduce is escalation 4 (`maintainer.md`), so the lead asks the maintainer. Under `sdd/policy.md`, *Issue intake*, the PR then links the issue with `Refs #2058`.

## Premise

**A caller reaches the case.** Whole-document formatting reaches it through the CLI (`reihitsu-format`, `scripts/format.sh`) on any interface, abstract, partial, or extern indexer whose signature holds a wrap that the line-break phase joins after `DeclarationBraceLineBreakRewriter`. The case is reachable.

**The premise was real before #2121.** I built a detached worktree at a13a845 (the parent of 951046e), ran its `scripts/format.sh` twice over all six of the issue's inputs (fixtures below), and saw what the issue describes. For every input, pass 1 laid the list out over several lines and pass 2 collapsed it. For F1, pass 1 gave:

```csharp
    int this[[A] int a]
    {
        get;
    }
```

and pass 2 gave `    int this[[A] int a] { get; }`. F2 through F6 behaved the same way: `{ get; set; }` for F2, and `int this[int a = int.MaxValue]` and `int this[int a = I.C]` for F5 and F6.

**The premise is false at HEAD (ffa2559).** I ran `scripts/format.sh /tmp/sk2058/b` twice on the same six fixtures. Pass 1 gave the one-line form for every input, and pass 2 reported `Formatted 0 of 6 file(s).` with no diff:

```csharp
    int this[[A] int a] { get; }                        // F1, F3, F4
    public abstract int this[[A] int a] { get; set; }   // F2
    int this[int a = int.MaxValue] { get; }             // F5
    int this[int a = I.C] { get; }                      // F6
```

I made CRLF copies of all six (`sed 's/$/\r/'`). They give the same lines with `\r\n` and are stable in pass 2. `scripts/trace.sh` on F1 shows that `LineBreakPhase` joins only `[A]⏎int a`. The list is never expanded, and pass 2 is stable.

The fixtures (F1 to F4 also declare `class AAttribute : Attribute { }` above the interface, written over three lines; F6 also declares `const int C = 1;` in the interface):

```csharp
// F1
interface I
{
    int this[[A]
             int a] { get; }
}
// F2
abstract class C
{
    public abstract int this[[A]
                             int a] { get; set; }
}
// F3
interface I
{
    int this[
        [A]
        int a] { get; }
}
// F4
interface I
{
    int this
        [[A]
         int a] { get; }
}
// F5
interface I
{
    int this[int a = int
                     .MaxValue] { get; }
}
// F6
interface I
{
    int this[int a = I
                     .C] { get; }
}
```

**Why it no longer reproduces.** At a13a845, `AccessorListLayout.Apply` collapsed a list of unattributed auto accessors only when `SyntaxNodeUtilities.CanJoinSignatureOntoAccessorList(node)` held, that is, only when the whole signature could join the opening brace. `DeclarationBraceLineBreakRewriter`, at index 12 of `LineBreakPhase.CreateRewriters`, makes that decision for an indexer. That is before `AttributeTargetFormattingRewriter` (index 14) joins a parameter's attribute list onto its parameter, and before the rewriters that join a wrapped member access, which follow index 12. 951046e (FMT-BREAK-024 as amended in `sdd/changes/2026-12/accessor-list-wrapped-declaration.md`) replaced that check with `SyntaxTriviaUtilities.WouldJoinAcrossUnjoinableTrivia(previousToken, openBrace)`. The new check reads only the gap between the token in front of `{` and `{`, and no later rewriter changes that gap. Nothing the decision reads is joined afterwards, so it is the same in pass 1 and pass 2.

## Mechanism and candidates

The mechanism is gone at HEAD. Before 951046e: *the layout of a list of unattributed auto accessors was decided on whether the whole declaration was on one line, at a point in `LineBreakPhase` before later rewriters of the same phase join wraps inside the declaration.* At HEAD, the decision reads only the gap in front of the opening brace.

I took the dispatch from `LineBreakPhase.CreateRewriters`. Two rewriters call `AccessorListLayout.Apply`: `PropertyLayoutLineBreakRewriter` (index 10, properties) and `DeclarationBraceLineBreakRewriter` (index 12, indexers). The rewriters after them that can join a wrap inside a signature are `AttributeTargetFormattingRewriter` (14), `BinaryOperatorLineBreakRewriter` (15), `ChainLineBreakRewriter` (16), and `TernaryLineBreakRewriter` (17). Inside a property signature, every join (type and name, FMT-BREAK-056; the `.` of a name, FMT-BREAK-052; type arguments, FMT-BREAK-015) runs before index 10. Inside an indexer signature, the parameter attribute list and the expressions of a default value are joined later.

## Breaking inputs

Failure classes: FC-012 and FC-010 (two rewriters of one phase reach different results, so a second pass changes the output), FC-016 (sibling shapes), and FC-017 (an idempotency claim needs a second pass, under LF and CRLF). FC-004, FC-019, and FC-020 apply to the trivia cells.

Class matrix. Axes: the declaration kind (indexer; explicit-interface indexer; abstract indexer; property); the later join that removes the only wrap (parameter attribute list; member access in a default value; binary operator in a default value; ternary in a default value; property initializer); the accessors (`get;`; `get; set;`; with an accessor modifier); how the list is written (one line; over several lines); the trivia in the joined gap (none; `//`; `/* */`; `#if`/`#else`/`#endif`); and the line ending (LF; CRLF). For every cell, I ran `scripts/format.sh` twice at HEAD under LF and CRLF:

| Cell (fixture) | Pass-1 output | Pass 2 | Holds |
|---|---|---|---|
| F1 to F6 (issue inputs) | one-line list on the closing-bracket line | no change | yes |
| H1: `int this[[A]⏎int a]⏎{⏎get;⏎}` (list written over several lines) | `int this[[A] int a] { get; }` | no change | yes |
| H2: `public int this[long a = 1⏎+ 2] { get; private set; }` | `+ 2] { get; private set; }` (the wrap stays, FMT-BREAK-017; the list stays on the end line) | no change | yes |
| H2: `public int this[string a = true⏎? "x" : "y"] { get; set; }` | ternary over two lines, `: "y"] { get; set; }` | no change | yes |
| H3: `public int P { get; private set; } = int⏎.MaxValue;` | `public int P { get; private set; } = int.MaxValue;` | no change | yes |
| H4: `public abstract int this[[A]⏎int a] { get;⏎protected set; }` | `public abstract int this[[A] int a] { get; protected set; }` | no change | yes |
| T1: `int this[[A] // c⏎int a] { get; }`, the same with `/* d */`, and with `#if DEBUG`/`#else`/`#endif` between `[A]` and the parameter | the join is refused, the wrap stays, the list stays on the end line (as written) | no change | yes |

In H2, the expression-bodied accessor `{ get => a; }` turned into `=> a`, and in H3, `J.this[...] { get => a; }` did too. Those lists are not auto-accessor lists and are not members of this class.

**A sibling outside the issue.** An accessor with an attribute (G1: `int this[[A]⏎int a] { [B] get; }`, G2: `int this[int a = int⏎.MaxValue] { [B] get; }`) is stable at HEAD under LF and CRLF. Its pass-1 output is the expanded list `{⏎[B]⏎get;⏎}`, while the same indexer written without the wrap (G3) keeps `{ [B] get; }` on one line. FMT-BREAK-024 states explicitly that it does not decide this ("whether a declaration that the phase joins onto one line counts as on one line is not decided by this requirement"). Open issue #2059 already tracks it as an output question. It is not part of this run.

Inputs the test implementer must cover, as characterization tests (whole pipeline, LF and CRLF, plus the second-pass check):

- F1 (parameter attribute list wrapped from its parameter, interface indexer): none found that pins it. `ListElementAttributeLayoutSinglePassTests` covers an element access (`var v = this[[A] x => x`), not an indexer declaration.
- F2 (abstract indexer, `{ get; set; }`): none found.
- F3 (wrap behind `[` and behind `[A]`): none found.
- F4 (wrap in front of `[` and behind `[A]`): none found. `WrappedIndexerAccessorListLayoutTests` pins the wrap in front of `[` alone.
- F5 (`int⏎.MaxValue` in a default value): none found.
- F6 (`I⏎.C` in a default value): none found. It overlaps with F5 (same join), so the lead may decide one test covers both.
- H1 (the same as F1 with the list written over several lines): none found.
- Pinned already, no new test: a wrapped binary default value (`WrappedDeclarationAccessorListLayoutTests.ListOfAnIndexerWithAWrappedBinaryDefaultValueStaysOnTheClosingBracketLine`), a wrapped parameter default, modifier, or type argument (`WrappedIndexerAccessorListLayoutTests.InterfaceIndexerWithWrappedParameter*`, `...WrappedTypeArgument...`), and comments or directives in front of `{` (`WrappedDeclarationAccessorListLayoutTests.ListBehind*InFrontOfTheOpeningBrace*`).

## Surfaces

| Surface | Must change / must stay / not involved |
|---|---|
| `LineBreakPhase` (`AccessorListLayout`, `DeclarationBraceLineBreakRewriter`, rewriter order) | must stay: the decision already reads only the gap in front of `{` |
| Other formatter phases | not involved |
| Analyzers (RH5408, RH5523) | not involved: no diagnostic changes |
| Code fixes, Fix All | not involved: no output changes |
| `Reihitsu.Core` | not involved |
| Specs (FMT-BREAK-024, FMT-PIPE-004) | must stay: HEAD meets both for the issue's inputs |
| Rule docs | not involved |
| Formatter tests | characterization tests for F1 to F6 and H1 (above) |

## Refuse option

Refusing the class means leaving the construct as written. It costs nothing to adopt, but it is worse than what HEAD already does: HEAD gives the required one-line output in one pass. Declaring a shape unsupported is not an option, because nothing here costs a special case or a refusal. The simplest option is no production change, which is my recommendation. The issue's prescribed solution (a different rewriter order, or judging the list after the joins) would add a change where none is needed.

## Output questions

_None._ HEAD's output for every input in the issue is what the issue's *Required output* and FMT-BREAK-024 require.

## Internal choices

- **The PR link.** Policy says a bug that does not reproduce gets `Refs #2058`, and the maintainer decides how to proceed (escalation 4). The issue's purpose (one-pass, one-line output) is met at HEAD by #2121, so the lead may suggest in the escalation that the maintainer close it as fixed by #2121. My recommendation is `Refs #2058` and that suggestion.
- **F5 and F6 as one test or two.** They use the same join (a member access in a default value). One test with both indexers is enough; two tests cost nothing extra. I lean toward one test with both, as in the issue.

## Issue goals

- "Each input above gives the one-line accessor list in pass 1, a second pass changes nothing": already true at HEAD. Keep it as what the tests assert. No visible change.
- "A regression test with the idempotency check covers each shape": keep it, as characterization tests (the policy for a bug that does not reproduce). No visible change.
- *Affected* ("the fix is probably a rewriter order change or judging the list after the joins"): drop it. It is a prescribed solution that 951046e has already overtaken, and no production change is needed. No visible change.
- The *Today's output* section is stale against HEAD. The PR should state that.

## Architecture findings

_None._ The structural cause (one rewriter predicting a declaration's shape before later rewriters of the same phase join it) was removed by 951046e. The one remaining instance, the attributed-accessor branch's `IsSingleLineExcludingAttributeLists`, is left undecided by FMT-BREAK-024 and is tracked by #2059. It is stable and not a defect of this run.

## Follow-up candidates

_None new._ The attributed-accessor sibling (G1 and G2 expand, while G3, written without the wrap, stays on one line) is already filed as #2059 (output question). The wrapped indexer parameter list joining onto one line is already a follow-up of #2121 (change doc, *Decisions*).

Prompt note: the prompt carried no intended fix, suspected cause, or hoped-for verdict apart from the issue itself. I treated the issue's *Affected* section as a proposal, as above.
