Role: test implementer
Commit: 5693332 (tests written on 83f6e40 plus the spec author's 3309931; production code untouched)
Verdict: tests written

Repair round 1, worklist item A1 (`10-auditor.md` finding #1, `00-lead.md` decision 9). The prompt carried a description of the change asked for (tests for finding #1, expected values = single fixes in sequence); it named no fix or cause beyond the auditor's finding, and the expected values come from SHARED-FIX-002 (Fix All = the single fixes in sequence) and SHARED-FIX-007 (*The line begins with a member*: each member ends on a line of its own), not from any code.

## The class

Every provider that reaches the shared-line break and still returns `WellKnownFixAllProviders.BatchFixer`:

- `rg -ln "FormatMemberOnLinesOfItsOwnAsync" src` → the helper's callers: three bases (`ExpressionBodyToBlockCodeFixProviderBase<TNode>`, `GetOnlyMemberExpressionBodyCodeFixProviderBase`, `EmptyTypeDeclarationShouldUseSemicolonCodeFixProviderBase`), RH2001, RH3202, RH3203, RH5110, RH5111, RH5113, RH5401, RH5404, RH5408, RH5417, RH5419. `rg -n "SeparateMemberAsync" src` adds `TargetAttributePlacementCodeFixProviderBase`.
- `rg -n "BatchFixer" src` crossed with that list: exactly RH5111, RH5113, RH5401, RH5408, RH5419. Every other helper caller returns `DocumentOrderFixAllProvider.Create(...)`.
- The remaining public entries of `BlankLineCodeFixUtilities` that touch the break: `SharesLineWithSiblingMemberAcrossMultiLineComment` (only the get-only base, DocumentOrder) and `FormatNodeInDocumentAsync` (`ExpressionBodyCodeFixUtilities.ConvertBodyAsync` → only the ExpressionBodyToBlock base, DocumentOrder, and RH3208, which handles local-function statements, not members). No other `BatchFixer` provider calls the helper, so no further provider belongs to the class.

## Tests
| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `RH5111AssignmentsMustHaveProperLineBreaksAnalyzerTests.FixAllOfTwoPropertyInitializersChainedAcrossLinesBeforeAThirdMemberEqualsTheSingleFixesInOneIteration` (LF, CRLF) | SHARED-FIX-002, SHARED-FIX-007; FC-008, FC-016 | `VerifyFixAllInOneIterationWithEndOfLine` | fails (both arms) |
| `RH5113DeclarationSemicolonMustStayOnDeclarationLineAnalyzerTests.FixAllOfTwoFieldsChainedAcrossLinesBeforeAThirdFieldEqualsTheSingleFixesInOneIteration` (LF, CRLF) | SHARED-FIX-002, SHARED-FIX-007; FC-008, FC-016 | `VerifyFixAllInOneIterationWithEndOfLine` | fails (both arms) |
| `RH5401ExpressionStyleGetOnlyPropertiesShouldBeSingleLinedAnalyzerTests.FixAllOfTwoPropertiesChainedAcrossLinesBeforeAThirdMemberEqualsTheSingleFixesInOneIteration` (LF, CRLF) | SHARED-FIX-002, SHARED-FIX-007; FC-008, FC-016 | `VerifyFixAllInOneIterationWithEndOfLine` | fails (both arms) |
| `RH5408SimpleAutoPropertiesShouldBeSingleLinedAnalyzerTests.FixAllOfTwoPropertiesChainedAcrossLinesBeforeAThirdMemberEqualsTheSingleFixesInOneIteration` (LF, CRLF) | SHARED-FIX-002, SHARED-FIX-007; FC-008, FC-016 | `VerifyFixAllInOneIterationWithEndOfLine` | fails (both arms) |
| `RH5419ExpressionStyleGetOnlyIndexersShouldBeSingleLinedAnalyzerTests.FixAllOfTwoIndexersChainedAcrossLinesBeforeAThirdMemberEqualsTheSingleFixesInOneIteration` (LF, CRLF) | SHARED-FIX-002, SHARED-FIX-007; FC-008, FC-016 | `VerifyFixAllInOneIterationWithEndOfLine` | fails (both arms) |

Inputs are the auditor's (class body; two reported multi-line members, the second starting on the first one's last line, a third unreported member on the second one's last line). Expected: all three members on lines of their own at depth 4.

Each test fails for the reported reason and only that one: the verifier's iterative single-fix check passes, and the failure is `Context: Fix all in document`, with the third member left on the second one's line, for example `int Q => 2; int R => 3;` (RH5401), `int Q { get; } int R { get; }` (RH5408), `int _b; int _c;` (RH5113), `public int Q { get; } = 2; public int R { get; } = 3;` (RH5111), `int this[long a] => 2; int this[short a] => 3;` (RH5419). All 464 other tests of the five classes pass.

## Not covered, and why
- The two-member cell of each rule: already pinned by each class's `GetFixAllScenario` (two adjacent members, `BatchCodeFixTestsBase`), and the auditor saw it hold.
- Project and solution Fix All scopes: the verifier runs them in the same `Verify` call after the document scope; they need no separate test.
- Comment or directive in the gap, documentation modes: unchanged by this repair. The comment-gap cell per `formatAsync` group is pinned by the 05 tests (RH5110/RH5412 for the 3-argument overload that RH5111/RH5401/RH5408/RH5419 share, RH5113 for `MoveSemicolonAsync`).
- DocumentOrder callers: sequential by construction (auditor). Their three-member cell is not tested separately.

## Commands
```shell
scripts/test.sh --project analyzer --filter "FullyQualifiedName~ChainedAcrossLinesBefore"
```

## Follow-up candidates
_None._
