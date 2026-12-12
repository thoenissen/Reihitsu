Role: skeptic
Commit: d3dcd7b
Verdict: proceed

My prompt named the issue, the slug, the lane, and the handovers to read. It carried no intended fix, suspected cause, or hoped-for verdict, so there was nothing to set aside. The issue body proposes an approach ("as RH5111 does"). I treated it as a proposal of an `agent-filed` issue.

Fixtures are under `/tmp/sk5107/` and are deleted after this run. Each one is quoted below where a result depends on it. Every `apply-fix.sh` run covered LF and CRLF, and both endings gave the same result.

## Premise

**The issue is real, and its divergence is larger than the issue says.** The issue says "with RH5107-004 in place no known input produces a different result". That is wrong.

**Code.** Today's provider computes the column itself: `anchorColumn` is the first parameter's offset in its line (`src/Reihitsu.Analyzer.CodeFixes/Rules/Layout/RH5107CommaMustBeOnSameLineAsPreviousParameterCodeFixProvider.cs`, the `else` branch of `ApplyCodeFixAsync`). When the comma is alone on its line, the provider deletes that line and leaves the next parameter where it is. Its own comment predicts that the formatter "converges on the same formatted output". That is a prediction of the indentation phase's column.

**Caller.** The RH5107 code fix and its Fix All are offered on any reported comma of a `ParameterList`. The analyzer registers `SyntaxKind.ParameterList` only. Whole-document formatting (the CLI) is the other side of the comparison.

**Evidence.** I ran `scripts/apply-fix.sh RH5107 /tmp/sk5107/fix` and then `scripts/format.sh` twice on a copy. The second format pass changed 0 files. Fixture `a.cs`:

```csharp
class C
{
    void A(int a
           ,
        int b)
    {
    }

    void H(int a
           , int b,
        int c)
    {
    }
}
```

Today's fix gives `void A(int a,⏎        int b)` and `void H(int a,⏎           int b,⏎        int c)`. The formatter aligns `int b` and `int c` in column 11. This confirms `01-spec-author.md` inputs a and h.

Two divergences that neither the issue nor the change doc names:

- **`attr.cs`.** The input is `void M([A]⏎           int a⏎           , int b)`.
  - Today's fix keeps `[A]` on its own line.
  - The formatter writes `void M([A] int a,⏎           int b)`.
- **`left.cs`.** The input is `void L(int a⏎                        , int b = 1 +⏎    2)`.
  - Today's fix leaves `2` in column 4.
  - The formatter writes `int b = 1⏎                   + 2`.

**Unions, lambdas, and anonymous methods agree today.** In `union.cs` (`union U(int⏎        , string);`) and in `lam.cs` (a lambda and an anonymous method whose `(` is not at the start of the line), today's fix and the formatter give the same list layout.

**The lane.** This is not a bug against a spec. The old RH5107-003 specified the hand-written output. The behavior-change lane (decision 1) is right.

**Severity: low.** The issue concerns which component decides the layout (a maintenance issue). Before the change, every input still ends analyzer-clean for RH5107. The user-visible gain is that a fixed file no longer needs a second formatter pass on the list.

## Mechanism and candidates

_N/A._ This is a behavior change, not a bug.

The dispatch, for the candidate sets below:
- The analyzer reports every separator of a `ParameterListSyntax` (`SyntaxKind.ParameterList`) whose comma starts a later line than the end of the parameter in front of it. A comment, directive, or disabled text in that gap keeps the comma from being reported (SHARED-JOIN-001).
- The fix finds the list with `FirstAncestorOrSelf<ParameterListSyntax>()`.

Parents of `ParameterListSyntax`, checked with `compile-fixture.sh` and `apply-fix.sh --diagnostics-only` on `/tmp/sk5107/ext`:

- **Reported and compile:**
  - method, constructor, and operator (`operator +(C a⏎, C b)`);
  - delegate (`delegate void D(int a⏎, int b);`);
  - local function;
  - record and class primary constructor;
  - union case-type list;
  - anonymous method;
  - parenthesized lambda.
- **Reported, but the code does not compile:** an extension block with two parameters (`extension(int a⏎, int b)`) fails with CS9285 ("An extension container can have only one receiver parameter"). This is rare.
- **A list nested inside a parameter's default value does not compile:** `Func<int, int, int> f = (int x⏎, int y) => x` as a default value fails with CS1736. RH5107 still reports both commas. That leaves the outer fix with a nested construct (SHARED-FIX-013, *Nested constructs*). This is rare, because the code does not compile.
- **Out of scope:** an indexer's `BracketedParameterList` and a function pointer's parameter list are different kinds, and RH5107 does not report them.

## Breaking inputs

Failure classes that reach the change:
- trivia and guard span: FC-001, FC-004, FC-005, FC-019, FC-020, FC-021, FC-040;
- one pass and Fix All: FC-007, FC-008, FC-009 / FC-043 (SHARED-FIX-010 and SHARED-FIX-011);
- parents and multi-line parameters: FC-027;
- formatting more than the list: FC-030;
- the formatter's output is analyzer-clean: FC-013;
- line endings and stability: FC-017;
- a stale provider summary: FC-031, because today's class summary describes the old guard;
- cost: FC-046.

Matrices for every change that apply:
- *Trivia in a gap*: the guard now covers the whole list.
- *Both sides of a removed token*: the comma moves.
- *Parents of the handled node*.
- *Picking the last element*: today's fix picks `Parameters[0]`.
- *Tokens that touch once elastic trivia is removed*: only through the joins inside a part.
- *Cost on the analyzer path*.
- The *Tab width* matrix, for one cell: the target has a tab in the whitespace in front of it.

These matrices do not apply: anchor token, converted type, ordering directive, and documentation-comment ownership. The change moves no declaration and no first token of a declaration.

Candidate inputs. Each line names its expected outcome and its coverage. "Spec" means an example in `sdd/specs/analyzer/RH5107.md` that has no test yet.

**Layout (RH5107-003), each under LF and CRLF:**
1. A comma alone on its line with an unaligned next parameter (A). Spec. The existing test `VerifyEmptyLineIsRemovedWhenCommaIsAloneOnItsLine` asserts the old output and must change.
2. The first parameter is below `(` (B). Spec. `VerifyContinuationStaysAlignedWhenFirstParameterIsOnItsOwnLine` and `VerifyHangingContinuationAlignsWithFirstParameterNotOpeningParenthesis` assert the old output and must change.
3. Two parameters share a line (D), `)` stands on its own line (E), and a later parameter is unaligned (F). Spec. No test found.
4. One application on either comma corrects both. Spec. `GetFixAllScenario` pins the Fix All result for the same shape, but not a single application.
5. Joins inside a part:
   - type and name (N). Spec.
   - an attribute list on its own line (`[A]⏎int a`, gives `[A] int a`). No RH5107 example and no test found. The RH5109 fix gives `[A] int a` for `void M(int x, [A]⏎           int a⏎           , int b)` (`apply-fix.sh RH5109 /tmp/sk5107/p9b`).
   - a default value across `=` (`int b⏎=⏎1`, gives `int b = 1`). No RH5107 example and no test found. The RH5109 fix gives the joined form on the same fixture.
   - a modifier (`ref⏎int a`, from the *Tokens that touch* matrix, word-word pair). Pinned for RH5109 only (its `Ref` example).
6. A multi-line parameter shifted left, where it keeps its code (O, and `R` below). Spec covers O. Fixture, using the RH5109 fix as a proxy with the same target and parts:

   ```csharp
   class C
   {
       void R(int x, int a
                           , int b = 1 +
                        2)
       {
       }
   }
   ```

   This gives `int b = 1 +⏎      2`: `2` moves 15 columns left to column 6, which is right of `void`.
7. A multi-line parameter whose later line would land left of the indentation of `(`'s line. Fixture `/tmp/sk5107/fix/left.cs`:

   ```csharp
   class C
   {
       void L(int a
                           , int b = 1 +
       2)
       {
       }
   }
   ```

   - The formatter gives `void L(int a,⏎           int b = 1⏎                   + 2)`.
   - The RH5109 fix, on the same list with `int x, ` in front, gives that same layout. This is RH5109-003's *A part that cannot keep its lines*.
   - Today's RH5107 fix leaves `2` in column 4.
   - The column-4 boundary, where the line lands exactly in `void`'s column and keeps its code, is the other side (FC-003).
   - No RH5107 example and no test found.
8. A blank line in front of the comma is removed, and one behind it stays. Spec. RH5109 proxy `/tmp/sk5107/blank/b.cs` gives the spec's output in layout-only mode.
9. `(` starts a line (spec). A lambda whose `(` starts a line: none found.
10. Parents with a fix result:
    - method, constructor, local function, lambda: existing tests (outputs unchanged);
    - operator, delegate, record or class primary constructor, union, anonymous method: none found. `VerifyMisplacedCommaOfAnonymousMethodIsReported`, `VerifyMisplacedCommaOfPrimaryConstructorIsReported`, and `UnionCaseTypeListCommaBelowCaseTypeIsReported` verify only the diagnostic.
    - For the anonymous method (`/tmp/sk5107/fix/lam.cs`), the block `{ return x; }` must stay on its line (FC-030). Whole-document formatting breaks it over three lines.
11. Lists of two elements and of three or more, with only the middle comma reported (`int a, int b⏎, int c`, D). Spec.
12. A nested list inside a default value (CS1736, rare). SHARED-FIX-013 *Nested constructs* decides it. No test needed beyond the lead's choice.

**Guard (RH5107-004).** Cells: Trivia {`/* */`, `/** */`, `///`, `//`, `#if`/`#endif` with disabled text, `#pragma`} × Gap {leading trivia of `(` on its own line; behind `(`; behind the reported comma on its line; on the line behind it; behind another comma; inside a parameter; in front of `)` on its own line} × documentation mode for the documentation comments. Every cell inside the list is withheld.

The gap in front of a reported comma cannot hold trivia, because SHARED-JOIN-001 means no diagnostic is reported there. The existing tests `VerifyNoDiagnosticWhenCommentFollowsThePreviousParameter`, `VerifyNoDiagnosticWhenDisabledTextIsInGap`, and `VerifyNoDiagnosticAndNoCodeFixWhenDirectivesSeparateConditionalParameter` pin that.

13. Behind the comma on its line, in every mode (P, Q, R, S, U). Existing `VerifySpecificationExample*` and `VerifyNoCodeFixFor*` tests, outputs unchanged.
14. On the line behind the comma (T, V, own-line `///`, `#if X … #else … #endif`). Existing tests assert the old fix output and must change to "withheld":
    - `VerifyCommentOnTheLineBehindTheCommaKeepsTheFix`;
    - `VerifyDocumentationCommentOnTheLineBehindTheCommaKeepsTheFix`;
    - `VerifySingleLineDocumentationCommentOnTheLineBehindTheCommaKeepsTheFix`;
    - `VerifyDirectiveOnTheLineBehindTheCommaKeepsTheFix`.
15. A comment behind another, reported comma of the same list. `VerifyFixAllMovesOnlyTheCommaWithoutACommentBehindIt` asserts that the first comma is fixed and must change: both commas are withheld.
16. Elsewhere in the list (W, X, Y, Z, O). Spec.
17. A `//` comment behind `(` on its line (`void M( // c⏎int a⏎, int b)`). None found.
18. A comment in front of `)` on its own line (`int b⏎// c⏎)`, the leading trivia of `)`). None found.
19. Offered cases:
    - a comment behind `)` (M) and behind the token in front of `(` (N). Spec.
    - a comment behind a `)` that stands on its own line and joins the last parameter. Fixture `/tmp/sk5107/nest/paren.cs`: `void M(int a⏎           , int b⏎    ) // note`. The formatter gives `void M(int a,⏎           int b) // note`. None found.

**Shared fix requirements:**
20. A tab in front of a moving line of a multi-line part is withheld (change doc item 12). None found.
21. A tab in the whitespace in front of `(`'s line (*Tab width* matrix: the target has the tab in front of it). Fixture `tab.cs`: `\tvoid M(int x, int a⏎\t       , int b)`. The RH5109 fix aligns the parameters with 8 spaces, counting the tab as one column (FMT-PIPE-018). Today's RH5107 fix also writes 8 spaces (`anchorColumn` = 8), so the output does not change. None found for RH5107.
22. A syntax error elsewhere in the document is withheld (item 13, SHARED-FIX-011). None found.

**Fix All:**
23. Two reported commas in one list. `GetFixAllScenario` pins the final text.
24. Two lists in one document. `VerifyFixAllAlignsEveryContinuationInOneDocument` pins it with one iteration.
25. A long list with many reported commas, from the *Cost* matrix: a small list and the deep end. None found.
    - Every diagnostic of a list now rewrites the whole list, so N diagnostics give N whole-list rewrites.
    - Today's provider is `WellKnownFixAllProviders.BatchFixer`. It merges the separately computed edits of every diagnostic, and here those edits overlap.
    - Every other parts-delegating fix uses `DocumentOrderFixAllProvider`.
    - `RH5109ParametersMustBeOnSameLineOrSeparateLinesCodeFixCostTests` pins the single-fix cost of the shared path for RH5109, with one diagnostic per list. It does not pin RH5107's many diagnostics per list.

**Analyzer side:**
26. Formatter output is RH5107-clean. `RH5107CommaMustBeOnSameLineAsPreviousParameterFormatterTests` pins it, unchanged.

## Surfaces

| Surface | Must change / must stay / not involved |
|---|---|
| RH5107 analyzer | Must stay. What it reports does not change. |
| RH5107 code fix | Must change: the layout of the list and the list-wide guard, under SHARED-FIX-010, SHARED-FIX-011, and SHARED-FIX-013 |
| Fix All | Must stay correct under SHARED-FIX-002. Overlapping whole-list edits (candidates 23 and 25) put today's provider choice in question. |
| Formatter (`ReihitsuFormatter`, layout-only mode) | Not involved. FMT-PIPE-035 already serves the RH5109 fix for the same target and parts. |
| `Reihitsu.Core` | Not involved. `SyntaxNodeUtilities.LeadingAndInteriorContainsCommentOrDirective` already decides exactly RH5107-004's span: the full-span start of the list through the end of `)`, without the trailing trivia of `)`. |
| Rule page `documentation/rules/RH5107.md` | Changed (*How to fix it*). The example is unchanged, and `RuleDocumentationExampleTests` checks it. |
| Spec `RH5107.md` | Changed. For the gaps, see *Internal choices*. |
| Tests | 8 existing RH5107 fix tests flip (candidates 1, 2, 14, 15). New tests are needed for the "none found" cells. |
| RH5105, RH5106, RH5108, RH5109 | Must stay. For RH5108's divergence, see *Follow-up candidates*. |

## Refuse option

**Refuse the issue.** Keep the hand-written edit, which costs 0 production lines, and close the issue as not planned. The cost is that the fix and the formatter keep two layouts for the inputs above. The maintainer has already rejected this (Q1 answered A).

**The requested change is cheap.** It reuses the RH5109 machinery for the same construct. It replaces about 100 lines of the provider with a call through the layout-only mode, needs no new type and no new mechanism, and removes the provider's column prediction. So the change shrinks the source.

**Local refusals inside the change are all rare classes:**
- a comment or directive in the list: RH5035 reports it, and Q2 decided it;
- a tab in front of a moving line of a part: RH5601 reports it;
- a syntax error;
- a nested list in a default value, which does not compile.

**Declare the shape unsupported.** This is an option, because RH5107-004 is a refusal of the shape. It is named here and escalated (escalation 10, *Output questions* below).
- **Shape:** a comment, directive, or disabled text in a parameter list, from the leading trivia of `(` through the leading trivia of `)`. Excepted are the trailing trivia of `)` and the trailing trivia of the token in front of `(`.
- **What it would delete:** the comment and directive checks of the RH5107 and RH5109 fixes, which would ask `FindUnsupportedSyntax` instead (RH5109 already does). It would also delete the formatter's parameter-list handling of a first parameter held off the `(` line by a comment, and the parameter-list handling of a comment behind a comma. The argument-list counterparts of both stay, so little is deleted.
- **What it would refuse:** whole files that people commonly write, such as `#if`-guarded parameters, `/* unused */` inside a parameter, and `// …` behind a parameter. RH5107 itself exempts the conditional-parameter shape (SHARED-JOIN-001).
- **Recommendation:** do not declare it.

**Simpler options:** _None._ A narrower change, such as keeping today's guard or laying out only the comma's two neighbours, would keep a layout decision of the fix's own. The narrower guard is FC-001: it would inspect a smaller span than the list the fix lays out.

## Output questions

One, escalation 10. It is batched, and the run refuses the class locally (RH5107-004) until the maintainer answers.

**1 · RH5107 · Comma must be on same line as previous parameter — comment elsewhere in the parameter list**

Input:
```csharp
class C
{
    void W(int a, // c
           int b
           , int c)
    {
    }
}
```

Before (`main`): the fix is offered.
```csharp
class C
{
    void W(int a, // c
           int b,
           int c)
    {
    }
}
```

After, A (recommended): the comma is reported, and no fix is offered. The input stays as written. This is the maintainer's batch-1 answer.

After, B: the formatter refuses the whole file as unsupported, and the input stays unchanged:
```csharp
class C
{
    void W(int a, // c
           int b
           , int c)
    {
    }
}
```
The CLI reports `error: C.cs(3,19): unsupported syntax: <reason>. The file was left unchanged.`

The RH5107 and RH5109 fixes, and every fix that formats a node holding this list, are no longer offered on that code. The shape would be declared in a change of its own.

Why A: B refuses whole files for parameter comments and `#if`-guarded parameters that people commonly write, to save one cheap check that the two fixes already share.

What B would delete: the comment and directive checks of the two parameter-list fixes, and the formatter's handling of a comment that holds the first parameter off the `(` line or stands behind a comma, for parameter lists only.

## Internal choices

None of these changes a visible output beyond what the Q1 and Q2 answers decide. Each case follows the answered pattern of Q1-A (the fix lays out the list "as the RH5109 fix does"), whose reason gives one output for each. The lead records them under that answer.

1. **The spec lacks RH5109-003's *A part that cannot keep its lines* clause** (candidate 7). RH5107-003 says that a multi-line parameter "moves as one piece". It does not say what happens when that would put a later line left of the indentation of `(`'s line.
   - **Recommendation:** add RH5109-003's sentence and its two-sided example, the column-4 boundary included.
   - **Alternative:** leave it to FMT-PIPE-035 by reference. A test would then assert an output no RH5107 requirement names.
2. **Joins inside a part are not exemplified beyond type and name** (candidate 5). RH5107-003's "such as" covers them in text, but `Uses` lacks FMT-BREAK-016, FMT-BREAK-061, and FMT-BREAK-062. Change doc item 7 lists only the type and name join, so the visible change for `[A]⏎int a` and for `int b⏎=⏎1` is missing from *Visible output changes*.
   - **Recommendation:** widen item 7 and `Uses`, and add one example with an attribute list and a default value.
3. **The spec's paragraph that the list never gets a single line** (RH5107-003) is a derivation from FMT-BREAK-012, and I confirmed it (*Premise*, *Mechanism*). If the provider carries a check of its own for it, that check predicts the line-break phase's decision (question 10), and the layout-only mode decides it anyway. This is noted for the auditor, not as a fix proposal.
4. **The change doc does not list the 8 existing tests whose expectations flip** (candidates 1, 2, 14, 15). That is fine for the change doc. The test implementer needs the list, and it is given above.

## Issue goals

- **"The fix produces its result by formatting through `ReihitsuFormatter`, without its own column computation."** Keep it.
- **"Every RH5107 code-fix test still passes unchanged (or the changed expectations are argued from the specs)."** Keep the bracketed form. Eight tests change, each argued from the rewritten RH5107-003 or RH5107-004 (*Breaking inputs*).
- **"No input exists on which the fix result differs from whole-document formatting of the same code."** Change it. It is overstated and cannot hold under the shared requirements:
  - each parameter keeps its code (SHARED-FIX-013: `int  a`, `1 +⏎2`);
  - a `(` that starts a line stays (SHARED-FIX-006, FMT-PIPE-017);
  - a tab in front of `(`'s line counts as one column (FMT-PIPE-018);
  - code outside the list, such as an anonymous method's block, is not formatted (SHARED-FIX-006).

  **Replacement:** "formatting the fixed document changes the layout of the parameter list no further (where its parameters start, its commas, and its parentheses)."

  This changes no visible output: every one of those outputs is already decided by an unchanged shared requirement or by the Q1 answer.
- **"Low priority: with RH5107-004 in place no known input produces a different result."** This is a stale claim, not a goal. The PR should state that inputs A, B, D, E, F, `[A]⏎int a`, and the left-shifted multi-line parameter diverged.
- **"As RH5111 does."** The model for this construct is the RH5109 fix. This changes nothing visible.

## Architecture findings

The issue itself is the architecture finding. The RH5107 code fix and the formatter's `LineBreakPhase` and `IndentationPhase` own the same decision: where the parameters of a wrapped list start and in which column. The fix's comment predicts the indentation phase's column.

Inputs that show the two disagreeing: `a.cs` (A, H), `attr.cs`, and `left.cs` above. The change removes the duplicate within the components the run changes, so no structural change outside the run is needed.

## Follow-up candidates

- **RH5108 (and RH5105 and RH5106) through `CollapseTokenGapCodeFixProviderBase`.** These fixes collapse one token gap. They compute no column, but they leave the rest of the list in a layout the formatter then changes.
  - Fixture `/tmp/sk5107/r8/a.cs`: `void M(⏎        int a,⏎        int b)`. `apply-fix.sh RH5108` gives `void M(int a,⏎        int b)`, with `int b` left in column 8. The formatter, and now the RH5107 and RH5109 fixes, put it in column 11.
  - This refines the lead's existing candidate: the defect is an incomplete layout, not a second column owner.
  - It carries an output question for the follow-up issue: does the RH5108 fix lay out the whole list, as RH5107 and RH5109 now do (`void M(int a,⏎       int b)`), or keep moving only the first parameter (today's output)? I recommend the whole list, for agreement with its siblings.
  - RH5105 and RH5106 are not checked.
