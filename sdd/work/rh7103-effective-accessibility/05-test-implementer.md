Role: test implementer
Commit: edf6f31
Verdict: tests written

This is a behavior change, so the tests are derived from the spec examples (SHARED-ORDACC-001 to SHARED-ORDACC-006, RH7102-001, RH7103-003/-006/-009, RH7109-001, RH7110-001/-005), the change doc's *Visible output changes* (sections 1 to 8), and the skeptic's candidate list (`03-skeptic.md`). My prompt carried no intended fix, cause, or verdict.

Every test was run on `edf6f31` plus the test changes, with no production change. 77 test cases fail today, and every failure is the change's own difference: a missing diagnostic, an extra diagnostic, or the fix moving the member to the old target. None fails on a compiler error or on layout. Each failing fix-result diff (below) differs only in the target. The other 447 cases in the four rules' test classes pass, and so do the architecture tests (281/281, `EveryRequirementOfAnEnforcedSpecIsCovered` included).

## Tests

New files, all in `tests/Reihitsu.Analyzer.Test/Ordering/`:
- `RH7102ConstantsMustAppearBeforeFieldsDefaultAccessibilityTests.cs` (`BatchCodeFixTestsBase`)
- `RH7103StaticElementsMustAppearBeforeInstanceElementsDefaultAccessibilityTests.cs` (`BatchCodeFixTestsBase`)
- `RH7109ReadonlyElementsMustAppearBeforeNonReadonlyElementsDefaultAccessibilityTests.cs` (`BatchCodeFixTestsBase`)
- `RH7110MembersMustBeOrderedByAccessibilityDefaultAccessibilityTests.cs` (`AnalyzerTestsBase`)

"Fails" means it fails today and must pass after the change. "Passes" means it passes today and must stay green, as stable valid code or as unchanged behavior.

### RH7102 (new class)
| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| ConstantsAfterFieldsWithoutModifierInAClassAndAnInterfaceAreReportedAndFixed | RH7102-001, SHARED-ORDACC-002 | `Verify(source, fixed)` | Fails (0 of 2 diagnostics) |
| PrivateConstantAfterFieldWithoutModifierIsReportedInEveryClassLikeDeclaration (class, struct, record, record class, record struct) | SHARED-ORDACC-002 | `Verify(source)` | Fails ×5 |
| PrivateConstantAfterFieldWithoutModifierInAUnionIsReported | SHARED-ORDACC-002 | `Verify` + `UnionSupport` | Fails |
| PublicConstantAfterFieldWithoutModifierInAClassIsNotReported | RH7102-001, SHARED-ORDACC-002 | `Verify(source)` | Passes |
| InternalConstantAfterFieldWithoutModifierInAnInterfaceIsNotReported | RH7102-001, SHARED-ORDACC-002 | `Verify(source)` | Passes |
| FixMovesAConstantWithoutModifierInFrontOfTheFirstPrivateField (LF, CRLF) | RH7102-005, SHARED-ORDACC-002 | `VerifyCodeFixWithEndOfLine` | Fails ×2: today `K` lands between `_x` and `_a` |
| AccessibilityModifierInAnExcludedBranchCountsAsAbsent | SHARED-ORDACC-002; FC-020 | `VerifyNoCodeFixIsOffered`, `VerifyWithPreprocessorSymbols("DEBUG")` | Fails: no diagnostic without `DEBUG` |
| FixAllCorrectsEveryDiagnostic (scenario `int _a; private const K; private int _b; const L;` → `K, L, _a, _b`) | SHARED-FIX-001, SHARED-FIX-002 (base) | base | Fails (1 of 2) |

### RH7103 (new class)
| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| CompoundAccessibilityWrittenInEitherKeywordOrderIsOneGroup | SHARED-ORDACC-001 | `Verify(source, fixed)` | Passes |
| PrivateStaticFieldAfterFieldWithoutModifierInAClassIsReportedAndFixed | SHARED-ORDACC-002, RH7103-003 | `Verify(source, fixed)` | Fails |
| PublicStaticMethodAfterMethodWithoutModifierInAnInterfaceIsReportedAndFixed | SHARED-ORDACC-002, RH7103-003 | `Verify(source, fixed)` | Fails |
| PrivateStaticFieldAfterFieldWithoutModifierIsReportedInEveryClassLikeDeclaration (×5) | SHARED-ORDACC-002 | `Verify(source)` | Fails ×5 |
| PrivateStaticMethodAfterMethodWithoutModifierInAUnionIsReported | SHARED-ORDACC-002 | `Verify` + `UnionSupport` | Fails |
| PublicStaticFieldAfterFieldWithoutModifierInAClassIsNotReported | SHARED-ORDACC-002, RH7103-003 | `Verify(source)` | Passes |
| PrivateStaticMethodAfterMethodWithoutModifierInAnInterfaceIsNotReported | SHARED-ORDACC-002, RH7103-003 | `Verify(source)` | Passes |
| PrivateStaticMethodAfterMethodWithoutModifierOfAClassNestedInAnInterfaceIsReported | SHARED-ORDACC-002; FC-002 | `Verify(source)` | Fails |
| PublicStaticMethodAfterMethodWithoutModifierOfAClassNestedInAnInterfaceIsNotReported | SHARED-ORDACC-002; FC-002 | `Verify(source)` | Passes |
| PrivateStaticMethodAfterPartialMethodWithoutModifierIsReportedAndFixed | SHARED-ORDACC-002 | `Verify(source, fixed)` | Fails |
| FixAllMovesStaticFieldsWithAndWithoutModifierInFrontOfTheFirstPrivateInstanceField | RH7103-003, RH7103-008 | `Verify(source, fixed)` | Fails (1 of 2) |
| FixMovesAStaticFieldWithoutModifierInFrontOfTheFirstPrivateInstanceField (LF, CRLF) | RH7103-006, SHARED-ORDACC-002 | `VerifyCodeFixWithEndOfLine` | Fails ×2: today `_b` lands between `_x` and `_a` |
| FixMovesAPrivateStaticFieldInFrontOfTheFirstInstanceFieldWithoutModifier | RH7103-006, SHARED-ORDACC-002 | `Verify(source, fixed)` | Fails: today `_b` lands between `_x` and `_a` |
| AccessibilityModifierInAnExcludedBranchCountsAsAbsent | SHARED-ORDACC-002; FC-020 | `VerifyNoCodeFixIsOffered`, `VerifyWithPreprocessorSymbols("DEBUG")` | Fails |
| StaticConstructorAfterInstanceConstructorsOfAnyAccessibilityIsReportedAndFixed (LF, CRLF) | RH7103-009, RH7103-001, SHARED-ORDACC-003 | `VerifyCodeFixWithEndOfLine` | Fails ×2 |
| StaticConstructorAfterAnInstanceConstructorOfEachAccessibilityIsReportedAndFixed (public, internal, protected internal, protected, private protected, private, none) | RH7103-009 | `Verify(source, fixed)` | Fails ×6; the no-modifier row passes |
| FixMovesTheStaticConstructorInFrontOfTheFirstInstanceConstructor (`private C(int)`, `C(string)`, `public C()`, `static C()`) | RH7103-009 | `Verify(source, fixed)` | Fails: today it lands in front of `C(string)` |
| StaticConstructorInFrontOfEveryInstanceConstructorIsNotReported | RH7103-009 | `Verify(source)` | Passes |
| StaticConstructorIsNotComparedWithAnInstanceConstructorOfAnotherRegion | RH7103-009 | `Verify(source)` | Passes |
| StaticConstructorAfterAnInstanceConstructorOfTheSameRegionIsReported | RH7103-009 | `Verify(source)` | Fails |
| ExplicitImplementationIsNotComparedWithMembersThatHaveAnAccessibility | SHARED-ORDACC-004 | `Verify(source)` | Passes |
| StaticExplicitImplementationAfterInstanceExplicitImplementationIsReportedAndFixed | SHARED-ORDACC-004 | `Verify(source, fixed)` | Passes (unchanged behavior, answer 1A of batch 2) |
| FixMovesAStaticExplicitImplementationInFrontOfTheFirstExplicitImplementation (`Run`, `I.M`, `J.S`) | RH7103-003, SHARED-ORDACC-004 | `Verify(source, fixed)` | Fails: today `J.S` lands in front of `Run` |
| StaticMethodWithoutModifierAfterExplicitImplementationIsNotReported | SHARED-ORDACC-004, RH7103-003 | `Verify(source)` | Fails (reported today; change doc §4) |
| StaticExplicitImplementationAfterInstanceMethodIsNotReported (public, private, none) | SHARED-ORDACC-004 | `Verify(source)` | The no-modifier row fails; the other two pass |
| StaticPropertyAfterExplicitPropertyImplementationIsNotReported | SHARED-ORDACC-004 | `Verify(source)` | Fails |
| StaticEventAfterExplicitEventImplementationIsNotReported | SHARED-ORDACC-004 | `Verify(source)` | Fails |
| NestedTypesAfterAnExtensionBlockAreNotReported | SHARED-ORDACC-005, RH7103-003 | `Verify(source)` | Fails |
| StaticNestedTypeWithoutModifierAfterAnExtensionBlockIsNotReported | SHARED-ORDACC-005 | `Verify(source)` | Fails |
| FixMovesAStaticNestedTypeInFrontOfTheInstanceNestedTypeBehindAnExtensionBlock | SHARED-ORDACC-005, RH7103-006 | `Verify(source, fixed)` | Fails: today `Cache` lands in front of the block |
| NestedTypesAfterAPartialTypeWithoutModifierWhoseOtherPartIsPublicAreNotReported | SHARED-ORDACC-006 | `Verify(source)` | Passes |
| StaticNestedTypeAfterASinglePartPartialTypeWithoutModifierIsNotReported | SHARED-ORDACC-006 | `Verify(source)` | Fails |
| StaticPartialTypeWithoutModifierAfterAnInstanceNestedTypeIsNotReported | SHARED-ORDACC-006 | `Verify(source)` | Fails |
| PrivateStaticNestedTypeAfterANonPartialNestedTypeWithoutModifierIsReportedAndFixed | SHARED-ORDACC-006, SHARED-ORDACC-002 | `Verify(source, fixed)` | Fails |
| StaticNestedTypeAfterAPartialTypeThatStatesItsAccessibilityIsReported | SHARED-ORDACC-006 | `Verify(source)` | Fails |
| FixMovesAStaticNestedTypeInFrontOfTheInstanceNestedTypeBehindAPartialTypeWithoutModifier | SHARED-ORDACC-006, RH7103-006 | `Verify(source, fixed)` | Fails: today `S` lands in front of `N` |
| FixAllCorrectsEveryDiagnostic (scenario: the SHARED-ORDACC-002 class + interface example) | SHARED-FIX-001, SHARED-FIX-002 (base) | base | Fails (0 of 2) |

### RH7109 (new class)
| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| PrivateReadonlyFieldAfterFieldWithoutModifierInAClassIsReportedAndFixed | RH7109-001, SHARED-ORDACC-002 | `Verify(source, fixed)` | Fails |
| PrivateReadonlyFieldAfterFieldWithoutModifierIsReportedInEveryClassLikeDeclaration (×5) | SHARED-ORDACC-002 | `Verify(source)` | Fails ×5 |
| PrivateStaticReadonlyFieldAfterStaticFieldWithoutModifierInAUnionIsReported | SHARED-ORDACC-002 | `Verify` + `UnionSupport` | Fails |
| PublicReadonlyFieldAfterFieldWithoutModifierInAClassIsNotReported | RH7109-001, SHARED-ORDACC-002 | `Verify(source)` | Passes |
| FixMovesAReadonlyFieldWithoutModifierInFrontOfTheFirstPrivateField (LF, CRLF) | RH7109-005, SHARED-ORDACC-002 | `VerifyCodeFixWithEndOfLine` | Fails ×2: today `_b` lands between `_x` and `_a` |
| AccessibilityModifierInAnExcludedBranchCountsAsAbsent | SHARED-ORDACC-002; FC-020 | `VerifyNoCodeFixIsOffered`, `VerifyWithPreprocessorSymbols("DEBUG")` | Fails |
| FixAllCorrectsEveryDiagnostic (scenario `int _a; private readonly _b; private int _c; readonly _d;` → `_b, _d, _a, _c`) | SHARED-FIX-001, SHARED-FIX-002 (base) | base | Fails (1 of 2) |

### RH7110 (new class)
| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| MembersAfterMembersWithoutModifierInAClassAndAnInterfaceAreReported | RH7110-001, SHARED-ORDACC-002 | `Verify(source)` | Fails (0 of 2) |
| MembersWithoutModifierInTheirDefaultPlaceAreNotReported | RH7110-001, SHARED-ORDACC-002 | `Verify(source)` | Passes |
| DefaultAccessibilityIsDecidedByTheDirectlyContainingType | SHARED-ORDACC-002; FC-002 | `Verify(source)` | Fails |
| PublicMethodAfterMethodWithoutModifierOfAClassNestedInAnInterfaceIsReported | SHARED-ORDACC-002; FC-002 | `Verify(source)` | Fails |
| PublicFieldAfterFieldWithoutModifierIsReportedInEveryClassLikeDeclaration (×5) | SHARED-ORDACC-002 | `Verify(source)` | Fails ×5 |
| PublicMethodAfterMethodWithoutModifierInAUnionIsReported | SHARED-ORDACC-002 | `Verify` + `UnionSupport` | Fails |
| PublicMethodAfterPartialMethodWithoutModifierIsReported | SHARED-ORDACC-002 | `Verify(source)` | Fails |
| AccessibilityModifierInAnExcludedBranchCountsAsAbsent | SHARED-ORDACC-002; FC-020 | `Verify`, `VerifyWithPreprocessorSymbols("DEBUG")` | Fails |
| PublicConstructorAfterStaticConstructorIsNotReported | SHARED-ORDACC-003, RH7110-005 | `Verify(source)` | Passes |
| StaticConstructorAfterPrivateConstructorIsNotReported | RH7110-005 | `Verify(source)` | Passes |
| InstanceConstructorsAreComparedAcrossAStaticConstructor | RH7110-005 | `Verify(source)` | Passes |
| StaticConstructorAndExplicitImplementationAreNotCompared | RH7110-005 | `Verify(source)` | Passes |
| ImplicitImplementationIsCompared | RH7110-005 | `Verify(source)` | Passes |
| ExplicitImplementationIsNotComparedWithMembersThatHaveAnAccessibility | SHARED-ORDACC-004 | `Verify(source)` | Passes |
| ExplicitImplementationAfterPrivateMethodIsNotReported | RH7110-005 | `Verify(source)` | Passes |
| Public{Property,Indexer,Event,Operator,ConversionOperator}After…ImplementationIsNotReported (5 tests) | RH7110-005, SHARED-ORDACC-004 | `Verify(source)` | Pass ×5 |
| NestedTypesAfterAnExtensionBlockAreNotReported | SHARED-ORDACC-005, RH7110-001 | `Verify(source)` | Passes |
| ExtensionBlockAfterAPrivateNestedTypeIsNotReported | SHARED-ORDACC-005 | `Verify(source)` | Passes |
| NestedTypesAreComparedAcrossAnExtensionBlock | SHARED-ORDACC-005 | `Verify(source)` | Fails |
| NestedTypesAfterAPartialTypeWithoutModifierWhoseOtherPartIsPublicAreNotReported | SHARED-ORDACC-006, RH7110-001 | `Verify(source)` | Passes |
| PublicNestedTypeAfterASinglePartPartialTypeWithoutModifierIsNotReported | SHARED-ORDACC-006 | `Verify(source)` | Passes |
| PartialTypeWithoutModifierAfterAPrivateNestedTypeIsNotReported | SHARED-ORDACC-006 | `Verify(source)` | Passes |
| PublicNestedTypeAfterANonPartialNestedTypeWithoutModifierIsReported | SHARED-ORDACC-006, SHARED-ORDACC-002 | `Verify(source)` | Fails |
| PublicNestedTypeAfterAPartialTypeThatStatesItsAccessibilityIsReported | SHARED-ORDACC-006 | `Verify(source)` | Passes |

### Existing tests changed
| Test | Change | Requirement | Expected now |
|---|---|---|---|
| `RH7102ConstantsMustAppearBeforeFieldsAnalyzerTests.PrivateConstantAfterFieldWithoutAccessibilityModifierIsNotReported` → `…IsReported` | Asserted the old "not reported" (untagged characterization). Now reported, and the fix moves `B` in front of `_a` | RH7102-001, SHARED-ORDACC-002 | Fails |
| `RH7109ReadonlyElementsMustAppearBeforeNonReadonlyElementsAnalyzerTests.ImplicitAndPrivateClassFieldsDoNotProduceDiagnostics` → `ImplicitAndPrivateClassFieldsAreOneGroup` | Asserted the old separate groups. Now reported and fixed | RH7109-001, SHARED-ORDACC-002 | Fails |
| `RH7110MembersMustBeOrderedByAccessibilityAnalyzerTests.MembersWithoutExplicitAccessibilityAreIgnored` → `MembersWithoutExplicitAccessibilityCountAsPrivate` | Asserted the old "ignored". Now `Run` is reported. Moved from the *Non-diagnostic cases* region to *Diagnostic cases* | RH7110-001, SHARED-ORDACC-002 | Fails |
| `RH7109ReadonlyElementsMustAppearBeforeNonReadonlyElementsAnalyzerTests.CompoundAccessibilitiesAreOneGroupRegardlessOfKeywordOrder` | Tag `SHARED-ORDACC-001` added; assertion unchanged | RH7109-001, SHARED-ORDACC-001 | Passes |

### Existing tests checked and left as they are
I found these with a Roslyn scan of every raw-string fixture in the seven RH7102/RH7103/RH7109/RH7110 test files. The scan (`/tmp/claude-0/-home-user-Reihitsu/21bbfe78-459d-5cfc-b969-a42ed5799fc0/scratchpad/scan/scan.cs`, outside the repository) lists every member without an accessibility modifier, every static constructor, explicit implementation, extension block, and partial type. Each hit was then read by hand:
- The RH7109 interface tests (`MixedImplicitAndExplicitPublicInterfaceFieldsAreDetectedAndFixedWhenSafe`, `ExplicitPublicMutableAndImplicitReadonlyInterfaceFieldsReportWithoutCodeFixWhenInitialized`, `OrderedReadonlyInterfaceFieldsDoNotProduceDiagnostics`, `ImplicitReadonlyBeforeExplicitPublicMutableInterfaceFieldDoesNotProduceDiagnostics`, `InterfaceConstantsDoNotProduceDiagnostics`, `ReadonlyInterfaceFieldInARegionAfterAMutableFieldOutsideEveryRegionIsNotReported`, `ReadonlyFieldsAfterFieldsOfTheirGroupAreReported`). In an interface, a field without a modifier is already public, so the outputs are unchanged.
- `RH7103…AnalyzerTests.StaticAbstractInterfaceMemberIsReported`. Both members are public in an interface, so the output is unchanged.
- `RH7103…AnalyzerTests.NoCodeFixWhenACrossedFieldIsStaticOnlyInAnExcludedBranchThatOpensInTheInitializerOfThePreviousField`. Without `DEBUG`, `int _b` becomes private. `_c` is still reported, the first group member is still `private int _a`, and the test asserts only that no fix is offered. Expected to stay green; run it after the implementation.
- `RH7103…AnalyzerTests.NoCodeFixWhenDirectiveFollowsAttributeList` and the RH7109 `{TAB}`/`{LF}` fixtures are scan false positives: the member states `public` or `private` once the placeholders are expanded or `DEBUG` is defined.

The only other test files that name the four rules are `AnalyzerPackageMetadataTests` and `RulesetTests` (metadata and ruleset, not outputs). No CLI or formatter test uses these rules.

### Core helper tests that pin the replaced helper (for the lead)
`tests/Reihitsu.Core.Test/OrderingDeclarationUtilitiesTests.cs` holds two untagged tests of the helper that decision 5 in `00-lead.md` replaces:
- `GetEffectiveAccessibilityGroupForReadonlyOrderingUsesInterfaceDefaults`: interface defaults. Consistent with SHARED-ORDACC-002.
- `GetEffectiveAccessibilityGroupForReadonlyOrderingKeepsNonInterfaceDefaults`: asserts `None` for a class field without a modifier, which SHARED-ORDACC-002 contradicts for every caller.

I left both unchanged. The replacement helper's signature is not decided yet, so any test I wrote against it would guess an API. If the helper is removed or retyped, these two tests stop compiling, or the second one asserts the old grouping. Their fate needs a decision through the lead: delete them, or retarget them to the new helper with the groups SHARED-ORDACC-002 states. The analyzer-level tests above carry the spec either way.

## Scenarios (bug fix)

Not applicable (behavior change).

## Not covered, and why

- **Trivia matrices (Trivia in a gap, Both sides of a removed token, Documentation-comment ownership): FC-004, FC-019, FC-021.** The change decides which pairs are compared and which member is the target. The move itself (`TypeMemberOrderingCodeFixProviderBase` and the move-safety helpers) is unchanged, and the SHARED-ORDER / SHARED-FIX tests in the same classes pin it. FC-020 is covered where the change does reach it: a modifier in an `#if` decides the group (four `AccessibilityModifierInAnExcludedBranchCountsAsAbsent` tests).
- **Parents matrix, *Form* axis (single-line versus multi-line).** The group depends only on a member's modifiers and its directly containing declaration, not on layout. The fixtures still span both: one-line fields and multi-line methods, constructors, and types.
- **One-element boundary of *Picking the last element*.** A type with one member has nothing to compare. Two-element cases are in most tests. The fix-target tests have three or more members (`_x, _a, _b`; four constructors; `Run, I.M, J.S`; block or partial type, then type, then type).
- **FC-007, cross-rule part (an RH7102/RH7103/RH7109 move raising RH7110).** `Verify` checks that each fix converges on its own rule (iterative and Fix All), not on other rules. The skeptic's argument, that the target has the moved member's accessibility, holds. A cross-rule harness is outside these classes.
- **FC-009, explicit operators and indexers for RH7103.** Operators are always static and indexers never are, so RH7103 never compares two of them. Explicit methods, properties, and events are covered for RH7103. All six explicit kinds are covered for RH7110.
- **FC-013 and FC-014.** No formatter phase judges member order (skeptic, `03-skeptic.md`).
- **FC-031 (stale XML summaries).** These are in production code, which is the auditor's check. No test can pin it.
- **Destructors.** At most one per type and never static. `DestructorsDoNotCrashAnalyzer` already pins that they are handled.
- **A `file` member.** SHARED-ORDACC-001 leaves it unspecified, and it does not compile.

## Commands

```shell
scripts/test.sh --project analyzer --filter "FullyQualifiedName~DefaultAccessibilityTests|FullyQualifiedName~PrivateConstantAfterFieldWithoutAccessibilityModifierIsReported|FullyQualifiedName~ImplicitAndPrivateClassFieldsAreOneGroup|FullyQualifiedName~MembersWithoutExplicitAccessibilityCountAsPrivate|FullyQualifiedName~CompoundAccessibilitiesAreOneGroupRegardlessOfKeywordOrder"
scripts/test.sh --project analyzer --filter "FullyQualifiedName~Ordering.RH7102|FullyQualifiedName~Ordering.RH7103|FullyQualifiedName~Ordering.RH7109|FullyQualifiedName~Ordering.RH7110"
scripts/test.sh --project core --filter "FullyQualifiedName~OrderingDeclarationUtilitiesTests"
scripts/test.sh --project architecture
```

Today: the second command reports 77 failed and 447 passed. The 77 failures are the new or rewritten tests marked "Fails" above, and no other test fails.

## Follow-up candidates

_None._ Note for the validator, not a follow-up: the repository's own sources may gain RH7102/RH7103/RH7109/RH7110 diagnostics under the new grouping, for example interface members without a modifier, or a static constructor behind an instance constructor. The self-hosting run will show them.
