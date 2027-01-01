Role: test implementer
Commit: e118faf
Verdict: reproduced; tests written

Repair round 1, 07-auditor.md finding 1, for RH2005-008. The suggested change in the finding and the refusal in 00-lead.md row 10 were not used as a source; the expected values come from RH2005-008.

## Tests

All in `tests/Reihitsu.Analyzer.Test/Design/RH2005FieldsMustBePrivateConditionalDirectiveTests.cs`, a new class. Every test runs under LF and CRLF. "Either build" means without and with `NEVER` defined.

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `VerifyNoFixIsOfferedWhenAnotherBuildDeclaresAFurtherField` (2 rows), either build | RH2005-008 | `VerifyNoCodeFixIsOffered` | fails: the fix is offered |
| `VerifyNoFixIsOfferedWhenAnotherBuildGivesTheFieldAnotherName` (2 rows) | RH2005-008 | `VerifyNoCodeFixIsOffered` | fails: the fix is offered |
| `VerifyNoFixIsOfferedWhenOnlyTheCommaInFrontOfAnotherNameIsExcluded` (2 rows), either build | RH2005-008 | `VerifyNoCodeFixIsOffered` | fails: the fix is offered |
| `VerifyNoFixIsOfferedForADeclarationBehindPublicAndAConditionalInitializerWithoutReferences` (2 rows) | RH2005-008 | `VerifyNoCodeFixIsOffered` | fails: the fix is offered |
| `VerifyNoFixIsOfferedForAConditionalDirectiveAnywhereInsideTheDeclaration` (22 rows), either build | RH2005-008 | `VerifyNoCodeFixIsOffered` | fails: the fix is offered |
| `VerifyNoFixIsOfferedForAConditionalGroupThatIsOnlyPartlyInsideTheDeclaration` (8 rows) | RH2005-008 | `VerifyNoCodeFixIsOffered` | fails: the fix is offered |
| `VerifyFixAllSkipsTheFieldWithAConditionalDirectiveInsideItsDeclaration` (2 rows) | RH2005-008, SHARED-FIX-002 | `Verify`, `ApplyCodeFixesAtInOrderAsync`, `VerifyNoCodeFixIsOffered` | fails: the middle field is corrected too |
| `VerifyFixIsOfferedForConditionalDirectivesAroundTheDeclarationAndAPragmaInsideIt` (2 rows) | RH2005-008 | `VerifyCodeFixWithEndOfLine` | passes |
| `VerifyFixIsOfferedForAConditionalDirectiveBetweenTheAttributesAndTheFirstModifier` (4 rows) | RH2005-008 | `VerifyCodeFixWithEndOfLine` | passes |
| `VerifyFixIsOfferedForOtherDirectivesAndForDirectiveTextInsideTheDeclaration` (8 rows) | RH2005-008 | `VerifyCodeFixWithEndOfLine` | passes |
| `GetFixAllScenario`: two fields with a conditional group between their declarations | no tag | `BatchCodeFixTestsBase` | passes |

Places in the 22 rows: behind `public`; behind a second modifier; a declaration that starts with `static`; around the type; between type and name; between name and `=`; between two declarators; in front of the `;` behind an initializer; `#if`/`#elif`/`#endif` in an initializer; between two elements of an array initializer; in a lambda body.

The 8 rows put one end of the group outside the declaration, so `#if` and `#endif` each stand alone inside it, and `#elif` or `#else` is the first directive inside it.

Run of the class on the unchanged code: 40 rows fail, 16 pass, no compile error.

With the run without `NEVER` removed, the `NEVER` half was run alone: no compile error, and the 22 rows of places fail there too. The further-field and the comma example pass in that half today, because the analyzed build then declares `B` and RH2005-007 withholds the fix.

## Scenarios (bug fix)

| Scenario | Line ending | Surface | Result | Observed vs expected |
|---|---|---|---|---|
| `VerifyNoFixIsOfferedWhenAnotherBuildDeclaresAFurtherField`, the counterexample of finding 1 | LF, CRLF | code fix | reproduced | fix offered; expected none |

## Not covered, and why

- No existing test was changed. The two other RH2005 classes pass on the unchanged code. No existing test that expects a fix was found with a conditional directive inside the declaration; the implementer's run of the filter below confirms it or not.
- The other members of finding 1's table (active `[My(B = 1)]` on a property, type and name, a name inside the argument): RH2005-008 does not depend on references or on what the directive excludes, so they add no condition to the rows above.
- A directive next to a later `public`: RH2005-005, pinned by `VerifyNoFixIsOfferedForAnExcludedModifierInFrontOfAPublicBehindAnotherModifier`.
- Directive text in a comment on the line of `public`: no fix is offered there for any comment tried, also without directive text. The row uses a comment line of its own.
- FC-046: no time-bounded test; the change does not exist yet.
- FC-004, FC-006, FC-007, FC-021, FC-022 for the rewrite, and the formatter classes: the rewrite is not touched.

## Commands

- `scripts/test.sh --project analyzer --filter "FullyQualifiedName~RH2005"`
- `scripts/test.sh --project architecture`: 375 passed

## Follow-up candidates

_None._
