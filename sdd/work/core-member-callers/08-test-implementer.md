Role: test implementer
Commit: 670eed6adf1b1a668f5b84d9340c4d6fab3d0e51
Verdict: tests written

Repair round 1, findings #1 and #2 of `07-auditor.md`. Only test code changed.

- **#1**: `UnusedCoreMembersTests.Compile` uses `HostMetadataReferences.Create()`; the private reference set and the unused `System.Linq` using are deleted.
- **#2**: the class summary of `UnusedMemberScan` states both field cases, with the remedy for the reported one (make the field private). The summary of `IsOwnInitialization` says that a read is left out with the writes. The detection logic is unchanged. Four new data rows pin the two stated limits.

## Tests

In `tests/Reihitsu.ArchitectureTests/General/UnusedCoreMembersTests.cs`. No test verifies a requirement, so none is tagged.

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `MemberWithoutLiveCallerIsReported`, 2 new rows: static field that only an initializer of its own type reads; instance field that only a constructor of its own type reads | FC-002 | two compiled assemblies | green (characterization) |
| `UsedMemberIsNotReported`, 2 new rows: static field that is only written; field that only an object initializer writes | FC-002 | same | green (characterization) |

## Scenarios (bug fix)

_None new; the reproduction `EveryCoreMemberHasAProductionCaller` is green on this tree._

## Not covered, and why

- The new rows describe existing behavior of the scan, so none was red first.
- `Reihitsu.Core` has two non-private fields that are no constants, `XmlDocumentationElementOrderingUtilities.CanonicalElementOrder` and `ModifierOrderingUtilities.CheckedDeclarationKinds` (`rg`); neither is reported.

## Commands

```shell
scripts/test.sh --project architecture --filter "FullyQualifiedName~UnusedCoreMembers"
scripts/test.sh --project architecture
```

Results: 36 of 36, and 367 of 367 passed.

## Follow-up candidates

_None._
