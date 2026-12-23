Role: test implementer
Commit: ed33df4
Verdict: tests written

Focused run over the RH6001 to RH6022 classes, `RemoveWhitespaceRunCodeFixProviderBaseTests`, and `SpacingNextToCommentsTests`: 503 test cases, 103 red, 400 green. Every red one fails on a diagnostic that must go or on the side of a fix result that must differ, never on a compile error. `scripts/test.sh --project architecture`: 367 passed, `EveryRequirementOfAnEnforcedSpecIsCovered` included.

No intended fix or hoped-for verdict was in the prompt. `00-lead.md`, decision 3, names a structure for the implementation; no test depends on it.

## Tests

`Shared/SpacingNextToCommentsTests` is new. It runs all analyzers of the spacing namespace at once over each cell, in the documentation modes `Diagnose` and `None`, under LF and CRLF. Cells: `/* */`, `/** */`, and comments that span lines, with no whitespace, spaces, tabs, or form feeds around them; behind a token also `//` and `///`; in front of a token also a comment that starts its line.

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `SpacingNextToCommentsTests.VerifyGapWithACommentBehindTheTokenIsNotReported` (20 rows) | SHARED-SPACING-001; FC-001, FC-003, FC-016, FC-019, FC-021 | own compilation, all spacing analyzers | red |
| `….VerifyGapWithACommentInFrontOfTheTokenIsNotReported` (20 rows) | same | same | red |
| `….VerifySideInFrontOfTheTokenIsReportedWhenACommentIsBehindIt` (8 rows) | SHARED-SPACING-002 | same | 7 green, red: `s ?@.Length` (the dot is reported too) |
| `….VerifySideBehindTheTokenIsReportedWhenACommentIsInFrontOfIt` (9 rows) | SHARED-SPACING-002 | same | 8 green, red: `s?@. Length` (the `?` is reported too) |
| `….VerifyTrailingWhitespaceIsReportedWhenACommentStartsTheNextLine` (7 rows) | SHARED-SPACING-001, other side of the boundary | same | green |
| `….VerifyTheRequirementExampleIsNotReported` | SHARED-SPACING-001 | same | red |
| RH6001 `VerifyKeywordGluedToACommentIsNotReported` | RH6001-001, SHARED-SPACING-001 | `Verify` | red |
| RH6002 `VerifySidesWithACommentAreNotReported` | RH6002-004, SHARED-SPACING-001, SHARED-SPACING-002 | `Verify` | red |
| RH6002 `VerifyFixCorrectsOnlyTheSideWithoutAComment` (LF, CRLF) | RH6002-006, SHARED-SPACING-002 | `VerifyCodeFixWithEndOfLine` | red |
| RH6002 `VerifyFixOfAnAlignmentCommaCorrectsOnlyTheSideWithoutAComment` (LF, CRLF) | RH6002-003, RH6002-006, SHARED-SPACING-002 | same | red |
| RH6002 `VerifyFixKeepsACommentThatEndsOrSpansTheLine` (LF, CRLF) | RH6002-006, SHARED-SPACING-002 | same | red |
| RH6002 formatter test `VerifyFormatterOutputBehindADocumentationCommentInFrontOfACommaIsNotReported` | RH6002-004, SHARED-SPACING-001; FC-013 | `VerifyFormatter` | red |
| RH6003, RH6011, RH6012, RH6014, RH6015: `Verify…Behind{SameLine,LineStarting}CommentIsNotReported`, each also `…CarriageReturnLineFeed`; RH6011 also for a type parameter list; RH6008 and RH6017 `…SameLine…` only | RH6003-001, RH6008-001, RH6011-001, RH6012-001, RH6014-001, RH6015-001, RH6017-001 (each class its own), SHARED-SPACING-001 | `Verify` | red (26) |
| RH6003, RH6008, RH6011, RH6012 `VerifySpaceBehindAFormFeed…IsReported` | RH6003-001, RH6008-001, RH6011-001, RH6012-001 (each class its own), SHARED-SPACING-001 | `Verify` | green |
| RH6005 `VerifyOperatorKeywordGluedToACommentIsNotReported` | RH6005-001, RH6005-003, SHARED-SPACING-001 | `Verify` | red |
| RH6005 `VerifyFixInsertsOneSpaceAfterTheOperatorKeyword` | RH6005-004 | `Verify` with fix | green |
| RH6006, RH6007, RH6013, RH6018, RH6019, RH6020, RH6022 `VerifyWhitespaceBehind…InFrontOfACommentIsNotReported` | RH6006-001, RH6007-001, RH6013-001, RH6018-001, RH6019-001, RH6020-001, RH6022-001 (each class its own), SHARED-SPACING-001 | `Verify` | red |
| RH6009 `VerifyOpeningBraceGluedToACommentIsNotReported`, RH6010 `VerifyClosingBraceGluedToACommentIsNotReported` | RH6009-001 and RH6010-001, SHARED-SPACING-001 | `Verify` | red |
| RH6009 and RH6010 `VerifyEveryBraceOfTheRequirementExampleIsReported` (comment brace no longer marked) | RH6009-001 and RH6010-001, SHARED-DIAG-003 | `Verify` | red |
| RH6009 and RH6010 `VerifyTheRequirementFixExampleIsFixed` (comment line removed) | RH6009-004 and RH6010-004 | `Verify` with fix | green |
| RH6014 formatter test `VerifyDocumentationCommentBeforeClosingBracketStaysAnalyzerClean` | RH6014-001, SHARED-SPACING-001; FC-013 | `VerifyFormatter` | red |
| RH6016 `VerifySidesWithACommentAreNotReported` | RH6016-001, RH6016-002, SHARED-SPACING-001 | `Verify` | red |
| RH6016 `VerifyFixCorrectsOnlyTheSideWithoutAComment` (LF, CRLF) | RH6016-005, SHARED-SPACING-002 | `VerifyCodeFixWithEndOfLine` | red |
| RH6016 `VerifyFixKeepsACommentThatSpansTheLineOfTheSymbol` (LF, CRLF) | RH6016-005, SHARED-SPACING-002 | same | red |
| RH6016 `VerifyFixAllClosesTheGapBetweenTwoSymbolsNextToComments` (LF, CRLF) | RH6016-005, SHARED-SPACING-002; FC-008 | `VerifyFixAllInOneIterationWithEndOfLine` | red |
| RH6021 `VerifySidesWithACommentAreNotReported` | RH6021-001, RH6021-002, SHARED-SPACING-001 | `Verify` | red |
| RH6021 `VerifyFixCorrectsOnlyTheSideWithoutAComment` (LF, CRLF) | RH6021-005, SHARED-SPACING-002 | `VerifyCodeFixWithEndOfLine` | red |
| RH6021 `VerifyFixKeepsACommentThatSpansTheLineOfTheColon` (LF, CRLF) | RH6021-005, SHARED-SPACING-002 | same | red |
| RH6021 `VerifyUnspacedBaseListAndConstructorInitializerColonsAreReported` (`class E` removed) | RH6021-001, RH6021-003 | `Verify` | green |

`VerifyCodeFixWithEndOfLine` checks the single fixes, the Fix All result, and the exact line endings.

### Existing tests changed

- All 39 tests of 04-spec-author.md and the three that would have stayed green for nothing were rewritten or replaced. The renamed ones are the `Verify…IsNotReported` tests above.
- RH6011 `VerifyCommentBeforeOpeningGenericBracketDoesNotBroadenDiagnosticSpan` is removed: after the change its input and expectation equal the same-line test. RH6011-003 keeps two other tests.
- RH6003 `VerifyFixIsOfferedWhenACommentFollowsTheSemicolon` drops SHARED-WS-002.
- RH6008 and RH6017, the continuation-line tests: only their summaries changed, which said a sibling rule reports the gap.
- A search of all test projects for a marked diagnostic next to a comment found no further affected test.

## Not covered, and why

- Directive in a gap (FC-005, FC-020): pinned — RH6006, RH6007, and the other after-token rules (`…WhenADirective…`, `…WhenDirectiveFollowsOnNextLine`), RH6002 `VerifyDirectiveOnLineBrokenSideSurvivesFix`, RH6016 `VerifyFixRemovesWhitespaceOnEachReportedSideOnly`.
- Withheld fix for a comment on a later line: pinned per rule by `VerifyFixIsNotOfferedWhenACommentIsOnALaterLineOfTheGap` and `VerifyFixIsNotOfferedWhenCommentFollowsOnNextLine`.
- Analyzer-clean formatter output for `M( /* c */a, b)` and `[ /* c */0]`: no test through the formatter, because thoenissen/Reihitsu#2445 changes that output. The shared matrix covers the analyzer side.
- Fixes in the documentation mode `None`: no known host passes it to a code fix (`sdd/policy.md`, *Supported inputs*). The analyzers are tested in both modes.
- RH6004, RH6023, RH6024: unchanged. The shared matrix runs them, and they must report nothing in its cells.
- FC-046, cost: no test; the change adds no walk over nodes that the requirements ask for. The auditor judges the implementation.
- Renamer, documentation-comment ownership, unsupported shapes, and removed tokens: the change moves and removes no token and declares no shape.

## Commands

```shell
scripts/test.sh --project analyzer --filter "ClassName~SpacingNextToComments"
scripts/test.sh --project analyzer --filter "ClassName~RH600|ClassName~RH601|ClassName~RH602|ClassName~RemoveWhitespaceRun|ClassName~SpacingNextToComments"
scripts/test.sh --project architecture
```

## Follow-up candidates

_None._
