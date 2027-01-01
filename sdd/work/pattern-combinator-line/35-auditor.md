Role: auditor
Commit: 5d4e22cc8bdb2cd9fbb48d1f222cdb4ac6419eda
Verdict: pass

## Scope

Head 5d4e22c, base `origin/main` d50842a (confirmed with `git ls-remote`; it is the merge base). Repair delta against b80623c: one sentence of `sdd/changes/2027-01/rh5309-pattern-combinators.md` and two test files, otherwise only `sdd/work/`; nothing under `src/`, `sdd/specs/`, or `documentation/`. The prompt carried no intended fix, suspected cause, or hoped-for verdict. The scope did not grow. `scripts/lane-check.sh behavior-change`: confirmed. Nothing was built or run, because the validator uses the same tree; the results of `34-test-implementer.md` (307 passed before and after, build without warnings) are taken over.

Earlier findings 1 to 6: closed, as in `31-auditor.md`; the delta changes no code they depend on. The first hint of `31-auditor.md` and the finding of `30-spec-checker.md` are resolved: the sentence now limits the withheld fix in a `for` header or a tuple to a chain behind such a tested expression, which agrees with RH5309-006 and RH5309-008.

## Findings

_N/A — no finding._

## Guard scope

_N/A — the delta holds no predicate, guard, or exemption._

## Policy ownership

_N/A — the delta changes no policy; the corrected sentence agrees with RH5309-008, which owns the condition._

## Assertion adequacy

Compared with a script over both files at b80623c and 5d4e22c:

- The sorted `DataRow` lines are identical (62 and 107). Every row of a new method comes from exactly one old method, and the rows of the new methods add up to those of the old one: 14, 13, 13, 24, 24.
- Every new method has the attributes and requirement tags of the old method its rows come from. Every method that exists on both sides is unchanged in its rows, attributes, and body.

| Test | Invariant | Falsifying observation | Helper | Verdict |
|---|---|---|---|---|
| 4 methods from `FixLaysOutAChainInsideAnotherConstruct` | exact output in one application | other text, a second iteration | `VerifyFixOfAStatement`; body and parameters identical to the old method | ok |
| 6 methods from the two `Trivia…WithholdsTheFix` methods | the diagnostic is reported and gets no action | an action, a missing diagnostic | `VerifyNoFixOfAStatement`; body and parameters identical | ok |
| 7 methods `…InTheTestedExpressionWithholdsTheFix` | the same behind a tested expression, for both places of the combinator | the same | `VerifyNoFixBehindATestedExpression`; its body is identical to that of the old method | ok |
| 5 methods `Tested…DoesNotWithholdTheFix` | the combinator gets the column of the `is` in one application | other text, a second iteration | `VerifyFixBehindATestedExpression`; its body is identical to that of the old method | ok |

Names and summaries were read against every row: each row fits its method. In all test files the branch changes, no method holds more than 10 data rows.

Visible output: no expected value is added or changed.

## Failure classes dismissed

- FC-001 to FC-014, FC-016, FC-018 to FC-030, FC-032, FC-036, FC-038 to FC-046: the delta changes no compiled behavior of a shipped assembly, and no test input or measured cost.
- FC-015: the two new helpers replace two method bodies and leave no second copy.
- FC-017, FC-033 to FC-035: inputs, expected values, and helper bodies are identical to the audited ones.
- FC-031: the summaries describe the new methods, and the one that referred to the method above it now names the case itself. No `TODO`, commented-out code, or tracker number; no file outside `sdd/work/` names a removed method.
- FC-037: not claimed; the delta changes test code.

## Architecture findings

_None._

## Hints

_None._

## Follow-up candidates

_None._
