Role: auditor
Commit: 7c44cfaf43a8d31fb92caee0ea2c4daa3bd5c396
Verdict: pass, text cleanup

My prompt carried no intended fix, suspected cause, or hoped-for verdict.

## Scope

This is a full audit of head 7c44cfa against base `origin/main` 2857c2008c8e34ed450bd5358e9509e772325873.

- The checkout is at the head, the tree is clean, and `origin/main` is an ancestor of HEAD.
- The diff is what handovers 02 to 08 describe. The production change is one file: `src/Reihitsu.Analyzer/Rules/Design/RH2009MethodsShouldNotExceedTheComplexityLimitAnalyzer.cs`, +57/−8. The rest of the diff is the two RH2009 test classes, the RH2009 spec, `requirement-ids.txt`, the change doc, `documentation/rules/RH2009.md`, `documentation/cognitive-complexity.md`, and `sdd/work/`.
- The issue is thoroughly checked: thoenissen/Reihitsu#1916 (`agent-filed`).
- The issue's proposal (judge each lambda on its own, report it on `=>`) was replaced by maintainer answers 1A, 2A, and A in `00-lead.md`. The spec, the change doc, and the code follow those answers. The issue's purpose is met: complex code behind `=` no longer escapes the limit. A `Closes` link fits.

## Findings
| # | Severity | Location | Failure class | Repeats | Scope relation | What goes wrong | Suggested change |
|---|---|---|---|---|---|---|---|
| 1 | low | `src/Reihitsu.Analyzer/Core/CognitiveComplexityWalker.cs`, `Compute`, `<param name="body">`; `src/Reihitsu.Analyzer/Core/MemberBodyUtilities.cs`, class summary | FC-031 | – | PR-introduced | Two comments in counterpart files describe behavior from before the change. **(a)** `Compute` documents `body` as "Block body, or the expression of an expression body". Its new caller `Judge` passes an initializer's value, and `Judge`'s own param doc already lists "or the value of an initializer". **(b)** The `MemberBodyUtilities` summary calls the class "the one owner of which members the rules that judge a member's body judge" and says "a property or indexer with an accessor list, is not judged". RH2009 now also judges fields, events, and properties with an accessor list by their initializer (`Level`, `{ get; } = …`), and that selection lives in `RH2009…Analyzer.TryGetInitializer`, not here. Comments only: neither reaches compiled behavior, diagnostics, or rule metadata. | **(a)** Add the value of a field, event, or property initializer to the `body` param doc. **(b)** Narrow the summary to the bodies it owns, for example by saying that RH2009 judges initializers itself (RH2009-007). |

## Guard scope
| Decision | Inspected span | Counterpart predicate | Agreement | Verdict |
|---|---|---|---|---|
| A variable is a member judged by its initializer (RH2009-007) | `VariableDeclaratorSyntax { Parent.Parent: FieldDeclarationSyntax or EventFieldDeclarationSyntax }`, the grandparent of the declarator | RH2009-005: locals, top-level locals, and `for`/`using`/`fixed` declarators count toward their body or toward nothing. RH2009 non-goal: enum member values | Agree. The grandparent of a local, top-level, `for`, `using`, or `fixed` declarator is a statement node. An enum member is not a declarator. A fixed-size buffer has no initializer. Field and event-field declarations are the only member declarations that hold a `VariableDeclarationSyntax`. Tested: `LambdaInLocalDeclarationCountsTowardTheMethodOnly`, `LambdaInTopLevelLocalDeclarationIsNotJudged`, `EnumMemberValueIsNotJudged` | ok |
| A property is judged by its initializer | `PropertyDeclarationSyntax.Initializer` | `MemberBodyUtilities.TryGetBody` for a property: `ExpressionBody` only. Accessors are judged through the accessor kinds | Agree, and the two are disjoint. An initializer and an expression body cannot coexist on one property in valid code. A property with an accessor list gets no body from `TryGetBody`, so it is judged once by its initializer, and each accessor is judged by its own body (`PropertyWithInitializerAndAccessorBodiesIsJudgedByEach`: two diagnostics, not summed) | ok |
| The condition is the initializer, not its content | `initializer != null` | RH2009-007, "a field, event, or property without an initializer is not judged" | Agree. Both sides are tested: `_count`, `Total`, and `First` have no initializer, and `_start` and `Mode` have one without a lambda | ok |
| Compare with the limit, and the no-nesting exception | `Judge`: `hasNestedStructure && ExceedsLimit` | The pre-change `OnMember` code, moved byte-for-byte into `Judge` | One owner for both paths | ok |
| No recursion in an initializer | `member: null` from `OnInitializer` | `OnMember`: a symbol only for a method or local function | Agree. `Factorial` at limit 5 (not reported) and limit 4 (5) pins it. The walker resolves `Factorial(…)` to `Func<,>.Invoke`, not to the field | ok |

## Policy ownership
| Policy | Owners found by rg | Verdict |
|---|---|---|
| Which members' bodies are judged, and their name token | `MemberBodyUtilities.MemberKinds`/`TryGetBody`. Consumers: RH2008 (line 46/57) and RH2009 `OnMember` | One owner, unchanged |
| Which initializers are judged, and their name token | `RH2009…Analyzer.TryGetInitializer` only. `rg "FieldDeclarationSyntax or EventFieldDeclarationSyntax\|EqualsValueClauseSyntax" src/Reihitsu.Analyzer` finds no other member-selection owner | One owner. The decision is disjoint from the body selection, and lead decision 9 placed it in the analyzer. The stale `MemberBodyUtilities` summary is finding #1 (b) |
| Cognitive-complexity scoring | `CognitiveComplexityWalker.Compute`, whose only caller is `Judge` | One owner, reused unchanged |
| Limit comparison and reporting | `Judge`, called by `OnMember` and `OnInitializer` | One owner. The private copy in `OnMember` was removed |

## Assertion adequacy
Every test below uses the verifier with exact markup locations and the exact message, which carries the complexity and the limit. The verifier fails on any extra or missing diagnostic.

| Test | Invariant | Falsifying observation | Helper | Verdict |
|---|---|---|---|---|
| `FieldInitializerLambdaIsReportedOnTheFieldAgainstTheDefaultLimit` | Spec `Score`: 21/15 on the field name | No diagnostic, a wrong score (16 if nesting starts at 0), or a location on `=>` | `VerifyComplexity`, no config | adequate |
| `ConstFieldPropertyAndEventAreJudgedByTheirInitializers` | `Mode` 3, `Next` 5, `Changed` 5. `_start` (no nesting), `_count`, and `Total` (no initializer) not reported | A missing kind, or a diagnostic on the unreported members | `VerifyComplexity` | adequate |
| `EveryLambdaOfOneInitializerCountsTowardItsMember` | `Handlers` 18 | Any per-lambda judgment (9) | `VerifyComplexity` | adequate |
| `VariablesOfOneDeclarationAreNotSummed` / `…ReportedEachWithItsOwnComplexity` / `SeparateDeclarationsAreNotSummed` | Answer A: per variable, 9 each, each on its own name | Summing to 18 at limit 15, or a diagnostic on the wrong identifier at limit 8 | `VerifyComplexity`, `Unmarked` | adequate |
| `VariablesOfOneDeclarationAreJudgedOneByOne`, `OnlyTheMiddleVariableAboveTheLimitIsReported`, `EventFieldWithSeveralVariablesIsJudgedPerVariable` | Per-variable judgment and location. Three-element cell with first, middle, and last distinct (FC-026) | A diagnostic on the first or last variable, or a summed score | `VerifyComplexity` | adequate |
| `PropertyWithInitializerAndAccessorBodiesIsJudgedByEach` | Property 3 and `get` 3, not summed | A single diagnostic, or 6 | `VerifyComplexity` | adequate |
| `LocalFunctionInInitializerLambdaDoesNotCountTowardTheField`, `LocalFunctionInsideFieldInitializerLambdaIsJudged` | A local function is left out of the field's score and judged on its own | `Count` reported, or `Compute` ≠ 5 | `VerifyComplexity` | adequate |
| `InvokingTheDelegateTheFieldHoldsIsNotRecursion` / `FieldWithoutRecursionIsReportedBelowItsComplexity` | No recursion point. Limit boundary on both sides (FC-003) | A diagnostic at limit 5 (6 with recursion), or none at limit 4 | `VerifyComplexity`, `Unmarked` | adequate |
| `NestedInitializerLambdaIsScoredLikeAnExpressionBody` (6 rows) | `=` scores equal `=>` scores for a lambda in an argument, in a `?:` branch, and in a lambda | Any row pair that differs | `VerifyComplexity` | adequate, and the paired rows make the equivalence itself the assertion |
| `ExplicitInterfacePropertyInitializerIsReportedOnItsIdentifier`, `PartialPropertyIsJudgedByTheInitializerOfItsImplementingPart`, `StaticInterfaceMemberInitializersAreJudged`, `StructFieldAndRecordPropertyInitializersAreJudged`, `VerbatimFieldIdentifierIsReportedOnTheWholeToken` | Location on the identifier token, one diagnostic per partial property, and the kinds across type kinds | A location on `I.` or a partial token, a duplicate on the declaring part, or a missing type kind | `VerifyComplexity` | adequate |
| `IncludedCodeInAnInitializerCounts` / `ExcludedCodeInAnInitializerCountsAsAbsent` | SHARED-DIAG-008 in an initializer | Disabled text scored, or the defined branch ignored | `VerifyComplexity`, `DefineSymbols`, `Unmarked` | adequate |
| `ConstructorInitializerAndBaseTypeArgumentLambdasAreNotJudged`, `FieldInitializerIsJudgedNextToUnjudgedBaseTypeArguments`, `InitializerLambdasCountTowardTheirMemberAndConstructorInitializerLambdaDoesNot` | Answer 2A on both sides of the boundary | A diagnostic on `C()`, `D`, or a lambda. `_first`, `Factory`, `_other`, or `Changed` missing | `VerifyComplexity` | adequate |
| `LambdaInLocalDeclarationCountsTowardTheMethodOnly`, `LambdaInTopLevelLocalDeclarationIsNotJudged`, `EnumMemberValueIsNotJudged` | Parents of the handled node that must stay unjudged | A diagnostic on `compute`, `f`, or `A` | `VerifyComplexity` | adequate |

## Failure classes dismissed
- FC-001, FC-002: checked under *Guard scope*. The grandparent check covers exactly "a field or event field", and "has an initializer" is an explicit condition.
- FC-003: both sides are covered for an initializer present or absent, nesting present or absent, the limit (5/4), the 2A boundary, and field versus local.
- FC-004, FC-005, FC-019, FC-020, FC-021, and the trivia matrices: no edit of tokens or trivia. RH2009 has no code fix.
- FC-006, FC-022, FC-036: no rewrite, literal handling, or rename.
- FC-007 to FC-009, FC-018, FC-030, FC-043: RH2009 has no code fix.
- FC-010 to FC-012, FC-028, FC-029, FC-038 to FC-042, the tab matrix: no formatter or CLI change.
- FC-013, FC-014: RH2009 is a design rule about complexity, not layout or an order the formatter rewrites. SHARED-DIAG-010 does not apply.
- FC-015, FC-016: see *Policy ownership*. The sibling parents of `EqualsValueClauseSyntax` (local, `for`, `using`, `fixed`, parameter, enum member, property, field, event field) were enumerated, and each is either judged as specified or pinned as unjudged.
- FC-023, FC-024, FC-025, FC-026, FC-027: covered by the tests above: verbatim identifier, explicit interface, partial, static interface members, struct, record, three variables, and nested parents (argument, `?:`, lambda in lambda, object initializer).
- FC-017, FC-033 to FC-035: assertions are exact. Expected values come from spec examples, which the spec author confirmed against today's analyzer on the expression-bodied-property equivalents, not from patched code. Paired `=`/`=>` rows pin the equivalence. Line endings play no part, because the analyzer reads no layout.
- FC-031: finding #1.
- FC-032: self-hosting was re-run on the head build, not taken from earlier.
- FC-037: no text-only claim.
- FC-044: no guard models a compiler result. Recursion still uses `GetSymbolInfo`.

## Architecture findings
_None._ The initializer selection and the body selection are separate decisions with one owner each. Lead decision 9 records the placement. Its only consequence here is the stale summary of finding #1 (b).

## Hints
- **Self-hosting.** `scripts/test.sh --project selfhosting --filter "Name~RH2009"` on the head passed: 11 passed, 0 failed. This includes the RH2009 analyzer row built from source. The change adds no RH2009 violation to the repository's own code, which confirms the skeptic's scan.
- **Test helpers.** The six private helpers in `RH2009MethodsShouldNotExceedTheComplexityLimitInitializerTests` repeat those of the main class word for word. This is accepted by lead decision 8, because RH2111 forbids growing the main class. A shared static helper class in the test project would remove the copy. This is test-only, so it is not a finding.
- **RH0001-007 wording.** Its `Why` still says RH2009 compares "the cognitive complexity of a member's body". Lead decision 7 keeps it. It is listed here only so the item is not raised again.

## Follow-up candidates
_None_ beyond the Playground visualizer already recorded in `00-lead.md`.
