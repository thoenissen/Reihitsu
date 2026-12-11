Role: skeptic
Commit: dea3dd92d4741d4188a09d55f7b4956c6460ad26
Verdict: proceed narrower

My prompt named only the issue, slug, lane, and branch. It carried no intended fix or suspected cause, so I had nothing to ignore. I did not use the issue's own list of candidates (`rg -l 'SyntaxFactory\.(Token|Identifier|IdentifierName)\('`) as the candidate set. I derived the set from the sources of elastic trivia instead (below).

## Premise

**The mechanism is real, and the harness detects it.** As a positive control I ran a worktree at `dccce75^`, the commit before RH2001 got `RemoveElasticTrivia`, with `scripts/apply-fix.sh RH2001 <dir>` on this fixture (8-space whitespace-only lines):

```csharp
namespace N
{
    public class C
    {
        private int _a;
    #nullable enable
          // above, off depth
        
        private int Value { get; set; }
    #pragma warning disable CS0169
          // below, off depth
        
        private int _b;
    }
}
```

- At `dccce75^`, LF arm: `#pragma` moved to column 0, the comment moved to column 8, and the whitespace-only line was emptied.
- At `dccce75^`, CRLF arm: the same changes, and the status was `fixed ... [line-ending-drift]`.
- At HEAD: only `private int _value;` changed, in both arms.

So `apply-fix.sh`, and the test verifier that applies `GetOperationsAsync`, run the code action's cleanup. The defect class shows up through them.

**Reachability.** The caller is the code fix itself, through a lightbulb or Fix All. The CLI runs no code fix. RH3103 reports and fixes a `Nullable<T>` type wherever RH3103-004 lists it, including where the type ends its line. That was observed for a field, a return type, a parameter, and a local (fixtures below).

**Which candidates fail.** Only **RH3103** fails. Every other candidate I probed leaves the lines around the changed node as written under LF and CRLF. The issue's own examples all turn out unaffected today: `ExpressionBodyCodeFixUtilities`, RH7104, `CasingAnonymousMemberUtilities`, and RH3005. RH2001 was already fixed in dccce75.

## Mechanism and candidates

**Mechanism.** A code fix returns a document in which some token still carries trivia that Roslyn marks as elastic. The code action's cleanup then lays out the gaps in front of and behind that token, using the workspace formatter's own rules and its own line ending. The gap behind the token includes the whole leading trivia of the next token. So directive lines, comment lines, and whitespace-only lines between the fix's token and the next token get re-laid.

- Membership is decidable: does the returned document hold elastic trivia on a token?
- The effect is visible only where a gap next to such a token differs from what the workspace formatter writes.
- I established the span behaviourally: in every failing fixture, exactly the gap behind the elastic token changed. I did not read Roslyn's source for it.

**How the candidate set was derived.** It is the set of things that put elastic trivia into a fix's output. I searched `src/Reihitsu.Analyzer.CodeFixes`, `src/Reihitsu.Core`, and the non-phase code of `src/Reihitsu.Formatter`. Formatter phases are bound by FMT-PIPE-034 and are already checked class-wide by `PhaseTreeRoundTrip.FindElasticTrivia`. The sources searched for:
- `SyntaxFactory.Token(kind)`, `Identifier(string)`, `IdentifierName(string)`, `Literal(...)`, called without explicit trivia;
- node factories that create their own tokens (`NullableType(type)`, `ThisExpression()`, `FieldDeclaration(...)`, `VariableDeclarator(string)`, `Block(...)`, `ArgumentList()`);
- `SyntaxFactory.SeparatedList(nodes)` without separators, and separated-list `Add`/`Insert`;
- `Elastic*` trivia and `SyntaxRemoveOptions.AddElasticMarker`;
- `SyntaxGenerator`, `DocumentEditor`, and `SyntaxEditor` (none are used);
- `Renamer`.

| # | Candidate | Source of elastic trivia | Probe result (LF and CRLF) |
|---|---|---|---|
| 1 | **RH3103**, `RH3103UseShorthandForNullableTypesCodeFixProvider.ApplyCodeFixAsync` | `SyntaxFactory.NullableType(typeArgument).WithTrailingTrivia(...)` leaves the leading elastic marker on the created `?` | **Fails** wherever the type ends its line (below) |
| 2 | RH2001 | `FieldDeclaration`/`VariableDeclarator`/`Token(ReadOnlyKeyword)`; removed by its private `RemoveElasticTrivia` | Unaffected at HEAD; fails at `dccce75^` (the control) |
| 3 | RH3005 | `SyntaxFactory.Token(operatorTokenKind).WithTrailingTrivia(Space)` leaves a leading elastic marker on the operator | Unaffected for all six operators and for a multi-line operand. The affected span runs from the operand in front of the operator to the operand behind it. Both of its gaps are single spaces the fix writes itself, so nothing outside can change |
| 4 | Attribute-list merge fixes of the 16 shape rules (RH5502–RH5531 via `TargetAttributeListShapeCodeFixProviderBase.ApplyMergeCodeFixAsync`, then `AttributeTargetUtilities.MergeAttributeListGroup`, which uses `AttributeListMergeSeparators.Spaced`) | `SyntaxFactory.SeparatedList(mergedAttributes)` creates elastic commas (also stated in the doc comment of `AttributeListMergeSeparators.Spaced`) | Unaffected outside the list (RH5524 probe `[A][B]` → `[A, B]`). However, **the space behind each comma is written only by the cleanup**: the merge writes none itself. Existing RH5524/RH5529/RH5531 tests pin `[A, B]` |
| 5 | `ExpressionBodyCodeFixUtilities.WithBody` (`SyntaxFactory.Token(SyntaxKind.None)` as the semicolon), used by RH3202, RH3203, RH3205, RH3206, RH3207, RH3208 | Possibly; I did not establish whether this token carries elastic trivia into the document | Unaffected for all six (directive, off-depth comment, whitespace-only line in front of and behind the converted member; no drift) |
| 6 | RH3101 | `SyntaxFactory.ThisExpression().WithTriviaFrom(...)` replaces both markers | Unaffected |
| 7 | RH7104, `CasingAnonymousMemberUtilities`, RH3001, RH3003, RH3004, RH3006, RH8201 | None: every created token gets explicit trivia (most have a code comment saying why) | RH7104, RH3001, RH3003, RH3006, and an anonymous member through RH4115 were probed: unaffected. RH3004 and RH8201 were not probed (static evidence only) |
| 8 | Casing fixes through `Renamer.RenameSymbolAsync` | None observed | RH4115 plain rename unaffected. A rename conflict (local `MyValue` vs. field `myValue`) is `no-fix-offered` |

## Breaking inputs

**Failure classes that apply:**
- FC-030: the issue's principle.
- FC-016: sibling fixes; enumerated above.
- FC-004, FC-020, FC-021: directive, comment, and whitespace-only lines in the gap behind the created `?`.
- FC-006: the matrix *Tokens that touch once elastic trivia is removed*.
- FC-008: Fix All.
- FC-017 and FC-033: the assertion must be on the full text under both line endings, through the code-action path with its cleanup. The workspace formatter writes the platform's newline: on Linux the CRLF arm drifts, on Windows the LF arm would. The column changes fail on both platforms.
- FC-015: see *Architecture findings*.

### RH3103, the gap behind the created `?`

**Axes:**
- *what stands behind the type*: the next token on the same line; on a later line; touching it with no gap.
- *the trivia in between*: none; an indented directive (`#pragma`, `#if`/`#else`/`#endif` with disabled text); an off-depth comment line; a `/* */` behind the type.
- *the position*: from RH3103-004.
- *the line ending*: LF; CRLF.

Command for the cells below: `scripts/apply-fix.sh RH3103 <dir>`. Indentation in the fixtures is exact.

**Return type with the name on a later line.** Fails.

```csharp
using System;

namespace N
{
    public class C
    {
        public Nullable<int>
    #pragma warning disable CS0169
              // off depth
            Get()
        {
            return null;
        }
    }
}
```

- LF: `public int?`; `#pragma` moved to column 0; the comment moved from column 14 to column 12.
- CRLF: the same, plus `[line-ending-drift]`.

**Parameter.** Fails.

```csharp
        public void Set(Nullable<int>
      // off depth
                        value)
```

The comment moved from column 6 to column 24, and CRLF drifts.

**Local, with `#if`/`#else`/`#endif`.** Fails.

```csharp
            Nullable<int>
    #if DEBUG
              x = 1;
    #else
              x = 2;
    #endif
            x = 3;
```

`#if DEBUG` and `#else` moved to column 0, and CRLF drifts.

**Field.** Fails: `private Nullable<int>` / `    #pragma warning disable CS0169` / `              _n;` — the `#pragma` moved to column 0, and CRLF drifts.

**`as` with `??` wrapped onto the next line.** Holds without trivia between the lines (`var b = o as Nullable<int>` / `                    ?? 1;`): only the first line changes. The same cell with a comment or directive between the two lines was not run. It is a cell to cover.

**Same-line cells.** Today these get their spacing from the cleanup. A change must keep the output shown, because each other output would be a visible change and therefore an output question:

| Input | Output today | Without the cleanup's spacing |
|---|---|---|
| `Nullable<int> _n;` | `int? _n;` (unaffected) | unchanged |
| `Nullable<int>  _n;` (two spaces) | `int? _n;` (the cleanup collapses the gap) | `int?  _n;` |
| `Nullable<int>_n;` (no gap; no RH rule reports it: RH6012 and RH6015 report nothing) | `int? _n;` (the cleanup inserts the space) | `int?_n;` |
| `o as Nullable<int>?? 0` (RH6024 reports `??` at (11,39)) | `o as int? ?? 0` | `o as int??? 0`, which **does not compile**: `scripts/compile-fixture.sh` gives CS0077, CS1525, CS1003. This is the matrix cell "two operators that combine into another token", with one side built by the fix and one from source |

**The gap in front of `?`** holds only what `NormalizeTypeArgumentTrivia` writes. It is pinned by `FixWritesTheShorthandAndKeepsTheCommentsAroundTheTypeArgument`: `Nullable</* a */ int /* b */> _c` → `/* a */ int /* b */? _c`, observed unchanged in my probe. `List<Nullable<int>>` → `List<int?>` holds.

**Other positions** (`typeof`, `default`, array element, type argument, alias, cast, `is`): the next token is `)`, `>`, `[`, `,`, or `;`, normally on the same line. Existing tests pin them (`NullableGenericInEveryListedTypePositionIsReportedOverTheWholeName`, `NullableGenericInIsAsAndCastIsReportedAndFixed`, and others).

**Fix All.** RH3103's test class derives from `BatchCodeFixTestsBase`. A Fix All cell with two declarations whose type ends its line is not pinned.

**Existing tests that pin the failing cells:** none found. I searched `RH3103UseShorthandForNullableTypesAnalyzerTests` for CRLF data rows (none) and for directives behind the type (the only directives are inside the type, RH3103-005).

### Matrix *Tokens that touch once elastic trivia is removed*, for the other candidates with elastic trivia

These apply only if the run touches them:
- **RH3005.** The operator stands between two spaces the fix writes, so no pair touches. Removing its marker changes no output.
- **Attribute merge** (comma next to an attribute name). Removing the elastic commas without writing a space gives `[A,B]`, which compiles. That is a visible change against the pinned `[A, B]`.
- **ExpressionBody** (`;` of kind None). Not a text token; no pair.

### Candidates shown unaffected, and existing pins

- **RH2001.** Pinned by `VerifyFixKeepsTheLinesBehindThePropertyAsWritten` (data rows: indented `#nullable`/`#pragma`/`#region`, a misindented comment, whitespace-only and blank lines, LF/CRLF) and its siblings from dccce75.
- **RH3202–RH3208, lines behind the converted member** (indented directive, off-depth comment, whitespace-only line, CRLF): no existing test found. The closest are `VerifyExpressionBodyWithDirectiveAfterExpressionIsFixed` (directive inside the expression body, LF only) and `VerifyFixSeparatesAnOperatorFromAFieldBehindItAcrossAComment`.
- **RH3005.** `FixOfComparisonFollowedByACommentAndALineBreakKeepsTheLineBreakBehindIt` (LF/CRLF) pins the line behind the comparison. No test pins a directive or an off-depth comment line behind it.
- **RH3101, RH7104, RH3001, RH3003, RH3006, the casing fixes:** these create no elastic trivia, so a test cannot show anything about this mechanism for them. Recommend no new test (`coverage-first.md`); the lead decides against the issue's "shown unaffected by a test" (*Issue goals*).

## Surfaces

| Surface | Must change / must stay / not involved |
|---|---|
| RH3103 code fix | Must change: the lines behind the type stay as written under LF and CRLF, and the same-line cells keep today's output |
| RH3103 analyzer, rule doc | Not involved |
| RH3103 Fix All | Involved through the same path; needs a test cell |
| RH3103 spec (`sdd/specs/analyzer/RH3103.md`) | Probably not involved: SHARED-FIX-006 ("the layout of the code around it MUST stay as it was") decides the failing cells. The spec checker decides |
| RH2001 (`RemoveElasticTrivia`) | Must stay in behaviour; its tests pin it. It moves only if the lead picks a shared owner |
| RH3005 code fix | Not involved visibly; carries a latent elastic marker (internal choice below) |
| Attribute-list shape fix base / `AttributeTargetUtilities` `Spaced` merge | Must stay in output (`[A, B]`); its separator depends on the cleanup (internal choice below) |
| `ExpressionBodyCodeFixUtilities`, RH3202–RH3208 | Must stay |
| RH3101, RH7104, RH3001, RH3003, RH3004, RH3006, RH8201, casing fixes | Not involved |
| `Reihitsu.Formatter` | Not involved. Phases add no elastic trivia (FMT-PIPE-034); RH3103 calls no formatter entry point |
| `Reihitsu.Core` | Not involved, unless a shared owner is placed there |
| Tests | RH3103 tests must be added (LF and CRLF, single fix and Fix All) |

## Refuse option

- **Withhold the fix** where the reported type's trailing trivia ends its line. This is a cheap check, a few lines. The requested change costs about the same: a different way to create one token, plus keeping a separator in front of `??`. Refusing gives up the fix for declarations whose type ends its line, which is a rare shape. Removing the cause is no more expensive and keeps the fix, so refusing buys nothing.
- **Declare the shape unsupported:** not an option. The defect lives in the code action's cleanup, which acts on trivia that no formatter input carries. The precheck sees text-parsed or fix-built nodes and has no shape to recognise here; declaring would delete no special case.
- **Narrower option:** fix RH3103 alone and do not build a shared removal (see *Issue goals*).

I found no `Reihitsu.Core` helper that removes or avoids elastic trivia. The only removal is RH2001's private `RemoveElasticTrivia`.

## Output questions

_None._ This holds as long as the change keeps the same-line outputs listed under *Breaking inputs* (`int? _n` for a gap of zero or two spaces, `int? ?? 0`). If it cannot keep them, those cells become output questions.

The failing cells are decided by SHARED-FIX-006 (*the layout of the code around it MUST stay as it was*), so they are not in question.

## Internal choices

1. **RH3005's latent marker.** Removing it changes no output in any cell, since both gaps of its span are fix-written single spaces. Leaving it keeps a fix whose correctness depends on the cleanup agreeing with its own spaces. Recommend: remove it if a class-wide check (choice 3) is adopted; otherwise leave it.
2. **The attribute merge's elastic commas.** The `, ` between merged attributes is written by the cleanup, not by the fix. That is the issue's FC-030 principle applied to a visible output that happens to be correct today. Options:
   - leave it;
   - write the space explicitly, with no visible change: `SpacedBehindList` already writes commas without trivia for the formatter's own merge, where a later phase adds the space, but no phase runs after this fix.
   Recommend: the explicit space if choice 3 is adopted; otherwise leave it and record why.
3. **Where the rule "a fix's output carries no elastic trivia" lives.** Today it lives in code comments: RH2001, RH3001, RH3003, RH3004, RH3006, RH8201. No shared code-fix requirement states it, and no check enforces it. The formatter, by contrast, has FMT-PIPE-034 plus `PhaseTreeRoundTrip.FindElasticTrivia`. Options:
   - (a) fix RH3103 only;
   - (b) a shared helper that removes elastic trivia, as the issue proposes;
   - (c) one statement of the rule plus one check by its cause over every code-fix test, which would catch RH3103, RH3005, the merge commas, and any future fix.
   Recommend (c) if it stays test-side and small, otherwise (a). (b) alone gives one owner of a removal, not of the rule. Fixes that already build explicit trivia would not use it, and one that forgets it is not caught.

## Issue goals

The issue is `agent-filed`; its goals are proposals.

- **"Probe each candidate ... fix those that change text outside the node."** Keep. Done here for the whole class: one failing member, RH3103.
- **"Share one elastic-trivia removal where several need it" / Done when "elastic-trivia removal has one owner".** Drop as written. Only RH3103 needs a change. A "removal" is one of several ways to fix it, and the repository's usual way is building tokens with explicit trivia. A removal helper would be a prescribed mechanism, not the purpose. The purpose (no fix output re-laid by the cleanup) is better served by *Internal choices* 3. No visible output changes either way.
- **Done when "each candidate is either shown unaffected by a test or fixed with a regression test under LF and CRLF".** Change it to: RH3103 gets regression tests under LF and CRLF, and the candidates that carry elastic trivia (rows 2–5) are pinned by an existing or new test. Candidates that create no elastic trivia (rows 6–8) need no test for this mechanism. No visible output changes.

## Architecture findings

- **The rule is stated in several places but has no owner (FC-015).** The invariant "a code fix's output carries no elastic trivia, so the code action's cleanup does not lay out code around it" is:
  - stated in six code comments (`RH2001...CodeFixProvider.RemoveElasticTrivia`, and the comments in RH3001, RH3003, RH3004, RH3006, RH8201);
  - not stated by any `SHARED-FIX` requirement;
  - not checked for code fixes, while phases have FMT-PIPE-034 and `PhaseTreeRoundTrip.FindElasticTrivia`.
- **Two formatters own the same gaps.** Wherever a fix leaves an elastic token, the Roslyn workspace formatter in the cleanup decides the gaps around that token, next to the fix's own layout or `ReihitsuFormatter`'s. The places that show it:
  - RH3103: lines behind the type are re-laid (failing cells above);
  - the attribute merge: the comma space is written only by the cleanup;
  - RH3005: a latent marker with no visible effect;
  - RH2001 before dccce75 (the control).
- This reaches the run: the run's own defect (RH3103) is one instance. The lead decides between a narrow RH3103 fix and *Internal choices* 3.

## Follow-up candidates

- **RH3005 leaves a multi-line operand's later lines at their old columns.** This is not elastic trivia. `var b7 = 1 < Get(x,` / `                             _a);` becomes `var b7 = Get(x,` / `                             _a) > 1;`: `Get(` moves 4 columns left, `_a)` does not.
  - `scripts/apply-fix.sh --diagnostics-only RH5203` on that result reports `RH5203: Multi-line arguments should be aligned` at (10,30)–(10,32) under LF and CRLF.
  - `scripts/format.sh` moves `_a)` to column 25.
  - So the fix raises another RH diagnostic in the code it edits, and leaves code the formatter changes again (FC-007, SHARED-FIX-007). Out of scope.

Fixtures were written under `/tmp/sk2194` and deleted afterwards; the worktree at `dccce75^` was removed.
