Role: skeptic
Commit: db4d57b
Verdict: output question

The prompt carried no intended fix, suspected cause, or hoped-for verdict, so there was nothing to ignore. I worked from the issue (thoenissen/Reihitsu#2098, `agent-filed`), `00-lead.md`, `01-spec-author.md`, `02-spec-author.md`, the change doc `sdd/changes/2026-12/async-arrow-join.md`, and the spec diff against `origin/main`. Every fixture below was written to `/tmp/skaaj/` and was run against the tree at db4d57b. That tree differs from `main` only in specs and work files, so its formatter is `main`'s.

The verdict is `output question` because of one case that the draft decides without the maintainer having seen it. It belongs to the RH5110 fix result, which the lead already queued as (b). The draft is otherwise sound, and I recommend going on once that question is answered.

## Premise

**The issue is real.** It is reachable through `reihitsu-format` over a file, that is, through whole-document formatting.

- **Today's output.** `scripts/format.sh /tmp/skaaj/fmt` on the issue's input (`a_issue.cs`) leaves every wrap at the `=>` as written. Only the final newline changes.
- **The cause in the code.** `PropertyLayoutLineBreakRewriter.CollapseExpressionBody` is the only place that joins the gaps at a member's `=>`. It is reached only from `VisitPropertyDeclaration`, `VisitIndexerDeclaration`, and `VisitAccessorDeclaration`. No requirement or code decides the gap of a method, local function, constructor, finalizer, operator, or conversion operator.

**Which members reach the line-break phase with an arrow.**

- Only the members whose structural transform returns early keep their arrow. The guards are `ExpressionBodiedTransformUtilities.RequiresExpressionBodyPreservation`, which is `KeptParts.IsKeptNode` or `ExpressionBodyRewriteUtilities.BlocksRewrite`, and, for methods and local functions only, `RequiresAsyncExpressionBodyPreservation`. All six `ExpressionBodied*Transform` rewriters use them.
- These are exactly the three reasons that FMT-BREAK-026 names as explanation. I found no fourth reason.
- `/tmp/skaaj/reach/a.cs` confirms that each of these shapes keeps its arrow wrap on `main` and so reaches the phase:
  - a method in a C# 14 `extension` block;
  - an `async T?` method;
  - a local function kept for a conditional group;
  - a method whose active branch is the `#if !DEBUG` branch;
  - a blank line *behind* the arrow (`=>⏎⏎await …`).

**Severity.** The case is cosmetic and rare.

- I shallow-cloned `thoenissen/Scruffy` and searched it and `src/`. No file holds:
  - an `async` member whose return type is not written as `Task`/`ValueTask` and that has an expression body;
  - a `using X = System.Threading.Tasks.Task…` alias;
  - a method arrow wrapped across a conditional group.
- So for both 1A and 2A: no corpus hit.
- The change is still cheap (see *Refuse option*). Rarity is no reason to refuse it, and the maintainer has answered 1A and 2A in any case.

**Other code fixes.** I checked every code fix whose formatter target could hold a kept member's arrow gap outside a part. RH5110 is the only one whose result changes.

| Fix | Why its result does not change |
|---|---|
| RH5404 | It needs the type on one line, so no member in it can hold a wrapped arrow. |
| RH5417, RH5403 | They need the body or block on one line. `scripts/apply-fix.sh RH5417 /tmp/skaaj/fx5417` and `scripts/apply-fix.sh RH5403 /tmp/skaaj/fx5403`, with an async-alias local function whose arrow is wrapped, give `no-diagnostic`. |
| RH5111, `FluentChainCodeFixHelper` | Their target is an assignment or a chain inside the expression, so the arrow gaps are outside the target. |
| RH3202, RH3203, RH3208 | They are withheld for FMT-STRUCT-025 members, or they do not report FMT-STRUCT-007 members. |
| RH5401, RH5419 (`FormatNode`) | Properties and indexers only. |

This confirms the spec author's claim in `02-spec-author.md`.

## Mechanism and candidates

_N/A._ This is a behavior change, not a bug.

## Breaking inputs

**Failure classes that reach the change:** FC-025, FC-027, FC-019/FC-020/FC-021 (through the *Trivia in a gap* matrix), FC-004, FC-010, FC-017, FC-013, FC-038, and FC-030 (the RH5110 fix formats only its declaration).

**FC-028 does not reach the change.** No caller passes a method, constructor, or operator to `FormatNode`; the only callers are RH5401 and RH5419. That rules out detached-node formatting of these members.

**Trivia in a gap** (this matrix applies because the change joins two gaps):

- In each gap I tried an end-of-line `//`, a `/* */` on the line, a `/* */` on a line of its own, a `/** */`, `#pragma`, and `#if`/`#else`/`#endif`.
- Each one makes the whole file unsupported: `scripts/format.sh /tmp/skaaj/triv` → `Formatted 0 of 7 file(s). Skipped 7 file(s) with unsupported syntax`. The message is FMT-UNSUP-013 ("between the arrow of an expression body and the code in front of it") or FMT-UNSUP-012 ("… and its expression").
- `PrecheckPhase` checks every `ArrowExpressionClauseSyntax` whatever its parent, so the result holds for every member kind.
- The only cell the join meets is the one without trivia. Existing tests that pin the refusal for a method: `ExpressionBodyNextLineExpressionTests.LineCommentTrailingArrowWithExpressionOnNextLineIsUnsupported`, `BlockCommentTrailingArrowWithExpressionOnNextLineIsUnsupported`, `BlockCommentLeadingNextLineExpressionIsUnsupported`, and `LineCommentBeforeNextLineExpressionIsUnsupported`, plus `ExpressionBodyArrowCommentTests`. No new trivia test is needed beyond one per gap for a member kind those tests leave out, if the test implementer finds one.

**Parents of the handled node** (`ArrowExpressionClauseSyntax`, taken from its owners):

The parents are method, local function, constructor, finalizer, operator, conversion operator, property, indexer, and accessor. The spec's set of nine matches the Roslyn owners. The candidate inputs below have no existing test that pins the joined output (`none found`), unless a test is named:

1. Async alias method: the arrow in front of the wrap, behind it, and a blank line in front of the arrow. This is the FMT-BREAK-026 example.
2. Async alias local function, also nested in a local function, a lambda block, or an accessor block.
3. A blank line **behind** the arrow (`=>⏎⏎await …`). The draft's text covers it ("also where a blank line stands in it"), but no example shows it.
4. A custom task type (`async MyTask M()`), `async T?`, and an alias of `Task<int>`.
5. A method in an `extension` block.
6. Kept for a conditional group: method, constructor, finalizer, operator, and conversion operator (the spec example), and also a **local function**, which the example leaves out. Also the case where the active branch is the `#if` branch (`#if !DEBUG`).
7. A head spanning lines: a constraint clause, a multi-line parameter list, and a constructor initializer on its own line (the spec example). Also a constructor initializer whose argument list spans lines (`: this(1,⏎2)⏎=> …` gives `2) => …`).
8. A multi-line expression behind the joined arrow, which the indentation phase lays out from the new column (FC-027): a lambda block, a switch expression, a collection initializer, a raw string, a chain, a conditional, and the `??` example.
   - Today the method keeps `=>` on its own line (`/tmp/skaaj/fmt/b_kinds.cs`).
   - The property analogue, which is already joined (`/tmp/skaaj/prop/p.cs`, stable over two passes), gives the expected shape. For example, `Task LambdaBody => Task.Run(() =>⏎{` puts `{` under the lambda's `(`, and `Task Chain => Task.Delay(1)⏎.ContinueWith` puts `.ContinueWith` under `.Delay`.
   - One or two of these cells are enough. The `??` example is already in the spec.
9. A disabled branch stays byte-identical. This is in the spec example.
10. LF and CRLF, and a second pass that leaves the output unchanged, for every new example (FC-010, FC-017).

**RH5110 fix** (`scripts/apply-fix.sh RH5110 /tmp/skaaj/fx` and `/tmp/skaaj/fx2`, LF and CRLF, all `fixed`). Today's results:

| Fixture | Input behind the clause | Fix result on `main` | Draft's result |
|---|---|---|---|
| `fx/a_example.cs` | `⏎        => 1+2;` | `where T : class⏎        => 1+2;` | `where T : class => 1+2;` (spec example) |
| `fx/e_blank_line.cs` | blank line, then `=> 1+2;` | blank line kept, `=>` on its own line | joined, blank line removed (FMT-BREAK-026 "also where a blank line stands") |
| `fx/c_arrow_own_line.cs` | `⏎        =>⏎        1+2;` | unchanged lines | **in question, see Output questions** |
| `fx2/g_async_multiline.cs` | `=> await Run(a,⏎             b);` | the part keeps its lines | `where U : class => await Run(a,` with `b);` moved by the same 16 columns, so it stays under `a` (FMT-PIPE-035 shift) |
| `fx2/b_async_arrow_ends_line.cs` | `where U : class =>⏎        await …` | the part cannot keep its lines, so it is formatted: `where U : class =>⏎            await T.Delay(1);` | joined: `where U : class => await T.Delay(1);` (the formatter's own layout, by 1A) |
| `fx/b_arrow_ends_line.cs` (non-async `int`) | `where T : class =>⏎        1+2;` | block body (cannot keep its lines) | unchanged: block body |

- **The test that changes.** `RH5110GenericTypeConstraintsShouldBeOnTheirOwnLineCodeAroundTheClausesTests.VerifyFixKeepsAnExpressionBodyOnALaterLineAndPlacesItsArrow` (line 1098) pins today's `where T : class⏎        => 1+2;`. It is the existing test that the change updates (`coverage-first.md`), as `02-spec-author.md` says.
- **Already-joined arrows.** `VerifySpecificationExampleOfAnExpressionBodyBehindTheClauseIsKept` (line 133), `VerifySpecificationExampleOfAnExpressionBodyThatKeepsItsLinesMovesWithTheClause` (line 1289), and the test at line 1570 already have the arrow on the clause line. They should not change.
- **The fix is withheld for a comment in front of the arrow.** `VerifyNoFixIsOfferedForACommentInFrontOfTheArrow` and `…OnTheClausesLine` pin this.

**FC-013 / SHARED-DIAG-010.** I ran `scripts/apply-fix.sh --diagnostics-only <ID> /tmp/skaaj/after` over the change doc's three formatter After blocks: the issue shape, the `??` neighbour, and the multi-line head. I used RH5302, RH5203, RH5110, RH5113, RH5103, RH5101, RH5102, RH5109, RH5105, RH5106, RH5040, and RH5104. Every run reported `0 diagnostic(s)` under LF and CRLF.

## Surfaces

| Surface | Must change / must stay / not involved |
|---|---|
| `LineBreakPhase` (the member-arrow join, today in `PropertyLayoutLineBreakRewriter`) | Must change: the join covers the six further member kinds. |
| `StructuralTransformPhase` (FMT-STRUCT-004/005/007/025) | Must stay: which bodies are kept does not change. |
| `PrecheckPhase` (FMT-UNSUP-012/013) | Must stay: it already covers every arrow owner. |
| `IndentationPhase` | Must stay: it lays out from the joined line as it does for properties. |
| RH5110 code fix | Result changes through the formatter, with no change to the provider expected. The provider has no arrow prediction: its offer checks are `HasOpeningBraceOnLastClauseLine`, `HoldsTabInFrontOfALineOfAPart`, and `FindUnsupportedSyntax`. |
| RH5110 Fix All | Not involved beyond the single fix. |
| Other code fixes (RH5404, RH5417, RH5403, RH5111, chain fixes, RH3202/3203/3208, RH5401/5419) | Not involved: see *Premise*. |
| Analyzers | Not involved. No rule reports a wrapped arrow of these members, and none reports the new output. |
| `Reihitsu.Core` | Not involved. |
| Rule pages | Not involved. RH5110's page shows no expression body on a later line. |
| CLI, Playground | Formatted output changes. Options, messages, and exit codes do not. |
| Tests | Must change: the RH5110 test named above, plus new formatter tests and an RH5110 test. |

## Refuse option

**Refuse, that is, leave the construct as written.** This is today's output, and it costs nothing. The requested change is small:

- the existing join is applied to six more declaration kinds;
- no new type;
- no new mechanism;
- no new guard, because the precheck already refuses every trivia cell.

The class is rare (no corpus hit). But the maintainer chose the join in 1A and 2A, so refusing is no longer open without asking again. I do not recommend it.

**Declare the shape unsupported.** I name it, as `sdd/policy.md`, *Special cases do not grow the source*, asks. There are two candidate shapes:

- **(i)** An `async` method or local function whose return type is not written as `Task`/`ValueTask` and that has an expression body. The span runs from its `async` modifier through its `;`, with nothing excepted.
  - It would delete the async branch of the structural guard (`RequiresAsyncExpressionBodyPreservation` and its call sites in the method and local-function transforms) and FMT-STRUCT-025.
  - The RH3202 and RH3208 fixes would then be withheld by SHARED-FIX-010 instead of their own check.
- **(ii)** A conditional group that crosses an expression body's span from the `=>` to the `;`. It would delete the conditional-group part of `ExpressionBodyRewriteUtilities.BlocksRewrite` for the formatter. The analyzers still read that predicate, so the predicate stays.

Neither declaration deletes any code this run adds: the join still serves properties and the remaining reasons. Both would refuse whole files that people write, such as `async UniTask M() => …` with a custom task type, or an alias. Both would also contradict the outputs the maintainer chose in 1A and 2A, which format these members.

My recommendation is not to declare either. Whether 1A and 2A already answer escalation 10 for these shapes is the lead's call. If not, the lead asks it with the next batch.

**Simpler options.** None. The narrowest change that meets 1A and 2A is the existing join applied to the other arrow owners. No `Reihitsu.Core` helper decides this join. The rewriter already uses `LineBreakTriviaUtilities.CollapseTokenToSameLine` and `SyntaxTokenNavigationUtilities.GetPreviousToken`.

## Output questions

This adds a row to the lead's queued question (b), the RH5110 fix result. It is the side of the boundary the change doc does not show: the arrow on its own line, with the expression on the line after it.

The draft's RH5110-003 text gives option A below. The `=>` joins the clause's line, and its later lines keep their offset to it, because the layout-only mode keeps every line break inside the part behind the last clause (FMT-PIPE-038). So the expression hangs under the moved arrow.

The Before is real output (`scripts/apply-fix.sh RH5110 /tmp/skaaj/fx`, fixture `c_arrow_own_line.cs`, LF and CRLF alike). The Afters are not built. I derived A from the 16-column shift: the `=>` moves from column 8 to column 24.

**RH5110 · Generic type constraints should be on their own line with proper indentation — fix result when the arrow stands alone on the line behind the clause**

Input:
```csharp
class D
{
    int M<T>() where T : class
        =>
        1+2;
}
```

Before (`main`):
```csharp
class D
{
    int M<T>()
        where T : class
        =>
        1+2;
}
```

After, A (the draft's text):
```csharp
class D
{
    int M<T>()
        where T : class =>
                        1+2;
}
```

After, B (recommended):
```csharp
class D
{
    int M<T>()
        where T : class => 1+2;
}
```

After, C (keep the arrow where the fix puts it today): as Before.

The other side of the boundary is the change doc's own RH5110 example: an arrow that already has its expression on its line (`⏎        => 1+2;`). It becomes `where T : class => 1+2;` under A and B, and stays as Before under C.

The same three options apply to an `async` method with an alias return type in the same shape (`/tmp/skaaj/fx2/c_async_arrow_own_line.cs`). Its Before is likewise unchanged lines, and under B it gives `where U : class => await T.Delay(1);`, which is exactly what formatting the document gives it under 1A.

Why B: the arrow and its expression then stand as every other kept arrow does after formatting, instead of an expression hanging far right under the moved arrow.

The lead's queued question (a), a head spanning lines, needs no addition from me. The constructor initializer whose argument list spans lines (candidate 7) is on the same side as the rows the change doc already shows.

## Internal choices

- **Two statements that are already in the draft.** The draft states the blank line *behind* the arrow (candidate 3) and the RH5110 blank line in front of the arrow (`fx/e_blank_line.cs`) only in the requirement text. I recommend that the test implementer cover both from that text. They need no new spec example, and no visible output is in question: FMT-BREAK-026 "also where a blank line stands in it" gives one output.
- **Is the conditional-group local function covered by 2A?** The FMT-BREAK-026 conditional-group example leaves out a local function. Answer 2A names local functions, so the case follows the answered pattern. I recommend that the spec author add it to the example, or that the test implementer cover it from the requirement text. Either works.

## Issue goals

The issue is `agent-filed`. Its one goal, joining a wrap on either side of the `=>` of a kept async expression body, serves its purpose and needs no change. Answer 2A widened it. The issue's Affected Surface names FMT-STRUCT-025, but that requirement needs no change of its own. That is a stale pointer, not a goal, and changes no visible output.

## Architecture findings

_None._

- The member-arrow join has one owner, the line-break rewriter.
- The lambda's `=>` (FMT-BREAK-041, `JoinedGapUtilities.GetGap`) is a different construct.
- The precheck refusals that make the join safe are stated once (FMT-UNSUP-012/013) and do not depend on the member kind.
- The RH5110 fix predicts nothing; the layout-only mode reads the phases' result.

## Follow-up candidates

- **A new-rule candidate (P11).** No analyzer reports a wrapped arrow of a method, local function, constructor, finalizer, operator, or conversion operator that the formatter keeps, while RH5401 and RH5419 report it for properties and indexers. Under P11 this is a different construct from those rules, so it is a new-rule candidate, not a gap in either rule.
  - It damages no user code.
  - Corpus: no corpus hit. Neither `src/` nor `thoenissen/Scruffy` holds a kept member with a wrapped arrow.
  - It is a rare shape, so it goes to the deferred register.
