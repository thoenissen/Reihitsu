Role: skeptic
Commit: 483650c
Verdict: proceed

The change is right as answered. Before the tests, three things need a decision or an amendment, none of them an output question: Fix All of RH5531 on two targets (*Breaking inputs*, defect 1), the bodyless event that SHARED-ATTR-006 leaves out (*Internal choices* 1), and two stale or list-shaped sentences (*Internal choices* 2 and 3).

## Premise

Real. All reported cases are reached by the analyzers and their code fixes on compiling code (`scripts/compile-fixture.sh`: compiles, with `[AttributeUsage(All, AllowMultiple = true)]` classes `A`, `B`, `D`, `F`; `param:`/`typevar:` on a declaration is only CS0657). Run on `483650c` with `scripts/apply-fix.sh --diagnostics-only`, LF and CRLF alike:

- RH5505, RH5507, RH5511, RH5514, RH5515, RH5517, RH5518, RH5519, RH5530, RH5531, RH5523, RH5524, RH5529 report no `param:`/`typevar:` list on a record, record struct, class, static constructor, conversion operator, const field, event, property, method, nested class, enum member, or accessor with a body. Cause: `AttributeTargetUtilities.TryResolveLayoutTarget` returns false for these two targets on any owner but a parameter or type parameter.
- `int Q { [return: A] get => 1; }` and the same with a comment in the accessor list: RH5527 reports; without the specifier RH5530 reports nothing. Cause: RH5530 and RH5531 decide by `IsAttributeListOnSingleLinePropertyAccessor`, every other attribute rule by `IsAttributeListOnInlineAutoPropertyAccessor`.
- `{ [assembly: A] [assembly: B] get; }` and the same with `module:`, `typevar:`, `property:`, `event:`, `return:`, `param:` on an inline auto-property: RH5531 reports only the method-target pairs. The formatter merges every one of these (`[assembly: A, B]` and so on) and leaves `[type: A] [type: B]` and `[foo: A] [foo: B]`. That is what RH5531-002 now says.

No conflict with the formatter: its output of all fixtures is stable on a second pass and reported by none of RH5530, RH5531, RH5528, RH5518; the fixes of the declaration rules write the layout it writes.

## Mechanism and candidates

The attribute rules pick the rule for a list by the target its specifier names, and RH5530/RH5531 pick the layout by "the declaration is on one line", while the formatter decides both by the owner node and by "inline auto-property". Members: every list whose owner resolves to a target in `TryResolveImplicitTarget` and whose specifier is `param:` or `typevar:`; every accessor list on a one-line `BasePropertyDeclarationSyntax` whose accessor list has a body, an expression body, or a comment.

## Breaking inputs

**Defect 1 — Fix All of the merge handles only one of two interleaved targets (FC-008, SHARED-FIX-002).** RH5531 today merges one target per accessor. RH5531-002 now lets one accessor hold several groups. The shape-rule code fixes share `WellKnownFixAllProviders.BatchFixer` (`TargetAttributeListShapeCodeFixProviderBase`), which computes each fix on the starting code and drops or mis-merges edits that touch the same stretch. RH5531 cannot be run on the new input yet, so this was measured on RH5524, which has the same base and the same merge (one real `FixAllContext`, document scope, on a one-parameter record):

| Lists | After one Fix All application | Holds |
|---|---|---|
| `[property: A] [field: A] [property: B] [field: B] int X` | `[property: A, B] [field: A] [field: B] int X` | no, `[field: B]` stays reported |
| `[property: A] [B] [property: D] [F] int X` | `[property: A, D] [B] [F] int X` | no |
| `[param: A] [property: B] [D] [param: B] [property: D] [F] int X` | `[param: A, D, B, F] [property: B] [property: D] int X` | no |
| `[property: A][field: A][property: B][field: B] int X` | `[property: A, B] [field: A, B]   int X` (three spaces) | no, the single fixes give one space (SHARED-ATTR-018) |
| `[property: A] [property: B] [field: A] [field: B] int X` | `[property: A, B] [field: A, B] int X` | yes |
| `[property: A] [property: B] [property: D] int X` | `[property: A, B, D] int X` | yes |
| two groups on two parameters | both merged | yes |

The single fix is right in every row (`scripts/apply-fix.sh RH5524`: fixed). The accessor counterparts are `int P { [return: A] [B] [return: D] [F] get; set; }`, `int P { get; [param: A] [return: B] [D] [param: B] [return: D] [method: F] set; }`, and `int P { [return: A][B][return: D][F] get; set; }`, expected after one application: `[return: A, D] [B, F] get;`, `[param: A, B] [return: B, D] [D, F] set;`, and `[return: A, D] [B, F] get;` (the formatter gives the same lists for the first two). No comment, directive, or code is lost. It breaks an unchanged requirement, so the expected value is decided. RH5524 has the defect on `main`; RH5529 shares the code.

**Existing tests that pin the old behavior and must change** (beside the `VerifyNoDiagnosticForParamAndTypevarListsOnEveryOtherOwner` tests of RH5505, RH5506, RH5513, RH5514, RH5530, RH5531, which the spec author names):

| Test | Input | New result |
|---|---|---|
| RH5530 `VerifyNoDiagnosticForSingleLineIndexerAccessorAttributeWithPropertyAttribute` | `this[int index] { [First] get { return index; } set { } }` | `[First]` reported |
| RH5530 `VerifyNoDiagnosticForSingleLineEventAccessorAttributeWithPropertyAttribute` | `Changed { [First] add { } remove { } }` | `[First]` reported |
| RH5530 `VerifyNoDiagnosticForCommentInsideAccessorAttributeListOfSingleLineProperty` | `{ [First /* c */] get; set; }` | reported and fixed: the comment inside the list is inside the accessor list; RH5527 reports `{ get; [return: A /* c */] set; }`, and FMT-BREAK-069 lays it out over several lines (decision 2 covers it) |
| RH5531 `VerifyDiagnosticWithoutCodeFixWhenCommentSitsBetweenOneLineAccessorLists` | `{ [A] /* c */ [B] get; set; }` | RH5531 silent; RH5530 reports `[B]` only (RH5527 does so on the `return:` variant; `[A]` is SHARED-ATTR-005's) |

**Candidate inputs.** "028" means an example of SHARED-ATTR-028.

| Class or matrix | Input | Expected | Existing test |
|---|---|---|---|
| Parents of the handled node (`TryResolveImplicitTarget`) | `param:`/`typevar:` on class, record, `record class`, struct, `record struct`, `union`, interface, enum, delegate, method, operator, conversion operator, finalizer, local function (in a method and top-level), constructor (instance, static), property, indexer, field, `const` field, enum member, event field, event with accessors, each accessor kind | placement and shape rule of the owner report; the fix keeps the specifier | none found; the silence tests above pin the reverse |
| same, owner without a target | `[param: A]` on an extension block (CS7014) or a broken member | no rule | none needed, does not compile |
| FC-003 | `param:` on a parameter, `typevar:` on a type parameter, both crossed, on a lambda | unchanged: RH5523, RH5524, RH5529, none | RH5523, RH5524, RH5529 tests tagged SHARED-ATTR-028; SHARED-ATTR-027 tests |
| Trivia in a gap, behind the list | `[param: A] /* c */ void M()`; `{ [A] /* c */ get => 1; }` | not reported (SHARED-ATTR-005) | pinned without the specifier and for a multi-line accessor list; none found on one line |
| Trivia between the brackets | `[param: A /* c */] void M()`; `[param: A, /* c */ B] void M()` | RH5513 reported and fixed; RH5514 reported, no fix | pinned without the specifier only |
| One line, body | both accessors attributed: `int Q { [A] get => 1; [B] set { } }`, `this[int i] { [A] get => _v; [B] set => _v = i; }`, `event E { [A] add { } [B] remove { } }` | all lists reported; one Fix All puts each following token on a line of its own (as RH5527 does) | none found |
| One line, body on the other accessor | `{ [A] get; set { } }`-shaped, `{ get => 1; [param: A] set { } }` | reported | the predicate is pinned in `AttributeTargetUtilitiesTests`; no rule test found |
| One line, mixed targets | `{ [return: A] [B] get => 1; }` | RH5527 reports the first, RH5530 the second | none found |
| One line, comment | comment in front of `}`, between accessors, in an accessor's modifiers (`private /* c */ set`) | RH5530 reports | none found |
| boundary | comment behind the accessor list, `int P { [A] get; set; } // c` | not reported | pinned for the predicate |
| FC-026 | `[param: A] int F2; [param: B] int F3;`; `[param: A] class N1 { } [param: B] class N2 { }` | as without the specifier (SHARED-ATTR-026) | pinned without the specifier |
| Merge, same target written differently | `{ [A] [type: B] [method: D] get; }` | `[method: D]` reported, merged to `[A, D] [type: B]` | `[A] [method: B]` and `[A] [type: B]` apart |
| Merge, unknown or ignored target | `[foo: A] [foo: B] get;`, `[type: A] [type: B] get;` | not reported | none found |
| Merge, first list holds a comma; three lists | `[return: A, B] [return: D] get;`, `[param: A] [param: B] [param: D] set;` | one list | method target only |
| Merge outside the exemption | `int⏎P { [return: A] [return: B] get; set; }`; the two lists in a multi-line accessor list | not reported by RH5531 | none found for other targets |
| Interface, abstract, partial member | `int P { [A] [B] get; [param: A] [param: B] set; }` in an interface | as an auto-property | RH5530 only |

FC-046: the sibling scan per list exists today for RH5524 and RH5531 and does not grow. The two matrices about removed tokens and documentation comments: the merge runs only where the accessor list holds no comment or directive, and the split keeps its guards, so no new cell.

## Surfaces

| Surface | Must change / must stay / not involved |
|---|---|
| `Reihitsu.Core` | must change: `TryResolveLayoutTarget` (and its summary). `HaveSameTarget` must stay: it keeps `param:` apart from the owner's target |
| Analyzers | must change: RH5530, RH5531 (exemption; RH5531 also the merge of every target). The other 20 rules change through the resolution only |
| Code fixes | must change: the scope and mode copies of RH5530 and RH5531; Fix All of the shape fixes (defect 1) |
| Formatter | must stay. `AttributeTargetFormattingShared.UsesParameterLayout` reads `TryResolveLayoutTarget`; with the owner's target it still answers "declaration layout" |
| RH5523, RH5524, RH5529 | must stay silent on declarations |
| Rule pages | RH5530 and RH5531 changed; the others not involved |
| CLI, Playground | not involved |

After the change nothing outside Core needs `IsAttributeListOnSingleLinePropertyAccessor`, and the placement base already applies the inline exemption RH5530 overrides for.

## Refuse option

Leaving the rules silent costs nothing and is what `main` does; the maintainer answered against it (2A, 3A, 4A). The class is rare (no corpus hit, two register entries), but the code is analyzer code, which *Special cases do not grow the source* does not limit, and it removes special cases rather than adding any. Declaring `param:`/`typevar:` lists on declarations unsupported deletes no special case and would refuse the legitimate `[param: AllowNull] set`, so it is no option.

For defect 1: withholding the merge does not help, because each single fix is safe. The existing helper is `DocumentOrderFixAllProvider`, which the placement base already uses for the same reason; it needs the analyzer instance per provider. A narrower choice, RH5531 alone, leaves RH5524 and RH5529 with the defect they have.

## Output questions

_None._ The comment inside an accessor's own list (table above) and the bodyless event (below) follow answer 2A: each gets what its `return:` variant gets.

## Internal choices

1. **SHARED-ATTR-006 names a property or indexer; the code, a Core test (`...ReturnsTrueForBodylessEventAccessor`), and the formatter (FMT-BREAK-032 names events) also exempt a one-line event without bodies.** The draft now builds on the narrower wording: RH5530-001 and RH5531-001 demand a report for `event Action E { [A] add; remove; }`, RH5527 and RH5530 are silent there today, and the formatter keeps the line and merges `[A] [B]` to `[A, B]`. The report would break SHARED-DIAG-010. `extern` does not make it compile either (CS0073), so only code that is being typed reaches it. Recommendation: write "property, indexer, or event" in SHARED-ATTR-006; the output stays as today, by answer 2A. This replaces the `register` follow-up in `00-lead.md`.
2. **Boundary stated twice as a list.** SHARED-ATTR-014 (second sentence), RH5530-001 (last sentence), and RH5531-001's `Why:` repeat which declarations are not exempt; the lists already miss case 1. The cause is "SHARED-ATTR-006 does not exempt the accessor's lists". Recommendation: keep that as the requirement and move the enumerations to the examples.
3. **Stale `Why:`** in FMT-BREAK-027: the rules "do not ask for an accessor's list on a line of its own while its property stands on one line". Now true only for an inline auto-property. Reword.
4. RH5528's page says every `return:` attribute gets its own list, while RH5531 now asks for `[return: A, B]` on a one-line auto-property. RH5531's page states its case, and rule pages leave corner cases out. Recommendation: leave RH5528's page.

## Issue goals

- The RH5523 join in the issue's first example, the RH5524/RH5529 merge on declarations, and the RH5528/RH5518 split on a one-line property are stale: `main` no longer does any of them. Drop them; nothing visible changes.
- The list of requirements to change (RH5502-001, RH5504-001, RH5523-001, SHARED-ATTR-002, and others) is a prescribed solution and partly wrong; the spec author's list replaces it. Nothing visible changes.

## Architecture findings

- **The analyzer and the code fix each decide which lists a rule checks and which shape it asks for.** `IsAttributeListInScope` and `ResolvePlacementMode`/`ResolveListShapeMode` are written in the analyzer bases and again in both code-fix bases, and again in RH5530 and RH5531 on both sides. The change has to alter each copy alike, above all RH5531's "every target, but only on an inline auto-property". A missed copy shows as a diagnostic without a fix, or a fix that merges another group than reported. The register holds this as `attribute-list-in-scope-check-three-copies.md`; the run touches the code anyway, so the cleanup may be an adjacent fix.
- Defect 1 is not structural: one Fix All provider is the wrong one for overlapping fixes.

## Follow-up candidates

- If defect 1 is repaired for RH5531 alone: RH5524 and RH5529 leave a diagnostic after one Fix All application on the first three rows of its table, against SHARED-FIX-002. No damage to user code; no corpus hit. Repairing the shared base removes the candidate.
