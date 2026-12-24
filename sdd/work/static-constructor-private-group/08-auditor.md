Role: auditor
Commit: da9adf301934a19f9634119d6f2e568aba6857e0
Verdict: pass

No intended fix, suspected cause, or hoped-for verdict was handed to me.

## Scope
Full audit. Head `da9adf301934a19f9634119d6f2e568aba6857e0`; base `be7b5980590eaaa41a09b8cef867b1ed722d3ce6`, which `git ls-remote` confirms as `main` and which is merged. The working tree is clean and the diff is what the handovers describe. `scripts/lane-check.sh behavior-change`: confirmed.

Run on a fixture with `scripts/apply-fix.sh --diagnostics-only`, LF and CRLF alike:

- Compiling cells (`scripts/compile-fixture.sh`: compiles): the static constructor of a `partial` generic interface, of an interface with an attribute, `extern`, only `<remarks>`, and the name on a second line, of a `private` interface nested in a class, of a class nested in an interface (expression body), of a class, and of a union — all RH8018 at the name, none RH8017. A documented one in an interface — not reported. `static void Run()` in an interface — RH8020. A `protected` constructor — RH8017; one without a modifier in a nested class — RH8018.
- Rejected by C#: `public static` and `private protected static` in a class; `private static`, `static partial` without a body, and `static Other()` in an interface — all RH8018. An instance constructor in an interface — RH8017 only.

The one requirement of the issue holds: RH8018 reports every static constructor, RH8017 none, and the change doc covers the three requirements.

## Findings
| # | Severity | Location | Failure class | Repeats | Scope relation | What goes wrong | Suggested change |
|---|---|---|---|---|---|---|---|

_N/A — no finding._

## Guard scope
| Decision | Inspected span | Counterpart predicate | Agreement | Verdict |
|---|---|---|---|---|
| `IsPurePrivateDeclaration`: a static constructor is in the private group | the declaration's node kind and its own modifiers | the non-private group is the negation of the same call in `MatchesAccessibilityGroup` | exact complement: every constructor is checked by one rule | ok |
| same | same | SHARED-DOC-002, first item | the same condition; the container and the other modifiers are not read in either | ok |
| same | same | `OrderingDeclarationUtilities`, RH2004 (a static constructor has no group, or is not reported) | differ on purpose: SHARED-ORDACC-003, RH2004-003 | ok |

## Policy ownership
| Policy | Owners found by rg | Verdict |
|---|---|---|
| Documentation group | `DocumentationAnalysisUtilities.IsPurePrivateDeclaration`, called only by `MatchesAccessibilityGroup`, which `SplitElementDocumentationAnalyzerBase` uses | one owner |
| Default accessibility | `DeclarationModifierUtilities.GetDefaultAccessibility`, unchanged; its comment leaves exceptions to each caller | one owner |

## Assertion adequacy
| Test | Invariant | Falsifying observation | Helper | Verdict |
|---|---|---|---|---|
| RH8017 `VerifyNoDiagnosticForStaticConstructorOfInterface` | never RH8017 on `static I()` | a diagnostic; seen before the change | `Verify(source)`, exact set | ok |
| RH8017 `VerifyNoDiagnosticForStaticConstructorsWithAccessModifier` | a rejected modifier does not decide the group | a diagnostic besides CS0515; seen before the change | `Verify(source)`, exact set | ok |
| RH8017 `VerifyDiagnosticForInstanceConstructorOfInterface` | boundary: only `static` moves the group | no diagnostic, when the condition drops `static` | `Verify(source, expected)`, exact location | ok |
| RH8018 `VerifyDiagnosticForStaticConstructorOfInterface` | RH8018 at the name | no diagnostic or another span; the first seen before the change | same | ok |
| RH8018 `VerifyDiagnosticForStaticConstructorOfNestedPrivateInterface` | the container's accessibility does not matter | no diagnostic; seen before the change | same | ok |
| RH8018 `VerifyDiagnosticForStaticConstructorsWithAccessModifier` | the same three inputs as RH8017, reported once each | a missing diagnostic; seen before the change | same, 3 locations | ok |
| RH8018 `VerifyDiagnosticForStaticConstructorOfUnion` | unchanged in a union | no diagnostic | same | ok, characterization |
| RH8018 `VerifyDiagnosticForStaticConstructorOfClassNestedInInterface` | unchanged in a nested class | no diagnostic | same | ok, characterization |
| RH8018 `VerifyNoDiagnosticForInstanceConstructorOfInterface` | the other side of the boundary | a diagnostic | `Verify(source)`, exact set | ok |

Visible output is decided: every new expected value follows answer 1A or an unchanged part of SHARED-DOC-002, and the two rule pages carry the texts of answer 2A word for word. No existing expected value changed.

## Failure classes dismissed
Checked against the change and holding:

- FC-001, FC-002, FC-003, FC-015 — the tables above; `static` and "constructor" are both explicit conditions, and each has a boundary test.
- FC-016, FC-027, *Parents of the handled node* — class, struct, record, record struct, union, interface, nested in both directions, and several lines: run above or pinned by existing tests. The condition reads no parent.
- FC-024 — `partial` and `extern` run above; the group reads each part's own modifiers.
- FC-017, FC-033, FC-034, FC-035 — the reported shape is a test, five tests failed before the change, and the expected values come from the specs.
- FC-031 — the summaries of `IsPurePrivateDeclaration`, `Private`, and `NonPrivate` and the new inline comment describe the code.
- FC-032 — the cleaner built and tested behind the change; the merge of `main` touches no file of the diff, and the lead reports a green build on the head.
- FC-046 — one kind test and one scan of the modifiers; no walk.

Cannot reach the change:

- FC-004 to FC-009, FC-018 to FC-023, FC-025, FC-026, FC-028 to FC-030, FC-036 — neither rule has a code fix, nothing is rewritten, and no token gap, literal, or identifier is read.
- FC-010 to FC-014 — no formatter phase owns or changes documentation presence.
- FC-037 — the diff is not claimed as text only.
- FC-038 to FC-043 — no unsupported shape or precheck is involved.
- FC-044 — the guard reads syntax and models no computed result.
- FC-045 — no expression type is read.
- The remaining class matrices apply to rewrites, ordering fixes, columns, or walks, which the diff has none of.

## Architecture findings
_None._

## Hints
_None._

## Follow-up candidates
_None._
