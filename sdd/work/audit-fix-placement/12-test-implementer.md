Role: test implementer
Commit: 6a743a71e7001f0d6894f7798bd65906727bbc44
Verdict: tests written

Repair round 1: decision 12 of `00-lead.md` (audit finding #1) and RH7310-005 as changed in 823be9a. The prompt only named the change. It carried no suspected cause and no hoped-for verdict. Decision 13 (dead fallback in `BracesWouldSplitDirectivePair`) changes no behavior and gets no test: the input it covers has a syntax error and never reaches the provider (auditor finding #2).

All tests are in `tests/Reihitsu.Analyzer.Test/Formatting/RH7310EmptyRegionsShouldBeRemovedAnalyzerTests.cs`. Expected values come from the RH7310-005 examples in 823be9a. The namespace outputs follow the same SHARED-FIX-007 body-edge removal.

## Tests
| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `FixIsOfferedForACommentAboveTheRegionWhenTheClosingBraceFollowsTheEndRegionDirectly` (LF, CRLF). This replaces `NoFixIsOfferedForACommentAboveTheRegionWhenTheClosingBraceFollowsTheEndRegionDirectly`, which flips under decision 12 | RH7310-005 | `Verify` | fail: the fix is withheld, so the region stays |
| `FixIsOfferedForACommentAboveTheRegionWhenABlankLineAndTheClosingBraceFollowTheEndRegion` (LF, CRLF). Auditor member f1 and the new spec example | RH7310-005 | `Verify` | pass |
| `FixIsOfferedForACommentAboveTheRegionWhenTheClosingBraceOfANamespaceFollowsTheEndRegionDirectly` | RH7310-005 | `Verify` | fail: the fix is withheld |
| `FixIsOfferedForACommentAboveTheRegionWhenTwoBlankLinesAndTheClosingBraceOfANamespaceFollowTheEndRegion`. Auditor member f4 | RH7310-005 | `Verify` | pass |
| `NoFixIsOfferedForACommentAboveTheRegionWhenACommentLineFollowsTheEndRegionInFrontOfTheClosingBrace`. The other side of the new "does not start with `}`" condition (FC-003), following the spec author's source-line reading | RH7310-005 | `VerifyNoCodeFixIsOffered` | pass |
| `FixAllRemovesTheRegionWhoseCommentEndsUpAboveTheClosingBraceBesideAWithheldRegion`. A kept closing-brace region next to a withheld code-direct region in one document | RH7310-005 | `Verify` with `MarkupMode.Allow` | fail: both regions stay |

Run on 6a743a7: the RH7310 class gives `Failed: 4, Passed: 44, Total: 48`. The 4 failing cases are exactly the ones marked fail above. Each fails with an iterative code-fix diff in which `#region` and `#endregion` stay below the comment, which is today's withheld fix. `scripts/test.sh --project architecture` passes: 247/247, and requirement coverage holds after the rename.

## Scenarios (bug fix)
| Scenario | Line ending | Surface | Result | Observed vs expected |
|---|---|---|---|---|
| Comment directly above `#region`, `}` of a type directly below `#endregion` | LF, CRLF | code fix | reproduced | no fix is registered. Expected: the fix is offered and the comment ends up directly above `}` |
| Same, `}` of a namespace | LF | code fix | reproduced | no fix is registered. Expected: the fix is offered |
| Same, inside Fix All next to a withheld region | LF | Fix All | reproduced | both regions stay. Expected: the closing-brace region is removed |
| Blank line(s), then the `}` of a type or a namespace | LF, CRLF (type) / LF (namespace) | code fix | holds | the fix is offered with the specified output |

## Not covered, and why
- Existing tests whose output the spec diff changes: only the flipped `…ClosingBraceFollowsTheEndRegionDirectly`. I searched the test projects with `rg RH7310`, and the only other hit is `RulesetTests.cs` (severity config). `FixIsOfferedForACommentAboveTheRegionWhenABlankLineFollowsTheEndRegion`, the code-direct `NoFix…` tests (`//` and `/* */`), and the earlier Fix All test keep their outputs under the changed text. They are unchanged.
- The namespace cases run under LF only. The CRLF axis goes through the same `RemoveDirectiveLines` path, and the type cases already cover it under both line endings.
- Formatter parity and idempotency: the formatter never removes a region (`AGENTS.md`, region formatting), so this rule has no counterpart surface.
- A `}` below `#endregion` inside a method body: RH7310 does not report a region inside executable code (`VerifyEmptyRegionInsideMethodBodyIsNotReported`).
- A directive in the gap (FC-019 counterpart): a directive line directly below `#endregion` is neither blank nor `}`, so it takes the same arm as the comment-line test.
- Other failure classes are unchanged from 03/06-test-implementer.md. This round changes only the `}` arm of one condition.

## Commands
```shell
scripts/test.sh --project analyzer --filter "FullyQualifiedName~RH7310EmptyRegions"
scripts/test.sh --project architecture
```

## Follow-up candidates
_None._
