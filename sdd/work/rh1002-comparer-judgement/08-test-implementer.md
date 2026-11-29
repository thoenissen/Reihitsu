Role: test implementer
Commit: see `git log -1 -- sdd/work/rh1002-comparer-judgement/08-test-implementer.md` (tests and handover in one commit)
Verdict: tests written

Follow-up that carries maintainer answer 4 of `00-lead.md` (batch 3, A) into the tests. Inputs: `00-lead.md`, `05-test-implementer.md`, `07-spec-author.md`, `git diff 164e37a HEAD -- sdd` (SHARED-EQUAL-005 and the change doc). The prompt carried the answer's effect on the tests and no intended fix, suspected cause, or hoped-for verdict. Expected values come from SHARED-EQUAL-005's requirement sentence and example as changed in 826697b (FC-035).

## Tests

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| RH1002 `VerifyDefaultOfTypeParameterIsNoComparerOnlyWhenKnownToBeReferenceType` (updated to SHARED-EQUAL-005's example as written: `default(TU)` not reported, new `default(TW)` with `TW : TK` reported) | SHARED-EQUAL-005 | `Verify` | fails: 5 reported, 4 expected; the extra one is line 35, `default(TU)` |
| RH1002 `VerifyDefaultOfTypeParameterChainIsNoComparerOnlyWhenItReachesClassType` (new: `TX : TQ` with `TQ : class?` not reported; two-level `TZ : TU : TR` not reported; two-level `TY : TW : TK` reported) | SHARED-EQUAL-005; FC-002, FC-003 | `Verify` | fails: 3 reported, 1 expected; the extra ones are `default(TX)` and `default(TZ)` |
| RH1001 `VerifyCreationWithDefaultOfTypeParameterIsReportedOnlyWhenKnownToBeReferenceType` (extended: `new(default(TU))` not reported, `new Dictionary<S, int>(default(TW))` reported) | RH1001-003, SHARED-EQUAL-005; FC-003 | `Verify` | fails: 4 reported, 3 expected; the extra one is line 30, `default(TU)` |

`VerifyDefaultOfTypeParameterInsideOtherFormsIsJudgedByItsConstraint` (RH1002) uses only `TC` and `TR`, whose outcomes do not change; left as is and passes.

## Build state at this head

`scripts/test.sh --project analyzer` (Release) does not build: `src/Reihitsu.Analyzer/Rules/Performance/RH1001TypesUsedAsKeysMustImplementEqualityMembersAnalyzer.cs(178,58): error S3358: Extract this nested ternary operation into an independent statement.` That line came in with a1dae1e (implementer). I did not touch it. The runs above used `--configuration Debug`, which builds.

## Not covered, and why

- `System.Enum` constraint: unspecified by SHARED-EQUAL-005; no test.
- A type parameter that combines a class type with another type parameter constraint (`where T : SComparer, TR`): reaches a class type directly, which `default(TK)` already pins; no separate cell.
- Line endings and code-fix paths: neither rule has a code fix or touches layout (as in `05-test-implementer.md`).
- `rg "default\(T"` over the test projects: the three tests above and `VerifyDefaultOfTypeParameterInsideOtherFormsIsJudgedByItsConstraint` are the only ones with a type-parameter chain or a `class`-constrained `default`; the `TestData` fixtures at RH1001 line 277 and RH1002 lines 344 and 484 use `struct`-constrained or plain `default` shapes whose outcome does not change.

## Commands

```shell
scripts/test.sh --project analyzer --filter "FullyQualifiedName~DefaultOfTypeParameter"
scripts/test.sh --project analyzer --configuration Debug --filter "FullyQualifiedName~DefaultOfTypeParameter"
```

## Follow-up candidates

_None._ (The Release build break is in this run's own code, for the lead to route to the implementer.)
