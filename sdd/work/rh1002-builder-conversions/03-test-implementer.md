Role: test implementer
Commit: 42844e83
Verdict: tests written

The prompt carried no intended fix, suspected cause, or hoped-for verdict. It stated that the maintainer chose option A; `00-lead.md` records the same answer, and the expected values below come from RH1002-007, its example, and the change doc written from that answer.

All tests are in the new class `RH1002TypesUsedForEqualityComparisonMustImplementEqualityMembersBuilderConversionTests` (`tests/Reihitsu.Analyzer.Test/Performance/RH1002TypesUsedForEqualityComparisonMustImplementEqualityMembersBuilderConversionTests.cs`). They are not in the existing RH1002 test class because that class is at 2456 lines of a 3000-line limit: adding them there failed the build with RH2111 (3033 lines). A separate class per concern has precedents: `RH7110MembersMustBeOrderedByAccessibilityExtensionBlockTests` and `RH2009MethodsShouldNotExceedTheComplexityLimitInitializerTests`. Every test uses `Verify(source[, Diagnostics(…, MessageFormat, n)])` from `AnalyzerTestsBase<TAnalyzer>`.

## Tests
| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `VerifyBuilderConversionRequirementExample` (the RH1002-007 example, verbatim) | RH1002-007 | `Verify` | fail: expected 4, actual 9; the 5 extra are the builder-overload calls on lines 14–18 |
| `VerifyConversionOfBuilderCreatedWithCustomComparerIsNotReported` (the issue's input: local and chain, set and dictionary, one line and split over two lines) | RH1002-007; FC-027 form axis | `Verify` | fail: expected 0, actual 6 |
| `VerifyBuilderCreatedWithoutComparerIsReportedOnlyAtItsCreation` (`CreateBuilder<S>()`, `CreateBuilder<S, int>()`, `CreateBuilder(EqualityComparer<S>.Default)` then converted) | RH1002-007; FC-003 | `Verify` | fail: expected 3 (creations), actual 6 |
| `VerifyConversionOfBuilderFromParameterFieldOrToBuilderIsNotReported` (parameter, field, `this.` field, `ToBuilder()`; set and dictionary) | RH1002-007 | `Verify` | fail: expected 0, actual 6 |
| `VerifyStaticCallOfBuilderOverloadIsNotReported` (positional and `builder:` named argument; set and dictionary) | RH1002-007; FC-016 | `Verify` | fail: expected 0, actual 4 |
| `VerifyNullConditionalCallOfBuilderOverloadIsNotReported` | RH1002-007; FC-016 | `Verify` | fail: expected 0, actual 2 |
| `VerifyBuilderOverloadWithExplicitTypeArgumentsIsNotReported` (extension and static, set and dictionary) | RH1002-007; FC-016 | `Verify` | fail: expected 0, actual 4 |
| `VerifyBuilderOverloadIsNotReportedInAnyEnclosingExpression` (field initializer, arrow body, return, yield return, argument, lambda body, interpolation, a builder overload nested in a builder overload) | RH1002-007; FC-027 (*Parents of the handled node*) | `Verify` | fail: expected 0, actual 9 |
| `VerifyConversionOfImmutableCollectionIsReported` (`set.ToImmutableHashSet()`, `map.ToImmutableDictionary()`, `setBuilder.ToImmutableHashSet().ToImmutableHashSet()` with only the outer call reported) | RH1002-007; FC-002, FC-003 | `Verify` | fail: expected 3, actual 4; the extra is the inner builder call (13,32) |
| `VerifySequenceOverloadOnBuilderWithNonCustomComparerIsReported` (`EqualityComparer<S>.Default`, `null`, `(IEqualityComparer<S>)null`, static form with a comparer) | RH1002-007; FC-002, FC-003 | `Verify` | pass (5 diagnostics) |
| `VerifySelectorOverloadOnDictionaryBuilderIsReported` (without a comparer and with `EqualityComparer<S>.Default`) | RH1002-007; FC-002 | `Verify` | pass (2) |
| `VerifyBuilderSeenAsSequenceIsReported` (local of type `IEnumerable<S>`, cast to it, cast to a pair sequence) | RH1002-007; FC-002 | `Verify` | pass (3) |
| `VerifyOtherConversionsOfBuilderAreReported` (`ToFrozenSet`, `ToHashSet`, `ToFrozenDictionary`, `ToDictionary`) | RH1002-007; FC-016 | `Verify` | pass (4) |
| `VerifySequenceOverloadOnBuilderWithCustomComparerIsNotReported` | SHARED-EQUAL-002 | `Verify` | pass |
| `VerifyConversionOfBuilderOfEquatableStructIsNotReported` | SHARED-EQUAL-001 | `Verify` | pass |
| `VerifyConversionOfDictionaryBuilderWithStructValueIsNotReported` | RH1002-002 | `Verify` | pass |
| `VerifyToImmutableOnBuilderIsNotReported` | RH1002-001 | `Verify` | pass |

Every failing test fails only on extra diagnostics at builder-overload calls. I checked the reported spans against the fixtures, and every expected diagnostic is present at its marked span. The 8 passing tests pin the neighbours that must stay. The whole RH1002 filter gives 89 tests: 80 passed, 9 failed, and the 9 failures are the ones listed above. `scripts/test.sh --project architecture` gives 282 passed. RH1002-007 is now covered, and the earlier `RequirementCoverageTests` failure is gone.

## Scenarios (bug fix)
_N/A._ This is a behavior change.

## Not covered, and why
- **Existing tests that assert a changed output.** I searched the test projects with `rg` for `RH1002`, `ToImmutableHashSet`, `ToImmutableDictionary`, and `Builder`. No test asserts a builder-overload call. The only `ToImmutableHashSet()`/`ToImmutableDictionary()` calls in the existing RH1002 class are on `IEnumerable<…>` fields (sequence overloads), and they stay as they are. No existing test is changed.
- **Skeptic cells.** All 17 are covered: 1–9 by the not-reported tests, 10–14 by the reported tests, and 15–17 by the last four tests.
- **`using static` / simple-name call forms (`IdentifierNameSyntax`, `GenericNameSyntax`).** They cannot bind to the builder overloads: extension methods are not imported as simple names. The skeptic's `scripts/compile-fixture.sh` run gave CS0103. Without a binding there is no input.
- **Line endings, formatter, code fix, Fix All (FC-007 to FC-014, FC-019 to FC-021, FC-028, FC-029).** RH1002 has no code fix, no formatter phase judges the construct, and the change touches no token gap. The analyzer decision reads the bound method symbol, not the layout, so a CRLF variant reaches the same code.
- **FC-004 to FC-006, FC-018, FC-022 to FC-026, FC-036, FC-038 to FC-043.** These cover rewrites, trivia, renames, and unsupported shapes. The change makes none of them.
- **FC-031.** This covers XML summaries of the changed analyzer methods. It is a check on the implementation, not a test.
- **Element-position matrices.** They do not apply: the rule does not pick an element by its position.

## Commands
```shell
scripts/test.sh --project analyzer --filter "FullyQualifiedName~RH1002TypesUsedForEqualityComparisonMustImplementEqualityMembersBuilderConversionTests"
scripts/test.sh --project analyzer --filter "FullyQualifiedName~RH1002TypesUsedForEqualityComparisonMustImplementEqualityMembers"
scripts/test.sh --project architecture
```

## Follow-up candidates
- The existing class `RH1002TypesUsedForEqualityComparisonMustImplementEqualityMembersAnalyzerTests` is 2456 lines in its type body, close to the RH2111 limit of 3000. The next RH1002 change will have to split it as well. Splitting it by requirement is an optional cleanup that changes no visible output.
