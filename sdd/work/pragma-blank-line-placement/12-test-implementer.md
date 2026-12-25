Role: test implementer
Commit: 86cf108eda53105bae0680cafd7fab7b32131a06
Verdict: tests written

Repair round 1: finding 1 and the second hint of `10-auditor.md`, and the example that `11-spec-author.md` added. The suggested change to production code in finding 1 was not used to derive a test.

## Tests
| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `BlankLinePhaseDirectiveGapCostTests.ManyAlternatingDirectivesAreSeparatedAtLinearCost` (new) | FMT-BLANK-026; FC-046, FC-017 | `AssertLinearCost` in the class: exact output of 4,000 pairs, and the time ratio to 100 files of 40 pairs | fails: 3.075 s against 0.056 s, ratio 55.3, bound 7 |
| `BlankLinePhaseDirectiveGapCostTests.ManyDirectivesBelowOneCommentArePlacedAtLinearCost` (changed: uses the same helper; input, size, and bound as before) | FMT-BLANK-026; FC-046 | the same | passes |
| `HeaderGapDirectiveBlankLineTests.CommentDirectlyBehindUsingBlockGetsBlankLineAboveItInFrontOfWholeGroup` (new, the added spec example) | FMT-BLANK-026, FMT-BLANK-011, FMT-BLANK-023, FMT-BLANK-024 | `AssertRuleResult` (LF, CRLF, second pass) | passes |

Renamed in `MemberGapDirectiveBlankLineTests`, nothing else changed, all pass:

| Old name | New name |
|---|---|
| `ConditionalGroupAboveDirectiveRunKeepsItsPlacement` | `ConditionalGroupAboveSwitchingDirectiveKeepsItsPlacement` |
| `EndIfAboveDirectiveRunBehindUsingBlockGetsTheBlankLine` | `EndIfAboveSwitchingDirectiveBehindUsingBlockGetsTheBlankLine` |
| `DirectiveRunAcrossRegionGetsBlankLineBehindEndIf` | `SwitchingDirectivesAcrossRegionGetBlankLineBehindEndIf` |

**Noise.** Each side is measured three times in turn and the shortest time counts, so a pause neither fails the test nor hides a quadratic cost. The second half matters: in a first version, a slow first measurement of the small files (0.392 s instead of 0.045 s) brought the red ratio down to 12.4.

| Production code | Machine | Ratio, alternating directives | Ratio, below one comment |
|---|---|---|---|
| head | no other load | 55.3 | passes |
| head | 8 busy loops | 73.2 | passes |
| throwaway linear insertion, in a separate worktree, removed again | no other load, 3 runs | 0.3 to 0.4 | 1.3 |
| the same | 8 busy loops, 3 runs | 0.2 to 0.6 | 0.9 to 1.2 |

The new cost test takes about 11 s while it is red and about 1 s once the cost is linear.

## Not covered, and why

- **The cost behind the using block, behind the namespace head, and in front of a switch section**: all gaps reach one insertion loop. `rg InsertBlankLinesAtSeparationPoints src -g '*.cs'` gives three callers, all in `BlankLineEditor`, and one non-virtual method; the callers differ only in the range of lines they pass. One test covers it.
- **The shapes the audit found quadratic on `main` too** (whole groups, a comment between the directives): outside finding 1.
- **The added example**: a search of all test sources for a using directive, a comment on the next line, and an `#if` below it, with only comments, directives, or blank lines between, found no test, so none pinned it.

## Commands

```shell
scripts/test.sh --project formatter --filter "FullyQualifiedName~BlankLinePhaseDirectiveGapCostTests"
scripts/test.sh --project formatter --filter "FullyQualifiedName~HeaderGapDirectiveBlankLineTests|FullyQualifiedName~MemberGapDirectiveBlankLineTests"
```

Results on the unchanged production code: 1 passed, 1 failed; 52 passed. `scripts/test.sh --project architecture`: 368 passed.

## Follow-up candidates

_None._
