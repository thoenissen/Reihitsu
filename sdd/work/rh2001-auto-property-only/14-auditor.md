Role: auditor
Commit: c9c1cee323c9e3ca2051ed1a8a4345efe2dd04e1
Verdict: pass

The prompt carried no intended fix, suspected cause, or hoped-for verdict to set aside.

## Scope

Repair delta against `6676e782ecf36562777e310f71e08e8f0b89ad6c` (audit 08), repair round 1. Head `c9c1cee323c9e3ca2051ed1a8a4345efe2dd04e1` is checked out with a clean tree. Base `origin/main` `9be4ad2b9c65d558c1822536c309e10a1c84c310` is an ancestor of the head. Issue: thoenissen/Reihitsu#1299. Maintainer answers: 1A, 2A, 3B (`00-lead.md`). Decisions 8 and 9 apply to this round.

`git diff 6676e782..HEAD`, excluding `sdd/work/`, matches handovers 09–13. It touches six files: the spec `RH2001.md` (`Uses`, RH2001-013 text, Why, examples), the change doc, the rule page, the analyzer (`ValueText` and `IsAccessorWithoutBody`), the code fix (`IsAccessorWithoutBody`, decision 8), and `FieldKeywordTests` (one summary and one fixture changed, six tests added). Scope did not grow: there is no new surface and no spec change beyond the 3B and decision-9 amendments. `scripts/lane-check.sh behavior-change`: confirmed.

I relied on the implementer's red/green evidence (11: 4 failing before, 396 RH2001 passing after) and the cleaner's warning-free Release build (12). No finding depends on re-running them.

## Previous findings

- **#1 closed.** `IsFieldAssignedValue` compares `right.Identifier.ValueText == "value"`. Both members are covered: (a) `@value` and (b) `value` are reported without a fix, in `set` and `init` with expression and block bodies, and also with `value`, `\U00000076alue`, `@value`, and every letter escaped. The members that held still hold: `this.value`, `this.@value`, `this.value` and `@field` are not reported. RH2001-013 names SHARED-DIAG-002 for `value`, states the departure from SHARED-DIAG-005 for parentheses and `!`, and explains it under Why. `Uses` lists both requirements.
- **#2 closed.** The analyzer's `AccessorAddsNoLogic` and the code fix's `IsSupportedPropertyShape` both call `SyntaxNodeUtilities.IsAccessorWithoutBody`. No inline copy remains in either RH2001 file. The two remaining `accessor.ExpressionBody != null` branches in the analyzer choose between the expression and block forms of an accessor that has a body.
- **#3 closed.** The rule page names `init => field = value;`, the block forms, the property's `=> field;`, `@value`, and gives `get => (field);` as an "other form" example.

## Findings
| # | Severity | Location | Failure class | Repeats | Scope relation | What goes wrong | Suggested change |
|---|---|---|---|---|---|---|---|

_None._

## Guard scope
| Decision | Inspected span | Counterpart predicate | Agreement | Verdict |
|---|---|---|---|---|
| "The assigned expression is the accessor's parameter `value`" | `AssignmentExpressionSyntax.Right` as `IdentifierNameSyntax`, compared by `Identifier.ValueText` | SHARED-DIAG-002 (compare by value). The compiler binds `value` in a `set`/`init` accessor to the implicit parameter, which no local can shadow (CS0136) and which hides any member named `value`, so an identifier with value text `value` there is always the parameter | Agree. `this.value` and similar are a `MemberAccessExpression`, not an `IdentifierName`, and stay unreported. `(value)` and `value!` are not `IdentifierName` either, as 1A requires | holds |
| Accessor has no body | `SyntaxNodeUtilities.IsAccessorWithoutBody` (`Body == null && ExpressionBody == null`) | Same helper in the code fix and in `IsAutoPropertyAccessorList` | One owner. Span and boundary are identical to the inline copies it replaced | holds |
| Code fix refuses bodied accessors | `IsAccessorWithoutBody(accessor) == false` | Previously `Body != null \|\| ExpressionBody != null`, the same predicate negated | Agree (De Morgan) | holds |

## Policy ownership
| Policy | Owners found by rg | Verdict |
|---|---|---|
| Accessor without a body | `rg "Body (!=\|==) null" src` with accessor hits: only `SyntaxNodeUtilities.IsAccessorWithoutBody` (Core:262). `GetOnlyMemberExpressionBodyRewriteUtilities.ConvertAccessorToExpressionBody` checks `body == null \|\| ExpressionBody != null` for a different decision ("has exactly a block body to convert"), outside the run | one owner |
| Name comparison by value in RH2001 | `rg "\.Text\b"` over the RH2001 analyzer and code fix: only `DescribeQualifier` in the code fix, which builds a description string and makes no name comparison | one owner (the repository convention `ValueText`) |

## Assertion adequacy
| Test | Invariant | Falsifying observation | Helper | Verdict |
|---|---|---|---|---|
| `VerifySpecificationExampleOfTheEscapedSetterParameterIsReportedWithoutFix` | The spec example `Escaped`/`Unicode` is reported at the property name, with no action | A missing diagnostic (failed 0 of 2 before the repair), an extra one, or a registered action | `VerifyNoCodeFixIsOffered` | adequate |
| `VerifyVerbatimSetterParameterIsReportedInEveryAccessorBody`, `VerifyUnicodeEscapedSetterParameterIsReportedInEveryAccessorBody`, `VerifyOtherSpellingsOfTheSetterParameterAreReported` | Every spelling of `value` in {set, init} × {expression, block} is reported without a fix | As above. Each failed 0 of 4 before the repair (11) | `VerifyNoCodeFixIsOffered` | adequate |
| `VerifyEscapedSetterParameterWithLogicOrInAnotherFormIsNotReported` | An escaped `value` under an operator, in parentheses, or behind `!` stays unreported (FC-003, other side) | Any RH2001 diagnostic. This falsifies an implementation that unwraps or binds semantically instead of comparing an `IdentifierName` | `Verify` (exact set, compiler errors included) | adequate |
| `VerifySetterAssigningAMemberNamedValueIsNotReported` | A member named `value` reached through `this` is logic, for every spelling | Any RH2001 diagnostic | `Verify` | adequate |
| `VerifySpecificationExampleOfOtherFormsIsNotReported` (changed) | `Wrapped` and `Forgiven` stay unreported (1A). `Escaped` moved to the reported example | Any diagnostic | `Verify` | adequate. The summary matches the fixture |
| Code fix `IsAccessorWithoutBody` swap | Existing RH2001 code-fix and Fix All tests (396 RH2001 tests green, 11/12) | A bodied property gets a fix, or an auto-property loses one | existing | adequate (behavior-neutral refactor) |

## Visible output is decided (check 10)
- `Escaped`, which was not reported in audit 08's tree and is now reported without a fix, and every other spelling of `value` reported without a fix: covered by answer 3B in `00-lead.md` and by the change doc's *Decisions* ("The setter's parameter is compared by its value"). The other spellings (`value`, `\U00000076alue`, `@value`, all letters escaped) follow from SHARED-DIAG-002, which this run does not change.
- Escaped `value` under an operator, in parentheses, or behind `!`, and `this.value`, are not reported. RH2001-013 requires this ("an operator … on `value`, another member", and the exact forms of 1A).
- Rule page: the added forms restate RH2001-013 as answered by #1251 Q4/Q5, 1A, and 3B.

## Failure classes dismissed
- FC-001, FC-002: the one changed guard inspects the same `IdentifierName` span. The qualifier "the accessor's parameter" is satisfied by `ValueText` because the language binds every such name in a `set`/`init` body to the parameter (see Guard scope).
- FC-003: both sides are tested (identifier `value` in every spelling vs. operator, parentheses, `!`, member access).
- FC-015, FC-016: see Policy ownership. Both RH2001 copies of the body check are gone. The other spelling-dependent spot (`DescribeQualifier`) makes no comparison.
- FC-023: the verbatim and Unicode spellings of `value` are covered. Escaped `field` stays as audit 08 traced it, and this repair does not touch the `FieldExpression` checks.
- FC-031: the summaries of `IsFieldAssignedValue` (extended), `AccessorAddsNoLogic`, `IsSupportedPropertyShape`, and the changed test describe the code. The change doc's *What*, entries 3, 5, and 6, *Decisions*, and *Alternatives* agree with RH2001-013. No remaining text in `src`, `tests`, `sdd` (outside `sdd/work/`), or `documentation` calls `@value` unreported (checked with `rg "@value|u0076alue"`).
- FC-017, FC-033, FC-034, FC-035: see Assertion adequacy. The expected values come from the spec and 3B, and the reported tests failed before the production change.
- FC-004 to FC-014, FC-019 to FC-022, FC-024 to FC-030, FC-036, FC-038 to FC-044, and all matrices: the repair changes one identifier comparison and swaps in a helper with identical semantics. There is no rewrite, no trivia handling, no formatter phase, no code-fix output change, no unsupported shape, and no model of a compiler result. Audit 08's walk stands for the unchanged code.
- FC-032: the implementer's and cleaner's results were produced after fff7603, the only compiled change of this round.
- FC-037: this is not a text-only claim.
- Check 11 (cost of special cases): the repair adds no special case. It replaces `.Text` with `.ValueText` and an inline predicate with the shared one.

## Architecture findings
_None._ Audit finding #2's shared decision now has one owner.

## Hints
- `00-lead.md` leaves the `Commit` column empty for decisions 8 and 9. Decision 8 is carried out in fff7603, and decision 9 in f8bc9c4. This is lead bookkeeping, not a finding.
- The rule page says "The setter's parameter" where the spec says "the accessor's parameter", which also covers `init`. The examples beside it name `init`, so a reader is not misled.

## Follow-up candidates
_None._
