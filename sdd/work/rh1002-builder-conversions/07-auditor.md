Role: auditor
Commit: a4b834f52322c1ce9942c6430bda7d75942b8da7
Verdict: pass

The prompt carried no intended fix, suspected cause, or hoped-for verdict.

## Scope

Full audit. Head a4b834f5 (checked out, clean tree). Base origin/main 5b674b59, confirmed with `git ls-remote origin refs/heads/main` and merged (`git merge-base --is-ancestor`). The diff matches the handovers:
- one production file: `RH1002…Analyzer.cs`, +32 lines, a new private `IsBuilderConversion` and one call site;
- one new test class: `RH1002…BuilderConversionTests.cs`, 17 tests;
- the RH1002 spec (RH1002-001 pointer, RH1002-007 added), `requirement-ids.txt`, the change doc, and `sdd/work/`.

`scripts/lane-check.sh behavior-change`: confirmed.

## Findings
| # | Severity | Location | Failure class | Repeats | Scope relation | What goes wrong | Suggested change |
|---|---|---|---|---|---|---|---|

_N/A — no confirmed finding._

## Guard scope
| Decision | Inspected span | Counterpart predicate | Agreement | Verdict |
|---|---|---|---|---|
| Exempt the call (RH1002-007) | Only the bound method symbol. It is unreduced through `ReducedFrom`; the check takes its name, requires exactly one parameter, and requires that the parameter type be named `Builder` and nested in a type whose `OriginalDefinition` is `ImmutableHashSet`1` (for `ToImmutableHashSet`) or `ImmutableDictionary`2` (for `ToImmutableDictionary`). The guard runs after `IsRelevantContainingType`, so only methods of the BCL static classes reach it. | RH1002-007's qualifier "binds to the overload that takes only a builder" (FC-002). The receiver's static type is not inspected, so a builder seen as `IEnumerable<T>` binds to the sequence overload and stays reported. | Agree. Neither sequence overload passes: `IEnumerable<T>` with or without a comparer, or the selector overloads, which take 2–4 parameters. A cross-mapped name, such as `ToImmutableHashSet` with a dictionary builder, cannot pass because the name switch selects the type. A user-defined `ToImmutableHashSet(Builder)` is rejected earlier by the containing-type check. Static calls, reduced calls, explicit type arguments, named arguments, and `?.` all reach the same symbol. The query-clause path (`invocationExpression == null`) binds only `GroupBy`, `Join`, and `GroupJoin`, which the name switch rejects. | ok |

## Policy ownership
| Policy | Owners found by rg | Verdict |
|---|---|---|
| Which builder conversion RH1002 reports | `rg -n 'ToImmutableHashSet\|ToImmutableDictionary\|\.Builder\b\|"Builder"' src`. Outside RH1002, the hits are ordinary call sites in other analyzers and tooling, plus `ImmutableArray<…>.Builder` parameters in `CasingCodeFixProviderBase{T}.cs`. None of them decides the policy. `StructEqualityPerformanceAnalyzerBase`, `EqualityComparerArgumentUtilities`, and RH1001 have no builder or conversion logic. The only owner is `RH1002…Analyzer.IsBuilderConversion`. | one owner, ok |

## Assertion adequacy
| Test | Invariant | Falsifying observation | Helper | Verdict |
|---|---|---|---|---|
| `VerifyBuilderConversionRequirementExample` | RH1002-007 example verbatim: exactly the 4 marked diagnostics | An extra diagnostic on any builder-overload call, or a missing one on `CreateBuilder<S>`, the sequence overloads, or `ToFrozenSet` | `Verify` + `Diagnostics(id, MessageFormat, 4)`: exact set with markup locations and message | ok |
| The 7 not-reported RH1002-007 tests (custom-comparer builder; created without a comparer; parameter, field, or `ToBuilder()`; static form; null-conditional; explicit type arguments; enclosing expressions) | No diagnostic on a builder-overload call, for every call form, parent, nesting level, and the multi-line form | Any diagnostic other than the marked creations | `Verify(source)` asserts that there is no diagnostic, or an exact marked set | ok |
| The 5 still-reported RH1002-007 tests (sequence overload with a non-custom comparer; selector overload; builder seen as a sequence; other conversions; immutable collection, including the nested outer call) | Every neighbour of the boundary stays reported at its exact span (FC-003) | A missing diagnostic, or one at another span | exact `Diagnostics(…, n)` | ok |
| `VerifySequenceOverloadOnBuilderWithCustomComparerIsNotReported`, `…EquatableStruct…`, `…DictionaryBuilderWithStructValue…`, `VerifyToImmutableOnBuilderIsNotReported` | Unchanged neighbours (SHARED-EQUAL-002, SHARED-EQUAL-001, RH1002-002, RH1002-001) stay unreported | Any diagnostic | `Verify(source)` | ok |

FC-035 does not apply. 03-test-implementer recorded the failing counts before 639ae43, and each of them was caused only by the extra builder-overload diagnostics.

## Failure classes dismissed
- FC-001, FC-002, FC-003: traced under *Guard scope*. Both sides of the boundary are tested.
- FC-015: one owner (*Policy ownership*).
- FC-016: siblings are covered. Both builder kinds are covered in every call form. Per the skeptic's reflection probe, the two overloads are the only static methods of the five classes that take a builder. RH1001 judges declarations, not this call.
- FC-027 (*Parents of the handled node*): the decision reads only the bound symbol. The test still covers a field initializer, an arrow body, `return`, `yield return`, an argument, a lambda body, an interpolation, nesting, and the two-line form. Simple-name call forms (`IdentifierNameSyntax`, `GenericNameSyntax`) cannot bind to an extension method; the skeptic got CS0103.
- FC-031: `CheckIfDiagnosticShouldBeReported`'s summary is generic and stays true. The summary of `IsBuilderConversion` describes its code. The comments contain no `TODO` and no tracker numbers.
- FC-017, FC-033, FC-034, FC-035: see *Assertion adequacy*. The issue's input is tested verbatim (`VerifyConversionOfBuilderCreatedWithCustomComparerIsNotReported`, first and chained lines).
- FC-004 to FC-014, FC-018 to FC-026, FC-028 to FC-030, FC-036, FC-038 to FC-043: these classes need a rewrite, a code fix, Fix All, a formatter phase, trivia, a rename, or the precheck. RH1002 has no code fix, and the change touches no formatter and no token gap.
- FC-032: the change compiles nothing that the formatter or code fixes depend on.
- FC-037: no proof of a text-only change is claimed.
- FC-044: the guard reads the compiler's bound overload and models nothing.
- Considered and dismissed: `GetTypeByMetadataName` returns null when a compilation defines `ImmutableHashSet`1` twice. Then `IsBuilderConversion` would be false. But the same ambiguity also makes `IsRelevantContainingType` fail for the static class, so the call is not reported at all and the two checks cannot diverge in a way that reports. No caller-relevant input was found.

## Checks 1, 7, 9, 10, 11
- Check 1 (specs): RH1002-007 and the RH1002-001 pointer hold for every cell 1–17 the skeptic listed. The issue's input, its option A, and its "Done when" are all addressed.
- Check 7 (code quality): the change adds no public member and no new type. The cost is one name switch per relevant call before any lookup, and the switch returns early for every other method name.
- Check 9 (scope): the diff stays within the run's scope, and the lane check is confirmed.
- Check 10 (visible output): every changed or new expected value is demanded by the maintainer's answer to output question 1 (option A, recorded in `00-lead.md` *Maintainer answers* and in the change doc *Decisions*), or by unchanged RH1002-001, RH1002-002, SHARED-EQUAL-001, and SHARED-EQUAL-002. The rule page is unchanged, consistent with `create-rule-doc`, which keeps rule-specific exceptions off the page.
- Check 11 (special cases): the new code serves no rare input class and adds no special case.

## Architecture findings
_None._

## Hints
_None._

## Follow-up candidates
_None_ beyond those already in `00-lead.md` (the exception paragraphs on the RH1002 rule page, and the size of the RH1002 test class).
