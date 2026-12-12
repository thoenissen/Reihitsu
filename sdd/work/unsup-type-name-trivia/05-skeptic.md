Role: skeptic
Commit: 6c21e40
Verdict: output question

This pass challenges only the spec author's amendment, 9bb4eb8, which widens the declared places after batch 2. The spec and the change doc at 6c21e40 are those of 9bb4eb8. Production code is still `main` dc12bb4. My prompt carried no intended fix, suspected cause, or hoped-for verdict.

Fixtures are under `/tmp/sk05/`, outside the repository. The scan is `/tmp/sk05/scan.cs`, run with `dotnet run scan.cs -- <src|litall> <dirs>`.

The amendment holds once these are settled:

- one boundary that lead decision 9 settled by pattern turns out to rest on a wrong premise (*Output questions*, 1);
- four wording defects (*Internal choices*).

## Premise

The new places are real, and callers reach them. Every *before* in the change doc's sections 4 and 5 shows the formatter formatting the place today. The spec author measured these with `scripts/format.sh` and `scripts/apply-fix.sh` (RH3202, LF and CRLF). I did not re-measure them.

**How often people write them.** `/tmp/sk05/scan.cs` (Roslyn, mode `src`) looks for a comment, directive, or disabled text in five places:

- in front of a parameter list's `(`, behind an owner token that is not a modifier;
- between two tokens of a parameter's type, in every parameter list;
- inside a lambda's return type;
- inside a conversion operator's type;
- inside an explicit interface specifier's name.

| Corpus | Files | Hits |
|---|---|---|
| This repository's `src/` and thoenissen/Scruffy (`/tmp/skcorpus/scruffy`) | all `.cs` | 0 |
| dotnet/runtime subset (`/tmp/skcorpus/rt`: `System.Private.CoreLib/src/System`, `System.Text.Json/src`) | 2,091 | 0 |

The amendment refuses no file in these corpora. The input class is rare, and the self-hosting scan cannot trip on it.

**The deleted special case is safe.** This repeats the change doc's *Special cases* claim, which I checked in the code.

- `LineBreakListRewriter.CollapseOwnedOpenParenToDeclarationLine` has these callers:
  - in `LineBreakListRewriter`, the visits of anonymous method, class, extension block, interface, struct, record, union, operator, and lambda (the lambda only when it has a `ReturnType`);
  - in `DeclarationBraceLineBreakRewriter.NormalizeDeclaration`, constructor, method, conversion operator, destructor, indexer, local function, and delegate.
- Each caller passes the owner. The previous token is resolved with `SyntaxTokenNavigationUtilities.GetPreviousToken`, which does not descend into directives, and for every one of these owners it lies inside the owner. An input that reaches the join therefore holds both tokens of the gap.
- FMT-UNSUP-017's new row names every one of these owners. Once the row is enforced, the refusal at line 108 serves nothing.
- `CollapseOpenParenToDeclarationLine` (line 177) is the one join that can meet the gap in an input without the owner token: the parameter list alone, which RH5107 and RH5109 pass. It keeps its refusal, as *Checked and kept* says.
- RH5107 (line 74) and RH5109 (line 96) ask `FindUnsupportedSyntax` about the list (FC-043 holds).

## Mechanism and candidates

_N/A._ This is a behavior change.

The dispatch for the `(` row is the caller list under *Premise*. For FMT-UNSUP-024's additions, the inputs are every `ParameterSyntax.Type` (the parents of `ParameterListSyntax` and `BracketedParameterListSyntax`), `ParenthesizedLambdaExpressionSyntax.ReturnType`, `ConversionOperatorDeclarationSyntax.Type`, and `ExplicitInterfaceSpecifierSyntax.Name`. A union's case-type list is a `ParameterListSyntax` whose parameters have only a type, so the scan reports it under `UnionDeclaration`.

## Breaking inputs

**Failure classes:** FC-003, FC-005, FC-019, FC-020, FC-021, FC-016, FC-027, FC-038, FC-039, FC-040, FC-041, FC-042, FC-043, FC-046, and FC-017. Each applies as in 03-skeptic.md, now to the new places. Only the new cells are listed below.

**Trivia in a gap.** For the `(` row and for each of FMT-UNSUP-024's four additions:

- trivia: none; `/* */`; `/** */`; `#if`/`#endif`; `#if false` with disabled text; `#pragma`;
- line: on one line; on a line of its own; an end-of-line `//`.

The cell "none" is pinned by the existing join tests: the bare `(` is still joined.

**Parents.** For the `(` row, each owner, also as a generic owner where it can be one, so that the token in front of `(` is a `>`:

- method; constructor; finalizer;
- operator, also `checked`, and a `true` or `false` operator;
- conversion operator; delegate; local function; anonymous method;
- class, struct, record, and record struct with a primary constructor;
- union;
- extension block, plain and generic;
- lambda with a return type.

Each of these is nested inside a lambda inside a field initializer, and inside an argument. A modifier in front of `(` is the modifier row's, not this row's: `static (int x) => x` and `async (int x) => x` are its other side.

For FMT-UNSUP-024's parameter types, cover every parameter list kind:

- method, constructor, indexer, delegate, local function, operator;
- anonymous method; lambda as an argument and as a field initializer;
- record primary constructor, union, extension block;
- and as a nesting cell, a lambda with typed parameters nested three levels deep.

**Precedence cells, each with its expected reason.** Each comes from the general sentences:

- `Func<int, int> g = int /* c */ (int x) => x;` as a local gives FMT-UNSUP-017's `(` reason, because FMT-UNSUP-004 excepts values.
- A directive in that gap inside a field with two declarators gives FMT-UNSUP-010's reason.
- `void M(Dictionary<int // c⏎, int> a)` gives FMT-UNSUP-009's reason.
- `void M(System. /* c */ String a)` and `void M(int /* c */ [] a)` give FMT-UNSUP-017's separator and rank reasons.
- `void M(delegate*<ref /* c */ int, void> p)` gives FMT-UNSUP-017's modifier reason.
- `int System. /* c */ IDisposable.Dispose()`-style separators inside an explicit interface specifier's name give FMT-UNSUP-017's reason. `int IComparer<string /* c */>.Compare(...)` gives FMT-UNSUP-024's.
- A `#region` pair in a parameter type or in front of a primary constructor's `(` gives the new place's reason, not FMT-UNSUP-023's.

**FC-038.** I looked for a phase that writes a comment into the `(` gap and found none:

- I merged `param:` lists with a comment between them: `Func<int, int> f = [param: A] /* c1 */ [param: B] (int a) => a;` in `/tmp/sk05/p38`. The merge is refused, the comment stays between the lists, and the second pass changes nothing (`Formatted 0 of 1`).
- The lambda case of `[A] /* c2 */ [B] (int x) => x` becomes `[A] /* c2 */⏎[B]⏎(int x) => x`. That is outside every declared place, and the output is stable.

**FC-041.** Cover a node-level input that holds only the parameter list, for the `(` row. RH5107's `FixIsOfferedForACommentBehindTheClosingParenthesisOrInFrontOfTheOpeningParenthesis` and RH5109's `VerifyCommentBehindTokenBeforeOpeningParenthesisIsOfferedACodeFix` pin it and stay as they are. Also cover an input that holds only the type, for FMT-UNSUP-024; I found no existing test for that.

**FC-046.** Add two cells to the cost matrix of 03-skeptic.md:

- lambdas with typed parameters nested deeply, each in the body of the one before;
- a long parameter list whose types are deeply generic.

FMT-UNSUP-024 now has to visit every lambda wherever it stands. A walk of each lambda's subtree from each lambda is quadratic.

**FC-042.** No guard other than the refusal at `LineBreakListRewriter.cs:108` serves only the new places:

- `LambdaReturnTypeSpacingRule` decides token pairs and holds no comment branch;
- the guards in `AttributeTargetFormattingRewriter` and `ListElementInteriorJoinRewriter` serve places that are not declared.

The doc comments of `CollapseOwnedOpenParenToDeclarationLine` and `CollapseOpenParenToDeclarationLine` fall under FC-031 (04-spec-author.md says so).

**Existing tests whose inputs hold an amended place.** I scanned every string literal under `tests/` (`/tmp/sk05/litall2.txt`). Snippets the tests wrap at run time were parsed inside a class or a method. Snippets built by concatenation are not covered, so the full test run may show more. Under coverage-first, these tests are updated, not duplicated.

Formatter output flips to "refused", or "supported" becomes refused:

- **`LambdaReturnTypeJoinTests`:**
  - `SpecExampleCommentInTheGapKeepsTheLineBreakAndLambdaWithoutReturnTypeIsUnchanged`
  - `DelimitedCommentInTheGapKeepsTheLineBreak`
  - `CommentLineInTheGapKeepsTheLineBreaks`
  - `DirectiveInTheGapKeepsTheLineBreaks`
  - `DisabledTextInTheGapKeepsTheLineBreaks`
- `LambdaReturnTypeSpacingTests.CommentBehindTheReturnTypeKeepsItsPlace`
- **`SameLineGapRulePhaseTests`:**
  - `DocumentationCommentInFrontOfTheLambdaParameterListKeepsItsPlace`
  - `DocumentationCommentInFrontOfTheCallingConventionKeepsItsPlace` (inside a parameter's type)
- `CommentJoinTests.ParameterListOpenerIsNotCollapsedIntoTrailingComment`
- `LineBreakRewriterTests.PreservesProtectedSourceDerivedParameterListOpeningGaps` (primary constructors, with a comment and with a directive)
- **`UnionDeclarationLayoutTests`:**
  - `BlockCommentBetweenUnionNameAndCaseTypeListStays`
  - `EndOfLineCommentBetweenUnionNameAndCaseTypeListKeepsItsLineBreak`
- `RH5105OpeningParenthesisMustBeOnDeclarationLineFormatterTests.VerifyFormatterGenericMethodCommentInGapIsStable`
- **`UnsupportedAttachedPartCommentTests`:**
  - `CommentInFrontOfATokenThatStartsNoSuchPartIsSupported`, rows "Parameter list of an anonymous method" and "Parameter list of a local function";
  - `CommentInFrontOfAMemberTokenThatStartsNoSuchPartIsSupported`, rows "Method parameter list" and "Indexer parameter list". The indexer row is a batch-1 place that 03-skeptic.md missed;
  - `SpecExampleCommentsOutsideTheGapsAreSupported` (the FMT-UNSUP-014 example whose `c10` the amendment removed).
- `ContinuationLineIndentationTests.FirstElementACommentKeepsBelowTheOpeningBracketOfOtherAngleBracketListsIsAContinuationLine` (parameter type)
- `NestedListInParameterAlignmentTests.WrappedUnmanagedCallingConventionListIsAlignedWithTheFirstConvention` (parameter type)
- `FunctionPointerCallingConventionSpacingTests.CommentBehindTheAsteriskKeepsItsPlace` (parameter type)
- `DeclarationHeadKeywordJoinTests.BlockCommentOnItsOwnLineBehindTheDelegateKeywordKeepsTheLineBreaks`. This is a batch-1 place that 03-skeptic.md's list missed.

The calling-convention and spacing tests (FMT-INDENT-012, FMT-SPACE-027, FMT-SPACE-014) can move their comment into a type that is still supported, such as a cast (`(delegate* unmanaged[Cdecl, // c⏎Stdcall]<void>)p`) or a `typeof`, so that their requirement's comment case keeps a vehicle.

These are already refused, and the reason stays FMT-UNSUP-017's:

- `ParameterContinuationLineAlignmentTests.LineCommentInsideAQualifiedParameterTypeIsUnsupported`
- `MultiLineCommentGapSpacingTests.MultiLineCommentBehindTheDotOfAQualifiedParameterTypeIsUnsupported`
- the parameter rows of `UnsupportedJoinedGapCommentTests.EveryRowOfTheTableIsUnsupportedInDeclarations`

These are unaffected:

- RH3004: the fix is withheld by its own guard (line 59), and it formats the lambda it builds.
- RH3106, RH5105, and RH6015: their fixes do not call the formatter.
- RH5107 and RH5109: the input is the list.
- RH5020, RH5033, RH5035, and RH7302: analyzer tests only.

**Candidate inputs no existing test pins** ("none found"):

- the `(` row for these owners:
  - finalizer, operator, conversion operator, delegate;
  - struct, record struct, and interface primary constructors;
  - extension block, plain and generic;
- FMT-UNSUP-024 for:
  - a parameter type of a constructor, a delegate, an indexer, an anonymous method, a lambda, a record primary constructor, a union, and an extension block;
  - a lambda's return type, and a conversion operator's type;
  - the explicit interface name of a property, an indexer, an event, and an operator;
- the precedence cells above;
- the FC-046 cells.

## Surfaces

| Surface | Must change / must stay / not involved |
|---|---|
| `PrecheckPhase` (FMT-UNSUP-017 `(` row, FMT-UNSUP-024 additions) | Must change |
| `LineBreakListRewriter.CollapseOwnedOpenParenToDeclarationLine` refusal (line 108) | Must change: it goes (FC-042). Its doc comment follows (FC-031) |
| `LineBreakListRewriter.CollapseOpenParenToDeclarationLine` refusal | Must stay (parameter-list-only input) |
| `AttributeTargetFormattingRewriter`, `LambdaReturnTypeSpacingRule`, `ListElementInteriorJoinRewriter` | Must stay |
| Code fixes | No code change. Formatter-based fixes on a node holding a new place are withheld (SHARED-FIX-010); RH5107 and RH5109 keep theirs for a comment in front of `(` |
| Analyzers, rule pages, CLI code | Not involved |
| Tests | Must change (list above) |

## Refuse option

The refuse option is to keep formatting the new places. The maintainer rejected it for every place in batch 2 (2B, 3B, 4B).

The policy's "a shape that deletes nothing is not declared" applies to FMT-UNSUP-024's additions, which delete nothing. The maintainer chose them anyway, so I do not reopen them.

It applies with more force to the one member of the `(` row that no answer names and that deletes nothing: the gap behind a lambda's attribute list. That member is *Output questions* 1.

The cost of the requested change is a few precheck arms plus the walk FMT-UNSUP-024 already needs, and one refusal deleted. That is well under 100 lines.

Simpler options: _None._

## Output questions

**1 · Formatter, CLI — a comment between a lambda's attribute list and its parameter list (shape)**

Lead decision 9 declares this gap from answer 4B's pattern. The *Why* that FMT-UNSUP-017 and the change doc (section 5) give for it is that "a comment in it keeps the parameter list off the attribute list's line". That is not so. The line-break phase puts a lambda's attribute list on its own line with or without a comment (FMT-BREAK-027): `[A] (int x) => x` becomes `[A]⏎(int x) => x`. A comment there only ends the attribute list's line, as it does behind a declaration's attribute list.

The only exceptions are `param:` and `typevar:` lists, which FMT-BREAK-027 keeps on the lambda's line. There a `// c` keeps the line break, and a `/* c */` on one line stays as written (`/tmp/sk05/pa`).

The same comment in front of a lambda's return type or modifier, and in front of a method's return type, is laid out the same way and reported by the same rule (RH5033). No answer and no pattern reaches those cases. Decision 9 therefore refuses one of four identical layouts. The maintainer never saw this boundary (*Both sides of a boundary*).

Input (`/tmp/sk05/oq/A.cs`; `scripts/compile-fixture.sh` compiles it):
```csharp
using System;

class A : Attribute;

class C
{
    void M()
    {
        Func<int, int> f = [A] /* c */ (int x) => x;
        Func<int, int> g = [A] /* c */ int (int x) => x;
        Func<int, int> h = [A] /* c */ static (int x) => x;
        Func<int, int> i = [A] (int x) => x;
    }

    [A] /* c */ void N()
    {
    }
}
```

Before (`main`; `scripts/format.sh`, and a second run changes nothing):
```csharp
using System;

class A : Attribute;

class C
{
    void M()
    {
        Func<int, int> f = [A] /* c */
            (int x) => x;
        Func<int, int> g = [A] /* c */
            int (int x) => x;
        Func<int, int> h = [A] /* c */
            static (int x) => x;
        Func<int, int> i = [A]
            (int x) => x;
    }

    [A] /* c */
    void N()
    {
    }
}
```

Diagnostics, from `scripts/apply-fix.sh --diagnostics-only` under LF and CRLF alike:
- RH5033 reports (9,32), (10,32), (11,32), and (15,9).
- RH5035 reports only (9,32).

After, A (recommended): formatted as in *Before*, all four alike. Not declared.

After, B (as drafted): the input unchanged.
- The CLI reports `error: <path>(9,32): unsupported syntax: a comment or directive in front of the ( of a parameter list. The file was left unchanged.`
- Without line 9, the file is formatted as in *Before*.
- Code fixes that format such a lambda, or the member around it, are no longer offered there.
- Declared in this change.

After, C: the input unchanged.
- The CLI reports `error: <path>(9,32): unsupported syntax: a comment or directive behind the attribute list of a lambda. The file was left unchanged.` The same reason applies to lines 10 and 11, while line 15 stays formatted.
- Code fixes that format such a lambda, or the member around it, are no longer offered there.
- Declared in this change.

Why A: the formatter itself puts the code behind a lambda's attribute list on a new line, so the comment changes nothing about the layout. The lambda then reads like a method with a comment behind its attribute list, which stays supported.

Special cases B or C would delete: none.

If A is chosen, the spec author removes "the `]` of a lambda's attribute list" from FMT-UNSUP-017's row, from its *Why*, and from the change doc's *What*, section 5, and *Decisions*. The case moves to the row's other side.

## Internal choices

These are spec wording defects for the spec author. None changes visible output.

1. **FMT-UNSUP-017's intro and the change doc's *What*** say the whole `(` row is "the gap … which FMT-BREAK-011 and FMT-BREAK-045 join". The `]` of a lambda's attribute list is in the row, and no join owns that gap; FMT-BREAK-027 breaks it. Under answer A of question 1 this goes away. Under B or C, the sentence has to except that gap.
2. **FMT-UNSUP-017's *Why*** says "a comment in it keeps the parameter list off the attribute list's line". That holds only for `param:` and `typevar:` lists. The change doc's section 5 *Before* ("a line break is inserted behind the comment") is true but omits that the same line break is inserted without the comment. Repair both under B or C. Under A they go.
3. **FMT-BREAK-011's new sentence** ends "so the join of the opening parenthesis or bracket never meets one". An input that holds the parameter list without the owner token (RH5107, RH5109; FMT-UNSUP-003) is not refused, and there the join still meets the comment and refuses it. That is the refusal *Checked and kept* keeps. Recommendation: "never meets one where the input holds the declaration", as FMT-UNSUP-017's *Why* already words it.
4. **Change doc header.** *Affected requirements* lists FMT-BREAK-011 twice, as "changed" and as "clarified". Merge the two entries.

## Issue goals

The issue is `agent-filed`. This pass adds nothing to 03-skeptic.md: the amendment follows answers 2B, 3B, and 4B, and none of its goals needs dropping.

## Architecture findings

_None._

## Follow-up candidates

_None new._ The two candidates in 00-lead.md stand.

If question 1 is answered A, nothing follows from it. The line break behind a lambda's attribute list is the formatter's own layout (FMT-BREAK-027), not a defect.
