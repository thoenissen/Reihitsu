Role: auditor
Commit: 9acee9359380d76386b2eadafffaaf63315902c1
Verdict: findings

The prompt carried no intended fix, suspected cause, or hoped-for verdict.

## Scope

Head `9acee9359380d76386b2eadafffaaf63315902c1`, base `origin/main` `dedcf3135b256798707d15ddecea0a54cc586388` (equal to `git ls-remote` and to the merge base). Full audit of the whole diff, first audit of the run. `scripts/lane-check.sh behavior-change`: `LANE CHECK: confirmed`.

The production code meets every requirement of the change; both findings are in the tests. Run at the head with `scripts/apply-fix.sh`, LF and CRLF, on fixtures outside the repository:

- `--diagnostics-only` for each of the five rules on a named and an unnamed `<param>` and `<typeparam>` and a `<value>` in front of a namespace, an accessor, a parameter, and a local function: no diagnostic in any of the 20 cells.
- `--diagnostics-only` for each of the five rules on `D(int a, __arglist)`, an `init` indexer with `@index`, a comment behind code, an `operator ++` and an instance `operator +=`, a property that uses `field`, and positional records with a parameter named `value` and with an unnamed first element: as SHARED-DOC-015, -016, and -021 state.
- The RH8202 fix on 12 comments of new kinds (type with an attribute, field and enum member behind code, one-line `/** */`, element over several lines above `#if`, nested in `<remarks>`, two elements in one comment, extension block and its member, no end tag, end tag of another name): ten fixed as SHARED-DOC-018 states, the two without an end tag of their own withheld (SHARED-DOC-017), no other text lost.

The issue's four instances and its "Done when" items are met. The two items taken from thoenissen/Reihitsu#1449 (`value` on an indexer with a setter, RH8202 on explicit implementations) are met.

## Findings
| # | Severity | Location | Failure class | Repeats | Scope relation | What goes wrong | Suggested change |
|---|---|---|---|---|---|---|---|
| 1 | medium | `tests/Reihitsu.Analyzer.Test/Documentation/`, `VerifySpecificationExampleIgnoresCommentsWithoutDocumentationEntry` in the test classes of RH8110, RH8109, RH8103, RH8102, and RH8202 | FC-017 | – | same requirement | All five tests use the same SHARED-DOC-020 example, but most places in it hold no element the tested rule judges, so the test cannot fail there. RH8110: the source holds no unnamed `<typeparam>` at all, so the test passes whatever the rule does. By rule and place (namespace, accessor, parameter, local function), covered / uncovered: RH8110 none / all four; RH8109 parameter / the other three; RH8103 local function / the other three; RH8102 and RH8202 namespace and accessor / parameter and local function. No other test covers the 13 uncovered cells. The code holds in all 20 (see *Scope*), so only the tests are weak. | Give each rule a test in which each of the four places holds an element that rule would report. The specification example and its tests can stay. |
| 2 | low | `tests/Reihitsu.Analyzer.Test/Documentation/RH8202ValueTagMustNotBeUsedAnalyzerTests.cs`, summaries of `VerifySpecificationExampleReportsElementsOnExtensionBlocks`, `VerifyDiagnosticForValueElementOnEveryKindOfType`, `…OnFieldsConstructorsAndEvents`, `…OnEachPartAndMergedExtensionBlock`, `…OnEachPartOfPartialUnion` | FC-031 | – | PR-introduced | "and removed by the code fix" is appended behind a clause it does not belong to. The first reads "… is reported on an extension block, and correct elements are not and removed by the code fix", which does not say what the test checks; the others have the same misplaced ending ("nested and file-local types included and removed by the code fix"). Comment only. | Reword, for example "… is reported on an extension block and removed by the code fix, and correct elements are not reported". |

## Guard scope
| Decision | Inspected span | Counterpart predicate | Agreement | Verdict |
|---|---|---|---|---|
| Which declarations the five rules check | `DocumentationEntryKinds`: 20 syntax kinds, registered by all five | SHARED-DOC-020, and every `MemberDeclarationSyntax` kind with a documentation entry | Same set; a namespace and a global statement are left out, and accessors, parameters, and local functions are not member declarations | agrees |
| Which parameters exist | the declaration's own parameter list in `GetParameters`; a union has none, an extension block has its receiver | SHARED-DOC-015; RH8101 and RH8104 use the same helper or node with `ParameterOwnerKinds` | `GetParameters` is unchanged, so the counterparts report as before | agrees |
| Whether a parameter has a name | the kind of `ParameterSyntax.Identifier` (`IdentifierToken`) | SHARED-DOC-015: receiver without a name and `__arglist` | Both give no name and keep the position; a verbatim identifier gives its value | agrees |
| Whether `value` is a parameter | `set` or `init` in the accessor list of a `BasePropertyDeclarationSyntax` | SHARED-DOC-021; the compiler binds `value` through the property's own set method | An event has only `add` and `remove`; an expression-bodied and a get-only property have none; each part of a partial property writes its accessors | agrees |
| Early return without elements | the top-level elements of the first documentation comment | the removed early return on an empty parameter list | A declaration without parameters now reaches the pairing; no comment gives an empty list | agrees |
| RH8202 on an explicit implementation | no predicate any more (`NeedsDocumentation` dropped) | `NeedsDocumentation` in RH8101, RH8105, RH8108, RH8030, and `SplitElementDocumentationAnalyzerBase` | They still use it for their own exemption (SHARED-DOC-009) | agrees |
| Whether the RH8202 fix is offered | `CanRewriteElement` on the reported element, unchanged | the reported location of the analyzer | Reads the comment, not the declaration, so the new kinds change nothing | agrees |

## Policy ownership
| Policy | Owners found by rg | Verdict |
|---|---|---|
| Checked declarations (SHARED-DOC-020) | `DocumentationAnalysisUtilities.DocumentationEntryKinds`; five registrations, no private list | one owner |
| Pairing by position (SHARED-DOC-015) | `DocumentationAnalysisUtilities.GetMismatchedElements`; callers RH8102, RH8109 | one owner; the former two copies are gone |
| Element without a name (SHARED-DOC-016) | `DocumentationAnalysisUtilities.GetUnnamedElements`; callers RH8103, RH8110 | one owner |
| `value` of a setter (SHARED-DOC-021) | `DocumentationAnalysisUtilities.GetDescribableParameterNames`; the other `SetAccessorDeclaration` hits decide nothing about parameters | one owner |
| A parameter is documented by name (SHARED-DOC-012) | RH8032, RH8033, RH8101, RH8108 | another decision (a set of names over the expanded documentation), untouched and already in `squad/deferred/param-name-matching-copies.md` |

## Assertion adequacy

All tests use `AnalyzerTestsBase.Verify`, which compares the count, ID, message, and marked span of every diagnostic, or `Verify(source, fixedSource)`, which also compares the exact text after the fix and after Fix All. The tests are grouped by invariant.

| Test | Invariant | Falsifying observation | Helper | Verdict |
|---|---|---|---|---|
| The kind tests of the five rules (`…OnEveryKindOfType`, `…OnEveryEnumMember`, `…OnFieldsConstructorsAndEvents`, `…OnPropertiesMethodsAndOperators`, `…OnEveryKindOfExplicitImplementation`, `…OnExtensionBlocks`, unions) | every kind of SHARED-DOC-020 is checked, once per element | a kind missing from the list, or one report per variable of a field | exact spans | adequate |
| `…OnEachPartAndMergedExtensionBlock`, `…OnEachPartOfPartialUnion`, the partial-type and partial-method tests | each part and each merged block is judged on its own | a report on one part only, or against another part's list | exact spans | adequate |
| `VerifySpecificationExampleIgnoresCommentsWithoutDocumentationEntry` (five classes) | a comment without a documentation entry is not reported | a report in one of the four places | no diagnostic expected | weak: finding 1 |
| `VerifySpecificationExampleCountsSetterValueAsLastParameter`, `…ReportsMisplacedSetterValue`, `VerifySetterValueIsParameter…`, `VerifyDiagnosticForValueElementWithoutSetter…` | `value` is the last parameter, only with `set` or `init` | a report on a correct `value`, or none on a misplaced or surplus one | exact spans, both sides of the boundary | adequate |
| `…ReportsParameterElementOfUnnamedReceiver`, `…NamingArgumentList`, `VerifyParameterElementsOfExtensionBlock…`, `VerifyTypeParameterElementsOfExtensionBlock…` | receiver, type parameters of a block, and parameters without a name | the token text compared as a name, or a lost position | exact spans | adequate |
| `…WithoutParametersAreReportedOneByOne`, `…WithoutTypeParametersAreReportedOneByOne`, `VerifyEveryFormOfUnnamed…` | named, unnamed, and nested elements on a declaration without a list | one missed or additional element | exact spans | adequate |
| The RH8202 tests with a fixed source, LF and CRLF | the element is removed with its lines, on every new kind and by Fix All | any other text in the output | exact text | adequate |
| `VerifyValueElementOnMethodIsJudgedByItsPlace` | one report per comment, top level first, samples skipped | a second report, or one in a sample | exact spans | adequate |
| The RH8101, RH8104, RH8108, RH8111, and RH8203 tests | rules that share a list or helper do not widen | a new report on an extension block, an enum member, or `value` | no additional diagnostic; three of the five also hold a reported control | adequate |

## Failure classes dismissed

Traced and holding: FC-001, FC-002, FC-003 (*Guard scope*; setter with and without, position before, at, and behind the last), FC-015 and FC-016 (*Policy ownership*), FC-007 and FC-008 (fix run and Fix All tests), FC-009 (the fix always removes text), FC-023 (`@class`, `@index`), FC-024 (partial, explicit, file-local, static interface members), FC-034 (the issue's own instances are tests), and *Parents of the handled node* with the declaration kind as its axis.

- FC-004, FC-005, FC-019, FC-020, FC-021, FC-022, FC-026, FC-030 — the RH8202 edit is unchanged and removes text inside the documentation comment only; the other four rules have no fix.
- FC-006, FC-018, FC-025, FC-027, FC-029, FC-036, FC-044, FC-045 — no code is rewritten or renamed, no expression or type is read, and no compiler result is modelled: the guards read the declaration's own syntax.
- FC-010, FC-011, FC-012, FC-013, FC-014, FC-028 — no formatter code changes, the fix does not call the formatter, and the formatter does not judge which elements a comment holds.
- FC-038, FC-039, FC-041, FC-042, FC-043 — no shape is declared unsupported; FC-040 is retired.
- FC-032 — the test results were gathered after the last compiled change (58d5f9d); every later commit changes only `sdd/work/`.
- FC-033, FC-035 — no bug reproduction; the expected values were written before the implementation and follow from the specs and answers.
- FC-037 — no text-only proof is claimed.
- FC-046 — one pass over the top-level elements of one comment and one over the parameter list; no recursion, no comparison of pairs.

The other matrices do not apply: no token is removed, moved, or built, no declaration is moved, and no column is computed.

Visible output (check 10): every changed or added expected value follows from answers 1A to 5A, S1A, or S2A, the answers of thoenissen/Reihitsu#1195 and thoenissen/Reihitsu#1199, thoenissen/Reihitsu#1449 (decision 1), the answered patterns of decisions 7 and 8, or an unchanged requirement. The five rule pages hold the texts of section 9 of the change doc. No open output question. Checks 9 and 11: no edit outside the scope; the change adds no special case to a code fix or the formatter.

## Architecture findings

_None._ The two copies the skeptic reported are now one helper each.

## Hints

- `sdd/specs/shared/diagnostics.md`, SHARED-DIAG-004, second paragraph: the list of texts now ends in "…, and the documentation comment that one part … `<inheritdoc>`, and the elements of the documentation comment …", with two final "and"s. The meaning is clear.

## Follow-up candidates

_None._ The RH8104 case of `03-skeptic.md` is already in `00-lead.md`.
