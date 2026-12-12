Role: skeptic
Commit: af44e46
Verdict: output question

The spec draft holds as written once three spec defects are repaired (see *Internal choices*). One boundary of the declared places is not decided and goes to batch 2 with the spec author's questions (see *Output questions*). My prompt carried no intended fix, suspected cause, or hoped-for verdict. All measurements ran on the branch at af44e46, whose production code is `main` dc12bb4. Fixtures are under `/tmp/sk2122/`, scans under `/tmp/skscan/`, and corpora under `/tmp/skcorpus/`, all outside the repository.

## Premise

The issue is real, and callers reach it.

- **CLI and whole-document formatting.** `scripts/format.sh /tmp/sk2122/issue` on the issue's input printed `Formatted: …/A.cs` and wrote:
  ```csharp
  class C
  {
      public int // c
          Q { get; set; } = 5;
  }
  ```
  The shape is formatted today and not refused, so the requested change has not happened yet.
- **Code fixes.** Every formatter-based fix whose formatted node holds one of the places reaches it. The spec author measured RH5111, RH5419, RH3202, RH5110, RH7101, and RH2001 as offered on `main` (02-spec-author.md).
- **Escalation 10 is answered.** The maintainer chose to declare in the run of thoenissen/Reihitsu#1830, then answered batch 1 with 1A, 2A, 3B, and 4B (00-lead.md). I do not reopen any of it.

**How often people write it** (`sdd/policy.md`, *Special cases do not grow the source*, last bullet). I ran a Roslyn scan (`/tmp/skscan/scan.cs`) over real code for the four places: between a type and its name, behind a head keyword, between `this` and `[`, and inside a declaration's type. It checks the 13 declaration kinds of `JoinedGapUtilities.GetDeclarationOfTypeEndingWith` plus the `var` pattern.

| Corpus | Files | Hits |
|---|---|---|
| This repository's `src/` and `tests/` code (string literals excluded) | 2,247 | 0 |
| thoenissen/Scruffy @42aefdf | 988 | 0 |
| dotnet/runtime @619842f: `System.Private.CoreLib/src/System` and `System.Text.Json/src` | 2,091 | 1 |

The one hit, `JsonDocument.Parse.cs:870`, is `private static async⏎#if NET⏎ValueTask<…>⏎#else⏎Task<…>⏎#endif⏎ReadToEndAsync(`. FMT-UNSUP-017's modifier row already refuses that file (`#if NET` stands behind `async`).

The change therefore refuses no file in these corpora that is formatted today. The input class is rare, and the self-hosting scan cannot be broken by this repository's own code.

## Mechanism and candidates

_N/A._ This is a behavior change, not a bug.

The dispatch that decides the places is:

- **Type to name.** `JoinedGapUtilities.GetDeclarationOfTypeEndingWith` covers:
  - `VariableDeclarationSyntax`;
  - `BasePropertyDeclarationSyntax` (property, indexer, event with accessors);
  - `MethodDeclarationSyntax`, `LocalFunctionStatementSyntax`, `DelegateDeclarationSyntax`, `OperatorDeclarationSyntax`;
  - `ForEachStatementSyntax`, `CatchDeclarationSyntax` with a name;
  - `DeclarationExpressionSyntax`, `DeclarationPatternSyntax`;
  - `FromClauseSyntax`, `JoinClauseSyntax`.

  `GetKeywordGapBehind` adds `(VarKeyword, VarPatternSyntax)`. This matches the spec rows of FMT-UNSUP-017 and FMT-UNSUP-024 one to one. A `ref` return type resolves through the span-end walk: `RefTypeSyntax` is the method's `ReturnType`.
- **Head keyword.** The four `DeclarationHeadKeyword` arms of `GetKeywordGapBehind`. They match the row.
- **`this` to `[`.** No `JoinedGap` exists for it today. The join is `LineBreakListRewriter.CollapseOwnedOpenParenToDeclarationLine`, which serves every parameter-list owner.

`GetGap` has three readers besides the precheck:

- `ContinuationJoinRewriter.IsJoinedGap`;
- `ListElementInteriorJoinRewriter` line 182, which treats every gap other than `None` or `ParameterModifier` as not its own;
- `GenericConstraintLineBreakRewriter` line 150.

## Breaking inputs

**Failure classes that reach the change.**

- **FC-005, FC-019, FC-020, FC-021.** Comments and directives in each of the four places; see the *Trivia in a gap* matrix below.
- **FC-003, both sides.**
  - On one line and on a line of its own.
  - A declaration's type next to a parameter's type, a tuple element in a parameter, and a type inside an expression.
  - A catch declaration with a name next to one without (`catch (Exception /* c */)` stays supported).
  - The leading trivia of the type's first token is outside FMT-UNSUP-024.
- **FC-016, FC-027.** Every declaration kind and every scope around it; see the *Parents* matrix below.
- **FC-038.** No phase produces a declared place. I traced it with `/tmp/sk2122/prod` (fixture below):
  - `DocumentationCommentFormattingPhase` moves a `/** */` that stands behind an attribute list in front of the type's first token: `[Obsolete] /** d1 */ int P1` became `[Obsolete]⏎/** d1 */ int P1`. That is outside FMT-UNSUP-024, which excepts the type's first token's leading trivia, and outside the type–name gap.
  - The same holds for a local function: `[Obsolete] /** d9 */ int Local()`.

  If the precheck counted that leading trivia, the formatter would refuse its own output on the second pass. This is the FC-038 cell to pin.

  Fixture `/tmp/sk2122/prod/A.cs`, after removing the lines other shapes refuse:
  ```csharp
  using System;
  using System.Collections.Generic;

  class C
  {
      [Obsolete] /** d1 */ int P1 { get; set; }

      [Obsolete] /// d2
      int P2 { get; set; }

      void M3()
      {
          [Obsolete] /** d9 */ int Local() => 1;
      }
  }
  ```
- **FC-039.** A declaration nested in a value or a lambda body, a declaration pattern in a switch arm, and a type nested in a declaration's type (`List<List<int /* c */>> P`).
- **FC-040.** `///` and `/** */` in each place, with documentation mode parsed and not parsed.
- **FC-041.** A node-level input that holds only the type, only the name, or only the parameter list must not be refused. Examples: a fix that formats a type argument list, or an indexer's parameter list without `this`.
- **FC-042.** Guards and text that serve only the declared places and must go:
  - the `DeclarationTypeName`/`DeclarationHeadKeyword` arm of `ContinuationJoinRewriter.IsJoinedGap`;
  - the doc comments that call these gaps "not refused": `JoinedGap.DeclarationTypeName` and `JoinedGap.DeclarationHeadKeyword` (JoinedGap.cs lines 160–172), the `JoinedGapUtilities` class summary, and `ContinuationJoinRewriter.IsJoinedGap`'s summary.

  Those doc comments are FC-031 as well.
- **FC-043.** A fix must ask about the node it formats:
  - RH2001 asks about the field it builds;
  - RH7101 asks about the type it formats;
  - `GetOnlyMemberExpressionBodyCodeFixProviderBase` asks about `convertedMember`;
  - `ExpressionBodyToBlockCodeFixProviderBase` asks about `GetFormattingInput(node)`, which for RH3208 is the label context.
- **FC-046.** FMT-UNSUP-024 adds a walk on the code-fix path; see the *Cost* matrix below.
- **FC-017.** Assert the reason and the location, not only "refused". The reasons meet those of FMT-UNSUP-004, 009, 010, 017, and 023.
- **FC-033.** LF and CRLF for each fix that is now withheld.

**Matrix "Trivia in a gap"**, for each of the four places: type to name, behind a head keyword, `this` to `[`, and between two tokens of a declaration's type.

- Trivia: none; `/* */`; `/** */`; an `#if`/`#endif` pair; an `#if false` pair with disabled text; `#pragma`.
- Line: on one line; on a line of its own; an end-of-line `//`.
- Cell "none": the join still happens. A bare gap is joined; the existing join tests pin this and stay green.

**Matrix "Parents of the handled node"**, for the type–name row and for FMT-UNSUP-024.

- Parent:
  - property, indexer, event with accessors, event field;
  - method, local function, delegate, operator, conversion operator (keyword row only);
  - local, field with one declarator, field with several declarators (FMT-UNSUP-010 wins for directives);
  - `for`, `using`, and `fixed` declarations;
  - `foreach`;
  - `catch` with a name and without one;
  - `out` declaration, deconstruction `var (a, b)`, tuple of declarations `(int a, int b) = t`;
  - declaration pattern in `is`, in a switch arm, and in a positional subpattern;
  - `var` pattern with an identifier and with a parenthesized designation;
  - typed `from` and `join`.
- Nesting: top level, and inside a lambda in an initializer value.
- Form: one line, and several lines.

**Matrix "Cost on the analyzer path"**, for FMT-UNSUP-024's check through `FindUnsupportedSyntax`. One cell nests type arguments deeply in a property type (`List<List<…<int>…>> P`), and one uses a long tuple return type. Each must finish in time that grows linearly.

**Precedence cells, each with its reason.** Settle every cell against the spec once the defects under *Internal choices* are repaired.

- `int /* c */ x = 1;` gives FMT-UNSUP-004's reason.
- A directive between the type and the name of a local or a single-declarator field gives FMT-UNSUP-017's new reason.
- The same in a field with several declarators gives FMT-UNSUP-010's reason.
- `delegate*<ref // keep⏎int, void> Pointer => null;` gives FMT-UNSUP-017's modifier reason. Pinned by `ParameterContinuationLineAlignmentTests.LineCommentBehindAFunctionPointerParameterModifierIsUnsupported`.
- `(int a // c⏎, int b) M()` gives FMT-UNSUP-009's reason.
- `System. /* c */ String P` and `int /* c */ [] P` give FMT-UNSUP-017's reasons.
- A `#region` between the type and the name, or inside the type: measured today as `a region directive inside a member`, at (4,1) and (6,1) for the fixtures under *Internal choices*. The spec is contradictory here; see *Internal choices*.

**Existing tests whose inputs hold a newly declared place.** I scanned every C# string literal in `tests/` (`/tmp/skscan/tscan.cs`, 120 test methods) and left out comments inside a variable declaration, which FMT-UNSUP-004 already refuses. Under coverage-first, these tests are updated, not duplicated. They already pin most matrix cells.

Expected values flip because the input is now refused or the fix is now withheld:

- **`DeclarationTypeNameJoinTests`:**
  - `SpecExampleCommentInTheGapKeepsTheLineBreak`
  - `BareGapIsJoinedNextToAGapWithACommentThatKeepsItsLineBreak`
  - `BlockCommentOnTheLineOfTheTypeKeepsTheLineBreak`
  - `BlockCommentOnItsOwnLineKeepsTheLineBreaks`
  - `DelimitedDocumentationCommentOnItsOwnLineKeepsTheLineBreaks`
  - `SingleLineDocumentationCommentOnItsOwnLineKeepsTheLineBreaks`
  - `ConditionalGroupKeepsTheLineBreaks`
  - `ConditionalGroupWithDisabledTextKeepsTheLineBreaks`
  - `PragmaDirectiveKeepsTheLineBreaks`
  - `PragmaDirectiveBehindTheTypeOfALocalKeepsTheLineBreaks`
  - `ConditionalGroupBehindTheTypeOfAFieldWithOneDeclaratorKeepsTheLineBreaks`
  - `CommentsInTheGapOfEveryOtherDeclarationKindKeepTheLineBreak` (catch, declaration pattern, delegate, indexer, operator)
- **`DeclarationHeadKeywordJoinTests`:**
  - `BareKeywordGapIsJoinedNextToAKeywordGapWithACommentThatKeepsItsLineBreak`
  - `ConditionalGroupBehindTheImplicitKeywordKeepsTheLineBreaks`
  - `PragmaDirectiveBehindTheEventKeywordOfAnEventWithAccessorsKeepsTheLineBreaks`
  - `ConditionalGroupWithDisabledTextBehindTheOperatorKeywordKeepsTheLineBreaks`
  - `DelimitedDocumentationCommentBehindTheDelegateKeywordKeepsTheLineBreak`
  - `BlockCommentBehindTheEventKeywordOfAnEventFieldIsRefused` (reason stays FMT-UNSUP-004's)
- **`IndexerParameterListJoinTests`:**
  - `SpecificationExampleSpanningParameterCommentAndDirectiveKeepTheListWhileOtherWrapsDoNot`
  - `LineCommentInFrontOfTheOpeningBracketDoesNotKeepTheListSplit`
  - `DirectiveAndDisabledTextInFrontOfTheOpeningBracketDoNotKeepTheListSplit`
- **`WrappedDeclarationAccessorListLayoutTests`.** 23 methods, every one whose input carries a comment, directive, or disabled text between the type and the name, inside the type, or in front of an indexer's `[`. Examples are `SpecificationExampleOfDeclarationsThatStayOverSeveralLines`, `ListBehindACommentInsideATypeArgumentListStaysOnTheNameLine`, `ListBehindACommentInsideATupleTypeStaysOnTheNameLine`, `ListOfAnIndexerBehindACommentInFrontOfTheOpeningBracketStaysOnTheParameterListLine`, and `FormatNodeJoinsTheExpandedListOfAPropertyBehindAnEndOfLineComment`.
- **`JoinedDeclarationInsideWrappedConstructTests`:**
  - `CommentBehindTheTypeOfADeclarationInsideACollectionExpressionKeepsTheLineBreakAndWrapsTheCollectionExpression`
  - `DirectiveBehindTheTypeOfADeclarationInsideACollectionExpressionKeepsTheLineBreakAndWrapsTheCollectionExpression`
- **`ListElementInteriorJoinTests.InteriorWrapHeldByConditionalDirectivesIsAlignedInsteadOfJoined`** (declaration expression).
- **`ContinuationLineIndentationTests`:**
  - `FirstDeclaratorBehindEndifDirectlyBehindTheTypeIsIndentedOneLevel`
  - `SpecExampleLinesACommentKeepsInsideABaseListOrATypeArgumentListAreContinuationLines`
- **`ListAndHeaderAlignmentTests`:** `AttributeListsAndTypeArgumentListsAlignToTheirFirstElement`, `WrappedFunctionPointerParameterListAlignsToItsFirstParameter`.
- **`ArgumentContinuationLineAlignmentTests.TypeArgumentInteriorLineHeldByLineCommentIsAlignedWithTheTypeArgument`.**
- **`StrandedDocumentationLineStartTests.ClosingAngleBracketBehindStrayDocumentationCommentIsAlignedAsBehindSingleLineComment`.**
- **`AutoPropertyTrailingCommentTests.RefusedJoinSignatureWithTrailingCommentKeepsTheListOnTheNameLine`.**
- **`WrappedAngleBracketListTests.SingleArgumentWithUnjoinableNestedGenericRefusesJoin`.**
- **`HorizontalSpacingTests`:** `BlockCommentBeforeGenericBracketOnSameLineIsGluedToBracket`, `BlockCommentBeforeGenericBracketOnContinuationLineKeepsGapUntouched`.
- **`PrefixKeywordSpacingTests.CommentBehindTheKeywordKeepsItsPlace`.**
- **`FirstCommentBehindOpeningTokenTests.FirstCommentBehindEveryOtherOpeningTokenGetsNoBlankLine`.**
- **`LineBreakRewriterTests.CollapsesAutoPropertyWithRefusedJoinSignatureOntoTheNameLine`.**
- **`UnsupportedVariableDeclarationTests`**, all tagged FMT-UNSUP-004 and all asserting "supported", now refused under FMT-UNSUP-017:
  - `CommentInAForeachVariableIsSupported`
  - `CommentInAnOutVariableIsSupported`
  - `CommentInACatchDeclarationIsSupported`
  - `CommentInADeclarationPatternIsSupported`

  FMT-UNSUP-004's spec text does not state this other side, so no spec change is needed. The tests' point — these places are not FMT-UNSUP-004's — now becomes "FMT-UNSUP-017's reason, not FMT-UNSUP-004's".
- **`RH5111AssignmentsMustHaveProperLineBreaksAnalyzerTests`:** `VerifyCodeFixPutsTheAccessorListOfAPropertyBehindAnEndOfLineCommentOnTheNameLine`, `VerifyEachCodeFixPutsTheAccessorListsOfPropertiesBehindEndOfLineCommentsOnTheirNameLines`.
- **`RH5111AssignmentsMustHaveProperLineBreaksFixGuardTests`** (RH5111-005; a `#pragma` or excluded code between a type and its name now withholds the fix):
  - `VerifyPragmaBetweenTypeAndNameOfALocalDeclarationDoesNotWithholdTheFix`
  - `VerifyPragmaBetweenTypeAndNameOfAFieldDeclarationDoesNotWithholdTheFix`
  - `VerifyExcludedCodeInFrontOfTheDeclaratorDoesNotWithholdTheFix`
  - `VerifyPragmaInFrontOfTheDeclaratorOfAForStatementDoesNotWithholdTheFix`
  - `VerifyPragmaInFrontOfTheDeclaratorOfAUsingStatementDoesNotWithholdTheFix`
- **`RH5408SimpleAutoPropertiesShouldBeSingleLinedFormatterTests.VerifyFormatterPutsTheListBehindAWrappedSignatureOnTheNameLineWithoutDiagnostic`.**
- **`RH5110GenericTypeConstraintsShouldBeOnTheirOwnLineAnalyzerTests.VerifySpecificationExampleOfCommentsThatDoNotStopTheReportIsFixed`** (the RH5110-006 example the spec author re-vehicled).
- **`RH5419ExpressionStyleGetOnlyIndexersShouldBeSingleLinedAnalyzerTests`:**
  - `VerifyFixPutsIndexersOnOneLine`
  - `VerifySpecificationExampleOfBlockCommentsThatDoNotWithholdTheFix`
  - `VerifySpecificationExampleOfWithheldFixes`
  - the `VerifyFixIsWithheldFor…` methods for `this`/`[` and type/`this`, which stay withheld but now through the precheck.

Unaffected, because the rule has no formatter-based fix or reports only:

- RH3103, RH6005, RH6011, RH6012, RH7105, and RH5020 fixes;
- RH5035, RH5046, and RH8303 analyzer tests;
- `RH6005…FormatterTests.VerifyFormatterOutputWithStrayDocumentationCommentBehindOperatorKeywordIsNotReported`. Its formatter output flips to "refused", but its point is that RH6005 does not report; check it.

Already refused for another shape, and staying refused:

- the RH2001 `VerifyNoFixIsOffered…` tests;
- `RH5404…VerifyNoFixIsOfferedForACommentBehindTheDotOfAQualifiedName`;
- `FieldDeclarationSplitTests.DirectiveBeforeFirstDeclaratorIsUnsupported` and `DisabledTextBeforeFirstDeclaratorIsUnsupported` (FMT-UNSUP-010).

**Candidate inputs no existing test pins** ("none found"):

- the four places through the CLI, with each reason and location (the change doc's examples);
- `var` pattern with an identifier and with a parenthesized designation;
- typed `join`, a `fixed` declaration, a deconstruction `var (a, b)`, and a tuple of declarations;
- FMT-UNSUP-024 on a `ref` return type (`ref /* c */ int M()`), a nullable, a pointer, a function-pointer type, and an omitted array size (`int[/* c */] P`);
- the other side of `catch` without a name;
- the FC-038 doc-comment cell above;
- the FC-046 cells.

## Surfaces

| Surface | Must change / must stay / not involved |
|---|---|
| `PrecheckPhase` (FMT-UNSUP-017 rows, FMT-UNSUP-024) | Must change |
| `ContinuationJoinRewriter.IsJoinedGap`, `DeclarationTypeName`/`DeclarationHeadKeyword` arm | Must change: the guard goes (FC-042). The `StatementSemicolon` arm keeps it |
| `JoinedGap`, `JoinedGapUtilities` doc comments | Must change (FC-031, FC-042) |
| `JoinedGapUtilities.GetGap` and its other readers (`ListElementInteriorJoinRewriter` line 182, `GenericConstraintLineBreakRewriter` line 150) | Must stay in behavior. The amended `formatter-architecture.md` row now says the eleventh shape's gaps, `this`/`[` included, are stated once in `GetGap`. `this`/`[` is joined by `LineBreakListRewriter`, not `ContinuationJoinRewriter`. The auditor checks that statement against the code |
| `LineBreakListRewriter.CollapseOwnedOpenParenToDeclarationLine` / `CollapseOpenParenToDeclarationLine` | Must stay (other parameter lists) |
| `ListElementInteriorJoinRewriter`, FMT-INDENT-015/034 layout, `AccessorListLayout` | Must stay |
| `DeclaredNameSpacingRule` | Must stay |
| `DocumentationCommentFormattingPhase` | Must stay. It is an FC-038 boundary, traced above |
| `Reihitsu.Core` (`SyntaxTriviaUtilities.WouldJoinAcrossUnjoinableTrivia`) | Must stay (many readers) |
| Code fixes (RH5111, RH5419, RH3202, RH3208, RH5110, RH5408, RH7101, RH2001, get-only expression-body fixes, …) | No code change expected. Withheld through SHARED-FIX-010. Their existing tests flip (above) |
| Analyzers | Not involved |
| CLI | Not involved in code. The message comes from the reasons |
| Rule pages | Not involved (`general-notes.md` covers a diagnostic without a fix) |
| Fix All | Not involved beyond the withheld fixes |
| Tests | Must change (above) |

## Refuse option

- **For the issue as a whole.** The refuse option is to keep formatting these places, which is today's behavior. The maintainer rejected it (escalation 10 answered, then 1A, 2A, 3B, 4B), so it is not open.
- **A narrower option.** Declare only the type–name gap and the keyword gap, the two that delete the `ContinuationJoinRewriter` guard. FMT-UNSUP-024 and the `this`/`[` row delete nothing, and the policy says "A shape that deletes nothing is not declared". I confirmed both:
  - the `this`/`[` refusal is the shared one in `CollapseOwnedOpenParenToDeclarationLine`;
  - FMT-UNSUP-024's guards serve type-argument and tuple lists everywhere.

  The maintainer chose 3B after being told no special case was found, and the change doc records that under *Decisions* and *Why*. The narrower option therefore conflicts with an answer. I do not recommend re-asking it.
- **Cost of the requested change.**
  - Production: the precheck gains reasons and arms for the three rows, plus one walk over each declaration's type tokens for FMT-UNSUP-024, which can be a partial file of `PrecheckPhase`, not a new type.
  - The guard arm in `ContinuationJoinRewriter` goes.
  - Doc comments change.
  - Well under 100 lines, so escalation 9 does not apply.
- **No commonly written code refused.** The corpus scan above found none.
- **Other simpler options.** _None._ No `Reihitsu.Core` helper decides "inside a declaration's type". `JoinedGapUtilities.GetDeclarationOfTypeEndingWith` already decides "a declaration's type" for the type–name row.

## Output questions

**1 · Formatter, CLI — a comment inside the explicit interface name of a member (the neighbour of "inside a declaration's type")**

The spec author's batch-2 question 2 draws the line for FMT-UNSUP-024 at "the type of a declaration". The explicit interface name in front of a member's name is part of the same declaration head but is not its type. Neither the draft nor that question shows it. Under *Both sides of a boundary*, it belongs in the same batch, next to that question.

Input:
```csharp
using System.Collections.Generic;

class C : IComparer<string>
{
    int IComparer<string // c
        >.Compare(string a, string b) => 0;
}
```

Before (`main`):
```csharp
using System.Collections.Generic;

class C : IComparer<string>
{
    int IComparer<string // c
                  >.Compare(string a, string b)
    {
        return 0;
    }
}
```

After, A (recommended): formatted as today (output as in *Before*). Not declared.

After, B: the input unchanged, and the CLI reports `Error: <path>(5,26): unsupported syntax: a comment or directive inside a declaration's type. The file was left unchanged.` Code fixes that format such a member, such as RH3202 here, are no longer offered there. Declared in this change, together with the inside of a declaration's type.

Why A: the explicit interface name belongs to the member's name, not its type. Refusing it would delete nothing, as with the type's inside.

Special cases B would delete: none.

Measured with `scripts/format.sh /tmp/sk2122/oq1`, which formatted the file, and a second run, which changed nothing. `scripts/compile-fixture.sh` compiles it.

## Internal choices

The three spec defects below are for the spec author to repair. None of them puts an output in question: an unchanged requirement or the draft's own general rule decides each one.

1. **FMT-UNSUP-024 contradicts FMT-UNSUP-023 on a `#region` inside a declaration's type.**
   - FMT-UNSUP-023 (unchanged) says it "is listed after every other", so another shape's reason wins.
   - The draft FMT-UNSUP-024 says that wherever another requirement refuses the same trivia, "the reason and the location are then the other requirement's".
   - Each therefore yields to the other.

   Today, `/tmp/sk2122/reg` is refused with `Error: …(6,1): unsupported syntax: a region directive inside a member.`:
   ```csharp
   using System.Collections.Generic;

   class C
   {
       public List<
   #region Element
           int
   #endregion
           > P { get; set; }
   }
   ```
   Recommendation: the unchanged FMT-UNSUP-023 decides, so FMT-UNSUP-024's reason applies and FMT-UNSUP-024's precedence sentence excepts FMT-UNSUP-023. The alternative is amending FMT-UNSUP-023, a requirement this change does not otherwise touch.

   The same rule changes the reason for `/tmp/sk2122/reg` and `/tmp/sk2122/reg2`. `reg2` is `public int⏎#region Name⏎#endregion⏎P { get; set; }`, measured today as `Error: …(4,1): unsupported syntax: a region directive inside a member.`; after the change it becomes FMT-UNSUP-017's type–name reason. This is a visible change to the reason of files already refused, and the change doc's *Visible output changes* should list it. An unchanged requirement decides it, so it is not in question.
2. **FMT-UNSUP-024's precedence list omits a meeting.** Its "They meet in …" list omits the gap behind a function-pointer parameter's modifier inside a declaration's type (`delegate*<ref // keep⏎int, void> Pointer => null;`). FMT-UNSUP-017's modifier row refuses it as well. `ParameterContinuationLineAlignmentTests.LineCommentBehindAFunctionPointerParameterModifierIsUnsupported` pins FMT-UNSUP-017's reason there. The general sentence already decides it; the list should name it or say it gives examples.
3. **FMT-UNSUP-017's precedence paragraph names only some variable declarations.** It names "a field, an event field, or a local" for the type–name meeting with FMT-UNSUP-004. FMT-UNSUP-004 also covers `for`, `using`, and `fixed` declarations, so the list should cover them or say it gives examples. The output is decided either way, because the precedence rule is general.

## Issue goals

The issue is `agent-filed`.

- **"A new FMT-UNSUP requirement".** Changed to three rows of FMT-UNSUP-017 plus FMT-UNSUP-024 (lead decision 2). This is internal and changes no visible output.
- **"Candidates to check: … the wrapped-declaration qualifier of FMT-BREAK-024".** Checked and kept. `AccessorListLayout.Apply` has no branch for a type–name comment, and the qualifier still serves `int this[int a, // a⏎int b] { get; }`, the example FMT-BREAK-024 keeps. Dropping the deletion changes no visible output.
- **"Neighbours … must be settled by the change".** Settled by 3B. The explicit interface name is one further neighbour (*Output questions*, 1).

## Architecture findings

_None._

## Follow-up candidates

- **A bare line break between a member's name and its type parameter list is not joined.** This is an ordinary-syntax gap, so it is core formatter work, not trivia (`sdd/policy.md`, *Formatter completeness*). `/tmp/sk2122/tpl` holds `T N⏎    <T>(T a) => a;`; `scripts/format.sh` keeps `T N⏎        <T>(T a)` and only converts the body. It sits next to the spec author's batch-2 question 3 (name to `(`). A search found no issue for it.
- **Off-position `/** */` comments in odd places produce blank lines.** Formatting `int P3 /** d3 */ { get; set; }` gives `int P3⏎⏎/** d3 */ {⏎get;⏎set;⏎}`, and `int M1 /** d6 */ () => 1;` gives `int M1⏎⏎        /** d6 */ ()⏎    {…}` (`/tmp/sk2122/prod`). These are outside this run's places, and the output looks wrong. This is an open question for `DocumentationCommentFormattingPhase` (FMT-DOC), which the issue manager can file with these inputs and outputs.
