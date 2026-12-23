Role: test implementer
Commit: c1f86d2
Verdict: tests written

32 new tests (data rows counted): 18 fail on the unchanged code, 14 pass. Each failure is a fix that is offered or withheld against the spec, or a diagnostic that is still missing. No input has a compiler error. The architecture tests pass (367).

## Tests

Classes are in `tests/Reihitsu.Analyzer.Test/Formatting/`: *Placement* and *TopLevel* are the two `RH7303…` classes of `05-test-implementer.md`, *RH7310* is `RH7310EmptyRegionsShouldBeRemovedAnalyzerTests`.

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| Placement `NoCodeFixForRegionsWhoseDirectivesAloneSeparateACommentFromCode` (3 rows; decision 13) | RH7303-006, SHARED-FIX-003 | `VerifyNoCodeFixIsOffered` LF, CRLF | fails |
| Placement `CodeFixIsOfferedForNestedRegionsThatNoCodeFollowsDirectly` (4 rows; one is a blank line between the `#endregion` lines) | RH7303-006, RH7303-004, SHARED-FIX-002; FC-003 | `Verify` with one Fix All iteration, `ApplyCodeFixAsync` per region, LF, CRLF | passes |
| Placement `CodeFixIsWithheldOnlyForTheEmptyRegionAtTheStartOfARegionThatHoldsCode` LF, CRLF | RH7303-006 | `Verify`, markup in the fixed state | fails |
| Placement `CodeFixIsWithheldForACommentThatWouldHeadTheRegionBelow` LF, CRLF (decision 16) | RH7303-006 | `TryApplyCodeFixAtAsync` per region, `Verify` with two Fix All iterations | fails |
| Placement `NoCodeFixWhenTheEndRegionBelowThatIsNotReportedStandsDirectlyAboveCode` LF, CRLF | RH7303-006 | `VerifyNoCodeFixIsOffered` | fails (no diagnostic yet) |
| Placement `NoCodeFixForACommentDirectlyAboveTheEndRegionInFrontOfALineThatIsNoClosingBrace`: 4 rows added (decision 14: two comments over two lines; decision 17: `/* a */ // b`, and `// c` behind the end of a comment over two lines) | RH7303-006 | as before | fails |
| Placement `CodeFixIsOfferedForACommentThatWouldNotStandDirectlyAboveCode`: 5 rows added (the same forms behind code, a `/** */` comment behind code, a `#pragma` between the comment and the `#endregion`) | RH7303-006, RH7303-004; FC-003 | as before | passes |
| TopLevel `CodeFixIsOfferedForACommentAboveTheEndRegionsOfNestedRegionsAtTheEndOfTheFile` LF, CRLF | RH7303-006 | `Verify` with one Fix All iteration | fails (diagnostics missing) |
| RH7310 `NoFixIsOfferedForEveryCommentFormThatStandsDirectlyAboveTheRegion` (4 rows; decisions 14, 17) | RH7310-005 | `VerifyNoCodeFixIsOffered` LF, CRLF | 2 fail (decision 17), 2 pass (decision 14, as on `main`) |
| RH7310 `FixIsOfferedForEveryCommentFormThatStartsBehindCodeAboveTheRegion` (4 rows) | RH7310-005; FC-003 | `VerifyCodeFixWithEndOfLine` LF, CRLF | 1 fails (`/** a */` behind code), 3 pass |

In `CodeFixIsWithheldForACommentThatWouldHeadTheRegionBelow` the fix of the lower region was run and matches; the `Verify` call behind the failing assertion has not been reached yet.

### Earlier test changed

TopLevel `RegionThatHoldsOrSplitsATopLevelStatementIsReportedAndRemoved`, row "Between two statements": its region held only `// a`, directly above the `#endregion` and with code directly below, and the test expected the fix. RH7303-006 withholds it, in the earlier wording too. The region now holds a blank line, so the row still pins the place; it passes. The row was my role's error; no implementer had worked against it.

No other test of `05-test-implementer.md` contradicts the amended RH7303-006: I read each input of the three classes in which a comment stands above a region directive.

## Not covered, and why

- **Decision 15**: no test can measure it, as the decision says.
- **RH7310 over several directive lines**: RH7310-005 reads only the line directly above the `#region`; decision 13 does not change it.
- **The comment inside each other element kind**: the check reads lines, not the element.

## Findings

- **RH7310 withholds the fix for a `/** */` comment behind code.** `int _a; /** a */`, `#region Methods`, `#endregion`, `int _b;`: no fix is offered on the unchanged code, although RH7310-005 says that a comment behind code keeps the fix. The parser puts a documentation comment behind code into the leading trivia of the next token, not into the trailing trivia of the code. The check is the one both rules share by decision 5, so both are pinned: the RH7310 row fails now, and the RH7303 row passes now and fails if the check is shared as it stands.

## Commands

```shell
scripts/test.sh --project analyzer --filter "FullyQualifiedName~RH7303DoNot|FullyQualifiedName~RH7310Empty"
scripts/test.sh --project architecture
```

## Follow-up candidates

_None._

The prompt carried no intended fix and no hoped-for verdict.
