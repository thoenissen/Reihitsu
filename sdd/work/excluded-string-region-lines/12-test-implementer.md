Role: test implementer
Commit: the commit that adds this file
Verdict: tests written

Repair round 1, findings 1 to 3 of handover 10, on the specs as of df28ac3. The prompt carried no intended fix; the *Suggested change* column of handover 10 was not used for expected values. A data row counts as one case; LF and CRLF are separate cases or run inside one.

| Finding | New cases that fail | New cases that pass |
|---|---|---|
| 1 | 41 | 16 |
| 2 | 38 | 5 |
| 3 | 1 | 0 |

Every failure was read. It differs from the specified output only in an offered fix, on a kept directive line, or, in the two regular-string rows named below, on an `#endregion` line of a part.

## Tests

`A/` is `tests/Reihitsu.Analyzer.Test/`, `F/` is `tests/Reihitsu.Formatter.Test/`.

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| **Finding 1** | | | |
| `NoFixIsOfferedWhenAQualifiedReferenceStandsBelowADirectiveLineNextToAnOpeningOfAString` in the `…CasingAnalyzerTests` of RH4002, RH4103, RH4106, RH4107, RH4111, RH4114 (`A/Naming`) and in `A/Design/RH2001…AnalyzerTests` (each: a `#pragma` without a tab, a region with tabs; LF, CRLF) | SHARED-FIX-018 | `VerifyNoCodeFixIsOffered` | fail, 28 |
| `A/Naming/RH4002…AnalyzerTests` | | | |
| `NoFixIsOfferedWhenAnotherDirectiveLineWithTheSameTextStaysNextToAnOpeningOfAString` | SHARED-FIX-018 | same | fail, 2 |
| `NoFixIsOfferedWhenTheQualifiedReferenceStandsBelowADirectiveLineOfAnotherDocumentNextToAnOpeningOfAString` (also in `RH2001…AnalyzerTests`) | SHARED-FIX-018 | `Verify` with a second document | fail, 2 + 2 |
| `FixAllCorrectsTheOtherClassAndKeepsTheOneWhoseRenameChangesADirectiveLineNextToAnOpeningOfAString` (RH2001: `…TheOtherProperty…`) | SHARED-FIX-018; FC-008 | `Verify`, single fixes and Fix All at every scope | fail, 2 + 2 |
| `FixAllKeepsAClassWhoseRenameChangesADirectiveLineOnlyBehindAnotherRename` | SHARED-FIX-018, SHARED-FIX-002; FC-008 | same | fail, 2 |
| `FixKeepsADirectiveLineAboveARenamedReferenceNextToAnOpeningOfAString` (also in `RH2001…AnalyzerTests`) | SHARED-FIX-018; FC-003 | `VerifyCodeFixWithEndOfLine` | pass, 2 + 2 |
| `FixKeepsADirectiveLineAboveARenamedReferenceInAnotherDocumentNextToAnOpeningOfAString` | SHARED-FIX-018 | `Verify` with a second document | pass, 2 |
| `FixIsOfferedWhenTheDirectiveLineStandsAboveAnotherMemberThanTheQualifiedReference` | SHARED-FIX-018 | `VerifyCodeFixWithEndOfLine` | pass, 2 |
| `FixIsOfferedWhenTheResultKeepsTheDirectiveLineAboveTheQualifiedReference` (line in column 0, with a tab and trailing whitespace) | SHARED-FIX-018 | same | pass, 2 |
| `FixIsOfferedWhenAQualifiedReferenceStandsBelowADirectiveLineNextToARegularString` (LF) | SHARED-FIX-018; FC-003 | same | pass, 1 |
| `FixIsOfferedWhenOnlyTheDirectivesOfTheBranchItselfStandAboveTheQualifiedReference` (LF) | SHARED-FIX-018; FC-002 | same | pass, 1 |
| `FixIsOfferedWhenTheOpeningOfAStringStandsInAnotherDocumentThanTheDirectiveLine` (LF) | SHARED-FIX-018 | `Verify` with a second document | pass, 1 |
| `A/Design/RH2001…AnalyzerTests.FixKeepsADirectiveLineBelowAPropertyItWritesOnFewerLinesNextToAnOpeningOfAString` | SHARED-FIX-018 | `VerifyCodeFixWithEndOfLine` | pass, 2 |
| `A/Naming/RH4107…AnalyzerTests.FixAllSkipsAGroupWhoseMemberIsUsedBelowADirectiveLineNextToAnOpeningOfAString` (the withheld member first, second) | SHARED-CASING-010, SHARED-FIX-018 | `Verify` with `BatchFixedCode` | 1 fail, 1 pass |
| **Finding 2** | | | |
| `F/Unit/ReihitsuFormatterLayoutOnlyModeKeptDirectiveLineTests` (each LF and CRLF, two passes) | | `FormatNodeInDocumentAsync` with the members as parts | |
| `DirectiveLinesInsideAPartStayAsWrittenNextToAnOpeningOfAString` (6 gaps) | FMT-PIPE-035, FMT-PIPE-044; FC-020, FC-004 | | 4 fail; one blank line and a comment without a space pass |
| `DirectiveLinesInsideAPartAreLaidOutNextToARegularString` (3 gaps) | FMT-PIPE-035, FMT-PIPE-044; FC-003 | | 2 fail; one blank line passes |
| `DirectiveLinesInsideAPartStayAsWrittenBehindAnOpeningOfAStringInFrontOfTheTarget` | FMT-PIPE-035, FMT-PIPE-044; FC-001 | | fail |
| `PartKeepsItsCodeWhenItsKeptRegionLinesStandLeftOfTheDistanceItMoves` | FMT-PIPE-035, FMT-PIPE-044 | | fail |
| `A/Formatting/RH5110…AnotherBuildTests`: `FixKeepsDirectiveLinesOf…` (`ATypeBelowTooManyBlankLines`, `ATypeWithoutBlankLines`, `AMethodBody`, `ATypeBehind…`), `FixAllKeepsDirectiveLinesOfSeveralTypes…` | FMT-PIPE-035, FMT-PIPE-044 | `VerifyCodeFixWithEndOfLine`, `VerifyFixAllInOneIterationWithEndOfLine` | fail, 10 |
| `RH5110…AnotherBuildTests.FixRemovesWhitespaceAtTheEndOfADirectiveLineOfATypeNextToARegularString` | FMT-PIPE-035, FMT-PIPE-044 | `VerifyCodeFixWithEndOfLine` | pass, 2 |
| `A/Formatting/RH5404…LinesAboveMembersTests`: `…AMethodBodyBelowTooManyBlankLines…` | FMT-PIPE-035, FMT-PIPE-044 | same | fail, 2 |
| same class: `…AMemberBelowADocumentationComment…` | FMT-PIPE-037, FMT-PIPE-044 | same | fail, 2 |
| same class: `FixAllKeepsDirectiveLinesOfSeveralTypes…` | FMT-PIPE-035, FMT-PIPE-037, FMT-PIPE-044 | `VerifyFixAllInOneIterationWithEndOfLine` | fail, 2 |
| `FixKeepsDirectiveLinesOfAnElement…` (RH5303, RH5304, RH5305), `…ABranch…` (RH5308), `…ACondition…` (`RH5403…HeaderTests`), `…AnotherAccessor…` and `…ASignatureNextToADocumentationComment…` (RH5417), all in `A/Formatting` | FMT-PIPE-035, FMT-PIPE-044; FC-016 | `VerifyCodeFixWithEndOfLine` | fail, 14 |
| **Finding 3** | | | |
| `A/Shared/KeptDirectiveLineCostTests.FixForManyTabsBehindKeptDirectiveLinesIsRegisteredInLinearTime` (category `Cost`) | RH5601-005; FC-046 | `LinearCostVerifier` | fail: ratio 62 for 8 times the tabs, bound 20 |

`A/Shared/KeptDirectiveLines.cs` holds the uncompiled branch the analyzer tests of finding 2 share.

## Observations

- **Finding 1, where the change appears.** The solution the renamer returns still holds the directive line as written. The line is changed only in the changed solution of the code action's operations (`CodeAction.GetOperationsAsync`), after the workspace's own processing of the action. In a throwaway copy, a comparison of the renamer's solution left all 33 failing casing cases failing; the same comparison on the operations' solution made them all pass. RH2001, with 8 failing cases, was not tried.
- **Finding 2, the rules handover 10 lists as holding or unconfirmed:**

| Rules | Result |
|---|---|
| RH5303, RH5304, RH5305, RH5308, RH5403, RH5417 | the fix is offered and fails. With the region line left of the distance the part moves, as in the fixture of handover 10, the kept lines stay, but the part loses its code (its blank lines are removed), which FMT-PIPE-035 forbids |
| RH3005, RH5101, RH5102, RH5105 to RH5109 | no fix is offered for a construct that holds a directive (RH5101-004, RH5102-004, RH5105-004 to RH5109-004); RH3005, RH5101, RH5105 to RH5108 run with `scripts/apply-fix.sh`; the fixtures for RH5102 and RH5109 raised no diagnostic, so their specs decide |
| RH5306, RH5307 | not reported where a directive stands between the brackets (their specs; the RH5306 fixture raised none) |

- **Finding 2 also shows without an opening.** The two failing regular-string rows: an `#endregion` line whose gap a phase changed does not move with its part and loses its trailing whitespace, while its `#region` line moves. The active `#endregion` of the *Active region* row stays behind in the same way. FMT-PIPE-035 decides the expected column. The behavior comes from the code finding 2 names.
- **The new examples of SHARED-FIX-018 hold on the build.** All three were compiled and run: the nested class gives `global::Order` and the `#pragma` line without its two spaces; without it, and in the other document, the results are as written there. No difference to the spec.
- The expected values come from the specs. A throwaway copy with rough patches, since deleted, showed that they can be met: all cases of finding 2 that it ran, the casing cases of finding 1, and the cost bound of finding 3 (1 s for both line endings). The RH2001 cases were not shown to be satisfiable there.

## Not covered, and why

- The other rules on `CasingCodeFixProviderBase<T>`: `rg "CasingCodeFixProviderBase<"` finds 27 providers; registration and Fix All are sealed in the base, and every rename goes through its `RenameDeclarationAsync` or `RenameOutsideHiddenCodeAsync`. The rules of the finding's table and RH4107 are tested.
- LF only for the three cases marked so: under CRLF, the rename writes one LF there today, see *Follow-up candidates*.
- The cost of a document Fix All for RH5601: it grew faster than linearly before this change too (handover 10), so a linear bound would fail for another reason.
- RH5603 to RH5605, the analyzers, and the whole-document formatter: not reached by the repair; pinned by the tests of handover 05.

## Commands

```shell
scripts/test.sh --project formatter --filter "FullyQualifiedName~KeptDirectiveLine|FullyQualifiedName~LayoutOnlyMode"
scripts/test.sh --project analyzer --filter "FullyQualifiedName~OpeningOfAString|FullyQualifiedName~NextToARegularString|FullyQualifiedName~FixIsOfferedWhen"
scripts/test.sh --project cost --filter "FullyQualifiedName~KeptDirectiveLineCost"
scripts/test.sh --project architecture
```

The changed analyzer classes ran in full: only the cases above fail. The other six cost tests of the class pass. Architecture: all 368 pass.

## Follow-up candidates

- A rename that qualifies a reference below an indented directive writes one LF into a CRLF document, for RH4002 (`scripts/apply-fix.sh RH4002`: `line-ending-drift`), also without an opening in the document. Handover 10 saw it on its fixture. It changes a line break, no code; corpus hit: not searched; whether `main` does the same was not run.
