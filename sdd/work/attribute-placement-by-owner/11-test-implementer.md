Role: test implementer
Commit: ce564e90
Verdict: tests written

Repair round 2, findings 1 to 3 of `10-auditor.md`. No production code changed. Paths are relative to `tests/Reihitsu.Analyzer.Test/`. On `ce564e90`, 34 rows are new: 28 red, 6 green. Every other test of the classes run is green. The changes suggested in the findings were not used: the expected outputs come from the requirements and, for the scopes, from decision 17.

## Tests

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| Finding 1: `VerifyFixAllSplitsTheListsOfStatements` in RH5502, RH5504, RH5514, RH5516, RH5518, RH5520, RH5528, LF and CRLF (14 rows), with the new `Formatting/StatementAttributeListSources` | SHARED-ATTR-017, SHARED-FIX-002, SHARED-FIX-005; FC-007, FC-009 | `VerifyEachCodeFixWithEndOfLine`, one Fix All iteration, compiler diagnostics off (CS7014) | red |
| Finding 1: RH5518 `VerifyFixAllSplitsTheListsOfTopLevelStatements`, LF and CRLF (2 rows) | same | same | red |
| Finding 2: `VerifyFixAllSplitsAListBehindASplitListOverSeveralLinesOfTheSameAccessor` (RH5531), `…OfTheTypeInFrontOfIt` (RH5506), `…OfTheMethodInFrontOfIt` (RH5514), LF and CRLF (6 rows) | SHARED-ATTR-017, SHARED-FIX-002; FC-008 | `VerifyFixAllInOneIterationWithEndOfLine` | red |
| Finding 2: RH5514 `VerifyFixAllSplitsAListThatStartsOnALineBegunInsideAnotherList` (8 rows, LF and CRLF in each) | SHARED-ATTR-017, SHARED-FIX-002; FC-003, FC-008 | same | 5 red; green: `LineBreakInsideTheLastAttribute`, `LineBreaksInFrontOfAndInsideTheLastAttribute`, `FirstListWithOneAttribute` |
| Finding 2: RH5514 `VerifyFixAllSplitsAListWhoseLineBeginsBehindASplitListOverSeveralLines` | SHARED-ATTR-017, SHARED-FIX-002; FC-003 | same | green |
| Finding 2: RH5514 `VerifyFixAllSplitsAListWhoseLineBeginsInsideAListTheFixIsWithheldFor`, LF and CRLF (2 rows) | SHARED-ATTR-017, SHARED-ATTR-019, SHARED-FIX-002; FC-003 | `Verify` with `MarkupMode.Allow` | green |
| Finding 3: `Base/TargetAttributeListShapeCodeFixProviderBaseTests.EveryListShapeFixAllSupportsTheScopesFromTheContainingMemberToTheSolution`, every provider of the base | none (decision 17) | `GetSupportedFixAllScopes` | red |

### Why the red rows are red

- Finding 1: "Iterative code fix application": every reported list is unchanged after its fix.
- Finding 2: "Fix all in document": the single fixes, which the helper applies first, give the expected text; Fix All puts the further lists of the later list in another column.
- Finding 3: the scopes are Document, Project, Solution.

### A boundary the finding does not name

When the reported list's line begins inside the *last* attribute of a split list in front of it, that line survives the split, so the single fixes use its own whitespace, not that of the line on which the earlier list starts:

```csharp
    [A, B(
         1)] [D, E]
```

```csharp
    [A]
    [B(
         1)] [D]
         [E]
```

Fix All gives this today, and the three green rows of the 8-row test pin it. In `ThreeListsOfWhichTheSecondBreaksInsideItsLastAttribute`, both cases stand in one chain.

### How the expected outputs were checked

The new tests were also run in a throwaway worktree on `origin/main`: 23 green, 11 red. All tests of findings 1 and 3 are green there, so the expected text is `main`'s output. The 11 red rows are those of finding 2, as the finding states for `main`.

## Not covered, and why

- **Other kinds of statement** (`while`, `using`, `switch`, and so on): no code between analyzer and fix reads the kind of the statement; the finding traced all of them to one path.
- **Finding 2 in the other split rules:** `rg "CreateSplitSeparator"` finds one call, in the shared base, with no override; the three rules cover the same owner, the next member, and the next type.
- **What a Fix All in the scope of a member or a type changes:** the public constructors of `FixAllContext` take no span, so only a host can create such a context; Roslyn selects the diagnostics and hands them to the same callback as for a document.
- **FC-046:** no cost test, as in `04-test-implementer.md`.
- **Formatter:** it does not change; the inputs of finding 1 do not compile and reach only the code fix.

## Commands

```shell
scripts/test.sh --project analyzer --filter "FullyQualifiedName~VerifyFixAllSplitsTheListsOf|FullyQualifiedName~EveryListShapeFixAll|FullyQualifiedName~VerifyFixAllSplitsAList"
scripts/test.sh --project analyzer --filter "FullyQualifiedName~.RH5502|FullyQualifiedName~.RH5504|FullyQualifiedName~.RH5506|FullyQualifiedName~.RH5514|FullyQualifiedName~.RH5516|FullyQualifiedName~.RH5518|FullyQualifiedName~.RH5520|FullyQualifiedName~.RH5528|FullyQualifiedName~.RH5531|FullyQualifiedName~TargetAttributeListShapeCodeFixProviderBaseTests"
```

The first command runs exactly the 34 new rows. Architecture tests: 368 passed.

## Follow-up candidates

_None._
