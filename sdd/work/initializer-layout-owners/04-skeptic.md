Role: skeptic
Commit: 8976bfb
Verdict: #2023: output question (one new boundary question; spec author's question 1 stands); #2025: proceed (untouched by the spec diff)

The prompt carried no intended fix, suspected cause, or hoped-for verdict. This handover challenges the spec diff `git diff 1de5019 HEAD -- sdd/specs` and the change doc `sdd/changes/2026-11/assigned-initializer-brace-joins.md`, after the maintainer's answer B (decision 9, `00-lead.md`). Every output quoted below is today's, from `scripts/format.sh` or `scripts/apply-fix.sh` on this branch. Fixtures were in the session scratchpad and are deleted. No production code was patched.

## thoenissen/Reihitsu#2023

### Premise

The change is real and reachable. The CLI and whole-document formatting reach every shape below. So do the code fixes that format an enclosing node: RH5301 and RH5303 format the object creation, RH5304 formats the assignment, and RH5111 formats the declarator or the assignment. No code fix formats an `InitializerExpressionSyntax` as its own target. Every `FormatNodeInDocument*` call in `src/Reihitsu.Analyzer.CodeFixes` passes an argument list, a declaration, a lambda, a statement, a chain, a member, an object creation, or an assignment. So the root fact *Assigned collection initializer* (FMT-PIPE-024) is still reached by no caller. See internal choice 1.

The change doc's *Why* holds:

**Claim: today's output is not idempotent.** Confirmed, and the defect goes deeper than one level. Fixture `E1` has these lines inside `new C { … }`:
- `e`: `Inner = { X = 1, Inner = { X = 2 } }`
- `f`: `Map = { [0] = { X = 1 } }`
- `g`: `Inner = { Inner = { Inner = { X = 3 } } }`

`scripts/format.sh` was run three times on copies:
- **Pass 1:** formats 4 of 4 files. Every outer brace stays on its `=` line; only the innermost one goes below.
- **Pass 2:** changes `E1` again. It moves the outer braces of `e` and `f` and the middle brace of `g`.
- **Pass 3:** changes `E1` again. It moves the outer brace of `g`.

So today the output converges by one nesting level per pass.

Mechanism: `VisitInitializerExpression` sends an assigned initializer that is not a collection initializer to `BracePlacer.EnsureBraceOnOwnLine`. That calls `TokenGapNormalizer.PlaceTokenOnOwnLine`, which returns the node unchanged when `TokenLocator.TryGetPreviousToken` finds no previous token. The token in front of the brace is the `=`, which lies outside the initializer. After the visit of a child has rebuilt the initializer, the node is detached, so the `=` cannot be found.

Other members of that class are stable today. Fixture `W3` (compiles) holds a `with` initializer, an anonymous object, `new D { … Inner = new D { … } }`, and `new D() { … Inner = new() { … } }`. Pass 1 formats it, pass 2 reports "Formatted 0 of 1 file(s)". `VisitWithExpression`, `VisitAnonymousObjectCreationExpression`, and `VisitObjectCreationExpression` place those braces from the owning node, where the token in front of the brace is still reachable. Answer B takes the assigned initializer off the failing path, so the change doc's claim that B removes the case is right.

**Claim: a brace moves when an element is added.** Confirmed, and the change doc leaves out a common form of it. Fixture `H1` (compiles) has a `Dictionary<string, string> Headers`:
- `Headers = { { "a", "b" } }` gives `Headers = {` ⏎ `{ "a", "b" }` ⏎ `}`. That is a collection initializer, joined.
- `Headers = { ["a"] = "b" }` gives `Headers =` ⏎ `{` ⏎ `["a"] = "b"` ⏎ `}`. That is an object initializer, on its own line.

Both are stable on a second pass. Output question 1 below covers this.

**Spec diff against the code and against other specs.** I found no contradiction that the run leaves standing, apart from these two:
- **RH5111-002.** Its *Why* says "A nested object initializer is the exception, because its opening brace goes on a line of its own". That now contradicts FMT-BREAK-016. The same sentence is on `documentation/rules/RH5111.md:24`. The spec author leaves both until its output question 1 is answered. Both must change under either answer. See *Output questions*.
- **The RH5111 test.** The summary of `RH5111AssignmentsMustHaveProperLineBreaksAnalyzerTests.VerifyNoDiagnosticsForNestedInitializerMemberValue` says "because the formatter never collapses that shape onto the operator line". That becomes false whatever RH5111 decides (FC-031).

Checked and still true:
- RH5304's non-goal (`Inner = { X = 1 }` is not reported).
- FMT-BREAK-038's comma list.
- FMT-BLANK-020's sentence on the assigned collection initializer.
- The `L =⏎{` in the FMT-BLANK-020 example, which is in that example's input block, not its output.

**Search for the old layout as expected output.** `rg -U '(\w|\]) =\r?\n[ \t]*\{'` over the specs, the rule pages, `src/`, and `tests/` finds `Name =⏎{` as expected output in two places only:
- `AttachedPartLineStartTests`, the `A =`/`{`/`[0] = arr[0]` block of the expected string (around line 859).
- The RH5111 test above.

Every other hit is an array declarator, a collection initializer in an input, or an analyzer input. `src/` has no hit, so the self-hosting rows are not affected.

**FC-013 on the new layout.** Fixture `B1` holds the new layout for `Headers = {`/`["a"] = "b"`, `Map = {`/`[0] = {`, and `Items = { // c`/`}`. It compiles. `scripts/apply-fix.sh` for RH5111, RH5301, RH5303, and RH5304 gives `no-diagnostic` under LF and CRLF for each. So no layout rule reports the formatter's new output. The spec author's sweep over every fixable RH5/RH6 ID covered the change doc's own shapes.

### Mechanism and candidates

This is a behavior change, not a bug, so there is no mechanism sentence. The non-idempotence above has one; its class has one failing member (the assigned initializer that is not a collection initializer), and B removes it.

Dispatch for the class "initializer assigned inside an object initializer":
- **Today's code:** `InitializerExpressionSyntax` with `Parent is AssignmentExpressionSyntax`, in `LineBreakInitializerRewriter.IsAssignedCollectionInitializer` (kind-gated), `LineBreakAssignmentRewriter.NormalizeCollectionInitializerAssignment` (kind-gated), and `ObjectInitializerContributor` (the `InitializerExpressionSyntax { Parent: AssignmentExpressionSyntax }` case, not kind-gated).
- **Spec set:**
  - Kinds of the right operand: `CollectionInitializerExpression` and `ObjectInitializerExpression`. The empty `{ }` is an object initializer.
  - Targets: `IdentifierNameSyntax` and `ImplicitElementAccessSyntax`.
  - Contents: elements, member assignments, index assignments (the dictionary initializer), nothing.
- **Non-members, checked:**
  - In a `with` initializer, `r with { Inner = { X = 1 } }` and `r with { Items = { } }` do not compile (`scripts/compile-fixture.sh`: CS1525 "Invalid expression term '{'"), so the formatter leaves them alone.
  - A compound assignment `d.Items += { 1 }` gives CS1525.
- **Membership differs between code and spec in one place.** `new L { 1, X =⏎{ 2 } }` (fixture `M1`) gives only CS0747, which is reported in binding. So the formatter formats it. It is an assignment inside a *collection* initializer, outside the spec's "element of an object initializer". Today it is joined (`X = {`/`2`/`}`). See internal choice 3.

### Breaking inputs

Failure classes that reach the change:
- **FC-010/FC-017:** idempotence on nesting; a second pass is required, and LF and CRLF.
- **FC-027:** nesting and enclosing scopes.
- **FC-019/FC-021:** trivia in the gap and at the brace.
- **FC-028:** whole document compared with the RH5304 node-level fix.
- **FC-031:** the summaries of `NormalizeCollectionInitializerAssignment`, `IsAssignedCollectionInitializer`, and the `ObjectInitializerContributor` comment ("A brace that starts its line takes the column of the assigned member"), and the RH5111 test summary above.
- **FC-042-like dead branch:** see internal choice 2.
- **FC-013:** checked above; holds.

Matrix *Trivia in a gap* (the `=`–`{` gap): unchanged by B. A comment or a directive in the gap is refused by FMT-UNSUP-020 for every assignment, whatever the right operand's kind. The generic rows of `UnsupportedAssignmentCommentTests` pin it, and skeptic 02's `U1`–`U3` showed it. The rows "none, brace on the next line" and "none, blank line between" are new for the object-initializer kinds (see below).

Trivia at the brace, not in the gap. Fixture `T1` (compiles). The *Today* column is the object-initializer output, and the collection rows show what B gives for the same shape:

| Cell | Input | Today | Existing test |
|---|---|---|---|
| empty, `//` behind `{` | `Items = { // c⏎}` | `Items =`⏎`{ // c`⏎`}` | none found |
| empty, `/* */` inside | `Items = { /* c */ }` | `Items =`⏎`{ /* c */`⏎`}` | none found |
| empty, own-line comment inside | `Items = {⏎// c⏎}` | `Items =`⏎`{`⏎`// c`⏎`}` | none found |
| member-setting, brace below, `//` behind `{` | `Inner =⏎{ // c⏎X = 1 }` | `Inner =`⏎`{ // c`⏎`X = 1`⏎`}` | none found |
| member-setting, comment before `}` | `Inner = { X = 1⏎// c⏎}` | blank line inserted above `// c` (FMT-BLANK-011) | none found |
| collection counterpart, `//` behind `{` | `Items =⏎{ // c⏎1 }` | `Items = { // c`⏎`1`⏎`}` (1 at brace + 4) | none found |
| collection counterpart, comment before `}` | `Items = { 1⏎// c⏎}` | `Items = {`⏎`1`⏎(blank)⏎`// c`⏎`}` | none found |

What these cells give under B follows from FMT-BREAK-016, FMT-BREAK-021, FMT-INDENT-023, and the comment rule "a comment that precedes a closing brace is one level deeper than the brace" (indentation.md, line 268). They are not output questions.

Matrix *Parents of the handled node*. Fixtures `P1` (compiles) and `E1`. Every row is stable on a second pass, except the nesting rows marked.

| Cell | Input | Today | Existing test |
|---|---|---|---|
| empty, one line | `Items = { }` | brace below `=` | none found |
| member-setting, one line | `Inner = { X = 1 }` | brace below `=` | none found |
| member-setting, brace written below `=` (`main`'s own layout) | `Inner =⏎{⏎X = 1⏎}` | unchanged | `RH5111…VerifyNoDiagnosticsForNestedInitializerMemberValue` (analyzer input only) |
| member-setting, blank line in the gap | `Inner =⏎⏎{ X = 1 }` | brace below `=`, blank line gone | none found |
| dictionary initializer (index elements) | `Headers = { ["a"] = "b" }` | brace below `=` | `AttachedPartLineStartTests` (the `A =`/`[0] = arr[0]` block) pins today's value and changes under B |
| index target | `Map = { [0] = { X = 1 } }` | `[0] =`⏎`{`; `Map = {` in pass 1, moved in pass 2 | none found |
| nested two levels | `Inner = { X = 1, Inner = { X = 2 } }` | not idempotent (pass 2 moves the outer brace) | none found |
| nested three levels | `Inner = { Inner = { Inner = { X = 3 } } }` | not idempotent (passes 2 and 3 each move one brace) | none found |
| enclosing creation: `new()`, field initializer, expression body, argument, lambda body, collection-expression element, `return` | `… new D { Inner = { X = 1 } } …` | brace below `=` in each | none found |
| boundary: object creation behind `=` | `Next = new() { X = 3 }`, `Next = new D { X = 3 }` | `new()`/`new D` on the `=` line, `{` on its own line; unchanged by B | the new FMT-BREAK-016 example |
| boundary: array creation behind `=` | `Arr = new[] { 1 }` | stays on one line; unchanged | FMT-BREAK-046 tests |
| node-level, RH5304 fix (root is the assignment) | the change doc's RH5304 input | brace below `=` for the inner `Inner = { X = 1 }` | none found |
| node-level, RH5301, RH5303, RH5111 fixes | the change doc's inputs | as the change doc's *before* | none found for the nested object initializer |

The enclosing-creation rows do not change the decision: the join happens inside the object initializer wherever the creation stands, and the outer layout of those parents is unchanged. One or two of them are enough; I list them because the matrix requires it. The nesting rows need a second-pass check (FC-017). The three-level row is the one that tells "converges in one pass" from "converges by one level per pass".

### Surfaces

| Surface | Must change / must stay / not involved |
|---|---|
| `LineBreakAssignmentRewriter` (the owner after decision 3) | must change: the join covers every initializer kind on the right of an assignment |
| `LineBreakInitializerRewriter.VisitInitializerExpression` | must change: an assigned initializer of any kind leaves the `else` branch (`EnsureBraceOnOwnLine`) and gets FMT-BREAK-021's element and closing-brace placement only |
| `ObjectInitializerContributor` (indentation phase) | must change, or stays with a dead branch: its "brace starts its line → member column" branch is reached by no input once every such brace is joined (internal choice 2); the brace-anchored part already produces the new layout (pass 1 of `e`) |
| `ReihitsuFormatterHelpers` root fact, FMT-PIPE-024 | not involved: no caller (internal choice 1) |
| Precheck, FMT-UNSUP-020 | not involved; must stay |
| Analyzers RH5301, RH5303, RH5304 | not involved (no diagnostic on the new layout; fixture `B1`) |
| RH5111 analyzer, RH5111-002, rule page `RH5111.md` | must change in text under either answer; the analyzer changes only under answer B to output question 2 |
| Code fixes RH5301, RH5303, RH5304, RH5111 and Fix All | results change as the change doc lists (they delegate to the formatter); no fix code changes |
| `Reihitsu.Core` | not involved |
| Spec | written; one wording addition after output question 1 (internal choice 4) |
| Tests | `AttachedPartLineStartTests` and the RH5111 test summary are updated; every "none found" cell above is new |

### Refuse option

- **Refuse: keep the old layout (answer A).** The maintainer rejected it. Its cost would have been zero production lines plus a separate fix for the non-idempotence. That fix is not optional either way, because today's output takes as many passes as the nesting has levels.
- **The requested change.** It widens one owner from one initializer kind to all of them, removes the `else`-branch path for assigned initializers, and removes a dead indentation branch. That is a net deletion of a few lines in three files, with no new type.
- **Declaring a shape unsupported.** Not an option: no shape here costs a special case.
- **Narrower option: join only the shapes the answer names** (one-line empty or member-setting, member target). That would add a kind or target test the requested change does not need, and it would leave the index-target and dictionary rows inconsistent with `{ "a", "b" }`. Not recommended, but it is the visible alternative output question 1 asks about.

### Output questions

**1 · Formatter — a dictionary initializer, and an initializer assigned to an index, inside an object initializer**

The maintainer's answer named the empty initializer and the one that sets members, each assigned to a member. These two neighbours are named by neither. The spec draft joins both, and the spec author's output question 3 covers the second one. I recommend asking them together, with the boundary on each side shown.

Input:
```csharp
var a = new D { Headers = { ["a"] = "b" } };
var b = new D { Headers = { { "a", "b" } } };
var f = new C { Map = { [0] = { X = 1 } } };
```

Before (`main`; `a` and `b` are stable, `f` is the first pass, and a second pass moves `Map`'s brace onto a line of its own as well):
```csharp
var a = new D
        {
            Headers =
            {
                ["a"] = "b"
            }
        };
var b = new D
        {
            Headers = {
                          { "a", "b" }
                      }
        };
var f = new C
        {
            Map = {
                      [0] =
                      {
                          X = 1
                      }
                  }
        };
```

After, A (recommended): `b` unchanged; `a` and `f` lay out like `b`:
```csharp
var a = new D
        {
            Headers = {
                          ["a"] = "b"
                      }
        };
var f = new C
        {
            Map = {
                      [0] = {
                                X = 1
                            }
                  }
        };
```

After, B: `a` stays as *Before*, and `f` becomes stable as *Before*'s second pass, with `Map =` and `[0] =` each followed by `{` on a line of its own.

Why A: the two ways of writing the same dictionary then share one layout, and the brace does not move when the author switches between them.

**2 · RH5111 · Assignments must have proper line breaks — an empty initializer, or one that sets members or entries, below the `=`**

This is the spec author's output question 1 (`03-spec-author.md`). It stands, and I agree with recommending B. Two additions before it is asked:
- **Both options change the rule page.** `documentation/rules/RH5111.md:24` gives the brace's own line as the reason for the exemption, and that reason is false once answer B is built. Under option A the sentence needs a new reason; under option B it goes. The *After* of each option should show the rule page's new sentence, or say that it is removed.
- **Option B reports more shapes.** It also reports `Headers =⏎{ ["a"] = "b" }` and `[0] =⏎{ X = 1 }` when output question 1 above is answered A. The option's text should say so, so that its list is complete.

The spec author's output question 2 (a brace the author wrote below the `=`) needs no answer, in my reading. The maintainer's answer lays these out "like `Items = { 1 }`", and that brace joins wherever it was written. Its output is pinned for the collection initializer by the tests skeptic 02 lists. The lead may still show it as a boundary in the batch.

### Internal choices

1. **The root fact *Assigned collection initializer* (FMT-PIPE-024, `ReihitsuFormatterHelpers`).** No caller formats an assigned initializer as its root, so this fact decides no visible output.
   - (a) Keep the fact and the FMT-PIPE-024 row as they are. Make only the in-tree check of the line-break phase kind-independent.
   - (b) Widen the fact and the row to every initializer assigned inside an object initializer.

   Recommend (a), as the spec author did. The in-tree check and the root check of `IsAssignedCollectionInitializer` then differ in kind; the implementer either splits the predicate or names the difference in its summary (FC-031).
2. **The dead branch of `ObjectInitializerContributor`.** The `IsFirstOnLine(initializer.OpenBraceToken)` branch gives a brace that starts its line the column of the assigned member. After B, no input reaches such a brace:
   - every assigned brace is joined;
   - a comment or directive in the gap is refused (FMT-UNSUP-020);
   - in a detached root the parent is not an assignment.

   The spec draft already deleted the matching FMT-INDENT-023 sentence.
   - (a) Remove the branch and its comment.
   - (b) Keep it.

   Recommend (a). Keeping it leaves an owner of a decision no spec states. Same output.
3. **The assignment inside a collection initializer** (`new L { 1, X = { 2 } }`, CS0747 only). Today it is joined because the check is `Parent is AssignmentExpressionSyntax`. The spec's "element of an object initializer" does not cover it.
   - (a) Leave the spec as is and the code as it is for this input.
   - (b) Widen the spec's sentence to "an element of an initializer".

   Recommend (a). Code that does not compile is rare, and the output does not change.
4. **Wording of FMT-BREAK-016's list** ("whatever the initializer holds: a collection initializer …, an object initializer that sets members …, or nothing"). After output question 1, add the dictionary initializer (`Headers = { ["a"] = "b" }`) to the list, or the opposite boundary if B is chosen, and add a matching line to the new example. Spec text only; recommend adding it.

### Issue goals

The goals are as decided in decisions 3 and 4. Answer B widens "the join has one owner" from the collection initializer to every assigned initializer, which the spec diff already states. No goal is dropped. The goal "a test pins the output of an assigned collection initializer whose `{` is written on the line below the `=`" is extended by the "none found" rows above; the three-level nesting row with a second pass is the one that matters most.

### Architecture findings

Today's non-idempotence (*Premise*) is a structural cause within the run's components. `BracePlacer.EnsureBraceOnOwnLine` is called on a node whose brace's previous token lies outside it, from a visitor that rebuilds the node bottom-up first. The decision then depends on whether a descendant changed. Answer B takes the only failing member off that path, and `W3` shows that the other callers are stable. Nothing further to change unless the implementation keeps an assigned initializer on that path.

### Follow-up candidates

The spec author's follow-up candidate (RH5301/RH5304 report no misaligned empty or member-setting initializer assigned inside an object initializer) stands. Extend it to the dictionary initializer, `Headers = {⏎["a"] = "b"⏎   }` misaligned, which RH5304 does not report because the initializer is not a collection initializer. Nothing else.

## thoenissen/Reihitsu#2025

No change since `02-skeptic.md`; the spec diff and the change doc do not touch it. FMT-BREAK-022's constructs do not include an initializer assigned inside an object initializer. Answer B changes only the non-complex path of `VisitInitializerExpression`. A complex element initializer's enclosing initializer is still always a collection initializer, so decision 5 (drop its `EnsureBraceOnOwnLine`) keeps its premise.

Verdict: proceed, under decisions 5–7.
