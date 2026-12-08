Role: skeptic
Commit: 22fb6c68148e897cb0c1c34d3f3908231aff1791
Verdict: proceed

My prompt carried no intended fix, no suspected cause, and no hoped-for verdict, so there was nothing of that kind to ignore. The issue's own prescribed solution ("ask `IsIndentingScope`") is a proposal of an `agent-filed` issue, and I challenge it below.

## Premise

**Real as a structural fact, with no visible defect known in the cells I ran.** One cell, where a type's or enum's own brace is missing, still has to be checked by a test (see *Breaking inputs*).

- **Two owners exist.** `GetScopeBraces` in `src/Reihitsu.Analyzer.CodeFixes/Base/TargetAttributePlacementCodeFixProviderBase.cs` switches over Block, `TypeDeclarationSyntax`, `NamespaceDeclarationSyntax`, `EnumDeclarationSyntax`, `SwitchStatementSyntax`, `AccessorListSyntax`, `InitializerExpressionSyntax`, and `AnonymousObjectCreationExpressionSyntax`. `IsIndentingAncestor` in `src/Reihitsu.Core/SyntaxIndentationUtilities.cs` switches over the same eight kinds plus `SwitchSectionSyntax`, which has no braces. The two kind sets agree today.
- **The issue's account of the semicolon repair checks out.** The skip `braces is { Open.RawKind: (int)SyntaxKind.None }` came in with commit 7a838450 (thoenissen/Reihitsu#1787). Before it, a default brace token reached `IsOffItsDepthColumn`, which reads `openBrace.SyntaxTree`. That explains why the issue says "whose attribute list does not start the file": `found.Open.SpanStart (0) < attributeList.SpanStart` was false at position 0.
- **Reachability.** The caller is the attribute-placement code fixes in separate-line mode. These are RH5501, 5503, 5505, 5507, 5509, 5511, 5513, 5515, 5517, 5519, 5521, 5525, 5527, and 5530. RH5523 is in single-line mode and never reaches `HasUnusableEnclosingScope`. The path is `TryGetFixableAttributeList` → `HasUnusableEnclosingScope`, and the missing-brace arm is reached in IDE mid-edit documents. `ComputeBaseIndentLevel`, and with it `IsIndentingAncestor`, has no caller outside this fix base (`rg "ComputeBaseIndentLevel\(" src`). So the shared decision has one consumer.
- **The doc comment of `HasUnusableEnclosingScope` claims more than exists.** It says "this guard checks parity explicitly". `rg` finds no test or code that checks parity of `GetScopeBraces` against `IsIndentingAncestor`. The statement is stale (FC-031).
- **Semicolon-declared types after other code work today and are already pinned.** Command: `scripts/test.sh --project analyzer --filter "FullyQualifiedName~DeclaredWithSemicolonAfterOtherCodeIsReportedAndMoved|FullyQualifiedName~UnionAttributeListOnDeclarationLineIsReportedAndMoved|FullyQualifiedName~VerifyNoCodeFixWhenEnclosingTypeIsMissingClosingBrace|FullyQualifiedName~RH5505ClassAttributesMustFollowPlacementRulesAnalyzerTests.SpecificationExampleIsReportedAndFixed"`. Result: `Passed! - Failed: 0, Passed: 13`.

## Mechanism and candidates

**Mechanism.** The fix base decides two things in its own switch: which ancestors of the list are brace scopes that `ComputeBaseIndentLevel` counts, and which tokens are their braces. It does not read either from the switch that does the counting. So any node kind, brace state, or position on which the two switches answer differently is counted by one and not the other.

Today the two differ on two axes, not on kinds:

- **Position.** `IsIndentingAncestor` counts an ancestor only when `IsBetweenBraces` holds, meaning the list's start lies between the braces. The mirror's missing-brace arm checks every ancestor with no position condition. That includes the list's own type or enum declaration, whose braces come after the list. The column arm does check `Open.SpanStart < attributeList.SpanStart`.
- **Switch section.** `IsIndentingAncestor` counts a switch section. The mirror skips it, because a section has no braces. This difference is consistent with SHARED-ATTR-021, which reads the switch statement's brace.

**Dispatch types.** The candidates come from the two switches and from Roslyn's type hierarchy:

| Kind | Defining type |
|---|---|
| block | `BlockSyntax` |
| class, struct, interface, record, record struct, union, extension block | `TypeDeclarationSyntax` |
| block-scoped namespace | `NamespaceDeclarationSyntax` |
| file-scoped namespace | `FileScopedNamespaceDeclarationSyntax`, which neither switch counts |
| enum | `EnumDeclarationSyntax` |
| switch statement | `SwitchStatementSyntax` |
| switch section | `SwitchSectionSyntax`, counted by `IsIndentingAncestor` only |
| accessor list | `AccessorListSyntax` |
| object, collection, array, `with`, and complex-element initializers | `InitializerExpressionSyntax` |
| anonymous object | `AnonymousObjectCreationExpressionSyntax` |

I ran extension block, union, and file-scoped namespace (results below): both switches handle them the same way. Each is a fix offered at the right depth.

**The public helper the issue names answers a different question.** `SyntaxIndentationUtilities.IsIndentingScope`, backed by `GetIndentingScopeRange`, behaves differently in three ways:

- It returns `false` for a scope whose brace is missing. This is pinned by `Reihitsu.Core.Test.SyntaxIndentationUtilitiesTests.GetChildIndentLevelAddsNoLevelWhenABraceIsMissing`.
- It returns `false` for an initializer. This is pinned by `IsIndentingScopeRecognizesBraceScopesOnly`. Anonymous objects are excluded too.
- It returns `true` for a non-empty switch section.

I ran both Core tests: `Passed: 2`. So a guard built on `IsIndentingScope` could never see a missing brace, and the missing-brace arm of SHARED-ATTR-012 would disappear. I did not establish what `IsIndentingScope` returns for a type declared with a semicolon. No test pins it, and I make no claim about it.

## Breaking inputs

**Failure classes that reach the change:**

- FC-015: the issue itself.
- FC-016: other private copies. `rg` over `src` finds no third switch over these kinds.
- FC-002: the "whose braces enclose the attribute list" qualifier of SHARED-ATTR-012 never became a condition of the mirror's missing-brace arm.
- FC-003: present and missing braces, and enclosing and own-declaration positions, are separate sides.
- FC-027: a semicolon-declared type nested in a braced scope.
- FC-031: the summaries of `HasUnusableEnclosingScope` and `GetScopeBraces` say "mirror" and "checks parity explicitly".
- FC-046: the change rewrites the ancestor walk; see the cost matrix below.

**Class matrix: what the guard does with an ancestor.** The axes are kind (table above), brace state (both present; opening missing; closing missing; none, meaning a semicolon-declared type), and position (the braces enclose the list; or the ancestor is the list's own declaration and its braces follow the list). Own-declaration cells exist only for type and enum kinds, and "none" exists only for type kinds. All results below were run with `scripts/apply-fix.sh <RH####> <dir>` under LF and CRLF, with identical results in both, unless a cell says otherwise.

1. **Semicolon-declared type at top level after other code: holds (fixed).** All of class, record, record struct, struct, union, and interface are already pinned:
   - class: `RH5505…ClassDeclaredWithSemicolonAfterOtherCodeIsReportedAndMoved`
   - record: `RH5505…SpecificationExampleIsReportedAndFixed` (`record R;` behind `class C`)
   - struct: `RH5507…StructDeclaredWithSemicolonAfterOtherCodeIsReportedAndMoved`
   - record struct: the RH5507 specification-example test, line 214
   - union: `RH5507…UnionAttributeListOnDeclarationLineIsReportedAndMoved`
   - interface: `RH5521…InterfaceDeclaredWithSemicolonAfterOtherCodeIsReportedAndMoved`

   I also ran these fixtures:
   - `using System;\n\n[Serializable] internal record Point(int X, int Y);` with RH5505: fixed to `[Serializable]\ninternal record Point(int X, int Y);`.
   - `[Serializable] internal record class R;` inside `namespace N { }` with RH5505: fixed at 4 spaces.

   Neither needs a new test: `record R;` and `record class` are the same `RecordDeclarationSyntax`, and the block-namespace depth is pinned by `RH5505…VerifyCodeFixIndentsInsideBlockScopedNamespace`.
2. **Semicolon-declared type nested in a braced scope: holds.** The union case is pinned by `UnionAttributeListOnDeclarationLineIsReportedAndMoved` (`union N` in `class C`). The interface case also holds: `[Obsolete] internal interface IMarker;` inside `internal class Outer { }` with RH5521 was fixed at 4 spaces. That is a candidate with no test found. It is cheap and optional, because union already pins the cell.
3. **Semicolon-declared type nested where the outer brace is off its depth column: holds, with today's result `no-fix-offered`. No test found; this must be covered.** It shows that the walk has to continue past the semicolon type to the outer brace, and a single-owner rewrite that treats the semicolon type as the scope it found would change it. Fixture, RH5505:

   ```csharp
   using System;

   internal class Outer
     {
       [Serializable] internal record Inner(int X);
   }
   ```

   Result: `== d_nested_semicolon_offcolumn_outer.cs [LF] == no-fix-offered` (CRLF the same). The diagnostic is reported and no action is registered (SHARED-ATTR-021).
4. **Closing brace missing on an enclosing type: holds (withheld).** Pinned by `RH5511…VerifyNoCodeFixWhenEnclosingTypeIsMissingClosingBrace`.
5. **Missing opening or closing brace on an enclosing block, block namespace, enum, switch statement, accessor list, initializer of each SHARED-ATTR-009 kind, or anonymous object, and a missing opening brace on an enclosing type: today's result not run. No test found; these must be covered.** `apply-fix.sh` refuses unparsable fixtures (`parse-error`, which I observed on a missing-brace fixture), so only a test with `GetCodeFixActionsAsync` can reach these cells, as the RH5511 test does. SHARED-ATTR-012 requires the fix to be withheld in every one of them. These are the cells the issue's prescribed `IsIndentingScope` would lose.
6. **The list's own type or enum declaration has a missing closing brace and no enclosing scope is broken: not run (parse-error), and no test found. This is the first test to write.** Example for RH5505: `using System;\n\n[Serializable] internal class C\n{\n    internal int Value;\n`, with no closing brace and the class at top level.
   - **What the code implies.** `attributeList.Parent` is the class. `GetScopeBraces` returns its braces, and `Close.IsMissing` makes the guard return `true`, so the fix is withheld. The parse shape (a class whose close brace is missing at end of file) is the one the RH5511 test already relies on. Whether RH5505 reports here, and what the provider does, is not established. The test implementer pins it.
   - **What the spec requires.** SHARED-ATTR-012 withholds the fix only for braces "whose braces enclose the attribute list", and its `Why:` is that a missing enclosing brace drops a level from the SHARED-ATTR-008 count. The declaration's own braces do not enclose its list and do not enter that count (`IsBetweenBraces` is false). RH5505-003, and the matching -003 of RH5507, RH5509, and RH5521, demand the fix.
   - **The other members of this class** are a missing opening brace on the own declaration, and the same shapes for struct, record, interface, union (RH5507, RH5505, RH5521) and enum (RH5509).
7. **Enclosing extension block, switch section, and file-scoped namespace: hold.** RH5513 fixtures:
   - `[Obsolete] public int Twice() => …` inside `extension(string value) { }` in a static class: fixed at 8 spaces. No test found; it is a candidate.
   - A local function in `case 1:` of a switch in a method: fixed at 16 spaces. Pinned by `RH5513…VerifyCodeFixIndentsInsideSwitchSection`.
   - A method in a class under `namespace N;`: fixed at 4 spaces. Pinned by `RH5505…VerifyCodeFixDoesNotIndentInsideFileScopedNamespace`.
8. **Enclosing braces present and at their depth, inside an initializer or anonymous object: hold.** Pinned by `RH5513…VerifyCodeFixAlignsToAttributeListColumnInsideObjectInitializer`, `…InsideAnonymousObject`, `…VerifyCodeFixAlignsToDeclarationColumnInsideArrayInitializer`, and `RH5527…InsideObjectInitializer`.
9. **Enclosing brace off its depth column: holds.** Pinned by `RH5517…NoFixIsOfferedWhenTheTypesOpeningBraceIsOffItsDepthColumn`, `RH5513…NoFixIsOfferedWhenTheEnclosingBraceIsOffItsDepthColumn`, and `…FixIsOfferedWhenTheEnclosingLambdaBraceIsAtItsDepthColumn`.

**Matrix "Cost on the analyzer path".** This applies because the change rewrites the per-list ancestor walk. The size axis is brace nesting depth around the list, with two cells: a small input, and a list deep in nested blocks (for example a local function inside a few hundred nested `{ }` blocks). Today the walk is O(depth), plus one O(depth) `ComputeBaseIndentLevel` call for the found brace. A rewrite that calls an O(depth) helper per ancestor turns it quadratic. No test found.

Other matrices do not apply. The change edits no gap and no token, and it does not move a declaration or pick a list element. So *Trivia in a gap*, *Both sides of a removed token*, *Documentation-comment ownership*, and *Picking the last element* do not reach it.

## Surfaces

| Surface | Must change / must stay / not involved |
|---|---|
| `TargetAttributePlacementCodeFixProviderBase` (`HasUnusableEnclosingScope`, `GetScopeBraces`, their summaries) | Must change |
| `Reihitsu.Core` `SyntaxIndentationUtilities` (`IsIndentingAncestor`; its only consumer is this fix base) | Must change if the single owner lives there. `IsIndentingScope` and `GetIndentingScopeRange` must stay: RH5204 and the formatter's layout read them, and they answer a different question |
| Analyzers RH5501–RH5530 | Not involved: their reporting conditions do not read this guard |
| Fix All (BatchFixer) | Must stay: it goes through the same registration guard |
| Formatter phases, `ReihitsuFormatter` entry points | Not involved |
| Specs `sdd/specs/shared/attribute-targets.md` (SHARED-ATTR-012, -021) | Must stay. Cell 6 is a code-versus-spec difference, not a spec defect |
| Rule docs | Not involved |
| Tests | Must change: add tests for cells 3, 5, and 6, and the cost cells |

## Refuse option

- **No change.** Leave the mirror in place and correct its stale summary. This costs no production lines and nothing visible. The cost is the drift risk the issue names: a new scope kind added to `IsIndentingAncestor` would be missed by the missing-brace guard. Today the kind sets agree, and `IsIndentingAncestor` has no other consumer, so a new kind would most likely be added while working on this very fix base. The input class the guard serves (mid-edit missing braces, off-column braces) is rare by the policy's measure, but the guard itself is cheap.
- **The requested change.** Its cost is small: one switch is deleted, and the remaining one exposes the braces of the kinds it counts, in Core or in the fix base. It needs no new type and stays well under 100 lines. It stays within Core plus its only consumer.
- **Withholding the fix** is what the guard already does. **Declaring a shape unsupported** is not an option: a missing brace is a syntax error the formatter already returns unchanged, and the placement edit does not pass through the formatter (SHARED-FIX-010 does not reach it), so declaring deletes no special case.
- **Simpler option the issue names: rejected.** Reusing `IsIndentingScope` is the only existing Core helper close to this decision (`rg` found no helper that returns a scope's brace pair), and it loses SHARED-ATTR-012's missing-brace arm and the initializer and anonymous-object kinds (see *Mechanism*).

## Output questions

_None._ Cell 6 is not in question: SHARED-ATTR-012 limits withholding to enclosing braces, and RH55xx-003 demands the fix, so making the code match puts nothing in question (`maintainer.md`). Keeping today's behavior would keep a difference from the spec.

## Internal choices

1. **Where the single owner lives.** Option a: Core's `IsIndentingAncestor` exposes the kinds and their braces, and the fix base reads them. Option b: the fix base owns the switch and Core's counting reads it. Option b is impossible, because Core cannot reference the CodeFixes project. Recommendation: Core, because `ComputeBaseIndentLevel` counts with it. No visible difference.
2. **Cell 6, once a test confirms today's withholding.**
   - Option a: the guard follows SHARED-ATTR-012 and checks only enclosing braces. The fix is then offered when only the list's own declaration's brace is missing, which is a visible change the spec already demands.
   - Option b: keep the withholding and file a follow-up.

   Recommendation: option a, as an adjacent fix. The single owner (`IsIndentingAncestor`) already asks "does this ancestor enclose the list", and keeping option b would need a second, non-enclosing membership rule next to it, which is exactly the duplication the issue removes.

## Issue goals

- **Prescribed solution "ask `IsIndentingScope`": drop it.** It answers a different question (missing brace means not a scope; no initializers or anonymous objects; switch sections included). Following it would withhold no fix for any missing brace, which breaks SHARED-ATTR-012 and changes visible output.
- **"The attribute-placement fixes behave as before": keep it, except cell 6.** If the test confirms that today's code withholds the fix where the spec demands it, "as before" would preserve a spec difference (see *Internal choices* 2). Changing it changes visible output, but toward an unchanged requirement.
- **"…including for a class, struct, record, interface, or union declared with a semicolon whose attribute list does not start the file": already met, and pinned by existing tests (cell 1).** It needs no new test. The member these tests do not cover is cell 3 (the walk past the semicolon type to an off-column outer brace).
- **"No private list of scope kinds remains": keep it.** But the fix base also needs the brace tokens, not only a yes/no answer, so the goal is "one owner of the kinds and their braces".

## Architecture findings

**Components and shared decision.** `TargetAttributePlacementCodeFixProviderBase.GetScopeBraces` and `SyntaxIndentationUtilities.IsIndentingAncestor` share one decision: which ancestors of an attribute list are brace scopes that the separate-line fix's depth counts, and what their braces are (FC-015). This is the issue's own finding, and it is in scope.

**Places that show it:**

- the two switches;
- the summaries that call one a mirror of the other;
- the membership predicates that already differ on position (cell 6).

## Follow-up candidates

_None._
