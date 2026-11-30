Role: test implementer
Commit: 9c3f55c
Verdict: tests written

My prompt carried no intended fix, no suspected cause, and no hoped-for verdict.

All new tests are in `tests/Reihitsu.Analyzer.Test/Ordering/RH7105DeclarationKeywordsMustFollowOrderAnalyzerTests.cs` and `tests/Reihitsu.Analyzer.Test/Ordering/RH7106ProtectedMustComeBeforeInternalAnalyzerTests.cs`. Each class also gets a private helper, `FindToken(root, kind, index)`, which picks the location for a single-fix application. I took every expected value from the spec examples and from the normative text of SHARED-MODORDER-001/002/003, RH7105-001/003/004, and RH7106-003/004. None came from running code.

I ran the tests on 9c3f55c with no production change: 61 fail and 4 pass, the four marked "passes now" below. Each failure is the missing behavior itself. Either the diagnostic count mismatches (expected N, actual 0, or actual 1 where only the property or method is reported today), or a single-fix assertion fails because the accessor's fix rewrote the property. No failure lists a compiler error in its actual diagnostics, so every source compiles. The canonical-order outputs compile too, as the passing "not reported" tests show.

## Tests
| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| RH7105 `EnumDestructorLocalFunctionAndAccessorAreReported` (spec example) | SHARED-MODORDER-001, RH7105-001, RH7105-003 | `Verify(source, AllowUnsafe)` | fails (4 expected, 0 actual) |
| RH7105 `EnumDestructorLocalFunctionAndAccessorAreFixed` (spec example, also Fix All) | RH7105-004, SHARED-MODORDER-002 | `Verify(source, fixed, AllowUnsafe)` | fails |
| RH7105 `EnumDestructorLocalFunctionAndAccessorInTheCanonicalOrderAreNotReported` | RH7105-002 | `Verify(source)` | passes now |
| RH7105 `ExternLocalFunctionAndReadonlyAccessorsAreReportedAndFixed` (`extern static` local function, `readonly internal get`, indexer `readonly private get`) | SHARED-MODORDER-001, RH7105-001, RH7105-003, RH7105-004 | `Verify` | fails |
| RH7105 `AccessorAndPropertyAreJudgedApart` (spec judged-apart example, struct part) | SHARED-MODORDER-001, RH7105-004 | `Verify` | fails (1 of 2) |
| RH7105 `MisorderedPropertyWithAnAccessorInOrderIsFixedWithoutTheAccessor` (judged-apart cell 2, two-modifier accessor in order) | SHARED-MODORDER-001, RH7105-004 | `Verify` | passes now; must stay |
| RH7105 `MisorderedPropertyAndItsMisorderedAccessorAreEachReportedAndFixedApart` (cell 3; single fix on each diagnostic, FC-009; Fix All, FC-008) | SHARED-MODORDER-001, RH7105-004 | `Verify` + `TryApplyCodeFixAtAsync` | fails |
| RH7105 `MisorderedMethodAndItsMisorderedLocalFunctionAreEachReportedAndFixedApart` (cells 4/5; FC-008, FC-009) | SHARED-MODORDER-001, RH7105-004 | `Verify` + `TryApplyCodeFixAtAsync` | fails (1 of 2) |
| RH7105 `NestedLocalFunctionsAreEachReportedAndFixedApart` (cell 6; FC-027 nesting) | SHARED-MODORDER-001, RH7105-004 | `Verify` + `TryApplyCodeFixAtAsync` | fails |
| RH7105 `LocalFunctionsInEveryEnclosingScopeAreReportedAndFixed` (constructor, property getter, lambda body, switch section; FC-016/FC-027) | SHARED-MODORDER-001, RH7105-001, RH7105-004 | `Verify` | fails |
| RH7105 `LocalFunctionInTopLevelStatementsIsReportedAndFixed` (global statement) | SHARED-MODORDER-001, RH7105-004 | `Verify`, `OutputKind.ConsoleApplication` | fails |
| RH7105 `AccessorsInEveryEnclosingDeclarationAreReportedAndFixed` (record struct, indexer with block bodies, multi-line accessor list) | SHARED-MODORDER-001, RH7105-001, RH7105-004 | `Verify` | fails |
| RH7105 `LineBreakBetweenTheModifiersOfALocalFunctionAndAnAccessorDoesNotWithholdTheFix` (Trivia "none", modifiers on two lines) | SHARED-MODORDER-002, RH7105-004 | `Verify` | fails |
| RH7105 `FixOfALocalFunctionKeepsTheLineEndings` (LF, CRLF; FC-033) | RH7105-004, SHARED-MODORDER-002 | `VerifyCodeFixWithEndOfLine` | fails |
| RH7105 `FixOfAnAccessorKeepsTheLineEndings` (LF, CRLF; FC-033) | RH7105-004, SHARED-MODORDER-002 | `VerifyCodeFixWithEndOfLine` | fails |
| RH7105 `TriviaBetweenTheModifiersOfALocalFunctionKeepsTheReportAndWithholdsTheFix` (10 rows: `/* */`, `/** */`, end-of-line `//`, `#pragma`, empty `#if X`, excluded modifier in `#if NEVER` between the modifiers; `/* */`, `//` line, `#pragma`, `#if X` between the last modifier and the return type; each with and without `X`; FC-004/005/019/020/021) | SHARED-MODORDER-003, RH7105-004 | `VerifyNoCodeFixIsOffered` | fails (no diagnostic) |
| RH7105 `TriviaBetweenTheModifiersOfAnAccessorKeepsTheReportAndWithholdsTheFix` (9 rows, as above, gap before the accessor keyword) | SHARED-MODORDER-003, RH7105-004 | `VerifyNoCodeFixIsOffered` | fails |
| RH7105 `CommentOrAttributeInFrontOfTheFirstModifierOfALocalFunctionOrAccessorStaysInFront` (`///` and `/** */` in front of a local function; `[A]` in front; `[A]` then `/** c */` in front of the first modifier; `//` line before an accessor; `[A]` on an accessor; documentation mode Diagnose and None; FC-040) | SHARED-MODORDER-002, SHARED-MODORDER-003 | `Verify` with a documentation-mode transform | fails |
| RH7105 `AccessorOfEachPartOfAPartialPropertyIsReportedAndFixedOnItsOwn` (FC-024) | SHARED-MODORDER-001, SHARED-DIAG-004, RH7105-004 | `Verify` | fails |
| RH7105 `AccessorOfTheDefiningPartOfAPartialPropertyIsReportedWhenTheImplementingPartIsInAnotherFile` (FC-024, the defining-part risk the skeptic named) | SHARED-MODORDER-001, SHARED-DIAG-004 | `Verify` with a second source | fails |
| RH7105 `EnumWithACompoundAccessibilityIsFixedWithoutChangingTheAccessibilityOrder` (FC-007, RH7105 half of the convergence) | RH7105-004 | `Verify` | fails |
| RH7105 `ParameterAndAnonymousFunctionModifiersAreNotReported` (non-goals: `this ref`, `scoped ref`, `ref readonly`, `async static` lambda, `async static delegate`) | — (non-goal, no requirement) | `Verify(source)` | passes now; must stay |
| RH7106 `EnumAndAccessorsAreReported` (spec example) | SHARED-MODORDER-001, RH7106-001, RH7106-003 | `Verify(source)` | fails |
| RH7106 `EnumAndAccessorsAreFixed` (spec example, also Fix All) | RH7106-004, SHARED-MODORDER-002 | `Verify` | fails |
| RH7106 `EnumAndAccessorsInTheCanonicalOrderAreNotReported` (enum, `set`, `init`, indexer) | RH7106-002 | `Verify(source)` | passes now |
| RH7106 `AccessorAndPropertyAreJudgedApart` (spec judged-apart example, A/B/R) | SHARED-MODORDER-001, RH7106-001 | `Verify(source)` | fails (2 of 4) |
| RH7106 `AccessorAndPropertyAreFixedApart` (B with an in-order `private protected set`; R both misordered; FC-008) | SHARED-MODORDER-001, RH7106-004 | `Verify` | fails |
| RH7106 `FixOfEachDiagnosticOfAPropertyAndItsAccessorChangesOnlyItsOwnModifiers` (FC-009) | SHARED-MODORDER-001, RH7106-004 | `TryApplyCodeFixAtAsync` | fails: the fix at the accessor's `private` rewrote the property |
| RH7106 `AccessorsInEveryEnclosingDeclarationAreReportedAndFixed` (interface default-implemented accessor, abstract property, `init`, record, multi-line accessor list) | SHARED-MODORDER-001, RH7106-001, RH7106-004 | `Verify` | fails |
| RH7106 `LineBreakBetweenTheKeywordsOfAnAccessorDoesNotWithholdTheFix` | SHARED-MODORDER-002, RH7106-004 | `Verify` | fails |
| RH7106 `FixOfAnAccessorKeepsTheLineEndings` (LF, CRLF) | RH7106-004, SHARED-MODORDER-002 | `VerifyCodeFixWithEndOfLine` | fails |
| RH7106 `TriviaBetweenTheKeywordsOfAnAccessorKeepsTheReportAndWithholdsTheFix` (9 rows, as for RH7105) | SHARED-MODORDER-003, RH7106-004 | `VerifyNoCodeFixIsOffered` | fails |
| RH7106 `CommentOrAttributeInFrontOfTheFirstKeywordOfAnAccessorStaysInFront` (`[A]`; `//` line plus `/** c */` in front of the first keyword) | SHARED-MODORDER-002, SHARED-MODORDER-003 | `Verify` | fails |
| RH7106 `AccessorOfEachPartOfAPartialPropertyAndIndexerIsReportedAndFixedOnItsOwn` (both parts misordered; only the implementing part; partial indexer; FC-024) | SHARED-MODORDER-001, SHARED-DIAG-004, RH7106-004 | `Verify` | fails |
| RH7106 `AccessorOfTheDefiningPartOfAPartialPropertyIsReportedWhenTheImplementingPartIsInAnotherFile` | SHARED-MODORDER-001, SHARED-DIAG-004 | `Verify` with a second source | fails |
| RH7106 `EnumWithNewIsSwappedInPlace` (FC-007, RH7106 half: `internal protected new` gives `protected internal new`, `new internal protected` gives `new protected internal`) | RH7106-004 | `Verify` | fails |

Together, the two FC-007 tests show that `new internal protected enum` converges to `protected internal new enum` whichever fix runs first.

## Not covered, and why
- **Existing tests whose asserted output changes:** none. I ran `rg` over `tests/` for every changed shape (`internal protected set|get|init`, `protected private set|get`, `readonly private|internal get|set`, `async static`, `new <access> enum`, `unsafe extern ~`, `internal protected enum`). Only formatter tests (`JoinSeparatorTests`, `LambdaModifierAnchorTests`) and RH5408 tests hold such shapes. Those tests run other rules or the formatter, not RH7105/RH7106, so they stay unchanged. No RH7105 or RH7106 test asserted that one of these kinds goes unreported.
- **RH2004/RH7107 behavior (decision 4):** their fixes use private `TryGetMemberDeclaration` copies (`RH2004AccessModifierMustBeDeclaredCodeFixProvider.cs:73`, `RH7107PropertyAccessorsMustFollowOrderCodeFixProvider.cs:81`). Only `ModifierOrderingCodeFixProviderBase` calls `OrderingDeclarationUtilities.TryGetMemberDeclaration`, so their own test classes keep pinning their behavior. `tests/Reihitsu.Core.Test/OrderingDeclarationUtilitiesTests.cs` covers the shared lookup directly. If the implementer changes that lookup, these are the tests to keep green.
- **Enum and destructor guard cells:** both are `MemberDeclarationSyntax` and take the existing member path. The member trivia tests (`CommentAfterAModifierWithholdsTheFix`, `PragmaDirectiveInFrontOfALaterModifierWithholdsTheFix`, `DirectiveBehindTheLastModifierWithholdsTheFix`, `CommentBetweenTheLastModifierAndTheTypeWithholdsTheFix`, `ConditionalDirectiveInFrontOfALaterModifierKeepsTheReportAndWithholdsTheFix`) pin those cells, as the skeptic noted. Each kind has a reporting test and a fix test.
- **RH7105 property and accessor both misordered in a class:** this cannot compile. An accessor's RH7105 pair is `readonly` plus `private`/`internal`, which is legal only in a struct. The struct case uses `unsafe public` (CS8657 rules out the `static` shape from decision 6, so no test uses it).
- **RH7106 on a destructor or local function:** neither can carry an accessibility (change doc).
- **Extension-block accessors:** none can carry two modifiers. `protected` is illegal in a static class and `readonly` is legal only on struct accessors, so no misordered list exists to test. `add`/`remove` accessors cannot carry modifiers (CS1609).
- **Picking the last element, Tokens that touch, Both sides of a removed token:** not applicable, as `02-skeptic.md` states. No positional pick changes, the fix writes explicit single spaces, and no token is removed.
- **Formatter parity, idempotency, FC-010 to FC-014, FC-028:** the formatter is not involved (02-skeptic.md, Surfaces). Its self-hosting scan already runs in CI.
- **FC-018, FC-022, FC-023, FC-036:** no rename, literal, or identifier handling is involved.
- **Unsupported shapes (FC-038 to FC-043):** the run declares no shape unsupported.

## Commands
```shell
scripts/test.sh --project analyzer --filter "FullyQualifiedName~Reihitsu.Analyzer.Test.Ordering.RH7105DeclarationKeywordsMustFollowOrderAnalyzerTests|FullyQualifiedName~Reihitsu.Analyzer.Test.Ordering.RH7106ProtectedMustComeBeforeInternalAnalyzerTests"
scripts/test.sh --project architecture
```
The architecture run passed (281/281) with the new tests and tags in place.

## Follow-up candidates
_None._
