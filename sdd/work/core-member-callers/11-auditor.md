Role: auditor
Commit: 97760268bbcc223c25edf6712b37d53dcc73a0b3
Verdict: pass

The launch prompt carried no intended fix, suspected cause, or hoped-for verdict.

## Scope

Repair delta (round 1) of `97760268bbcc223c25edf6712b37d53dcc73a0b3` against the audited `78457df3f4c4ada3e77b38f0ea78a91ba077968f`. The checkout is the head; `git ls-remote` gives `709b14e076960f998dba7cad44cf76334c65a308` for `main`, which is an ancestor of the head. Besides files under `sdd/work/`, the delta changes only `UnusedCoreMembersTests.cs` and `UnusedMemberScan.cs`, as 08 describes. No production file, spec, or change doc moved, so the scope did not grow, and the evidence of 07 for them stands.

Previous findings:

| # | Status | Evidence |
|---|---|---|
| 1 | closed | `Compile` uses `HostMetadataReferences.Create()`; the private set and its `using` are gone |
| 2 | closed | The class summary states both cases with the remedy for the reported one, the summary of `IsOwnInitialization` says that reads are left out too, and four rows pin the cases. The scan's logic is byte-identical |

The new statements were checked with 8 extra rows in a throwaway worktree outside the repository, since removed; the 36 rows and tests of the class passed next to them.

| Probe | `A` reported | Agrees with the summary |
|---|---|---|
| Read by a lambda in a field initializer | yes | yes |
| Read by a local function in the static constructor | yes | yes |
| Read by a lambda in the instance constructor | yes | yes |
| Read by the constructor on another instance | yes | yes |
| Read by the initializer of a nested type | no | yes, that is another type |
| Written by a live method, read by nothing | no | yes |
| Written only by an unused method | yes | yes, a member used only by unused members is unused |
| Read by a property initializer | yes | the summary does not name it, see *Hints* |

## Findings

_N/A — no finding._

## Guard scope

_N/A — the repair changes no predicate; only the documentation of `IsOwnInitialization` moved, and it matches the code._

## Policy ownership

| Policy | Owners found by rg | Verdict |
|---|---|---|
| Host reference set in tests | `HostMetadataReferences`, and the two copies the deferred register lists, `RewriteBindingUtilitiesTests` and `FixtureRunner`, each with its reason in a comment | ok; the run adds no copy, and the register entry is still right |

## Assertion adequacy

| Test | Invariant | Falsifying observation | Helper | Verdict |
|---|---|---|---|---|
| `MemberWithoutLiveCallerIsReported`, 2 new rows | A field that only its own type's initialization reads is reported, the field that depends on it is not | `First` missing, or `Second` in the list | exact ordered list | ok |
| `UsedMemberIsNotReported`, 2 new rows | A field that is only written from outside is not reported | Any name | empty list | ok |
| All rows, after the change of references | Same result as before the repair | Any other list, or a compiler error in `Compile` | same | ok; the expected values of the old rows are unchanged |

No test of a visible surface changes (check 10).

## Failure classes dismissed

- FC-001 to FC-003, FC-016, FC-044: no predicate changes; the statements about the existing one were probed above.
- FC-015: *Policy ownership*.
- FC-017, FC-033 to FC-035: *Assertion adequacy*; the new rows are characterization rows and 08 says so.
- FC-031: the summaries of the class, of `IsOwnInitialization`, of both data-driven tests, and of the `references` parameter describe the new code.
- FC-032: the build and the 367 architecture tests of 09 and 10 ran after the last compiled change, `670eed6`.
- FC-004 to FC-014, FC-018 to FC-030, FC-036, FC-038 to FC-043, FC-045: no analyzer, code fix, formatter phase, or shared helper changes in the delta.
- FC-037: the repair does not claim to be text only.
- FC-046: test code; the repair reads the reference files once per test host instead of once per compilation.

## Architecture findings

_None._

## Hints

- A field that only a property initializer of its own type reads (`public static readonly int A = 1; public static int B { get; } = A + 1;`) is reported like the documented case, and making it private is the remedy there too; the summary of `UnusedMemberScan` names constructors and field initializers only. `Reihitsu.Core` has no property initializer, so no caller produces this input, and it is no finding (`sdd/policy.md`, *Supported inputs*).

## Follow-up candidates

_None._
