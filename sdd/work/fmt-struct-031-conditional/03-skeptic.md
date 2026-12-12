Role: skeptic
Commit: a6d0d3bbcd456b5caf9410551180bf52b11a28f3
Verdict: output question

My prompt carried no intended fix, suspected cause, or hoped-for verdict. The lead's decisions 1 to 8 in `00-lead.md` are inputs I checked, not conclusions I adopted.

All fixtures are in `/tmp/sk` (outside the repository). The formatter outputs come from `scripts/format.sh` on the current tree, whose `src/` equals `main`. "Other build" means `scripts/compile-fixture.sh` run on a copy where `#if X` and `#if !X` are swapped and `#if DEBUG` is turned into `#if !DEBUG`.

## Premise

The issue is real, and more of the tool reaches it than the issue says.

- **Callers.** Whole-document formatting (CLI) reaches every input. Three code fixes reach it at node level: RH5110 (`FormatNodeInDocumentAsync`), RH5404, and the empty-type fixes (RH5412 to RH5416, RH5418), all of which format through the formatter.
- **Issue inputs, reproduced.** h04 (`/tmp/sk/fmt/f02.cs`, `class A⏎{⏎    int _x;⏎}⏎#if X⏎class D⏎#endif⏎;`) gives `…}⏎#if X⏎class D⏎#endif`. The issue's first input (`f01.cs`) gives `class B;⏎#if X⏎;⏎#else⏎#endif`. Both inputs compile in both builds. h04's output fails in the other build with CS1513 and CS1514. This matches the issue and the lead's intake check.
- **Kinds the issue does not name.** The same mechanism breaks every kind of declaration FMT-STRUCT-031 covers. Each input below compiles in both builds, and each output fails in the other build:
  - `f04.cs`, enum: `enum E⏎{⏎    A⏎}⏎#if X⏎class D⏎#endif⏎;` gives `…}⏎#if X⏎class D⏎#endif` (CS1513, CS1514).
  - `f05.cs`, block-scoped namespace: `namespace N⏎{⏎}⏎#if X⏎class D⏎#endif⏎;` gives the same shape (CS1513, CS1514).
  - `f09.cs`, extension block: `static class S⏎{⏎    extension(int i)⏎    {⏎        public int M() => i;⏎    }⏎#if X⏎    public static int N() => 1⏎#endif⏎    ;⏎}` loses the `;` (CS1002).
- **Code fixes today.** Each result below breaks the build that defines `X`:
  - `scripts/apply-fix.sh RH5412 /tmp/sk/fix5412`: `class E⏎{⏎}⏎#if X⏎;⏎#endif` gives `class E;⏎#if X⏎;⏎#endif`.
  - `scripts/apply-fix.sh RH5110 /tmp/sk/fix5110`: `class C<T> where T : class⏎{⏎}⏎#if X⏎;⏎#endif` (`a.cs`) gives `class C<T>⏎    where T : class;⏎#if X⏎;⏎#endif`. The nested `b.cs`, `class C<T> where T : class⏎{⏎    class E⏎    {⏎    }⏎#if X⏎    ;⏎#endif⏎}`, gives `class E;` in front of the group.
  - `scripts/apply-fix.sh RH5404 /tmp/sk/fix5404`: `class E { }⏎#if X⏎;⏎#endif` (`a.cs`) gives `class E;⏎#if X⏎;⏎#endif`.

  The input `class E { }⏎;` compiles, while `class A⏎{⏎};⏎;` fails with CS8803, CS8805, and CS8937 (`/tmp/sk/flip/stray1.cs` and `stray2.cs`), so each of these outputs breaks the other build.
- **No regression.** The removal came in with `sdd/changes/2026-12/type-semicolon-removal.md`. Its question 9 states the safety premise this issue disproves ("The directive case is safe in every configuration"). The spec author's reading of that answer is correct: the shown outputs `}⏎#if X⏎#endif⏎;` and `}⏎#if !X⏎;⏎#endif` are both safe and stay removed under the new condition.
- **The spec is not wrong instead.** FMT-PIPE-003 and the Why of FMT-STRUCT-031 ("in any configuration") demand the fix. No requirement with a good Why contradicts it.

## Mechanism and candidates

**Mechanism.** The removal (`DeclarationClosingBraceSemicolonRemovalTransform`, via `IsSemicolonBehindClosingBrace`) and the conversion (`EmptyTypeDeclarationSemicolonTransform`, via `CanConvertSafely`) decide from the active parse alone. They do this for a semicolon, or a semicolon position, that another build compiles behind other code than this closing brace, or in place of other code. A semicolon, or a semicolon position, belongs to this class when one of these holds:

- disabled text lies between the closing brace and that semicolon, or between the brace and the next token;
- the closing brace stands in a conditional branch that closes before the semicolon.

**Dispatch.** `IsSemicolonBehindClosingBrace` switches on `token.Parent`. It matches `BaseTypeDeclarationSyntax`, which covers class, struct, interface, record, record struct, union, and enum, and `NamespaceDeclarationSyntax`. The extension block, `ExtensionBlockDeclarationSyntax`, is a `TypeDeclarationSyntax` and so matches too (`f09` shows it). The conversion's candidates are the `Visit*Declaration` overrides of `EmptyTypeDeclarationSemicolonTransform`: class, struct, interface, record and record struct, and union. Every one of these candidates is in scope. The spec's examples use only `class`.

## Breaking inputs

**Failure classes.** These classes reach the change:

- FC-001: the guard reads the gap, the groups reaching into it, and for FMT-STRUCT-018 the next token's leading trivia.
- FC-002: the qualifiers "whose `#if` stands in front of the gap" and "of one branch" must each become a condition.
- FC-003: both sides of the keep boundary.
- FC-004, FC-019, FC-020, FC-021.
- FC-010: second pass, CRLF.
- FC-016: sibling declaration kinds.
- FC-027: top level, nested in a type, in a namespace, in an extension's container.
- FC-028 and FC-041: node-level entry points where the token that decides lies outside the formatted node.
- FC-044: no `#if` is evaluated, including `#if false`.
- FC-017 and FC-035: expected values must not come from a patched copy, which matters because the spec author's `/tmp/sim` was one.

FC-013 does not apply. RH5412 stays reported where the braces are kept, but it is a syntax-form rule, not a layout rule (SHARED-DIAG-010), and SHARED-EMPTY-004 already keeps such declarations reported. I found no rule that reports the kept semicolon's line. `scripts/apply-fix.sh --diagnostics-only` RH5404 and RH5412 on `/tmp/sk/diag/k.cs`, which holds the FMT-INDENT-040 and h04 outputs, give `no-diagnostic` under LF and CRLF.

**Matrices.** *Both sides of a removed token* and *Trivia in a gap* apply. Directives cannot stand in the brace's trailing trivia, so the gap's directive side is always the semicolon's leading trivia. For FMT-STRUCT-018 it is the next token's leading trivia.

**Candidate inputs.** All are parsed without `X` unless stated. Each holds when its output is right after one pass and unchanged after a second, under LF and CRLF.

| # | Input | Expected by the spec diff | Existing test |
|---|---|---|---|
| K1 | Issue's first input (empty, `#if X ; #else ; #endif`) | unchanged | none found (FMT-STRUCT-018 example `A`) |
| K2 | h01 to h05 | unchanged | none found (FMT-STRUCT-018 example `B`, `E`, `G`/`H`) |
| K3 | members, disabled text in the gap (h04) | unchanged | **pinned with the old output; must be updated**: `DeclarationClosingBraceSemicolonRemovalTests.DisabledTextBetweenClosingBraceAndSemicolonStaysAndTheSemicolonGoes` (an `#if false` gap); the `LineThatEndsAtALineBreakKeepsOneLineBreakInFrontOfTheSemicolon` row "class behind disabled text and its directive"; the end-of-file row "disabled text, without a final line break" |
| K4 | empty, disabled text in the gap: `class A⏎{⏎}⏎#if X⏎class B;⏎#endif⏎;` | unchanged (braces and `;` kept) | **pinned with the old output; must be updated**: `EmptyTypeDeclarationTrailingSemicolonTests.DisabledTextBetweenClosingBraceAndSemicolonStaysBehindTheNewSemicolon` |
| K5 | members, only an `#endif` in the gap whose `#if` stands in front (FMT-STRUCT-031 keep example `E`) | unchanged | none found |
| K6 | members, `}⏎#if !X⏎;⏎#else⏎;⏎#endif` (condition 3) | unchanged | none found |
| K7 | members and empty, `}⏎#if X⏎#else⏎;⏎#endif`: condition 3 with an empty first branch (`f03.cs`, `f08.cs`) | unchanged; today `…}⏎#if X⏎#else⏎#endif` and `class E;⏎#if X⏎#else⏎#endif`, both compiling in both builds | none found; **not in the change doc** (see *Internal choices*) |
| K8 | `}⏎#if !X⏎;⏎#elif Y⏎;⏎#endif` (condition 3 with `#elif`) | unchanged | none found |
| K9 | issue's first input **parsed with `X`** (`WithPreprocessorSymbols("X")`): the condition-3 shape, as a code fix in an IDE that defines the symbol sees it | unchanged | none found |
| R1 | `}⏎#if X⏎#endif⏎;` (empty group in the gap) | removed | pinned: `DirectiveBetweenClosingBraceAndSemicolonStaysBehindTheNewSemicolon` and the directive rows of the line-break and end-of-file tests |
| R2 | `}⏎#if !X⏎;⏎#endif` (group of one branch opened in the gap) | removed, group stays | pinned: `SemicolonInAnActiveConditionalGroupIsRemovedAndTheGroupStays` (same shape, parsed with `X`) |
| R3 | `}⏎#if X⏎#else⏎#endif⏎;` (group with `#else` opening and closing in the gap, no disabled text) | removed | formatter: none found; the RH5412 fix side is `VerifyConditionalGroupWithAnElseThatOpensAndClosesInTheGapKeepsTheFix` |
| R4 | `#pragma`, `#nullable`, `#warning` in the gap; comment-only gaps | removed | pinned (`PragmaBetweenClosingBraceAndSemicolonStaysAndTheSemicolonGoes` and the line-break and end-of-file rows) |
| D1 | enum, `f04.cs` | unchanged | none found |
| D2 | block-scoped namespace, `f05.cs` | unchanged | none found |
| D3 | extension block, `f09.cs` | unchanged, `;` in column 4 | none found |
| D4 | struct, interface, record, record struct, union with K1/K5 shapes | unchanged | none found; one or two kinds beyond `class` suffice, as the conversion and removal share one path per group |
| E1 | `class E⏎{⏎}⏎#if X⏎;⏎#endif` (disabled text, no semicolon token) | unchanged | none found (FMT-STRUCT-018 example `C`) |
| E2 | `class E⏎{⏎}⏎#if DEBUG⏎class F⏎{⏎    int _x;⏎}⏎#endif` (`f06.cs`) | unchanged; today `class E;` and the group, which compiles in both builds | none found |
| E3 | next token that stays behind a removed semicolon (FMT-STRUCT-018 second example) | as the spec shows | none found |
| E4 | nested empty type, disabled `;` behind it, next token the containing `}` | braces kept | none found |
| I1 | FMT-INDENT-040 at top level, nested once, nested in a namespace and a class, in a file-scoped namespace, and in an extension's containing class | `;` in the column of the brace's line | none found |
| I2 | kept `;` written deeper, or shallower than the brace (column 0 under a nested brace) | moved to the brace's column | none found |
| I3 | `/* c */ ;` on the kept line; `; // c` behind it | comment starts the line in the brace's column; trailing comment stays | none found |
| I4 | code behind the kept `;` on its line: `…#endif⏎; class D⏎{…}` (the input of the pinned K3 row) | `;` keeps its line, `class D` starts its own; the blank line between them is decided by the existing blank-line requirements, not taken from a run | none found |
| N1 | RH5110, nested kept semicolon (RH5110-005 new example) | as the spec shows | none found |
| N2 | RH5110 `b.cs`: nested empty type with disabled `;` behind it, inside the formatted node | braces kept | none found |
| N3 | RH5110 `a.cs` and RH5404 `a.cs`: the formatted declaration is the empty type, and the disabled text lies behind it, outside the node | **in question**, see *Output questions* 1 | none found |
| N4 | RH5404, nested kept semicolon (change doc) | `;` kept | none found |
| N5 | RH5412: E1 and E2 | reported, no fix offered | none found (SHARED-EMPTY-004 new example) |
| N6 | `FormatNode` and `FormatNodeInDocumentAsync` on a type whose nested kept semicolon lies inside the node | same result through both (FC-028) | `ReihitsuFormatterNodeClosingBraceSemicolonTests` covers removal only |

## Surfaces

| Surface | Must change / must stay / not involved |
|---|---|
| `DeclarationClosingBraceSemicolonRemovalTransform` (formatter, structural phase) | Must change: the keep condition |
| `EmptyTypeDeclarationSemicolonTransform` / `EmptyTypeDeclarationSemicolonAnalysisUtilities.CanConvertSafely` (`Reihitsu.Core`) | Must change: FMT-STRUCT-018's two clauses. `CanConvertSafely` is shared by the formatter transform and the empty-type fix base, while the analyzer uses only `ShouldReport`, so a clause added there keeps the diagnostic reported and withholds the fix with no second statement |
| `HasConditionalBoundaryInFrontOfSemicolon` / `SyntaxTriviaUtilities.ContainsUnbalancedConditionalDirectives` (`Reihitsu.Core`) | Must stay as SHARED-EMPTY-007's reading. They already make the formatter's decision except for the one-branch-group clause, so they are the existing helpers to build on |
| Indentation phase (`LayoutComputer` and contributors) | Must change: FMT-INDENT-040 |
| Line-break, blank-line, and spacing phases | Must stay; I4 checks them on the kept line |
| Empty-type fixes (RH5412 to RH5416, RH5418) | Must change through `CanConvertSafely` only (SHARED-EMPTY-004); their own guards stay |
| RH5110 and RH5404 fixes | Their guards (RH5110-005, RH5404-004) stay. Their results change through the formatter. N3 is open |
| Analyzers RH5412 to RH5418, RH5110, RH5404 | Not involved: reporting unchanged |
| Rule pages | Not involved (`general-notes.md` covers a withheld fix) |
| CLI | Not involved beyond whole-document output |
| Fix All | Not involved: no provider changes |

## Refuse option

- **The change itself is the refuse option.** "The formatter leaves the construct as written" is exactly what the requested change does for this class: it keeps the semicolon, keeps the braces, and keeps the line in the brace's column. The input class is rare, since a semicolon behind a type's closing brace with a conditional directive between them is seldom written. The cost is small: a cheap directive-position check reusing `HasConditionalBoundaryInFrontOfSemicolon`, one clause in `CanConvertSafely`, and one column rule. It needs no new type and does not evaluate any `#if` condition.
- **Broader refusal.** Keep the semicolon for any conditional directive or disabled text in the gap, which is the issue's SHARED-EMPTY-007 condition. This contradicts maintainer answer 9 (`}⏎#if !X⏎;⏎#endif` is removed), so it is not an option without a new question.
- **Narrower option.** Drop condition 3. The rewrite stays safe without it (02-spec-author.md re-derived this, and `f03`/`f07` today compile in both builds), so condition 3 is not a safety refusal but an output choice. See *Internal choices* for why I still recommend keeping it.
- **Over-reach of the disabled-text clause in FMT-STRUCT-018 (E2).** An empty braced type followed by any inactive conditional block before the next token keeps its braces and stays reported without a fix, also where conversion was safe. Under the CLI, every symbol is undefined, so `#if DEBUG`, `#if NET…`, and similar blocks all count. I judge an empty braced type directly followed by a conditional block rare. The alternative, reading whether the disabled text begins with `;`, is a text rule over trivia, which the policy excludes. The spec author rejected it correctly.
- **Declaring the shape unsupported.** The span is from the closing brace of a type declaration, enum, extension block, or block-scoped namespace, through the semicolon token behind it: the brace's trailing trivia and the semicolon's leading trivia. Within that span, the shape is a conditional directive (`#if`, `#elif`, `#else`, `#endif`) or disabled text. It excepts nothing.
  - **It would delete** the new keep condition (*Another build*), FMT-INDENT-040, FMT-STRUCT-018's kept-semicolon bullet, the directive handling in the removal's trivia split, and the directive and disabled-text part of SHARED-EMPTY-007/008 and of RH5110-005/RH5404-004. Fixes would be withheld through SHARED-FIX-010 instead. The comment part of RH5110-005/RH5404-004 stays.
  - **It would not delete** FMT-STRUCT-018's disabled-text clause for an empty type with no semicolon token (E1, E2). That needs a guard regardless.
  - **It would refuse** whole files for shapes the maintainer answered as removed: `}⏎#if X⏎#endif⏎;` and `}⏎#if !X⏎;⏎#endif`. It would refuse no code people commonly write.

  For declaring: the shape keeps coming back (the change that removed the semicolon, its retired FMT-STRUCT-032 and FMT-INDENT-039, and now this issue) and puts guards into two transforms, the indentation phase, and four fixes. Against declaring: the no-semicolon class keeps its guard anyway, it turns answered outputs into refused files, and the local keep is cheap. I recommend not declaring. The change doc's *Alternatives considered* entry ("not proposed") must not drop it: under `sdd/policy.md`, *Special cases do not grow the source*, it is escalation 10. It is question 2 below.

## Output questions

**1 · Formatter through the RH5110 and RH5404 code fixes · an empty type with a semicolon in another build's code behind it**

This case is within the run's issue. FMT-STRUCT-018's new disabled-text clause reads the token behind the closing brace, and that token lies outside the declaration a fix formats when the fix formats the empty type itself. FMT-STRUCT-031 states its node-level reach (*Inside the formatted node*), but FMT-STRUCT-018 does not, and the change doc lists neither result. If the lead reads FMT-STRUCT-018's text, which has no entry-point limit, as already deciding A, this question is resolved without asking, and the spec author only states the node-level reach. I raise it because B is an equally natural reading next to RH5110-005.

Input (compiles with and without `X`):
```csharp
class C<T> where T : class
{
}
#if X
;
#endif
```

Before (`main`, RH5110 fix; the build that defines `X` no longer compiles):
```csharp
class C<T>
    where T : class;
#if X
;
#endif
```

After, A (recommended): the fix keeps the braces, as formatting the whole document does:
```csharp
class C<T>
    where T : class
{
}
#if X
;
#endif
```

After, B: no fix offered; the diagnostic stays.

Same for RH5404 on `class E { }⏎#if X⏎;⏎#endif`: before `class E;⏎#if X⏎;⏎#endif`; A gives `class E⏎{⏎}⏎#if X⏎;⏎#endif`; B gives no fix.

Why A: the fix then gives the result whole-document formatting gives, and the constraint or the line layout still gets fixed.

**2 · Formatter · declaring a directive between a type's closing brace and its semicolon unsupported (escalation 10)**

Input (compiles with and without `X`):
```csharp
class A
{
    int _x;
}
#if X
class D
#endif
;
```

Before (`main`):
```csharp
class A
{
    int _x;
}
#if X
class D
#endif
```

After, A (declare): the input unchanged. The CLI leaves the file unchanged and reports it as unsupported at the `#if`. The RH5110, RH5404, and empty-type code fixes are no longer offered on that declaration. It would be declared in this work. The same holds for `class P⏎{⏎}⏎#if X⏎#endif⏎;` and `}⏎#if !X⏎;⏎#endif`, which today lose the semicolon as answered earlier.

After, B (recommended): the input unchanged. The file is formatted, and the semicolon stays where another build reads it differently. `class P⏎{⏎}⏎#if X⏎#endif⏎;` still gives `class P;⏎#if X⏎#endif`.

Why B: the keep is a cheap local check, and declaring would refuse whole files whose output was already answered while still needing a guard for an empty type followed by an inactive block.

What A would delete: keeping a semicolon for another build, placing such a semicolon's line, keeping an empty type's braces in front of a kept semicolon, keeping a directive's line when the semicolon goes, and the fixes' own checks for a directive or inactive code in front of that semicolon.

## Internal choices

- **Condition 3, for types with members.** The rewrite is safe without it. It changes outputs that compiled in both builds (K6, K7) to "unchanged". I recommend keeping it, for a reason the handovers do not give: with it, the same text gives the same output whichever build parses it. The issue's first input is the condition-1 shape when parsed without `X`, as the CLI parses it. A code fix in an IDE that defines `X` sees the condition-3 shape (K9). Without condition 3 that parse would give `class B⏎{⏎}⏎#if X⏎#else⏎;⏎#endif`; with it, both parses leave the input unchanged.
  - **Consequence:** `}⏎#if X⏎#else⏎;⏎#endif` (K7) is kept, while `}⏎#if !X⏎;⏎#endif` (answer 9), which means the same thing, is removed. This is a rare class left as written. The change doc's *Rare shapes left as written* should list K7, and the empty-branch form of condition 3, so the boundary is visible to the auditor.
- **One statement of the directive reading.** The formatter's keep condition is SHARED-EMPTY-007's condition minus the one-branch group. I recommend building it on `HasConditionalBoundaryInFrontOfSemicolon` and `SyntaxTriviaUtilities.ContainsUnbalancedConditionalDirectives`, so the two conditions differ in one clause and cannot drift (FC-015). This partly serves the issue's dropped "state the condition once" purpose without changing any output.
- **`#if false` in the gap (K3).** It is kept, although no build compiles it. The spec says no condition is evaluated, and this follows from that. No action needed, but the updated test should show it as a deliberate outcome.

## Issue goals

- "Required output" condition (disabled text, or a directive whose partner lies outside the gap): drop it, as decision 1 already does. It contradicts answer 9 and so changes no output that is in question. Agreed.
- "The formatter and the fix should state the condition once": dropped by decision 1. I recommend keeping its purpose through a shared helper (*Internal choices*). Nothing visible.
- "Requirement: … behind an **empty type's** closing brace": too narrow. h04 already has members, and enums, block-scoped namespaces, and extension blocks fail the same way (D1 to D3). The spec's FMT-STRUCT-031 scope already covers them. Tests should too. Nothing visible changes beyond what the spec states.
- "Principle: … `cleanup.md`": wrong file (the requirement is in `structural-transforms.md`). Stale, and has no effect.
- "Done when … formatted to themselves, regression tests first, FMT-STRUCT-031 states the condition, idempotency": keep all. Under answer 1A, h02's `    ;` is already in its brace's column, so all six inputs are fixed points.
- "Lane: bug-fix": superseded by decision 6 (behavior-change). Nothing visible.

## Architecture findings

_None._ The keep condition and SHARED-EMPTY-007 are two decisions by design (answer 9), not two owners of one decision. The risk that they drift apart is covered by the helper recommendation under *Internal choices*.

## Follow-up candidates

_None_ beyond the RH5404-003 wording candidate the spec author already recorded (02-spec-author.md).
