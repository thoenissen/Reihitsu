Role: skeptic
Commit: 5e62864
Verdict: #1549: proceed narrower (the brackets join; drop the split-fix addendum), lambda part as #2237; #2237: output question

No message carried an intended fix, a cause, or a hoped-for verdict. The lead's decisions 1–4 in `00-lead.md` were treated as the spec's current state, not as settled facts.

All fixtures are under `/tmp/sk/<dir>/` (deleted afterwards). The commands were `scripts/compile-fixture.sh`, `scripts/format.sh` (run twice where idempotency is claimed), and `scripts/apply-fix.sh [--diagnostics-only]`, on the branch at 5e62864. `src/` is unchanged from `main`, so these outputs are `main`'s. LF and CRLF gave the same results everywhere. No `build.sh` or `test.sh` run was needed.

## thoenissen/Reihitsu#2237

The lambda part of #1549 is the same question and is handled here.

### Premise

- **The case is real, and the CLI and whole-document formatting reach it.** Today an attributed lambda is broken behind its list, and RH5513/RH5527 report the one-line form. Fixture `/tmp/sk/api/a.cs`, which compiles:

  ```csharp
  using System;
  using System.Threading.Tasks;

  class Authorize : Attribute;

  class App
  {
      public void MapGet(string p, Delegate d)
      {
      }
  }

  class C
  {
      void M(App app)
      {
          app.MapGet("/admin", [Authorize] () => "secret");
          app.MapGet("/user", [Authorize] async (int id) =>
          {
              await Task.Yield();
              return id;
          });
      }
  }
  ```

  `apply-fix.sh --diagnostics-only RH5513` reports `a.cs(17,30)-(17,41)` and `a.cs(18,29)-(18,40)`, "Method attributes must be on their own line". `format.sh` writes:

  ```csharp
          app.MapGet("/admin",
                     [Authorize]
                     () => "secret");
          app.MapGet("/user",
                     [Authorize]
                     async (int id) =>
                     {
                         await Task.Yield();

                         return id;
                     });
  ```

- **The decision is not a rare shape. The maintainer asked for it, so it fails the "rare" test of `maintainer.md`.** The accepted change doc `sdd/changes/2026-12/index-list-lambda-attribute-line-break.md` records, under *A lambda's attribute list on the lambda's line is a separate change (answer "D later")*, that the maintainer raised exactly this option, `Func<int, int> f = [A] (int x) => x;` and `P([A] (int x) => x, 1);` on one line, and deferred it "to its own follow-up issue". #2237 is that issue.
  - The spec author's 02 handover says the deferral "could not be checked from the repository". It can: it is in the change doc named above.
  - `sdd/changes/2026-12/attribute-join-list-unwrap.md`, answer 3A, also has the maintainer answer that "an own list without a target, or with `return:` or `method:`, keeps the output of `main`".
  - The follow-up filter passes a case "the maintainer asked for", so this is not a shape that fails the filter (`maintainer.md`, *Rare shapes are the lead's*).
  - The answer also changes code people commonly write. The ASP.NET Core minimal-API form `app.MapGet("/x", [Authorize] () => ...)` is the case above. The corpus (`src/`, Scruffy) has no hit, but that form is the documented way to authorize an endpoint. `maintainer.md` still asks such a question.
  - So lead decisions 1 and 2 are not resolved under `maintainer.md`. They are output questions for the batch before the test implementer (OQ 1 below).
- **The issue's "Before" is stale.** The lambda now sits at the continuation column, not under `[` (spec author 01 says the same).

### Mechanism and candidates
_N/A_ (behavior change). The dispatch for the placement is `AttributeTargetFormattingShared.ResolvePlacementMode` → `UsesParameterLayout` (`src/Reihitsu.Formatter/Pipeline/LineBreaks/Utilities/AttributeTargetFormattingShared.cs`). It keys on `AttributeTargetUtilities.TryResolveLayoutTarget` (`src/Reihitsu.Core/AttributeTargetUtilities.cs`). The owners of an `AttributeListSyntax` come from `AttributeTargetUtilities.GetAttributeLists`. `LambdaExpressionSyntax` is the only expression owner, and only `ParenthesizedLambdaExpressionSyntax` compiles with one: `Func<int, int> f = [A] x => x;` gives CS8916 ("Attributes on lambda expressions require a parenthesized parameter list"), fixture `/tmp/sk/simple`.

### Breaking inputs

**Conflict the draft creates (FC-013, SHARED-DIAG-010).** The draft keeps a lambda's own list on its line and merges it "whatever its target" (FMT-BREAK-027, FMT-STRUCT-029). It exempts only RH5513/5514/5527/5528 (SHARED-ATTR-027). `TryResolveTarget` resolves a lambda's `field:`, `property:`, `event:`, `assembly:`, and `module:` list to those targets ("whatever declaration it is attached to", SHARED-ATTR-002). Their rules report the lambda's list today, so they would report the formatter's new output.

Fixture `/tmp/sk/targets/t.cs` compiles:

```csharp
using System;

class A : Attribute;
class B : Attribute;

class C
{
    void M()
    {
        Func<int, int> f = [field: A] (int x) => x;
        Func<int, int> p = [property: A] (int x) => x;
        Func<int, int> e = [event: A] (int x) => x;
        Func<int, int> q = [param: A] (int x) => x;
        Func<int, int> t = [typevar: A] (int x) => x;
        Func<int, int> y = [type: A] (int x) => x;
        Func<int, int> u = [foo: A] (int x) => x;
        Func<int, int> g = [field: A, B] (int x) => x;
    }
}
```

- `--diagnostics-only`: RH5517 on `(10,28)-(10,38)` and `(17,28)-(17,41)`; RH5518 on `(17,28)-(17,41)`; RH5515 on `(11,28)-(11,41)`; RH5519 on `(12,28)-(12,38)`; RH5513 on `(15,28)-(15,37)` (`type:`). RH5523, RH5524, and RH5529 report nothing.
- `/tmp/sk/am/a.cs` (`[assembly: A] (int x) => x`, `[module: A] (int x) => x`) compiles and gets RH5501 and RH5503.
- `/tmp/sk/shape/a.cs`: the lists `[assembly: A, B]`, `[module: A, B]`, `[field: A, B]`, `[property: A, B]`, and `[event: A, B]` on a lambda get RH5502, RH5504, RH5518, RH5516, and RH5520. `[param: A] [param: B]` gets RH5524, and `[typevar: A] [typevar: B]` gets RH5529.

The class matrix, by the target of a lambda's own list:

| Target | Rules | After the draft |
|---|---|---|
| none, `type:`, `method:` | RH5513, RH5514 | holds (SHARED-ATTR-027) |
| `return:` | RH5527, RH5528 | holds (SHARED-ATTR-027) |
| `param:` | RH5523 (inline), RH5524 (merged) | holds: the formatter keeps the list inline and merged |
| `typevar:` | RH5529 (merged) | holds |
| unknown (`foo:`) | none | holds |
| `field:` | RH5517, RH5518 | **fails**: the formatter's one-line, merged output is reported, and the fixes' output is reverted by the formatter |
| `property:` | RH5515, RH5516 | **fails** |
| `event:` | RH5519, RH5520 | **fails** |
| `assembly:` | RH5501, RH5502 | **fails** |
| `module:` | RH5503, RH5504 | **fails** |

All failing members are rare: no corpus hit, and each is an attribute the compiler does not apply where it is written. The draft's internal choice ("`[field: A]` keeps its rule's behavior") is the cause. OQ 2 below asks for the rare-shape decision.

**Failure classes that reach the lambda part:** FC-004, FC-019, FC-020, and FC-021 (trivia in the joined gap behind a lambda's list and in the merge stretch), FC-003, FC-010 and FC-017 (two passes, LF and CRLF), FC-013 (above), FC-015 (see *Internal choices*), FC-016 and FC-027 (parents), FC-028 (the code fixes RH5111 and RH3202 format nodes that hold such lambdas, change doc item 5), and FC-031.

**Matrix *Parents of the handled node*** (the lambda that carries its own list). Fixtures `/tmp/sk/parents/p.cs` and `/tmp/sk/coll/a.cs` compile with every row below. Today every row is broken behind `[A]`.

| Parent | Input | Existing test |
|---|---|---|
| local declaration | `Func<int, int> a = [A] (int x) => x;` | none found for the new output |
| field initializer | `Func<int, int> F = [A] (int x) => x;` | none found |
| arrow body (converted to a block) | `Func<int, int> G() => [A] (int x) => x;` | none found |
| `return` / `yield return` | `return [A] (int x) => x;` / `yield return [A] (int x) => x;` | none found |
| assignment | `f = [A] (int x) => x;` | none found |
| argument, first and later | `P([A] (int x) => x, 1)`, `M(y, [A] (int a) => a)` | `ParameterAttributeJoinInsideListTests.LambdaWithItsOwnAttributeListKeepsTheArgumentListWrapped` and `LambdaWithABlockBodyKeepsTheArgumentListWrapped` pin today's wrap and flip |
| index list | `this[[A] (int x) => x, 1]` | `IndexListLambdaAttributeLineBreakTests`, `IndexListLambdaAttributeSurroundingConstructTests`, `IndexListElementJudgedAsThePhaseLeavesItTests`, `ListElementAttributeLayoutSinglePassTests.IndexerArgumentCallWithAttributedLambda*` pin today's output; all change |
| array initializer | `new Func<int, int>[] { [A] (int x) => x, (int x) => x }` | none found. Today: `[A]⏎(int x) => x, (int x) => x` inside the braces |
| collection expression, not as first element | `Func<int, int>[] a = [null, [A] (int x) => x];` | none found. As the first element, `[[A] (int x) => x]` does not parse (CS1003), so no caller reaches it |
| conditional branch | `b ? [A] (int x) => x : (int x) => x` | none found |
| switch-expression arm | `0 => [A] (int x) => x,` | none found |
| parenthesized / cast | `(Func<int, int>)([A] (int x) => x)` | none found |
| nested lambda body | `(int y) => [A] (int x) => x + y` | none found |
| interpolation, C# 10 and C# 11+ | `$"{((Func<int, int>)([A] (int x) => x))(1)}"` | `NonVerbatimInterpolationLineBreakTests.LambdaAttributeInInterpolationKeepsItsLineInCSharp10` (C# 10 only) |

Nesting: a lambda with its own list inside another such lambda (`[A] (int y) => P2([B] (int x) => x)`). Today both are broken. Form: expression body, and block body (`[A] (int x) => { return x; }`).

**The token behind the list** (FMT-BREAK-027 names the list): another list, `static`, `async`, an explicit return type (`[A] int (int x) => x`, `[A] static int (int x) => { … }`), and `(`. Each compiles (`/tmp/sk/shapes/s.cs`). Today each is broken behind the list.

**Matrix *What stands in front of an anchor token*** (FMT-INDENT-028 and RH5205 both take the block column from `(` or `async`). The change puts the list in front of the anchor on its line.
- Cells in front of the anchor: `[A] `, `[A] static `, `[A] int `, `[A] static int `, `[return: A] [B] `, `[A] /* c */ [B] `, and `[A] // c` with a line break (the anchor then starts its line).
- Line: on the statement's line, and on a line of its own (argument list wrapped by a block-bodied lambda).
- Two cells checked: the hand-written *after* below gets no RH5205 diagnostic (`apply-fix.sh --diagnostics-only RH5205 /tmp/sk/r5205`, "no-diagnostic"):

  ```csharp
          Func<int, int> b = [Authorize] (int x) =>
                                         {
                                             return x;
                                         };
          app.MapGet("/user",
                     [Authorize] async (int id) =>
                                 {
                                     await Task.Yield();

                                     return id;
                                 });
  ```

  The other cells are unchecked.

**Matrix *Both sides of a removed token*** (the merge removes `]` and `[` between the lambda's lists of one target):
- Trivia: none, a `/* */` comment, a `/** */` comment, and an `#if`/`#endif` or `#pragma` directive.
- Side: behind the first list's `]`, in front of the removed `[`, behind the removed `]`, and in front of the token behind the last list.
- Line: the same line, or a line of its own.
- Today `[A] /* c */ [B] (int x) => x` and `[A] [B] /* c */ (int x) => x` are split and broken. `[A]⏎#if DEBUG⏎[B]⏎#endif⏎(int x) => x` keeps the directive (`/tmp/sk/shapes/s.cs`).
- Existing coverage for parameter owners only: `AttributeListStructuralFinalOutputTests.CommentLeadingTheTokenBehindTheListsBlocksTheMerge`, `DirectiveLeadingTheFirstListBlocksTheMerge`, and `DocumentationCommentBetweenTheListsBlocksTheMerge`. None was found for a lambda owner.

**Matrix *Trivia in a gap*** (the gap behind a lambda's list, which is now joined): every trivia member × same line / own line / end-of-line `//`. `Func<int, int> k = [A] // k⏎(int x) => x;` is in the spec. The rest: none found.

**A trailing comma** (`[A,⏎] (int x) => x`, `[A,] [B] (int x) => x`) compiles. Today the merge of `void P([A,] [B] int a, int b)` gives `[A, B]` and is idempotent (`/tmp/sk/tc`). For a lambda, none was found.

**Existing tests whose expected value flips** (to be updated, not duplicated):
- `AttributeListStructuralFinalOutputTests.LambdaAttributeListKeepsItsOutput` and `LambdaAttributeListWithALineBreakBehindTheOpeningBracketSettlesInOnePass`
- `ParameterAttributeJoinInsideListTests.LambdaWithItsOwnAttributeListKeepsTheArgumentListWrapped` and `LambdaWithABlockBodyKeepsTheArgumentListWrapped`
- the index-list tests named above, and `LongExpressionCostTests`
- the RH5513 and RH5527 analyzer tests, which have lambda cases

`RH5307IndexerBracketedArgumentsShouldBeSingleLinedAnalyzerTests.VerifyDiagnosticAndCodeFixForIndexerArgumentCallWithAttributedLambda` keeps its expected value, but its summary ("where formatting the document would also split that call") becomes false (FC-031).

### Surfaces
| Surface | Must change / must stay / not involved |
|---|---|
| Formatter: line-break phase placement (`AttributeTargetFormattingRewriter`/`AttributeTargetFormattingShared`) | must change |
| Formatter: `LineBreakListRewriter` lambda-attribute exceptions (`countsLambdaAttributeLineBreaks`, `_lambdaAttributeLineBreakAnnotation`) | must change (deleted under A) |
| Formatter: structural merge (`AttributeListShapeUtilities`) | must change (lambda lists merged, never split) |
| Formatter: indentation (FMT-INDENT-028) | must stay |
| Analyzers RH5513, RH5514, RH5527, RH5528 | must change |
| Analyzers RH5501–RH5504, RH5515–RH5520 | must change or must stay, depending on OQ 2 |
| Code fixes of those rules | not involved (no diagnostic, so no fix) |
| RH5205 analyzer and fix | must stay (RH5205-004 stays; see *Follow-up candidates*) |
| Code fixes that format a node holding such a lambda (RH5111, RH3202, RH5307) | not changed in code; their output changes through the formatter (change doc item 5) |
| `Reihitsu.Core` (`AttributeTargetUtilities`) | possibly (see *Internal choices*) |
| Rule pages RH5513, RH5514 | must change (done); RH5527, RH5528 not involved |
| Fix All | not involved |

### Refuse option
- **Refuse = leave the construct as written: today's line break behind the list (#2237's B).**
  - Cost of refusing: 0 lines. It keeps three exceptions alive: FMT-BREAK-013's sentence, the FMT-BREAK-014 index-list exception, and FMT-BREAK-062's undecided target. In code that is the `countsLambdaAttributeLineBreaks` and annotation machinery in `LineBreakListRewriter.SpansLinesAfterThisPass` (about 30 lines and two parameters). It also keeps the RH5513 fix and the formatter writing different columns.
  - Cost of A: one owner check in the placement, one in the merge predicate, and one exemption in the analyzers. The change deletes the machinery above, so it is net smaller.
  - The class is not rare (see *Premise*). A is the cheaper option, and it is still the maintainer's to pick.
- **Unsupported shape:** not an option. A comment between a lambda's list and the token behind it, or between its lists, costs no special case of its own: the generic join refusal (FMT-BREAK-001, inside `LineBreakTriviaUtilities.CollapseTokenToSameLine`) and the merge's existing comment guard already handle it. A shape that deletes nothing is not declared.
- **Other simpler option:** none for the lambda.

### Output questions

**1 · Formatter, RH5513 · Method attributes must be on their own line, RH5527 · Return value attributes must be on their own line — a lambda's own attribute list (not a rare shape: the maintainer deferred it to this issue, and minimal-API code writes it)**

Input:
```csharp
app.MapGet("/admin", [Authorize] () => "secret");
app.MapGet("/user", [Authorize] async (int id) =>
{
    await Task.Yield();
    return id;
});
```

Before (`main`): RH5513 on both `[Authorize]`. The formatter writes:
```csharp
app.MapGet("/admin",
           [Authorize]
           () => "secret");
app.MapGet("/user",
           [Authorize]
           async (int id) =>
           {
               await Task.Yield();

               return id;
           });
```

After, A (recommended): not reported. The formatter writes:
```csharp
app.MapGet("/admin", [Authorize] () => "secret");
app.MapGet("/user",
           [Authorize] async (int id) =>
                       {
                           await Task.Yield();

                           return id;
                       });
```

After, B (expression-bodied lambdas only): `/admin` as A. `/user` stays as today, and RH5513 still reports its `[Authorize]` when it shares its line.

After, C: unchanged from today.

Why A: the list is part of the lambda, and a one-line endpoint stays on one line.

The block of `/user` moves under `async`, behind the list. That position comes from an earlier maintainer decision that never anchors a block at an attribute list (FMT-INDENT-028), so it is shown, not asked. The spec author's Q1 and Q2 rows (`01-spec-author.md`; for `b`, use the block column corrected in `02-spec-author.md`) complete this question: no target, `return:`, `method:`, a modifier, an author-written line break, a comment, and Q2's merge of several lists. They belong in the same batch. Follow-up filter facts: no user code is damaged; no corpus hit; the maintainer asked for it.

**2 · RH5517 · Field attributes must be on their own line, RH5518 · Field attribute lists must use one attribute per list (and the assembly, module, property, and event rules RH5501–RH5504, RH5515, RH5516, RH5519, RH5520) — a lambda's own list of such a target, under OQ 1 A** (rare shape → lead)

Input:
```csharp
Func<int, int> f = [field: A] (int x) => x;
Func<int, int> g = [field: A, B] (int x) => x;
```

Before (`main`): RH5517 on `[field: A]` and on `[field: A, B]`, RH5518 on `[field: A, B]`. The formatter writes:
```csharp
Func<int, int> f = [field: A]
    (int x) => x;
Func<int, int> g = [field: A]
    [field: B]
    (int x) => x;
```

After, A (recommended): the formatter writes both on one line (`[field: A, B]` stays one list). No attribute rule reports a lambda's own list, whatever its target.

After, B (the draft): the formatter writes the same, but RH5517 and RH5518 report the formatter's output. Their fixes break or split the list, and the formatter reverts that.

After, C: the formatter keeps today's layout for these five targets only. FMT-BREAK-027 and FMT-STRUCT-029 then exclude them.

Why A: one rule lays out every list a lambda carries, and the formatter's output stays analyzer-clean.

The list of targets is complete: assembly, module, field, property, and event. Follow-up filter facts: no damage; no corpus hit; the lists are attributes the compiler does not apply where they are written. Rare shape.

### Internal choices
- **One owner for "this is a lambda's own list" (FC-015).** Under A, three places make this decision: the formatter's placement (`UsesParameterLayout`), the structural merge predicate (`AttributeListShapeUtilities.UsesMergedListShape`), and the analyzers' exemption. The existing `Reihitsu.Core` helper that already decides "which layout rules govern a list by its owner" is `AttributeTargetUtilities.TryResolveLayoutTarget`. It maps parameter and type-parameter owners and is read by the formatter and the analyzer and fix bases alike. Recommendation: one decision, not three copies. The design is the implementer's.
- **Where SHARED-ATTR-027 applies (OQ 2 A).** Applying it in the shared analyzer base (`AttributeTargetRuleAnalyzerBase.IsAttributeListInScope`) means one place instead of four per-rule overrides. RH5527 and RH5528 have no override today. Under OQ 2 B, four overrides are needed.

### Issue goals
- "Done when: the maintainer has answered" holds and stays. Decisions 1 and 2 do not meet it, because they were taken as rare shapes, which this case is not.
- "RH5513, RH5527, RH5528, their code fixes … change": no code fix changes, because the diagnostics go. RH5514 is affected too, and the issue omits it. Nothing visible changes beyond OQ 1.
- The recommendation B (no change) is a proposal. OQ 1 replaces it.

### Architecture findings
_None._ The conflict above is FC-013, an ordinary finding (`findings.md`).

### Follow-up candidates
- **RH5205-004 may no longer need its special case.** Its `Why:` says the column of a lambda behind an attribute list "depends on how it lays out the list and the code in front of it". Under A, the list stays on the lambda's line like `static`, which RH5205's fix already handles. Lifting the withhold would make the fix available for more code, a visible change.
  - Not checked by running a fix, since the formatter is not built yet.
  - Filter facts: no damage; no corpus hit → `register`.

## thoenissen/Reihitsu#1549

### Premise
- **Part 1, the line breaks inside a declaration's brackets, is real.** The lead's intake check (`00-lead.md`) and `/tmp/sk/tc` agree. `[A,⏎]` on a declaration stays as `[A,⏎ ]`.
  - Every attribute owner reaches this through whole-document formatting and the CLI.
  - Under the formatter-completeness goal (`sdd/policy.md`, *Formatter completeness*), a line break between tokens of ordinary syntax that the formatter keeps is a gap the formatter leaves to the author. So the brackets join (FMT-BREAK-068) is core formatter work, not only a rare-shape preference. This supports proceeding.
- **The issue's "Today's output" is stale, and its FMT-BREAK-015 claim is false.** The spec author's 01 handover shows both.
- **The addendum's "the maintainer decided" has no record.** The spec author confirmed this. The earlier record is lead decision 19 of `sdd/changes/2026-11/brace-fix-layout-line-endings.md`, which rejected "drop a line break in the target specifier" and chose to withhold the fix. Reproduced: `apply-fix.sh RH5514 /tmp/sk/q4` on `[method:⏎        A, B]⏎    void M()` gives `no-fix-offered` (LF and CRLF).
- **The lambda part is #2237's question.** See above: it is not a rare shape.

### Mechanism and candidates
_N/A_ (behavior change).

### Breaking inputs

**FMT-BREAK-068 conflicts:** none found. The joined outputs `int S { [return: A] get; set; }`, `void P([A] int a, int b)`, and `[return: A]⏎int M()` get no RH5527, RH5530, RH5513, or RH5523 diagnostic (`/tmp/sk/acc/a.cs`, "no-diagnostic").

**Failure classes:** FC-003, FC-004, FC-005, FC-019, FC-020, FC-021, FC-040 (the joined gaps), FC-010 and FC-017 (two passes, CRLF), FC-012 (the join must happen in the same pass as the list wrap it no longer causes, FMT-PIPE-004), and FC-031.

**Matrix *Trivia in a gap*** for each of the four gaps: behind `[`, between the target and `:`, behind `:`, and in front of `]`.
- Trivia: none, `/* */`, `/** */` (both documentation modes, FC-040), `#if`/`#endif` with disabled text, and `#pragma`.
- Line: the same line, a line of its own, and an end-of-line `//`.
- Existing: none found, except FMT-BREAK-068's `[method: // c⏎A]` example.

**Owners** (FMT-BREAK-068 names them, each as a cell with a bare line break in each gap):
- the compilation unit (`[assembly:⏎A]`)
- a type, a delegate, a method, an enum member, and a local function
- an accessor of an inline auto-property (`int S { [return:⏎A] get; set; }`) and of a multi-line property
- a parameter of a method, an indexer, a primary constructor (`record R([property:⏎A] int X)`), and a lambda
- a type parameter (`class G<[⏎A] T, U>`)
- a lambda's own list (`[param:⏎A] (int x) => x`)

**The list wrap must not count the joined line break**, in one pass:
- `void P([⏎A] int a, int b)`, `void P([A⏎] int a, int b)`, and `void Q([A(1)⏎] int a, int b)`
- `int this[[⏎A] int i, int j]`, `class G<[⏎A] T, U>`, and `M([param:⏎A] (int x) => x, 1)`

**Boundary cells:**
- the trailing comma `[A,⏎]` → `[A,]`. The existing one-line `[A,]` stays and is idempotent (`/tmp/sk/tc/t.cs`).
- a line break in front of a trailing comma, `[A⏎,]`, which is in none of the four gaps
- `[⏎⏎A]` (a blank line in the gap)
- `[⏎A, /* c */ B]` (a comment elsewhere in the list)
- the split with the specifier wrapped before the target name (`[⏎method: A, B]`) and around the colon (`[method⏎: A, B]`)

**Matrix *Documentation-comment ownership*:** `///` and `/** */` in front of a declaration whose first list is joined or split (`/// d⏎[method:⏎A, B]⏎void M()`), in both documentation modes. Existing: none found for these lists.

**Existing tests whose expected value flips:**
- `AttributeListStructuralFinalOutputTests.LineBreakInFrontOfTheClosingBracketKeepsItsOutput` (`[B⏎ ]` → `[B]`)
- `ParameterAttributeJoinInsideListTests.LineBreakKeptBehindTheOpeningBracketKeepsOneParameterPerLine` and `LineBreakKeptInFrontOfTheClosingBracketKeepsOneParameterPerLine` (both use bare line breaks; their inputs now stay on one line)
- `AttributeListStructuralTransformTests.LineBreakDirectlyBehindTheOpeningBracketStaysThere` concerns the structural phase alone, so it may stay
- the RH5518 test of SHARED-ATTR-023's deleted bullet, if the split-fix addendum is kept

**If the addendum is kept (Q4 A):**
- Matrix *Trivia in a gap* for the two specifier gaps the fix now rewrites.
- A specifier with a line break in a foreign line ending (still withheld).
- A tab-indented list.
- Fix All over two such lists (`BatchCodeFixTestsBase`).
- The list behind a `{` (SHARED-ATTR-022).
- FC-007: the fix's output must raise no other RH diagnostic. RH6021 reports neither `[method:A]` nor `[method: A]` (`/tmp/sk/colon`).

### Surfaces
| Surface | Must change / must stay / not involved |
|---|---|
| Formatter: line-break phase (new brackets join) | must change |
| Formatter: list wrap judgment (FMT-BREAK-062, FMT-BREAK-024 accessor layout) | must change (the joined line break does not count) |
| Formatter: structural split (FMT-STRUCT-028) | must stay (it copies the specifier as today) |
| Formatter: horizontal spacing | must stay |
| Split fix of RH5502–RH5531 (`TargetAttributeListShapeCodeFixProviderBase.HoldsLineBreakTheSplitCannotWrite`) | must stay if the addendum is dropped; must change if Q4 A stays |
| Analyzers RH5044, RH6013, RH6014 | must stay |
| Rule pages | not involved |

### Refuse option
- **Part 1, refuse = leave the line breaks in the brackets as written (today).**
  - Cost of refusing: 0 lines, but it leaves a completeness gap of ordinary syntax and `[A⏎ ]`.
  - Cost of the change: one join over four gaps. A comment, directive, or disabled text in a gap is refused by the generic join rule.
  - Rare (no corpus hit), but it is the formatter's own goal. Proceed.
- **The addendum, refuse = keep the split fix withheld for a line break in the specifier (today, lead decision 19 of the 2026-11 change).**
  - Cost of refusing: 0 lines, and the existing cheap guard stays.
  - Cost of Q4 A: a rewrite branch in the shared split fix, an exception clause in SHARED-ATTR-017, a retitled SHARED-ATTR-023, title and `Why:` edits in 14 rule specs, and a test matrix (above). It also writes the `name: ` spacing rule a second time (see *Architecture findings*).
  - The class is rare, and the formatter already gives `[method: A]⏎[method: B]` once FMT-BREAK-068 holds. A diagnostic without a fix is a supported end state (`sdd/policy.md`, *Code-fix coverage*).
  - **Recommendation: drop the addendum.** It keeps today's output, so nothing visible is in question, and the lead can decide it alone.
- **Unsupported shape:** not an option. A comment or directive in one of the four gaps costs no special case: FMT-BREAK-001's generic refusal covers it, and the split and placement already skip a list with a comment inside, as before.

### Output questions
_None of its own._ The lambda part is OQ 1 and OQ 2 under #2237. Q3 (brackets join) and Q4 (split fix) are rare shapes the lead decided. My recommendation for Q4 is the refuse option above, which needs no question.

### Internal choices
- **Q4, if kept: the `name: ` form.** No rule asks for it. `apply-fix.sh --diagnostics-only RH6021 /tmp/sk/colon` on `[method:A]⏎void M()` and `[method: A]⏎void N()` gives "no-diagnostic" for both, and the split fix already writes `[method:A]` for `[method:A, B]` today. So there are two readings that differ only in the fix's visible text, and both are analyzer-clean:
  - `name: `, as the draft has it, matches the formatter but restates its spacing rule;
  - dropping the gap's whitespace (`method:A`), like the gap without a line break, restates nothing.

  The choice changes visible fix output, so it is the lead's as a rare shape. It disappears if the addendum is dropped.

### Issue goals
- **"Declaration attribute list: join the wrap (A)."** Kept, and widened to every owner (decision 3). No objection: the gap is the same on every owner.
- **The addendum's prescribed split-fix output.** Drop it (see *Refuse option*). This changes no visible output against `main`. The PR then says `Closes #1549` for the brackets join and the lambda (once answered) and states that the split fix stays withheld for a line break in the specifier.
- **"Today's output" and the FMT-BREAK-015 claim.** Stale, as stated. No action.

### Architecture findings
- **Only if Q4 A stays:** the split fix writes the attribute-target colon spacing (`name: `) itself. That rule is also stated in the horizontal-spacing phase, so it is stated in two places that can drift (`findings.md`, third bullet). Dropping the addendum removes it.

### Follow-up candidates
_None._ The FMT-BREAK-011 wording point is already in `00-lead.md`.

## Whole run
- Fixtures: `/tmp/sk/{targets,shapes,simple,parents,coll,api,r5205,acc,am,shape,tc,q4,colon,fmt}`. All were compiled with `compile-fixture.sh` before use, except `simple` (CS8916, kept as evidence) and the collection-expression first-element line (CS1003, removed).
- No repository file other than this handover was edited.
- Nothing from memory was used.
