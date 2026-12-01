Role: skeptic
Commit: c2bd8756456ed6a558a50940e04cd10b366847c1
Verdict: proceed (tests lane: the behavior thoenissen/Reihitsu#1645 asks for is already shipped and specified; pin the unpinned inputs)

My prompt carried no intended fix or verdict to ignore. The coordinator comment on the issue is agent text; I checked its claim independently below.

## Premise

The issue's premise ("main keeps the wrap and puts `= 1` at the statement column") is stale. It described the tree before the accepted change doc `sdd/changes/2026-11/continuation-join.md`. That doc's *What* section says FMT-BREAK-016 joins both sides of the `=` of an anonymous-object member. Its line 22 records the maintainer's decision: batch 2 answers 1 B, 2 B, and 4 B extend the joins to "both sides of the `=` of an anonymous-object member and of a `let` clause". Its line 209 records the old `main` output, which matches the issue's "Before". The repository history is squashed at `eed7195` (#1946), so `git log` cannot show the earlier behavior. The change doc is the evidence.

- **Spec:** `sdd/specs/formatter/line-breaks.md` FMT-BREAK-016 (line 1123) names "an anonymous-object member declarator (`new { A = 1 }`)". The paragraph at line 1126 says FMT-UNSUP-017 refuses a comment, directive, or disabled text in front of or behind that `=`. So the issue's output question is already answered with its option A, by a maintainer decision recorded in an accepted change doc.
- **Code:** `src/Reihitsu.Formatter/Pipeline/LineBreaks/Rewriter/LineBreakAssignmentRewriter.cs` handles it. `VisitAnonymousObjectMemberDeclarator` calls `NormalizeAnonymousObjectMember`, which runs `NormalizeOperatorPlacement` (the gap in front of `=`) and then `NormalizeValuePlacement` (the gap behind it), only when `NameEquals` is present. The precheck refuses trivia in both gaps: `JoinedGapUtilities.GetEqualsGap` returns `JoinedGap.AnonymousMemberEquals`, and `PrecheckPhase` (line 633) runs the shared joined-gap scan on it.
- **Reachability:** the CLI and whole-document formatting reach it on any file that contains such a member. I checked this through `scripts/format.sh`, which runs `Reihitsu.Cli`.
- **Observed:** the issue's exact input (fixture A01, below) formats to option A, and a second pass changes nothing.

```
$ scripts/format.sh <dir>     # run twice; second pass: "Formatted 0 of 13 file(s)", diff -r pass1 pass2 empty
```

A01 input, written byte-exact as in the issue:

```csharp
class C
{
    void M()
    {
        var o = new { X
                          = 1 };
    }
}
```

A01 output, the same on both passes:

```csharp
class C
{
    void M()
    {
        var o = new
                {
                    X = 1
                };
    }
}
```

All fixtures compiled with `scripts/compile-fixture.sh` (29 of 29 compiled) before I formatted them.

- **Existing test:** `tests/Reihitsu.Formatter.Test/Regression/LineBreaks/ContinuationJoinTests.cs`, `SpecExampleEqualsOfAnAnonymousObjectMemberAndOfALetClauseJoinsBothSides`, passes on this tree. I ran it with `scripts/test.sh --project formatter --filter ...ContinuationJoinTests.SpecExample...|...UnsupportedJoinedGapCommentTests`: 122 passed, 0 failed.

## Mechanism and candidates

_N/A._ This is not a bug: the code meets FMT-BREAK-016 for the issue's input and for every member of its class I tried.

- **Dispatch type:** `AnonymousObjectMemberDeclaratorSyntax`, handled in `LineBreakAssignmentRewriter.VisitAnonymousObjectMemberDeclarator`.
- **Projection members:** a member with no `NameEquals` (a projection initializer such as `s.Length`) has no `=`, so it is outside the class. Fixture A05 mixes one with a wrapped named member, and the named member joins.

## Breaking inputs

**Failure classes walked:**

- FC-004, FC-019, FC-020, FC-021 (trivia in a joined gap): every trivia cell is refused under FMT-UNSUP-017, so nothing is dropped. Details are in table 2.
- FC-027 (parents, nesting, form): every cell holds. Details are in table 3.
- FC-010 (stability): every fixture is stable on the second pass under LF. Phase stability and CRLF are the test helper's job: `AssertRuleResult` checks LF and CRLF, a second pass, and `PhaseStabilityCheck`.
- FC-034: the issue's exact shape has no test. A one-line anonymous object whose member wraps in front of `=` combines FMT-BREAK-021's explode with the join. The existing spec-example test starts from an object that is already exploded.

No cell failed, so no defect class needs enumerating. The tables below are the candidate inputs and their coverage (`squad/coverage-first.md`). For every fixture, the method body is inside `class C { object M(int[] a) { … } }` (the second set adds `using System; using System.Linq;`), and the output is the same on both passes.

**1. The join itself (FMT-BREAK-016, FMT-BREAK-030)**

| # | Input statement | Output | Existing pin |
|---|---|---|---|
| A01 | issue input: `var o = new { X⏎= 1 };` (one-line object, wrap in front of `=`) | `var o = new⏎{⏎X = 1⏎};` (shown above) | none found. **Cover** (FC-034). |
| A02 | `var o = new { X =⏎1 };` (one-line object, wrap behind `=`) | same as A01 | none found for the one-line object. The exploded form is pinned by `SpecExample…JoinsBothSides` (`B =⏎2`). Optional. |
| A03 | `var o = new { X⏎=⏎1 };` (both gaps wrapped in one member) | same as A01 | none found. **Cover**. |
| A11 | `var o = new { X⏎⏎= 1 };` (blank line in front of `=`) | same as A01 | none found. **Cover**: the blank lines go with the join (FMT-BREAK-030). |
| B08 | `var o = new { X =⏎⏎1 };` (blank line behind `=`) | `var o = new⏎{⏎X = 1⏎};` | none found. **Cover**, same reason. |
| A04 | an object already exploded, with three members wrapped in front, in front, and behind `=` | `X = 1,` / `Y = y,` / `Z = "z"` | front and behind are pinned by `SpecExample…JoinsBothSides`. No new test. |
| A08 | `new { S =⏎"""⏎a⏎""" }` (raw literal value) | `S = """` on the member line, content and closing `"""` under the opening `"""` | none found for an anonymous member. **Cover**: FMT-BREAK-016 says "a value that spans several lines starts on the operator line". |
| A06 | `new { X⏎= new { Y⏎= 2 } }` (nested anonymous object as the value) | `X = new⏎{⏎Y = 2⏎}`, with the inner brace under `new` | none found. **Cover** (nesting cell). |
| A05 | `new { s.Length, X⏎= 1 }` (projection next to a named member) | `s.Length,⏎X = 1` | none found. Optional. |
| A12 | the A01 shape with a tab-indented `= 1` line | same as A01 | none found. Not needed: tabs are replaced before this phase. |

**2. Trivia in the gap (FMT-UNSUP-017)**

The CLI reports the reason `a comment or directive in front of or behind the = of an anonymous-object member`, leaves the file unchanged, and exits 2. Positions are line and column within each fixture file.

| # | Trivia and position | Reported at | Existing pin |
|---|---|---|---|
| A10 | `X // c⏎= 1` (end-of-line comment in front of `=`) | (5,25) | the in-front reason is pinned with `/* c */` only (`UnsupportedJoinedGapCommentTests` lines 105 and 317). Optional row. |
| B01 | `X /** d */⏎= 1` | (8,25) | none found. Optional row. |
| B02 | `X =⏎/* c */⏎1` (comment on its own line behind `=`) | (9,27) | the behind side is pinned with `// c` (line 318) and with `/* c */` on one line (`UnsupportedNameEqualsCommentTests` 230, `UnsupportedAssignmentCommentTests` 528). No new test. |
| B05 | `X⏎#pragma warning disable CS0168⏎= 1` | (9,1) | none found for this gap. **Cover**: one row. |
| B06 | `X =⏎#pragma …⏎1` | (9,1) | none found for this gap. **Cover**: one row. |
| B03 | `X⏎#if DEBUG⏎= 1 };⏎#else⏎= 2 };⏎#endif` (directive and disabled text in front of `=`) | (9,1) | none found for this gap. Optional, because the `#pragma` row already pins the directive half. |
| B04 | the same as B03, behind `=` | (9,1) | none found. Optional. |
| B07 | `X = // c⏎1` | (8,27) | pinned (`UnsupportedJoinedGapCommentTests` line 318). |

The directive cells reach the same trivia scan that the return-gap rows pin (`UnsupportedJoinedGapCommentTests` lines 366 and 367: `#pragma`, and `#if false` with disabled text). For this gap, only the gap classification is unpinned. That is why I ask for one `#pragma` row on each side, not the full matrix.

**3. Parents of the anonymous object (FC-027)**

In every case the wrapped `X⏎= 1` (or `V⏎= x, W =⏎x`) became one line, and the object took the usual exploded layout. The member sits one level inside the brace, and the brace sits under `new`.

| # | Parent | Output excerpt | Existing pin |
|---|---|---|---|
| A01 | equals-value clause | shown above | `SpecExample…` |
| C01 | `return` | `return new⏎{⏎X = 1⏎};`, brace at column 16 | none found |
| A13 | argument | `N(new⏎{⏎X = 1⏎});`, brace at column 11 | none found |
| C02 | lambda body | `() => new⏎{⏎X = 1⏎};` | none found |
| C06 | lambda inside an argument, two members | `x => new⏎{⏎V = x,⏎W = x⏎});` | none found |
| A09 | `select` clause | `select new⏎{⏎V = x⏎};` | none found |
| C08 | switch-expression arm | `0 => new⏎{⏎X = 1⏎},` | none found |
| C05 | collection-expression element | `[⏎new⏎{⏎X = 1⏎}⏎];` | none found |
| C07 | array-initializer element | `new[]⏎{⏎new⏎{⏎X = 1⏎}⏎};` | none found |
| C03 | interpolation | `$"{new⏎{⏎X = 1⏎}}"` | none found |
| C04 | first argument of an object creation, then `, 2` | `(new⏎{⏎X = 1⏎},⏎2);` | none found |

The join does not depend on the parent: the visitor normalizes every `AnonymousObjectMemberDeclaratorSyntax` it reaches. I recommend one DataRow test over a few parents (`return`, argument, `select`, switch arm). A full sweep is not needed. The test implementer should take the exact expected text from a run, not from these excerpts.

**Summary for the test implementer.** To cover: A01 (required, FC-034), A03, A11, B08, A08, A06, a small parent DataRow set, and the `#pragma` rows B05 and B06. Everything else is pinned or optional as marked. The join tests carry `Requirement("FMT-BREAK-016")`, plus FMT-BREAK-030 for the blank-line rows and FMT-BREAK-021 where the explode is part of the assertion. The refusal rows carry `Requirement("FMT-UNSUP-017")`.

## Surfaces

| Surface | Must change / must stay / not involved |
|---|---|
| Formatter `LineBreakAssignmentRewriter` (FMT-BREAK-016) | must stay |
| Formatter precheck, joined-gap reason (FMT-UNSUP-017) | must stay |
| Spec `line-breaks.md` FMT-BREAK-016, `unsupported-syntax.md` FMT-UNSUP-017 | must stay. Both already state the behavior, and the spec example exists at about line 1240 of `line-breaks.md` |
| Change doc | not involved: `continuation-join.md` already records the decision |
| Analyzers, code fixes, Fix All | not involved. No rule reports this wrap, which FMT-BREAK-016's `Why:` records under P11. No code fix creates or formats the wrapped shape for this issue |
| `Reihitsu.Core` | not involved |
| Rule docs | not involved |
| Tests (`Reihitsu.Formatter.Test`) | must change: add the pins listed above |

## Refuse option

There is nothing to refuse, because no production change is requested. The minimal option is no new test at all, closing the issue on the existing `SpecExample…JoinsBothSides`. It costs nothing, but it leaves the reported shape unpinned (FC-034), along with the both-gaps, blank-line, nested-value, and multi-line-value cells. The narrower option is A01 alone. I recommend the list above: data-row tests only, no production lines.

Declaring a shape unsupported: the only shape here, trivia in either gap, is already declared under FMT-UNSUP-017. No special case in the join exists for a declaration to delete. `NormalizeOperatorPlacement`'s `WouldJoinAcrossUnjoinableTrivia` guard is shared with the declarator, property, and enum `=`, which keep FMT-BREAK-001's refusal, so it stays.

## Output questions

_None._ The issue's question (A or B) is already answered with A by the maintainer (`continuation-join.md`, batch 2), and FMT-BREAK-016 states it.

## Internal choices

- **Where the new tests go.**
  - Join rows: `Regression/LineBreaks/ContinuationJoinTests.cs`, next to the spec-example test, or a focused new class such as `AnonymousMemberEqualsJoinTests`.
  - Directive rows: the existing reason DataRow test in `Unit/Precheck/UnsupportedJoinedGapCommentTests.cs` (around lines 317 and 318), or the directive test at lines 366 and 367.

  No visible output depends on the choice. I recommend a focused class for the joins, so the regression test for the issue is easy to find.

## Issue goals

- **"A change doc is needed (behavior change)":** drop it. The behavior shipped under `continuation-join.md`, and nothing visible changes.
- **Option B and the reference to #953:** moot, because the maintainer already chose the join.
- **"Each input gets a regression test with the idempotency check":** keep it. `AssertRuleResult` gives LF and CRLF, a second pass, and phase stability.
- **The "Before (`main`)" block:** stale on this tree. The PR should say the behavior already ships. The issue's purpose (option A) is met, so `Closes #1645` fits `squad/README.md`'s rule. The link choice is the lead's.

None of these changes a visible output.

## Architecture findings

_None._

## Follow-up candidates

_None._
