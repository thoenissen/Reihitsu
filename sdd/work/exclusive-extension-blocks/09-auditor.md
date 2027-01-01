Role: auditor
Commit: 155b0b5c025f477a8032d92c86f4b80f63e2e5be
Verdict: pass

## Scope

Full audit of `92b97eed6b798a8169edbc5a6ce30ce204c9a88e...155b0b5c025f477a8032d92c86f4b80f63e2e5be`. `HEAD` is the head SHA, `git ls-remote origin refs/heads/main` gives the base SHA, and that SHA is the merge base. The tree was clean and the diff holds the files the handovers name. `scripts/lane-check.sh behavior-change`: `LANE CHECK: confirmed — claimed behavior-change, diff needs behavior-change`. Traced statically, except the sweep below; build and test results are the cleaner's and the spec checker's.

Sweep: `scripts/apply-fix.sh --diagnostics-only RH2112` over three throwaway fixtures, LF and CRLF, 30 diagnostics as the spec gives them, no analyzer failure. Two fixtures compile; the third has four unrelated compiler errors (`unsafe`, a function-pointer field, an auto-property in a block, an instance operator), so its rows count only as far as the members are bound. Shapes beyond the tests: `async`, generic, `ref readonly`, and tuple-returning methods; a method with a local function and a lambda; `@class`; comments and attributes around the modifiers; a nullable `[ThreadStatic]` field; a partial event with the defining part first; a generic block with an indexer; an extension method of the same name in two blocks next to an ordinary overload; `#pragma warning disable RH2112`; `[GeneratedCode]` on one part of the class and on single members; a non-static class without a block that holds a field and a nested `static` class.

Issue: every goal is met or replaced by a recorded answer (*Issue goals* in `03-skeptic.md`). RH2112-001 to RH2112-006 hold for their examples and for the skeptic's rows 1 to 21, by trace and by the tests.

## Findings
| # | Severity | Location | Failure class | Repeats | Scope relation | What goes wrong | Suggested change |
|---|---|---|---|---|---|---|---|

_N/A — no finding._

Visible output (check 10): the kinds, accessibilities, location, parts, title, and message follow the maintainer's answers 3A, 4A, 6, 7A, 8A, and 9A. The three `protected` forms follow the answered pattern, recorded in the change doc's `Decisions` and as decision 1. Severity, category, and on-by-default are recorded under `Maintainer answers`. The rule page states nothing else.

## Guard scope
| Decision | Inspected span | Counterpart predicate | Agreement | Verdict |
|---|---|---|---|---|
| The class holds an extension block (`GetTypeMembers().Any(IsExtension)`) | Directly declared types of the symbol, all parts, generated ones included | `IsExtension` in `ExtensionDocumentation` and RH4122 | Same compiler property; a block in a nested type cannot compile (CS9283) | ok |
| Other code can use the member (`Public`, `Internal`, `ProtectedOrInternal`) | The member's own declared accessibility, over all parts | `NamingAccessibilityClassifier` (`protected internal` as internal, `private protected` as protected) | Agree | ok |
| The member is no extension (`IsImplicitlyDeclared`, `MethodKind.Ordinary`, `IsExtensionMethod`) | The member symbol | RH2112-001, RH2112-003, RH2112-004 | Drops the methods the compiler adds for block members, static constructors, accessors, and classic extension methods in every receiver form | ok |
| Nested type (`TypeKind.Class` and `IsStatic`) | The symbol, over all parts | RH2101-002, `NestedTypeAnalyzerHelper.IsStaticType` | Exact complement: RH2101 leaves out what this rule reports, and every other kind has its own rule | ok |
| One report per declaration (`HashSet` of declaration nodes) | The declaration that holds the declarator | RH2112-006 | One per field or event declaration, one per nested-type part, one per partial member | ok |

## Policy ownership
| Policy | Owners found by rg | Verdict |
|---|---|---|
| Part that carries a partial member's diagnostic (SHARED-DIAG-012) | `PartialMemberUtilities`, reused | ok |
| Location of a member's name | `OrderingDeclarationUtilities.GetDiagnosticLocation`, reused; a private copy in RH2004 that predates the run | ok; the copy is already a candidate in `00-lead.md` |
| What is generated code | `PartialMemberUtilities.IsGeneratedCode` for the choice of the part, the analyzer driver for the rest | ok |
| What a class with extension blocks may expose | The RH2112 analyzer only | ok |

## Assertion adequacy
| Test | Invariant | Falsifying observation | Helper | Verdict |
|---|---|---|---|---|
| `MembersNextToAnExtensionBlockAreReportedOnTheirNames` | Seven members, each on its name, with the rule's message | Another span, count, or message | `Verify` with numbered spans and `Diagnostics` | ok |
| `AccessibilityDecidesForEveryKindOfMember` (7 rows) | Both sides of the accessibility boundary per kind | A report on `Third` or `Fourth`, or none on `First` or `Second` | `Verify` | ok |
| `StaticMembersOfAnExtensionBlockAreNotReported`, `InstanceMembersOfAnExtensionBlockAreNotReported` | The methods the compiler adds are not reported | Any diagnostic; the implementer saw 35 of 40 cases fail without the check | `Verify` | ok |
| Other tests of a block's form and position, a class without a block, file-local class, `extern`, `#if` | RH2112-001 | A missing or an extra diagnostic | `Verify`, `VerifyWithPreprocessorSymbols` | ok |
| Tests of RH2112-003 to RH2112-005 | Private, `protected`, static constructor, classic extension methods, every nested kind | A missing or an extra diagnostic; the negative cases stand next to a real block, so they are not empty | `Verify` | ok |
| `DeclarationWithThreeNamesIsReportedOnceOnTheFirst` | One diagnostic, on the first name; one and two names are in the examples | A second diagnostic, or another name | `Verify` | ok |
| The 13 cases of the parts class | Parts in one and two files, either order, generated parts, partial members on the selected part, nested parts | A report on the wrong part, or twice | `Verify` with a second source | ok |
| `MembersNextToAnExtensionBlockAreAnalyzedInLinearTime` (2 rows) | Linear in the number of members | A ratio above 20; the test implementer measured 36 to 42 for a quadratic analyzer | `AssertAnalysisGrowsLinearlyAsync`, which also checks the count | ok |

## Failure classes dismissed

Traced and held: FC-001, FC-002, FC-003, FC-015 (tables above); FC-016, FC-027 (every member kind, every nested kind, single- and multi-line declarations); FC-017, FC-033, FC-034, FC-035 (*Assertion adequacy*; the expected values come from the spec); FC-020 for the judged span (`#if`, `#pragma`); FC-023 (no name is compared; `@class` swept); FC-024; FC-026 (declarators map to one declaration node); FC-031 (new comments agree with the code); FC-046 (one pass over the members; each step per member is constant; no recursion).

Cannot reach the change:

- FC-004, FC-005, FC-006, FC-018, FC-019, FC-021, FC-022, FC-025, FC-028, FC-029, FC-030, FC-036 — no rewrite, no rename, no gap, literal, or body is read or changed.
- FC-007, FC-008, FC-009 — no code fix.
- FC-010, FC-011, FC-012 — no formatter change.
- FC-013, FC-014 — which members a class offers is content the formatter does not judge (SHARED-DIAG-010).
- FC-032 — the last compiled change is `a0e7b7d`; the cleaner's and the spec checker's runs came after it.
- FC-037 — no text-only claim.
- FC-038 to FC-043 — no unsupported shape.
- FC-044 — accessibility, `static`, and extension state are read from the compiler, not modelled.
- FC-045 — no expression type is read.

Matrices: *Parents of the handled node*, *Picking the last element* (here the first name), and *Cost on the analyzer path* (list length; the nesting axis does not apply) hold. The others need a rewrite, a gap, a column, or an ordering fix.

## Architecture findings

_None._

## Hints

- `IsExposedNonExtension` returns `false` for an exposed nested type other than a `static` class. Its `returns` text is right, but neither the summary nor the code says that the rule for the nested kind reports it (RH2112-005).
- Where a hand-written file itself contains a `[GeneratedCode]` marker on the implementing part of a partial method, the unmarked defining part gets no diagnostic. The analyzer driver does this, for any rule, and SHARED-DIAG-001 covers it. Observed in one file only; the same pair split over two files was not run.

## Follow-up candidates

_None._ The RH2004 copy of `GetDiagnosticLocation` is already in `00-lead.md`.
