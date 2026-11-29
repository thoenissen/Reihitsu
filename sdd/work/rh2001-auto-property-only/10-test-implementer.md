Role: test implementer
Commit: f1dc7ec
Verdict: tests written

This is repair round 1, for audit finding #1 and its class. The prompt carried no intended fix, suspected cause, or hoped-for verdict to set aside. The lead's prompt gave answer 3B, which I applied. Expected values come from RH2001-013 as amended in f8bc9c4, SHARED-DIAG-002, and the maintainer answers 1A and 3B in `00-lead.md`. None were taken from code.

File: `tests/Reihitsu.Analyzer.Test/Design/RH2001PrivateAutoPropertiesShouldNotBeUsedFieldKeywordTests.cs`. The fixtures are C# raw string literals, so every escape is passed to the compiler as written. I checked them with `grep -n '\\u00\|\\U0'` after the edit: `\u0076alue`, `v\u0061lue`, `\U00000076alue`, `@\u0076alue`, and `\u0076\u0061\u006C\u0075\u0065` each appear once in the source text. The BOM and the LF line endings are preserved. `scripts/format.sh` changed nothing.

On f1dc7ec, before the implementer's repair, the class runs 40 tests and 4 fail. Each fails on `Mismatch between number of diagnostics returned, expected "N" actual "0"`, with no compiler diagnostic. The new not-reported tests pass, so they compile. `scripts/test.sh --project architecture`: 281 passed.

## Tests
| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `FieldKeywordTests.VerifySpecificationExampleOfOtherFormsIsNotReported` (changed: `Escaped` removed, so only `Wrapped` and `Forgiven` remain, per the amended example) | RH2001-013 | `Verify(source)` | passes |
| `FieldKeywordTests.VerifySpecificationExampleOfTheEscapedSetterParameterIsReportedWithoutFix` (spec example `Escaped` `@value` in an expression body, `Unicode` `\u0076alue` in a block body) | RH2001-013, RH2001-014, SHARED-DIAG-002 | `VerifyNoCodeFixIsOffered` | fails: 0 of 2 |
| `FieldKeywordTests.VerifyVerbatimSetterParameterIsReportedInEveryAccessorBody` (`@value` in `set` and `init`, with an expression body and with a block body) | RH2001-013, SHARED-DIAG-002 | `VerifyNoCodeFixIsOffered` | fails: 0 of 4 |
| `FieldKeywordTests.VerifyUnicodeEscapedSetterParameterIsReportedInEveryAccessorBody` (`\u0076alue` in the same four cells) | RH2001-013, SHARED-DIAG-002 | `VerifyNoCodeFixIsOffered` | fails: 0 of 4 |
| `FieldKeywordTests.VerifyOtherSpellingsOfTheSetterParameterAreReported` (`v\u0061lue` set expression, `\U00000076alue` set block, `@\u0076alue` init expression, every letter escaped in an init block) | RH2001-013, SHARED-DIAG-002 | `VerifyNoCodeFixIsOffered` | fails: 0 of 4 |
| `FieldKeywordTests.VerifyEscapedSetterParameterWithLogicOrInAnotherFormIsNotReported` (FC-003, the other side: `@value * 2`, `\u0076alue + 1`, `(@value)`, `\u0076alue!`, across set/init and expression/block) | RH2001-013 | `Verify(source)` | passes, and must stay green |
| `FieldKeywordTests.VerifySetterAssigningAMemberNamedValueIsNotReported` (FC-023 boundary: `this.value`, `this.@value`, `this.\u0076alue` assign a field named `value`, not the parameter) | RH2001-013 | `Verify(source)` | passes, and must stay green |

## Scenarios (bug fix)

_N/A._ This is a behavior change. Audit member (a) is `@value` and member (b) is `\u0076alue`. Both are reproduced by the failing rows above, on exactly the difference the auditor reported: `no-diagnostic` where the spec says reported.

## Not covered, and why

- **A setter-only property with an escaped `value`**: set-only versus get-and-set goes through the same per-accessor check, and `VerifySetOnlyPropertyWithoutLogicIsReported` already pins it. The spelling cells above use both a bodiless `get;` and a `get => field;` neighbour.
- **An escaped `field` (`\u0066ield`)**: it is not the `field` keyword and does not compile (CS0103, auditor 08). No input exists. `@field` and `this.field` are pinned by `VerifyGetterReadingAMemberNamedFieldIsNotReported`.
- **CRLF**: there is no layout and no fix or phase change. The decision reads identifier values only.
- **Code-fix convergence and Fix All**: the fix does not change. Every new reported property is asserted with no code action. Fix All across withheld and fixed properties is already covered by `VerifyFixAllSkipsThePropertiesWithAnAccessorBody` and the inherited scenario.
- **Formatter parity (FC-010 to FC-014)**: RH2001 is a design rule, and no formatter phase judges it.
- **Other failure classes**: the walk in 04 stands. This repair changes one identifier comparison, which can reach only FC-023 (name by value) and FC-003 (both sides). Both are covered above.

## Commands

```shell
scripts/test.sh --project analyzer --filter "FullyQualifiedName~RH2001PrivateAutoPropertiesShouldNotBeUsedFieldKeywordTests"
scripts/test.sh --project analyzer --filter "FullyQualifiedName~RH2001"
```

## Follow-up candidates

_None._
