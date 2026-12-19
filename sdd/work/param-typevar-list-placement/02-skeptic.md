Role: skeptic
Commit: c4e0097
Verdict: #1557: proceed (with spec and change-doc amendments, one rare-shape output question for the lead); #1131: proceed

The prompt carried no intended fix, suspected cause, or hoped-for verdict. The maintainer statements quoted to the coordinator agree with the answers 1A–4A recorded in `00-lead.md`; this handover works from those answers, the change doc, and the spec diff.

Fixtures were written under `/tmp/sk*` (outside the repository) and deleted afterwards. "Proxy" means the same input with `return:` in place of every `param:`/`typevar:` list whose owner is not a parameter or type parameter, formatted today; the answers give a `param:`/`typevar:` list on such an owner the layout a `return:` list has today. No `scripts/build.sh` or `scripts/test.sh` was run, so `timing.log` has no line from this role.

## thoenissen/Reihitsu#1557

### Premise

Real, and reachable by every caller:

- **CLI / whole-document formatting.** `scripts/format.sh` on one fixture per owner (below) places and shapes every `param:`/`typevar:` list on a declaration by the parameter layout today. Examples: `[param: A] [B]⏎struct S;`, `[typevar: A, B] interface I<T>;` (merged from two lists), `[param: A] C()`, `[param: A, B] add`, `[typevar: A, B] int L<T>()` inside a lambda's block, and `[param: A] [B]⏎void L()` as a top-level local function. The proxy gives each list a line of its own and one attribute per list. Both outputs were stable on a second pass.
- **Analyzers.** `apply-fix.sh --diagnostics-only` on the answer's output shape, with `[param:` and `[typevar:` put back in place of the proxy's `return:`, was run with all 31 rules RH5501–RH5531. Only RH5523, RH5524, and RH5529 report anything: RH5523 reports 25 lists and RH5524 4 lists per line-ending arm in the `param:` variant, RH5529 4 lists per arm in the `typevar:` variant, and RH5523 3 lists plus RH5524 2 per arm in the trivia variant. Every other rule reports 0. SHARED-ATTR-028 exempts exactly the lists those three report, so once the change is built the formatter's new output is analyzer-clean (SHARED-DIAG-010). No other rule reports these lists today, which confirms decision 10's premise.
- **Code fixes.** Several fixes format the declaration through the formatter and so pass on its placement (see *Surfaces*). The change doc's section 5 misses some of them.

How the code makes the decision, as fact rather than as a fix: every consumer reads one decision, `AttributeTargetUtilities.TryResolveLayoutTarget` in `src/Reihitsu.Core/AttributeTargetUtilities.cs`. Its clause "a specifier that already resolves to one of those two targets keeps it" maps a `param:`/`typevar:` list to `Parameter`/`GenericParameter` on any owner. Three groups of code read it:

- the formatter's `AttributeTargetFormattingShared.UsesParameterLayout`, which decides placement, decides shape for the structural split and merge (`AttributeListShapeUtilities.UsesMergedListShape`), and decides shape for the accessor pass (`AttributeTargetFormattingRewriter.ShapeAccessorAttributeLists`);
- the analyzer bases `TargetAttributePlacementAnalyzerBase` and `TargetAttributeListShapeAnalyzerBase` (`AttributeTargetRuleAnalyzerBase.IsAttributeListInScope`);
- the code-fix bases `TargetAttributePlacementCodeFixProviderBase` and `TargetAttributeListShapeCodeFixProviderBase`.

The answers delete that specifier clause as a rule: the node a list is attached to decides.

### Mechanism and candidates

_N/A_ (behavior change). The dispatch the candidates come from is `AttributeTargetUtilities.GetAttributeLists`, which handles `CompilationUnitSyntax`, `MemberDeclarationSyntax`, `AccessorDeclarationSyntax`, `LocalFunctionStatementSyntax`, `LambdaExpressionSyntax`, `ParameterSyntax`, and `TypeParameterSyntax`. The `MemberDeclarationSyntax` kinds are class, struct, interface, record, record struct, enum, delegate, enum member, method, constructor, finalizer, operator, conversion operator, property, indexer, event, event field, and field.

Owners no caller reaches with such a list, checked with `scripts/compile-fixture.sh`:

- a namespace (`[param: Obsolete]⏎namespace N;` gives CS1671);
- the compilation unit (`[param: Obsolete]` at the end of the file gives CS0116; one in front of a type attaches to the type);
- a local declaration statement (`[param: Obsolete] int x = 1;` gives CS7014, and `GetAttributeLists` does not reach statements).

### Breaking inputs

Failure classes that reach the change: FC-013 (parity, settled above), FC-016 and FC-027 (sibling owners, nesting, forms), FC-002 and FC-003 (owner boundaries, layout boundaries), FC-004, FC-019, and FC-021 (`MoveTokenToNewLine` in the gap behind a list, and the commas the split removes), FC-010 and FC-017 (second pass, CRLF), FC-030 and FC-032 (code-fix outputs that come from the formatter flip), and FC-031 (see the last bullet).

Matrices that apply: *Parents of the handled node* (the handled node is an `AttributeListSyntax` with `param:` or `typevar:`), *Trivia in a gap*, *Both sides of a removed token* (the comma the split removes), and *Documentation-comment ownership* (the change moves a declaration's first token off its lists' line).

Candidate cells. Every "after" below was checked by proxy and is stable on a second pass unless stated otherwise:

1. **Owner axis.** The cells are struct, interface (`typevar:`), record (`[param: A, B]`), record struct with a parameter list, enum type, a class with a primary constructor, constructor, operator, conversion operator, property, indexer, event field, event with accessors (`[param: A] [param: B] add`, `[param: A] remove`), field, `get`/`init` with expression bodies, an indexer setter with a block body (`[param: A] [B] set { }`), a nested local function in a lambda's block (`[typevar: A] [typevar: B] int L<T>() => 1;`), a top-level local function (`[param: A] [B] void L() { }`, `[typevar: A] [typevar: B] int K<T>() => 1;`), and a delegate with a parameter (`[typevar: A] delegate void D<T>([param: A] T x);`). The spec examples cover class, delegate, enum member, method, local function, finalizer, setter, and a single-line property accessor. Existing tests: none that assert the new output. `ParamAndTypevarListOnOtherOwnerPlacementTests.cs` holds the old output for most of these owners and has to be updated.
2. **Parameter-like neighbours** stay inline and merged; this is the FC-003 boundary. The cells are `record struct RS<T>([param: A] int Y)`, `extension([param: A] int i)` (C# 14 receiver), and `D<T>([param: A] T x)`. Each matched before and after. Pinned by `ParameterAttributeTargetLayoutTests`, `TypeParameterSplitAttributeListSinglePassTests`, and `LambdaOwnAttributeListLayoutTests` for the parameter and lambda sides; the extension receiver: none found.
3. **Accessor layout axis.**
   - `int P1 { get; [param: A,⏎ B] set; }`: today `[param: A,⏎ B] set;` in a layout over several lines; after `[param: A]⏎[param: B]⏎set;`. This is the line break between two attributes of an accessor's list, which is not in the spec's examples.
   - `int P2 { get; [param:⏎A] set; }`: stays on one line before and after.
   - `int P3 { get; [param: A] [param: B] set; } = 1;`: `[param: A, B]`, unchanged.
   - `int P4 { [param: A] get; set; }`: unchanged.
   - `int P5 { get; [param: A] [B] set; }`: unchanged.
   - `int P6 { get; [param: A] [param: B]⏎ set; }`: today `[param: A, B] set;`; after `[param: A]⏎[param: B]⏎set;`.

   `AccessorAttributeMergeCommaTests`, `AttributedAccessorListInsideJoinTests`, and `NoElasticPhaseOutputTests` pin today's merged output over several lines. The RH5111 test at line 2499 (`int Property { get; [param: A] [param: B] set; }`) stays valid.
4. **Trivia axis.** Method and accessor owners, today → after:

   | Input | Today | After |
   |---|---|---|
   | `[param: A] /* c1 */ void M1()` | unchanged | `[param: A] /* c1 */⏎void M1()` |
   | `[param: A] // c2⏎void M2()` | unchanged | unchanged |
   | `[param: A] /** c3 */ void M3()` | `[param: A]⏎⏎/** c3 */ void M3()` | the same |
   | `[param: A, /* c4 */ B] void M4()` | unchanged | unchanged (not split, not placed: the placement of FMT-BREAK-027 is unspecified for it) |
   | `/// …⏎[param: A] [param: B] void M5()` | `[param: A, B] void M5()` | `[param: A]⏎[param: B]⏎void M5()`, doc comment kept in front |
   | `[param: A]⏎/// …⏎void M6()` | doc comment relocated with a blank line | the same |
   | `[param: A] /* c7 */ [param: B] void M7()` | unchanged | `[param: A] /* c7 */⏎[param: B]⏎void M7()` |
   | `[param: A]⏎#if DEBUG⏎[param: B]⏎#endif⏎void M8()` | unchanged | unchanged |
   | `[param: A] /* c9 */ set => …` (accessors over several lines) | unchanged | `[param: A] /* c9 */⏎set => …` |
   | `int W { get; [param: A] /* c10 */ set; }` | `[param: A] /* c10 */ set;` (over several lines) | `[param: A] /* c10 */⏎set;` |
   | `[param: A] /// c11⏎void M11()` | relocated | the same |

   All are non-destructive. Existing tests: `ParamAndTypevarListOnOtherOwnerPlacementTests` (`BlockComment…`, `Directives…`, `DocumentationComment…`) pins the old output.
5. **Blank line behind the list.** `[param: A]⏎⏎void M()` and `[param: A]⏎⏎set { }` in an accessor list over several lines.
   - Today the list is joined onto the token behind it: `[param: A] void M()`, `[param: A] set`.
   - After, by proxy, the list and the blank line are kept: `[return: A]⏎⏎void M()`. Plain `[A]⏎⏎void M()` keeps the blank line today as well.

   This follows the answered pattern (one output: the plain list's), but the change doc does not list it. `ParamAndTypevarListOnOtherOwnerPlacementTests.BlankLineBehindAParamListIsRemovedWithTheLineBreak` pins the old output.
6. **CRLF and second pass** for one cell of each owner group (FC-010, FC-017). The proxy was checked only under LF in `format.sh`. Not pinned.
7. **Code-fix outputs** (FC-030, FC-032). Run under LF and CRLF with `scripts/apply-fix.sh`, with the "after" checked by proxy. The fixtures, with `class A : Attribute;`, are:
   - RH5408 on `[param: A]⏎int P⏎{⏎get;⏎set;⏎}`: today `[param: A] int P { get; set; }`; after `[param: A]⏎int P { get; set; }`.
   - RH5401 on `[param: A]⏎int P =>⏎1;`: today `[param: A] int P => 1;`; after `[param: A]⏎int P => 1;`.
   - RH5419 on `[param: A]⏎int this[int i] =>⏎i;`: today `[param: A] int this[int i] => i;`; after `[param: A]⏎int this[int i] => i;`.
   - RH5404 on `[param: A]⏎class D { int x; }`: today `[param: A] class D⏎{⏎int x;⏎}`; after `[param: A]⏎class D⏎{…}`. This contradicts the change doc's statement that RH5404 "leaves its attribute lists as written". That holds only when the list already shares the declaration's line.
   - RH5417 on a method, `[param: A]⏎void M() { return; }`: today `[param: A] void M()⏎{…}`; after `[param: A]⏎void M()⏎{…}`. The change doc lists only the accessor case. With the lists already on the method's line (`[param: A, B] [param: A] void M() { return; }`), the fix leaves them as written before and after (layout-only header, FMT-PIPE-035), as it does for `return:` lists.
   - RH3202, RH3203, RH3208, RH5105, RH5108, RH5109, RH5110, and RH5113 leave the lists as written in both placements (list on its own line, list on the declaration's line).
8. **Analyzer cells (SHARED-ATTR-028).**
   - RH5523, RH5524, and RH5529 must not report the owner cells of 1, 3, and 4.
   - The other 28 rules RH5501–RH5531 report none of them today, which is decision 10's "no rule's output changes".
   - Because the decision lives in one owner (*Premise*), whatever target the change resolves such a list to decides whether an owner rule (RH5513/RH5514 on a method, RH5505/RH5506 on a class, RH5530/RH5531 on an accessor, …) starts reporting it. A negative test on at least one owner rule per owner group pins decision 10.
   - Existing tests that flip:
     - `RH5524…AnalyzerTests.VerifyDiagnosticForSplitParameterSpecifierListsOnSingleLinePropertyAccessor`: today it asserts a diagnostic on a single-line setter; under 4A it is not reported.
     - `RH5523…FormatterTests.VerifyFormatterJoinsParamListsOfAMethodAndASetterOntoTheirOwnersLines` and `…KeepsAParamListInFrontOfAListOfAnotherTargetAndTheRuleIsClean`.
     - `RH5513…FormatterTests.VerifyFormatterKeepsAParamListInFrontOfAListOfAnotherTargetAndTheRuleIsClean`.
     - `AttributeTargetUtilitiesTests` line 457, a setter's `param:` list.
   - The other files with such lists are named in `01-spec-author.md`. The test implementer checks which of their cases have an owner that is not a parameter.
9. **FC-031.** These XML summaries describe the parameter shape "on any owner" and go stale with the change:
   - `AttributeListShapeUtilities.UsesMergedListShape` and the class summary;
   - `AttributeListSplitTransform` and `AttributeListMergeTransform` summaries;
   - `AttributeTargetFormattingRewriter.ShapeAccessorAttributeLists`;
   - `AttributeTargetFormattingShared.UsesParameterLayout`;
   - `AttributeTargetUtilities.TryResolveLayoutTarget`.

### Surfaces

| Surface | Must change / must stay / not involved |
|---|---|
| `Reihitsu.Core` (`AttributeTargetUtilities.TryResolveLayoutTarget` and its consumers' scope) | Involved: holds the one decision every surface reads; the cross-specifier behavior on parameter owners (output question 1) must stay unless the lead decides otherwise |
| Formatter, `StructuralTransformPhase` (split/merge of non-accessor owners) | Must change: split, no merge on declarations |
| Formatter, `LineBreakPhase` (`AttributeTargetFormattingRewriter` placement and accessor pass) | Must change: own line on declarations and in accessor lists over several lines; single-line accessor lists must stay (merge kept) |
| Analyzers RH5523, RH5524, RH5529 | Must change: no report on non-parameter / non-type-parameter owners |
| Other RH55xx analyzers | Must stay (report none of these lists) |
| Code fixes RH5523, RH5524, RH5529 | Must stay for parameter owners; no longer reached on other owners |
| Code fixes that format through the formatter (RH5401, RH5404, RH5408, RH5412–RH5416, RH5418, RH5417, RH5419, RH7101) | Code must stay; outputs change as cell 7 and change-doc section 5 state |
| Fix All | Not involved |
| Rule pages | Not involved (only RH5529's page shows `typevar:`, on a type parameter) |
| CLI | Not involved beyond formatting output |
| Tests | Must change: the first pass's `ParamAndTypevarListOnOtherOwnerPlacementTests.cs` and the files in cell 8 |

### Refuse option

- **Refuse (leave today's output):** this is the first pass's result, and the maintainer rejected it. It is not an option.
- **Declare the shape unsupported** ("a `param:`/`typevar:` list attached to a node other than a parameter, a type parameter, or a lambda", from the list's `[` through its `]`): it would delete nothing that the requested change does not delete anyway. The change itself removes the specifier special case from the layout decision. It would also refuse every file holding `[param: AllowNull] set;` / `[param: DisallowNull] set;`, which is commonly written nullable-annotation code (`RH2001…AttributeListTests` uses it). The policy says a shape that deletes nothing is not declared, so this is not an option to escalate.
- **Cost of the requested change:** the decision has one owner in Core, read by the formatter and the analyzer and code-fix bases, so the production change is expected to be small and to remove a special case. The test cost is large: about 1,000 lines of first-pass tests assert the old output. The input class is rare: no `[param:`/`[typevar:` list in `src/` or in `thoenissen/Scruffy` (988 `.cs` files, shallow clone).
- **Simpler option:** _None._

### Output questions

**1 · RH5523 · Parameter attributes must stay inline, RH5524 · Parameter attributes must use merged attribute lists, RH5529 · Generic parameter attributes must use merged attribute lists — a `param:` list on a type parameter and a `typevar:` list on a parameter** (shape)

This is a rare shape: CS0657, no corpus hit, no damage, and the formatter output is the same under every option. It is the lead's to decide (`maintainer.md`, *Rare shapes*). It is raised because the spec draft states it three ways:

- RH5523-001 and RH5524-001 newly say "MUST NOT report a `param:` list attached to a node that is not a parameter";
- RH5529-001 says the same for a `typevar:` list on "a node that is not a type parameter";
- SHARED-ATTR-028 scopes itself to "neither a parameter nor a type parameter", yet says a list on a parameter or a type parameter "is checked by its owner's target whatever its specifier (SHARED-ATTR-003)". SHARED-ATTR-003 does not say that for a crossed specifier, and the code does not do it (`AttributeTargetUtilitiesTests.TryResolveLayoutTargetKeepsTypeVariableTargetOnParameter`, `…KeepsParameterTargetOnTypeParameter`).

Input (compiles):
```csharp
using System;

class A : Attribute;
class B : Attribute;

class C<[param: A] [param: B] T>
{
    void M([typevar: A] [typevar: B] int a, [typevar: A]
        int b)
    {
    }

    void N<[param: A]
        U>()
    {
    }
}
```

Before (`main` and this branch, `apply-fix.sh --diagnostics-only`):
- RH5524 reports `[param: B]` on `T` (6,20);
- RH5529 reports `[typevar: B]` on `a` (8,25);
- RH5523 reports `[param: A]` on `U` (13,12);
- nothing reports `[typevar: A]⏎int b`.

After, A (recommended): unchanged from before.

After, B (the node decides, as SHARED-ATTR-028's sentence reads): RH5529 reports `[param: B]` on `T`; RH5524 reports `[typevar: B]` on `a`; RH5523 reports `[typevar: A]` on `b`; nothing reports `[param: A]` on `U`, because there is no placement rule for type parameters.

After, C (as the new RH5523-001/RH5524-001/RH5529-001 sentences read): none of the four is reported.

Why A: the answers concern lists on declarations; these lists sit on parameter-like owners, whose layout is the same under every option. A changes no output and needs only the three rule sentences reworded to "neither a parameter nor a type parameter", and SHARED-ATTR-028's parenthetical aligned with SHARED-ATTR-003.

Follow-up filter facts: no damage; no corpus hit.

### Internal choices

- **Change-doc section 5 is incomplete.** Add RH5401, RH5408, RH5419, and RH5417's method case. Correct the RH5404 statement: its output changes when the list stands on its own line. Fixtures and outputs are in cell 7. All follow decision 11's answered pattern, so no question is open, but the PR's list of visible changes depends on the change doc. Recommendation: amend before the change doc is accepted.
- **The blank line behind a `param:` list (cell 5)** is a visible change that the answered pattern decides. Recommendation: list it in the change doc's section 1, or as an example of FMT-BREAK-027.
- **SHARED-ATTR-028 scope "every rule" (decision 10):** agreed. It is the only reading under which the owner rules keep today's output (cell 8).

### Issue goals

The issue is `agent-filed`.

- *Behavior to write down* (stays on its owner's line, merged): superseded by the maintainer's answers 1A–3A. It is dropped as a goal; the visible output is decided by the answers.
- *Covering test*, a full-pipeline test for an accessor owner that is stable on a second pass: keep, asserting the new output (`[param: A]⏎set;`).
- *Done when* ("the requirement states the placement and the merged shape"): change it to "states the own-line placement and the split shape". The answers decide that.

### Architecture findings

_None._ The decision has one owner (*Premise*). The analyzer's scope check and the formatter's layout check both read it, as SHARED-DIAG-010 intends, and the change removes a special case rather than adding one.

### Follow-up candidates

- **New-rule candidate (P11), extending the spec author's candidate.** No rule reports a `param:` list that shares its line with the token behind it in an accessor list over several lines (`[param: AllowNull] set;`). RH5530-001 checks only accessor lists that resolve to the method target, so this is a new rule or a widening of RH5530, not RH5530's own gap. No damage; no corpus hit in `src/` or Scruffy, so it goes to the register.
- **Pre-existing:** `[typevar: A]⏎int b`, a `typevar:` list on a parameter with a line break behind it, is joined by the formatter, and no rule reports it (output question 1, *Before*). No damage; no corpus hit, so it goes to the register.

## thoenissen/Reihitsu#1131

### Premise

Real, and docs only. The `Uses` row of `line-breaks-attributes-accessors.md` now lists SHARED-ATTR-003, -004, -006, -014, -018, -027, and -028. The issue's Q1 (FMT-BREAK-012) and Q2 (the lambda lists in FMT-BREAK-027) are on `main` already (issue comment of 2026-11-16, confirmed in the current spec text). No caller is involved: it is a spec-reference change.

### Mechanism and candidates

_N/A._

### Breaking inputs

None. The architecture tests (`SpecConsistencyTests`, `RequirementCoverageTests`, the `Uses` checks) are the check; the spec author ran them (`01-spec-author.md`).

### Surfaces

| Surface | Must change / must stay / not involved |
|---|---|
| `sdd/specs/formatter/line-breaks-attributes-accessors.md` `Uses` | Must change (done) |
| Code, tests, rule pages | Not involved |

### Refuse option

Refuse: leave the `Uses` row incomplete, which costs nothing but leaves `sdd/README.md`'s rule unmet. The requested change costs one table row. _None simpler._

### Output questions

_None._

### Internal choices

The goal "Keep current behavior" is a constraint for this issue's own docs change. It does not conflict with #1557's behavior change in the same run. _None_ otherwise.

### Issue goals

The issue is `agent-filed`.

- "Docs/tests lane, no production change": the run's lane is behavior change because of #1557. This issue's own part stays docs-only. Drop the lane statement; no visible effect.
- "Let FMT-BREAK-027 reference them instead of restating the shared part": met by FMT-BREAK-027's Why, which references SHARED-ATTR-003, -004, -006, -027, and -028.
- "Anything that looks wrong goes to #1111/#1109": superseded by the squad's output-question process; no visible effect.

### Architecture findings

_None._

### Follow-up candidates

_None._

## Whole run

- Commands run: `scripts/compile-fixture.sh`, `scripts/format.sh` (two passes each), and `scripts/apply-fix.sh` (fix and `--diagnostics-only` modes) on temporary fixtures. No `build.sh` or `test.sh` run, so no timing-log entry.
- Corpus: `rg "\[\s*(param|typevar)\s*:"` finds no hit in `src/` or in a shallow clone of `thoenissen/Scruffy` (988 `.cs` files).
