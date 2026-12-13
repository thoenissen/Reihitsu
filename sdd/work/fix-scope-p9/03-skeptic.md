Role: skeptic
Commit: cb025c6
Verdict: proceed narrower

My prompt carried no intended fix, suspected cause, or hoped-for verdict. The spec author's handover carries a build note for RH5110 (decision 3 vs. FMT-PIPE-035). I treated it as a claim to check, not as a result. Every statement below comes from the spec diff `ade5593..a05d476`, the change doc, the code on `cb025c6`, and the measurements I quote. `src/` and `tests/` on `cb025c6` are identical to `main` (`035a71b`), so every "main" output below was measured on this commit.

## Premise

**Reachability.** It holds as `01-skeptic.md` states. The four code fixes are the only callers that reach the change. They are applied in the IDE through the analyzer package:
- RH5110 through `BlankLineCodeFixUtilities.FormatMemberOnLinesOfItsOwnAsync` or `FormatNodeInDocumentAsync`;
- RH5403, RH5404, and RH5417 through `ConstructPartsCodeFixUtilities.FormatAroundPartsAsync`.

**The spec diff states P9 for the four requirements, and it is consistent with SHARED-FIX-006 and SHARED-FIX-013.** I found no requirement with a good `Why:` that the change contradicts:
- RH5110-005 retires with its reason.
- FMT-STRUCT-018 and FMT-STRUCT-031 lose only their RH5110 mentions.
- No layout rule's fix output is formatter output, so SHARED-DIAG-010 is not touched.

The sibling brace fixes already keep the header. I measured `if ( a>0 ) {` with RH5402 and `if ( a>1 )⏎    a--;` with RH5405: both keep `( a>0 )` and `( a>1 )` as written. RH5406 and RH5407 do not report the fixture. So the change makes the four rules agree with their neighbours, not the other way round.

**Three gaps between the spec text and what it can be built on.** Each is detailed under *Breaking inputs* and *Output questions*.

1. **The change doc says "The formatter does not change." That is not established for header parts that a structural transform of the target rewrites.**
   - Every part on `main` is whole nodes, with one exception: the RH5303 `new` head, which no transform rewrites. The new header, `else`, accessor-keyword, and RH5110 body parts are token runs whose owner node is the target itself.
   - `KeptPartSkippingRewriter.Visit` skips only nodes marked as a part's outermost node. The target is never such a node. So these transforms run on the target and rewrite tokens inside such a part:
     - `ControlFlowBraceTransform.VisitIfStatement`;
     - `AttributeListSplitTransform` and `AttributeListMergeTransform` (`IsKeptNode(updated)` tests the owner);
     - `ExpressionBodiedMethodTransform` and `ExpressionBodiedLocalFunctionTransform`;
     - `EmptyTypeDeclarationSemicolonTransform`;
     - `DeclarationClosingBraceSemicolonRemovalTransform`.
   - `KeptParts.GetTokens` fails a part only when one of its tokens is missing:
     - A removed token fails the part, and the entry point then lays the part out as in the other mode, which is `main`'s output. Examples: the `,` of a split attribute list, or the `=>` of a converted expression body.
     - An inserted token does not fail the part, and `Restore` puts back only the trivia of the part's own tokens. Example: braces around `a--;`. The output is then one that no requirement states.
   - I read this from the code and did not run it: there is no entry point for the layout-only mode with these parts until the fixes are changed. The requirements already demand the kept code: the new RH5403-003, RH5404-003, RH5417-003, and RH5110-003, and FMT-PIPE-035's "every construct nested in it". So this is a formatter defect that the change newly exposes. It is not a spec question.
2. **The change doc's `Visible output changes` misses outputs that the new requirements change.** `sdd/README.md` requires every change to be listed. Measured on `main` (fixtures below):
   - the RH5403 fix adds braces to an unbraced `if` or `else` body next to the reported block;
   - it removes a trailing comma inside an initializer in the header;
   - the RH5404 and RH5417 fixes split a merged attribute list in the header and put each list on its own line;
   - the RH5417 fix realigns a wrapped parameter list in the signature;
   - the RH5110 fix removes a blank line in front of `{` and re-indents a misindented `{`.

   The new requirements keep all of these as written. They are not listed.
3. **RH5110: decision 3's output for code behind the last clause is not what FMT-PIPE-035 gives in some cells.**
   - The spec author flagged the `{` on the clause's line (*Alternatives considered*).
   - The same gap rule also decides two cells where the spec says "its lines stay as written": a body on a later line with a blank line in front of it, and a body whose `{` stands in another column. FMT-PIPE-035 says "the blank lines of every other gap … are the phases'", and the indentation phase gives the column of a part that starts a line.
   - I found no entry point that keeps that gap. Policy (*Special cases do not grow the source*) refuses new machinery for a rare class. Output questions 1 and 2 below.

**Severity.** No damage anywhere: every measured fixture compiles and converges, and keeps its comments and directives. Every shape here is rare:
- I searched `src/` and a shallow clone of thoenissen/Scruffy (deleted afterwards) for one-line member bodies, one-line types with merged attribute lists, an unbraced `else` behind `}`, and `where … =>` on one line. None occurs.
- `01-skeptic.md` found no one-line `if`/`while`/`foreach` with a block, and no constraint clause on its declaration's line.

## Mechanism and candidates

_N/A._ This is a behavior change. The candidate set for the new class (*Breaking inputs*, class T) comes from the dispatch code:
- the `StructuralTransformPhase` rewriter list (`src/Reihitsu.Formatter/Pipeline/StructuralTransforms/Rewriter/`), crossed with the target each fix passes;
- `RH5403StatementMustNotBeOnSingleLineCodeFixProvider.GetOwnBlocks`, with the analyzer's `StatementBlockParentPolicy.IsCovered`;
- `RH5417…CodeFixProvider.GetFormattingMember` and `GetParts`;
- `RH5110…CodeFixProvider.FindDeclaration`.

## Breaking inputs

Classes: FC-030 (central), FC-027, FC-019/FC-020/FC-021, FC-007, FC-009, FC-016, FC-017, FC-031, and FC-035 for the expected values. Fixtures were in `/tmp/skp9b` (deleted). Every "main" output was measured with `scripts/apply-fix.sh <ID> <dir>`. LF and CRLF gave identical diffs, with no `invalid-result` and no line-ending drift.

### Class T — a structural transform of the target rewrites a token-run part

Mechanism: a transform that rewrites the target node changes tokens inside a part that is a run of the target's own tokens, which `KeptPartSkippingRewriter` does not protect. Read from the code, not run (see *Premise* 1). Axis "transform" × "fix whose part holds the rewritten code":

| Transform | RH5403 (header / `else` part) | RH5404 (header) | RH5417 (signature) | RH5110 (header / body) |
|---|---|---|---|---|
| Control-flow braces (`ControlFlowBraceTransform`) | `if (a > 0) { a++; } else a--;`; `if (a > 0) a++; else { a--; }`; `if (a > 0) { a++; } else if (a < 0) a--;` — main adds braces | — | — | — |
| Attribute-list split (`AttributeListSplitTransform`) | — | `[Obsolete, Serializable] public class A { public int X; }` — main: `[Obsolete]`⏎`[Serializable]`⏎`public class A` | `[Obsolete, CLSCompliant(false)] public int M() { return 1; }` — main splits | `[Obsolete, Serializable] class C<T> where T : class`⏎`{`⏎`    T _x;`⏎`}` — main splits |
| Attribute-list merge, owner-level `[typevar: A][typevar: B]` | — | — | rare cell, not measured | rare cell, not measured |
| Expression body → block | — | — | — | `int M<T>() where T : class => 1+2;` (ch. doc §2); expression body on a later line `int M<T>() where T : class`⏎`        => 1+2;` — none found |
| Empty type → semicolon | — (RH5404 converts by design; ch. doc §8) | — | — | ch. doc §4 `E` |
| Semicolon behind `}` removed | — | — (RH5404-004 unchanged) | — | ch. doc §4 `F`, §5 |
| Initializer trailing comma | `if (Q(new[] { 1, 2, })) { a++; }` — main removes the comma; the initializer is an outermost node of the header part, so it is expected to hold: boundary cell | — | — | — |

Existing tests: `FixOfSingleLineUnionSplitsItsAttributeListAsTheFormatterDoes` (RH5404 analyzer tests) pins today's split. Its expected value changes under RH5404-003, and the spec author's list does not name it. None found for every other cell.

Main outputs measured (LF):

```csharp
// RH5403 input                                  // main
if (a > 0) { a++; } else a--;                    if (a > 0)⏎{⏎    a++;⏎}⏎else⏎{⏎    a--;⏎}
if (a > 0) a++; else { a--; }                    if (a > 0)⏎{⏎    a++;⏎}⏎else⏎{⏎    a--;⏎}
if (a > 0) { a++; } else if (a < 0) a--;         if (a > 0)⏎{⏎    a++;⏎}⏎else if (a < 0)⏎{⏎    a--;⏎}
if (Q(new[] { 1, 2, })) { a++; }                 if (Q(new[] { 1, 2 }))⏎{⏎    a++;⏎}
```

### Other cells the test implementer covers

- **Construct kinds** (Parents of the handled node):
  - RH5403 constructs are the statements `StatementBlockParentPolicy.IsCovered` admits: `if`/`else`/`else if`, `while`, `for`, `foreach`, `foreach (var (a, b) in …)`, `using`, `lock`, `fixed`, and `do`.
    - Measured on main: `using ( d ) { a++; }`, `lock ( o ) { a--; }`, and `for ( int i=0 ;i<a ;i++ ) { a--; }` give `using (d)`, `lock (o)`, and `for (int i = 0; i < a; i++)`, which the new requirement keeps as written. None found beyond the spec's `if`, `while`, and `do` examples.
    - `try`/`catch`/`finally` blocks are not reported (`try { a++; } catch ( Exception  e ) when ( a>0 ) { a--; } finally { a = 0; }` → `no-diagnostic`). Neither are switch-section blocks (`case 1: { a++; break; }` → `no-diagnostic`). So the spec's `catch (Exception e)` example names a case no caller reaches (*Internal choices*).
  - RH5404: class, struct, interface, record, record struct, union, enum, extension block.
  - RH5417: method, constructor (with and without initializer), finalizer, operator, conversion operator, property/indexer/event accessors.
  - RH5110: class, struct, interface, record, record struct, delegate, method, local function, extension block. Existing `Verify…ConstraintIsDetectedAndFixed` tests pin today's outputs and change.
- **A header that spans lines.** Joins inside a part (FMT-PIPE-035) and a later line laid out from a joined token:
  - RH5417 `public int M(int a,`⏎`                    int b) { return a; }`. Main realigns `int b` under `int a`; the new RH5417-003 keeps it (no join). None found.
  - RH5404 `public record R(`⏎`    int A,`⏎`    int B) { public int C => A + B; }`. Main gives `public record R(int A,`⏎`                int B)`. Under the new spec the line break behind `(` is a join, and `int B` keeps its offset to the token it hangs from. Measure the result, do not derive it. None found.
  - An attribute list on the line above `public  class A { … }`: main respaces `public  class`; the new spec keeps it. None found.
  - A header that does not start its line (`while (b) if (a > 0) {…}`) is pinned by `FixOfAnIfOnTheLineOfALoopHeaderPutsTheBracesUnderTheIf` and `FixOfAnElseIfBehindALoopHeaderOnOneLinePutsTheBracesWhereTheLineStarts`. Their headers are already formatted, so they should hold unchanged.
- **Trivia in the gap between a header part and the own `{`** (Trivia in a gap): none, `/* */`, `/** */`, `#if`/`#endif`, `#pragma`, an end-of-line `//`. Main keeps `if (a > 0) /* c */` and `while (a > 0) // c`⏎`{ a--; }` in place. Expected unchanged. The trivia behind a part's last token belongs to the gap, which the phases lay out. None found for RH5404 and RH5417.
- **Lines above the `else` part.** The `else` keyword is now a part, so a comment line above it stays with it (FMT-PIPE-037). Today it is the phases'. Cell: `if (a > 0) { a++; }`⏎` // c` (misindented)⏎`else { a--; }`. None found.
- **Both sides of a removed token (RH5404 empty type, braces → `;`):** `[Obsolete]  public  class B /* c */ { }` and `public  class B // c`⏎`{ }`. The header part's last token now borders the removed brace. None found.
- **Documentation-comment ownership.** The header no longer splits or moves attribute lists. Cell: a `///` comment between two attribute lists or in front of the first modifier of an RH5404 or RH5417 header, parsed and not parsed. None found.
- **What stands in front of RH5110's `where`.** The code in front is kept, so the `where` column comes from the indentation phase:
  - in front of `where`: `>`, `)`, a base-list type, `/* */`, an earlier clause;
  - line: the declaration's line or a line of its own;
  - and a header that spans lines (`void M<T>(int a,`⏎`        int b) where T : class`).
  - Existing tests: those `01-skeptic.md` names.
- **RH5110 code behind the last clause.** Axis "what" (`{`, `=>`, `;`) × "where" (the clause's line; next line in the declaration's column; later line after a blank line; later line in another column; behind a `//` or `/* */` comment).
  - Main, measured:
    - `class C<T> where T : class`⏎⏎`{` → blank line removed.
    - `    void M<T>() where T : class`⏎`        {`⏎`        }` → `{`/`}` moved to column 4.
    - `delegate void D<T>(T x) where T : class;` and interface `T Get<T>() where T : class;` → `;` stays behind the clause, as the new spec wants.
    - `class C<T> where T : class // c` → `// c` stays behind the clause.
    - `class C<T, U> where T : class where U : struct {` → `{` on its own line.
  - Cells 1 and 2 of *Output questions* decide the first two and the `{` on the clause's line.
- **FC-007/FC-009.** One application must silence the fix's own diagnostic. Nothing reports the new RH5110 result `where T : class {`: RH5404's non-goal decides that brace is not reported. Fix All with RH5404 and RH5110 on `class C<T> where T : class { int _x; }` converges in either order (§2 and §8). The test implementer should pin that pair.
- **Not a defect, a fact for the review notes.** RH5417 reports a lambda body in an RH5403 header but offers no fix for it. Measured: `if (Q(() => { return  1; }))`⏎`{`⏎`    a++;`⏎`}` → RH5417 `no-fix-offered` (`GetFormattingMember` returns `null` for lambdas). On main, the RH5403 fix removed that diagnostic as a side effect. Afterwards only formatting the document or a manual edit removes it. That is a supported end state (`sdd/policy.md`, *Code-fix coverage*), decided by decision 3.

## Surfaces

| Surface | Must change / must stay / not involved |
|---|---|
| Analyzers RH5110, RH5403, RH5404, RH5417 | not involved: no report changes |
| Code fixes RH5110, RH5403, RH5404, RH5417 | must change |
| Fix All of the four | must stay a `DocumentOrderFixAllProvider`; results change with the single fixes (SHARED-FIX-002) |
| `Reihitsu.Formatter`, structural transforms under layout-only mode | probably must change (class T); the change doc's "the formatter does not change" is not established |
| `Reihitsu.Formatter`, FMT-PIPE-035 | no requirement change needed for class T; for RH5110's gap behind the last clause, decision 3's output needs a capability the mode does not have (Output questions 1, 2) |
| `Reihitsu.Core` | `EmptyTypeDeclarationSemicolonAnalysisUtilities` may lose its RH5110 caller (decision 6) |
| Specs | RH5110, RH5403, RH5404, RH5417, FMT-STRUCT-018/031, FMT-PIPE-035 examples: changed as in the diff; see the gaps under *Premise* |
| Change doc | must gain the missing visible changes (*Premise* 2) and qualify "the formatter does not change" |
| Rule pages | not involved (agree with the spec author) |
| Tests | the spec author's list, plus `FixOfSingleLineUnionSplitsItsAttributeListAsTheFormatterDoes` |

## Refuse option

- **Withhold or leave as written for the whole change.** `01-skeptic.md` and the change doc's *Alternatives considered* reject this, and I agree. It withholds working fixes for common code, and telling the cases apart would mean predicting the formatter's result.
- **Class T: refuse the cells.** Withhold the fix when a header part holds code that a structural transform of the target rewrites. The cells are an unbraced embedded statement of the `if` chain, a list with several attributes on the declaration, and an expression body in RH5110's body part.
  - It is a cheap syntactic check, and the class is rare (no corpus hit; RH5405/RH5406 or the attribute rules report the input anyway).
  - The alternative keeps the code as the new requirements say. Its cost is whatever stops those transforms from touching a part. As I read the code, that is a test of the part marks the tree already carries.
  - Withholding for a rare class is the lead's decision. Keeping the code is what the spec already says (Output question 3).
- **RH5110, code behind the last clause on its line (a `{`).** Refuse by withholding (Output question 1). The check is cheap and syntactic: the body's `{` stands on the line the last clause ends on.
- **RH5110, a body on a later line after a blank line, or with its `{` in another column.** Lay out that gap as formatting does (Output question 2). This is the gap rule every SHARED-FIX-013 fix already follows, and it needs nothing new.
- **Declare a shape unsupported.** Not an option. Every class here is defined by what a code fix would change, not by trivia a cheap precheck sees, and declaring it would delete no formatter special case.
- **Simpler existing helper.** `rg` over `src/Reihitsu.Core` for a helper that decides "this node lies in a kept part": none. The marks live in `Reihitsu.Formatter` (`KeptParts.IsKeptNode`), which the transforms already call.

## Output questions

All three are rare shapes. Follow-up-filter facts for each: no damage under any option (everything compiles and converges, comments are kept), and no corpus hit (`src/`, thoenissen/Scruffy searched). So the lead decides them on the recommendation (`squad/maintainer.md`, *Rare shapes are the lead's*). They are needed before the test implementer starts, because the spec examples in §2 and §3 and RH5110-003's examples would be pinned otherwise.

**1 · RH5110 · Generic type constraints should be on their own line with proper indentation — a block body whose `{` stands on the last clause's line**

Input:
```csharp
class C<T> where T : class {
    int _x;
}

class D
{
    int M<T>() where T : class => 1+2;
}
```

Before (`main`, measured for `C`; `D` as change doc §2):
```csharp
class C<T>
    where T : class
{
    int _x;
}

class D
{
    int M<T>()
        where T : class
    {
        return 1 + 2;
    }
}
```

After, A (the spec as written, decision 3):
```csharp
class C<T>
    where T : class {
    int _x;
}

class D
{
    int M<T>()
        where T : class => 1+2;
}
```

After, B (recommended): `C` is reported and no code fix is offered; `D` as A.

Why B: the gap rule of FMT-PIPE-035 writes a line break in front of the `{` (FMT-BREAK-002). Keeping that `{` behind a clause that moves to a new line needs a capability no entry point has. The expression body and a `;` behind the clause also stay behind it under the gap rule, so only the `{` cell needs the refusal. For the expression body this is derived, not run: the line-break phase joins the gap in front of an expression body's `=>` (the gap of FMT-UNSUP-013), provided class T keeps the transform off the body part.

The boundary in this batch: §2's `{ int  _x  =  1; }` on the clause's line falls under B, the same as `C`. An expression body or a `;` on the clause's line falls under A. A `{` on the next line is question 2 or the spec's §1/§4.

**2 · RH5110 · Generic type constraints should be on their own line with proper indentation — a body on a later line that is not where formatting puts it**

Input:
```csharp
class C<T> where T : class

{
    T _x;
}

class D
{
    void M<T>() where T : class
        {
        }
}
```

Before (`main`, measured):
```csharp
class C<T>
    where T : class
{
    T _x;
}

class D
{
    void M<T>()
        where T : class
    {
    }
}
```

After, A (the spec as written: "its lines stay as written"):
```csharp
class C<T>
    where T : class

{
    T _x;
}

class D
{
    void M<T>()
        where T : class
        {
        }
}
```

After, B (recommended): as `main` for these inputs. The gap in front of the body is laid out as formatting lays it out, and the body's own code is kept.

Why B: the gap in front of a part is the phases' in every SHARED-FIX-013 fix (FMT-PIPE-035), and A would need a kept gap the entry point does not have. On the other side of this boundary, a body on the next line in the declaration's column, which is the common case, gives the same output under A and B (change doc §1, §4).

**3 · RH5403 / RH5404 / RH5417 · a header holding code that the formatter rewrites, not only respaces**

Input:
```csharp
using System;

[Obsolete, Serializable] public class A { public int X; }

class C
{
    void M(int a)
    {
        if (a > 0) { a++; } else a--;
    }
}
```

Before (`main`, measured; RH5404 on `A`, RH5403 on the block):
```csharp
using System;

[Obsolete]
[Serializable]
public class A
{
    public int X;
}

class C
{
    void M(int a)
    {
        if (a > 0)
        {
            a++;
        }
        else
        {
            a--;
        }
    }
}
```

After, A (recommended; what the new RH5403-003 and RH5404-003 already state, derived and not run):
```csharp
using System;

[Obsolete, Serializable] public class A
{
    public int X;
}

class C
{
    void M(int a)
    {
        if (a > 0)
        {
            a++;
        }
        else a--;
    }
}
```

After, B: as `main` for these inputs. A header whose code a structural rewrite changes is laid out as formatting lays it out.

Why A: P9's reason gives exactly this output, since the attribute list and the `else` body are not the reported block. B would add a third exception next to the tab and "left of the target" fallbacks.

Two more inputs belong here: `if (a > 0) a++; else { a--; }` gives `if (a > 0) a++; else`, then the else's block on its own lines; and the RH5417 and RH5110 cells of class T. All are listed under *Breaking inputs*. Whichever option is taken, the change doc must list these inputs under `Visible output changes`.

## Internal choices

- **RH5403-003's example "`catch (Exception e)`" names a case no caller reaches.** `StatementBlockParentPolicy.IsCovered` does not admit a `try`, `catch`, or `finally` block, so a `try` statement is never the construct. Recommend dropping it from the example list, together with "the body of its … `catch`, or `finally` clause" if the spec author agrees. This is spec wording only.
- **The change doc's "The formatter does not change".** Recommend rewording it to "The formatter's requirements do not change". The transforms may have to honour FMT-PIPE-035 for token-run parts (class T), and that is a formatter code change against an unchanged requirement.
- **Where class T is fixed, if the lead keeps Output question 3 at A.** It can be fixed in the transforms (formatter scope) or by passing different parts. That is the implementer's choice, and either changes no visible output beyond A.

## Issue goals

- The 2026-12-09 comment's "Done when" is met by the spec's RH5403 example: `() => { return  1; }` is kept and the statement is corrected. A regression test is still needed.
- Every other goal is as decided in rows 1–2 of `00-lead.md`. I have no further goal to drop.

## Architecture findings

_None._ Class T is one decision with one owner: FMT-PIPE-035 says a part keeps its code, and the pipeline's `KeptParts` enforces it. The protection works per node and misses token-run parts whose owner is the target. That is a local defect of the formatter that this change exposes, not two components owning one decision.

## Follow-up candidates

_None_ beyond those in `00-lead.md`. The sibling fixes RH5402 and RH5405 already keep the header (measured), so the principle needs no further rule here.
