Role: auditor
Commit: 6676e782ecf36562777e310f71e08e8f0b89ad6c
Verdict: findings

The prompt carried no intended fix, suspected cause, or hoped-for verdict to set aside.

## Scope

Full audit. Head `6676e782ecf36562777e310f71e08e8f0b89ad6c` (checked out, clean tree). Base `origin/main` `9be4ad2b9c65d558c1822536c309e10a1c84c310` is an ancestor of the head, so it is merged. The diff against the base is what handovers 01 to 07 describe: one production file (`RH2001PrivateAutoPropertiesShouldNotBeUsedAnalyzer`), three test files, the RH2001 spec, the ledger, the change doc, the rule page, and `sdd/work/`. `scripts/lane-check.sh behavior-change`: confirmed. Issue: thoenissen/Reihitsu#1299. Maintainer answers: #1251 Q4/Q5 and the run's 1A/2A, all recorded in `00-lead.md`.

Fixtures were run with `scripts/apply-fix.sh RH2001` and `scripts/compile-fixture.sh` in the session scratchpad, written byte-exact with `printf` and checked with `grep`, then deleted.

## Findings
| # | Severity | Location | Failure class | Repeats | Scope relation | What goes wrong | Suggested change |
|---|---|---|---|---|---|---|---|
| 1 | high | `RH2001PrivateAutoPropertiesShouldNotBeUsedAnalyzer.IsFieldAssignedValue` (`right.Identifier.Text == "value"`); `sdd/specs/analyzer/RH2001.md` RH2001-013, second paragraph ("the parameter written `@value` … are other forms") | FC-023, FC-002 (spec against spec) | – | PR-introduced | The check compares the setter parameter by its spelling. That breaks **SHARED-DIAG-002**, which `sdd/README.md` applies to every rule whether or not the spec lists it: "A name written with `@` MUST give the same result as the same name written without them." Neither the spec, the change doc, nor any handover names SHARED-DIAG-002, so the maintainer answered 1A without seeing the conflict. Failing members: (a) `private int P { get => field; set => field = @value; }` is not reported, while the same property with `value` is reported (`no-diagnostic` vs `no-fix-offered`, LF and CRLF). (b) `set => field = value;` compiles and binds to the same parameter, but it is not reported (`no-diagnostic`, constructed). Members that hold: `@field` and `this.field` bind to a member, so they are not the same name (tests `VerifyGetterReadingAMemberNamedFieldIsNotReported`). `field` is not the `field` keyword (CS0103), so no compiling input exists. A related set of members departs from **SHARED-DIAG-005**, if that requirement applies to a check of "is the accessor exactly `field`": `(field)`, `(value)`, `field!`, `value!`. The change doc's *Decisions* records the rejection of SHARED-DIAG-005, but the spec text of RH2001-013 does not name it, and `Uses` lists neither requirement. | The lead decides one option. (A) Keep 1A: RH2001-013 states that it departs from SHARED-DIAG-002 for `value` (and from SHARED-DIAG-005, if it applies) and why, and `Uses` gains the IDs. Tell the maintainer that the `@value` cell of 1A goes against a requirement that holds for every other rule. (B) Follow SHARED-DIAG-002: compare `ValueText`, so `@value` and `value` are reported. That flips a cell the maintainer answered, so it is an output question. Either way, (a) and (b) are decided together, because one comparison decides both. |
| 2 | medium | `RH2001PrivateAutoPropertiesShouldNotBeUsedAnalyzer.AccessorAddsNoLogic`, `accessor.Body == null && accessor.ExpressionBody == null` | FC-015 | – | PR-introduced | This is a private copy of `Reihitsu.Core.SyntaxNodeUtilities.IsAccessorWithoutBody`. That helper, through `IsAutoPropertyAccessorList`, is documented as "the one statement of that test for the analyzers, the code fixes, and the formatter". The skeptic (02, *Surfaces*) named this exact copy as FC-015 before it was written. It behaves the same today, and the diff gives no reason for the copy. The counterpart code fix keeps an older inline copy in `IsSupportedPropertyShape` (`accessor.Body != null \|\| accessor.ExpressionBody != null`). | Call `SyntaxNodeUtilities.IsAccessorWithoutBody(accessor)`. Whether the code fix's copy is switched as an adjacent fix is the lead's call. |
| 3 | low | `documentation/rules/RH2001.md`, Description, first paragraph | FC-031 (doc vs behavior) | – | PR-introduced | The page says a `field` property is flagged when every accessor with a body is "exactly `get => field;` or `set => field = value;`, or their block-bodied forms", and that one "written in any other form" is compliant. RH2001-013 and the tests also report `init => field = value;` / `init { field = value; }` (`VerifyInitAccessorWithoutLogicIsReported`, spec example `Name`) and the property expression body `=> field;` (`Plain`). As written, the page calls `private string Name { get => field; init => field = value; } = "";` compliant, but it is reported. This only touches documentation and cannot reach compiled behavior. | Name the `init` form and the property's `=> field;` next to the `get`/`set` forms, or drop the exhaustive "any other form" clause. |

## Guard scope
| Decision | Inspected span | Counterpart predicate | Agreement | Verdict |
|---|---|---|---|---|
| Attribute list exempts the property (RH2001-002) | `PropertyDeclarationSyntax.AttributeLists`, plus `AttributeLists` of every accessor, checked before the bodiless early return. So `[X] get => field;` is exempt (`VerifyAttributeExemptsAPropertyUsingFieldKeyword`) | Code fix `IsSupportedPropertyShape`: the same two spans. Before the change, the analyzer read `GetAttributes()` (property-targeted only) | Same spans, both syntactic. Excluded `#if` lists count as absent in both | holds |
| `partial` exempts the property | `Modifiers` of the one declaring syntax reference | All parts of a partial property carry `partial`; SHARED-DIAG-004/012 do not apply because the rule never reports it | Agree. P1–P5 and the two-document case are tested | holds |
| Accessor adds no logic (RH2001-013) | Per accessor: no body; `get` expression body or the single `return` expression of kind `FieldExpression`; `set`/`init` expression body or the single expression statement `SimpleAssignment(FieldExpression, IdentifierName "value")`; property expression body of kind `FieldExpression` | Code fix: any body or expression body withholds the fix (RH2001-014). `IsAutoProperty` requires a backing field | Every reported bodied property gets no fix. `FieldExpression` exists only where a backing field exists (C# 13 boundary tested) | holds |
| "is the parameter `value`" | `IdentifierName.Identifier.Text` | SHARED-DIAG-002 (compare by value, `ValueText`) | Disagree for `@value` and `value` | finding #1 |
| Accessor has no body | `Body == null && ExpressionBody == null`, inline | `SyntaxNodeUtilities.IsAccessorWithoutBody` | Same span and boundary, but a second owner | finding #2 |
| Private, not an explicit implementation, has a backing field | Symbol, unchanged except for the order | — | unchanged | holds |

## Policy ownership
| Policy | Owners found by rg | Verdict |
|---|---|---|
| Accessor without a body | `SyntaxNodeUtilities.IsAccessorWithoutBody` / `IsAutoPropertyAccessorList` (Core; used by RH5408, `AttributeTargetUtilities`, `OrderingDeclarationUtilities`); new inline copy in `RH2001…Analyzer.AccessorAddsNoLogic`; pre-existing inline copy in `RH2001…CodeFixProvider.IsSupportedPropertyShape` | finding #2 |
| Property has a backing field | `PropertySymbolExtensions.IsAutoProperty` only (`rg "IsAutoProperty"`) | one owner |
| `field` keyword use (`FieldExpression`) | only `RH2001…Analyzer` (`rg "FieldExpression" src`) | one owner |
| Attribute exemption | `RH2001…Analyzer.AddsNoLogic`/`AccessorAddsNoLogic`, and the code fix's `IsSupportedPropertyShape` refusal | Both are the same syntactic spans, so they agree. The fix's copy is now a refusal that no reported diagnostic reaches (see Hints) |
| Name comparison by value | repository convention `Identifier.ValueText` (RH41xx, RH4001 and others); RH2001 uses `.Text` | finding #1 |

## Assertion adequacy
| Test | Invariant | Falsifying observation | Helper | Verdict |
|---|---|---|---|---|
| `FieldKeywordTests` "not reported" tests (`…WithLogicIsNotReported`, `…OtherFormsIsNotReported`, `…GetterExpressionsOtherThanField…`, `…AccessorBlocksOtherThanOneStatement…`, `…SetterExpressionsOtherThanFieldAssignedValue…`, `…AccessorWithLogic…EveryPosition`, `…MemberNamedField…`, partial tests) | No RH2001 diagnostic on any of the listed properties | Any diagnostic: exact diagnostic set. All failed before the production change (04), so none is vacuous under the test language version | `Verify` | adequate |
| `FieldKeywordTests` "reported" tests (spec example, block/expression/init/set-only/multi-line/parents/readonly/comments/`#pragma`/`#if false`/`#if DEBUG`) | Exactly these diagnostics, and no code action | A missing or extra diagnostic, or a registered action | `VerifyNoCodeFixIsOffered` (analyzer set plus no action) | adequate |
| `VerifyConditionalAccessorBodyIs{Reported,NotReported}…` | Judged per build (SHARED-DIAG-008) | A verdict that does not change with `DEBUG` | `VerifyNoCodeFixIsOffered(…, "DEBUG")` / `VerifyWithPreprocessorSymbols` | adequate |
| `VerifyFieldIdentifierUnderCSharp13IsNotReported` / `…FieldKeywordNextToAMemberNamedFieldIsReported` | Under C# 13 there is no backing field; under C# 14 the keyword counts | Reported under 13, or not under 14 | language-version transform | adequate |
| `AttributeListTests` (A2–A10, spec example) | Each attribute position exempts; the plain neighbour stays reported (FC-003) | The attributed property reported, or the plain one not | `Verify`, `VerifyWithPreprocessorSymbols` | adequate. The `#if` "reported" rows are analyzer-only, but this run does not change the fix's withholding there |
| Fix All: `VerifyFixAllSkipsThePropertiesWithAnAccessorBody`, and both `GetFixAllScenario` overrides | Fix All converts the auto-properties only; withheld and exempt properties are kept | A changed or extra property, or a missing diagnostic | `Verify(source, fixed)` with markup allowed; `FixAllCorrectsEveryDiagnostic` | adequate |
| Flipped/retagged tests in `AnalyzerTests` | The issue's instances (FC-034: exact shapes) | as above | `Verify` / `VerifyNoCodeFixIsOffered` | adequate |

## Failure classes dismissed
- FC-001: the attribute and logic checks cover the property and every accessor, in every position (A7, `…EveryPosition`).
- FC-002: "the `field` keyword" is the `FieldExpression` kind, "exactly one statement" is `Count == 1`, and "every accessor" is `All`. The `value` qualifier is finding #1.
- FC-003: both sides are tested for attribute/none, one/two statements, `field`/other, C# 13/14, partial/non-partial, and partial type/partial member.
- FC-016: the exemptions for non-private, explicit, and extern properties survive (`VerifyNonPrivateExplicitAndExternPropertiesAreNotReported`).
- FC-044: nothing models a compiler result. Every decision is syntax per build or a symbol fact.
- FC-004, FC-005, FC-019, FC-020, FC-021, matrix *Trivia in a gap*: no edit. In the judged accessor bodies, `/* */`, `/** */`, own-line and end-of-line `//`, `#pragma`, `#if false`, and `#if DEBUG` in both builds are tested. `#region` reads the same trivia as `#pragma`.
- FC-006, FC-022, FC-026, FC-036, matrices *Both sides of a removed token*, *Documentation-comment ownership*, *Tokens that touch*, *Picking the last element*: no rewrite, literal, rename, or positional pick.
- FC-024: partial (one document and two), explicit, and static interface members are tested.
- FC-025: the property expression body is covered. Indexers reach `SymbolKind.Property`, but they are `IndexerDeclarationSyntax` without a backing field, so they are not reported, as before.
- FC-027, matrix *Parents of the handled node*: class, nested, struct, record, record struct, and interface are tested, along with multi-line forms.
- FC-007, FC-008, FC-009, FC-018, FC-030: the code fix is unchanged. Every RH2001-013 property is asserted with no action, and Fix All is tested across exempt, withheld, and fixed properties.
- FC-010 to FC-014, FC-028, FC-029, tab matrix: no formatter change. RH2001 is a design rule that no phase judges.
- FC-038 to FC-043: no unsupported shape.
- FC-017, FC-033, FC-034, FC-035: see *Assertion adequacy*. The tests failed first on exactly the expected difference, and the issue's shapes are used verbatim.
- FC-031: the changed XML summaries in the analyzer and the tests describe the new behavior. The rule-page mismatch is finding #3.
- FC-032: the implementer's and cleaner's results are from after the production change. No formatter change.
- FC-037: not a text-only claim.

## Architecture findings
Finding #2: a shared helper and a private copy of it. The decision "an accessor has no body" is owned by `SyntaxNodeUtilities.IsAccessorWithoutBody` (Core), restated in `RH2001PrivateAutoPropertiesShouldNotBeUsedAnalyzer.AccessorAddsNoLogic` (this diff), and restated in `RH2001PrivateAutoPropertiesShouldNotBeUsedCodeFixProvider.IsSupportedPropertyShape` (pre-existing). No input shows them disagreeing today. A narrow fix (calling the helper) is one line.

## Hints
- The code fix's attribute refusals in `IsSupportedPropertyShape` (property `AttributeLists`, accessor `AttributeLists`) and `.WithAttributeLists(node.AttributeLists)` in `TryCreateFieldDeclaration` no longer reach any diagnostic the analyzer reports, because the analyzer now exempts the same spans. This is harmless defense, not a finding.
- `symbol.DeclaringSyntaxReferences.Length == 1` looks like it is always true for a source property, the partial definition included, so it serves as an index guard. The `partial` modifier check does the exempting. Not traced in the Roslyn source.
- Handover 01 says SHARED-DIAG-005 "is not referenced wholesale". `sdd/README.md` applies `shared/diagnostics.md` to every rule whether or not the rule's spec references it, so any departure needs stating in the spec (part of #1).

## Follow-up candidates
_None._ The code fix's inline body check is part of #2, as a counterpart of the run's component.
