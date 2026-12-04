Role: skeptic
Commit: 57e542c
Verdict: proceed

My prompt carried no intended fix, suspected cause, or hoped-for verdict. I worked from thoenissen/Reihitsu#2073 (`agent-filed`, lane tests), `00-lead.md`, `01-spec-author.md`, and the spec diff `origin/main..57e542c` (`sdd/specs/shared/type-regions.md`, `sdd/specs/shared/ordering-move-safety.md`).

## Premise

The premise is real. The issue is a spec gap, not a defect. Every caller that runs the analyzers reaches the case: the IDE or build analyzer host over any `static class` whose C# 14 extension block holds a `#region`. No code fix is involved.

The claim follows from the code:

- `RegionDirectiveUtilities.GetOwningTypeDeclaration` (`src/Reihitsu.Core/RegionDirectiveUtilities.cs:153`) returns the innermost `BaseTypeDeclarationSyntax` whose `Span` holds the directive.
- `GetTypeRegions`/`GetTopLevelRegions` (:127, :140) keep only the directives that type owns before LIFO pairing. So a block's regions never enter the containing type's pairs.
- A directive in the leading trivia of the `extension` keyword lies outside the block's `Span`, so it belongs to the containing type.
- `IsWithinElementBody` (:23) stops at `TypeDeclarationSyntax`. The probes below show that it treats the extension block as "between declarations".

Each statement the spec diff adds matches today's output. I checked them with a throwaway analyzer test file in a separate `git worktree` of 57e542c (`/tmp/skwt`, since removed), run with `scripts/test.sh --project analyzer --filter "FullyQualifiedName~Reihitsu.Analyzer.Test.Skeptic"`. Result: `Passed: 15, Failed: 0`; a second file gave `Passed: 2`. Each probe used `Verify(source)` with Roslyn markup `{|RHxxxx:...|}`. The inputs are listed under *Breaking inputs* as P1–P17.

Formatter counterpart of the SHARED-TYPEREGION-005 clarification (RH7304 is a layout rule with a formatter counterpart, SHARED-DIAG-010): I ran `scripts/format.sh` on this file in a temporary directory:

```csharp
public static class X
{
    extension(int value)
    {
    #region Methods

        public int Twice() => value * 2;

            #endregion
    }
}
```

The first pass put `#region Methods` and `#endregion // Methods` at the 8-space member indentation. It also expanded the method to a block body, which is another rule's concern. A further pass printed `Formatted 0 of 1 file(s)`. So the formatter aligns region directives inside a block as RH7304 asks, and FC-013 does not arise.

## Mechanism and candidates

_N/A._ This is a spec for existing behavior. No defect was found.

The dispatch that decides the behavior:

- The owner of a region directive is the innermost `BaseTypeDeclarationSyntax`: class, struct, interface, record, record struct, union, enum, or `ExtensionBlockDeclarationSyntax`.
- "Between declarations" versus "inside executable code" is decided by `IsWithinElementBody`'s switch: `BlockSyntax`, `AccessorListSyntax`, `AnonymousFunctionExpressionSyntax`, `LocalFunctionStatementSyntax`, and `StatementSyntax` mean inside executable code; `TypeDeclarationSyntax`, both namespace forms, and `CompilationUnitSyntax` mean between declarations.

The region rules visit these kinds:

| Rules | Kinds registered |
|---|---|
| RH7305, RH7305A (`TypesOrganizedWithRegionsAnalyzerBase`, top-level only), RH7308, RH7309, RH7311, RH74xx | class, struct, interface, record, record struct, union |
| RH7103, RH7110 | the kinds above plus `ExtensionBlockDeclaration` |

## Breaking inputs

**Failure classes and matrices.**

- FC-003 applies to the clarified SHARED-TYPEREGION-005 condition, so both sides of it are listed: a directive between the block's members, and a directive in a method body inside the block.
- FC-016/FC-027 apply to the sibling owners. The *Parents of the handled node* matrix is applied to the region directive's owning declaration:
  - class, struct, interface, record, record struct, union, and enum are already specified and tested; the nested-enum case is `RegionDirectiveUtilitiesTests.GetTopLevelRegionsExcludesTheRegionsOfANestedEnum`.
  - The extension block is the new member.
  - Nesting axis: a block region at the top of the block, and a containing-type region around the whole block.
- No other matrix applies. The change touches no rewrite, no token, no gap, and no code fix.

**Cells that no caller can make differ.**

- RH7309 and the RH74xx rules: an extension block compiles only in a top-level, non-generic, static class, and such a class has no base type or interface. I checked both by compiling:
  - `scripts/compile-fixture.sh` on `public class C : System.IDisposable { ... extension(int value) { ... } }` gave `CS9283: Extensions must be declared in a top-level, non-generic, static class`.
  - On `public static class E : System.IDisposable { extension(int value) { ... } }` it gave `CS0714: 'E': static classes cannot implement interfaces`.
  - So every region of such a type is a custom region for RH7309, and no RH74xx override or interface region exists. No test is needed.

**Candidate inputs.** All results are observed. "Existing test" applies `coverage-first.md`; I searched for the rule IDs, `extension(` together with `#region`, and the requirement tags.

| # | Input (rule) | Observed | Existing test |
|---|---|---|---|
| P1 | SHARED-TYPEREGION-006 RH7311 spec example: `E` has `Methods`, a block with its own `Methods`, then `Methods` again | only the third `#region Methods` reported | none found. This is the issue's covering test; tag SHARED-TYPEREGION-006 |
| P2 | RH7311: `#region Extensions` of `E` around a block whose own region is also `Extensions` | nothing reported | none found |
| P3 | RH7311: two blocks (`extension(int value)`, `extension(string text)`), each with `#region Methods` | nothing reported. RH7311 visits no block (RH7311-001's kind list) | none found. Optional: it pins that region rules do not check a block's own outline |
| P4 | SHARED-TYPEREGION-006 RH7305 spec example: `E`'s only region lies inside the block | `RH7305` on `E` | none found |
| P5 | SHARED-TYPEREGION-006 RH7305 spec example: `#region Extensions` of `E` around the block | nothing reported | none found |
| P6 | RH7305: block without any region, nothing around it | `RH7305` on `E` | none found. Optional baseline for P4 |
| P7 | RH7305A: `E` with a field in `#region Fields`, a method in `#region Methods`, and a block holding only its own `#region Methods` | `RH7305A` on `E` | none found. Optional |
| P8 | RH7308: block inside `E`'s `#region Methods`, block holds `#region Properties` around a method | nothing reported | none found. Optional |
| P9 | RH7308: block without regions inside `E`'s `#region Properties` | nothing reported. The block's method is not judged by `E`'s region | none found. Optional |
| P10 | SHARED-TYPEREGION-005 RH7303 negative example (block's `#region Methods` between members) | nothing reported. The spec author also ran `apply-fix.sh RH7303`: `no-diagnostic`, LF and CRLF | none found |
| P11 | RH7303, the other side of P10: `#region Body`/`#endregion` inside a method body in a block | both directives reported | none found |
| P12 | RH7304: `#region Methods` at 4 spaces among block members at 8, `#endregion` at 8 | `RH7304` on `#region Methods` only | none found |
| P13 | RH7310: `#region Empty` / `#endregion` with nothing between, among a block's members | `RH7310` on `#region Empty` | none found |
| P14 | SHARED-TYPEREGION-006 for an ordering rule: block region does not split the containing type | — | pinned: `RH7110MembersMustBeOrderedByAccessibilityExtensionBlockTests.RegionInsideAnExtensionBlockDoesNotSplitTheMembersOfTheContainingType` (tagged SHARED-ORDER-004). The ORDER-004 rewording changes no value, so no new test |
| P15 | A pair crossing the block's end, with `#region Methods` inside the block and `#endregion` after it, next to two well-formed regions of `E` (RH7311) | nothing reported; compiles | none. No test needed (see below) |
| P16 | RH7305: `E`'s `#region A`, closed by `#endregion` inside the block; the block opens `#region B`, which `E`'s final `#endregion` closes | nothing reported; compiles | none. No test needed (see below) |
| P17 | P16 with a nested `public class N` in place of the block | nothing reported | none. It shows that the block behaves like a nested type in P16 |

P15 and P16 are outside every requirement. A pair that crosses the start or end of a member (the block is a member, SHARED-TYPEREGION-002) fails SHARED-TYPEREGION-006's precondition, which has existed since before this run. The old SHARED-ORDER-004 sentence "as if the block held no region directive" was the only text that touched this shape; see *Internal choices*. No test should pin P15 or P16.

Required for the issue: P1 (tag SHARED-TYPEREGION-006), P4, P5, and P10 (tag SHARED-TYPEREGION-005). I recommend P11–P13, because SHARED-TYPEREGION-005's amended sentence decides them and nothing pins them. The rest are optional.

## Surfaces

| Surface | Must change / must stay / not involved |
|---|---|
| Analyzers RH7303, RH7304, RH7305, RH7305A, RH7308, RH7309, RH7310, RH7311 | must stay. Observed output already matches the spec diff |
| Ordering analyzers RH7102, RH7103, RH7109, RH7110 and their code fixes | must stay. SHARED-ORDER-004 is reworded with the same rule |
| RH74xx (member-region grouping) | not involved. Unreachable, see *Breaking inputs* |
| Code fixes (RH7303, RH7309, ordering fixes) | not involved |
| Fix All | not involved |
| `Reihitsu.Core` (`RegionDirectiveUtilities`) | must stay. Its doc comment on `GetOwningTypeDeclaration` already lists the extension block |
| Formatter (region alignment) | must stay. It aligns block regions as RH7304 asks (format run above) |
| Rule docs under `documentation/rules/` | not involved. Nothing a user sees changes |
| Tests | must change. New tests for the cells above |
| Specs | changed by 57e542c. No further change needed |

## Refuse option

There is nothing to refuse: no fix and no formatter rewrite is in play. The alternative to this run is no spec change: close the issue as low priority and leave SHARED-TYPEREGION-006's extension-block exception. That costs nothing in production code, but it leaves the region rules' behavior for every static class with a regioned extension block unspecified, while SHARED-ORDER-004 already states it for the ordering rules. The run as written costs zero production lines and a handful of tests, so it is cheaper than leaving the two specs inconsistent.

Declaring a shape unsupported is no option here. No special case exists that a declaration would delete, and the shape is ordinary C# 14 code.

Narrower option: write only P1 and leave SHARED-TYPEREGION-005 untouched. I do not recommend it. Without the 005 amendment, 006's precondition ("every region directive … lies … between declarations (SHARED-TYPEREGION-005)") is not defined for a directive among a block's members, and the dropped exception would leave a hole.

## Output questions

_None._ Every case in the run's issue matches an unchanged rule spec's kind list or the clarified shared requirement. No visible output changes.

## Internal choices

- **SHARED-ORDER-004's dropped clause "as if the block held no region directive".** The old sentence defined the containing type's top-level regions by deleting the block's directives. It therefore also gave an answer when a pair crosses the block's boundary (P15, P16). The new text defers to SHARED-TYPEREGION-006, whose crossing precondition leaves those inputs unspecified, exactly as for a nested class (P17). The code and the observed output are the same under both. Recommendation: accept the new wording. Specifying crossing pairs for blocks alone would make blocks differ from nested types in the spec while they behave the same in the code.
- **SHARED-TYPEREGION-002 vocabulary.** 002 calls extension blocks nested types ("nested types (enums and extension blocks included)"), while 006 now lists "nested type, enum, and extension block declarations" separately. Under 002's wording both readings are the same set, with no output difference. Recommendation: leave as is. The explicit list in 006 is what the issue asked for.
- **Spec author's choices** (clarify 006 in place, reduce ORDER-004 to a reference, extend 005 and 002): I agree with all four. The reference in ORDER-004 removes a second statement of the ownership rule, which `findings.md` counts as a drift risk.

## Issue goals

The goals and "Done when" items of the `agent-filed` issue thoenissen/Reihitsu#2073 serve its purpose, and 57e542c meets them except for the covering test. I would drop or change none of them.

The issue's claims about the code are accurate today: `GetOwningTypeDeclaration` returns the innermost base type declaration, an extension block is one, and SHARED-ORDER-004 stated it for the ordering rules. The "Covering test" goal is met by P1 with the SHARED-TYPEREGION-006 tag.

## Architecture findings

_None._ Region ownership has one owner (`RegionDirectiveUtilities.GetOwningTypeDeclaration`), and every region and ordering rule calls it. 57e542c removes the one duplicated statement of the rule (the second sentence of SHARED-ORDER-004).

## Follow-up candidates

The spec author's candidate (no region rule checks an extension block's own regions; P3 shows it) was dropped by the lead in *Decisions taken* #1. I agree that no follow-up is needed under `maintainer.md`: RH7308-001, RH7309's requirement, and RH7311-001 each list the declaration kinds they check, and the extension block is not among them. So a spec decides the case, and it is not an open question. If the maintainer later wants block outlines checked, that is a scope change to those rules, not a gap of this run.

_None_ besides that.
