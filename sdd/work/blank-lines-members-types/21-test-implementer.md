Role: test implementer
Commit: c1c07cfc
Verdict: tests written

Repair round 1: auditor finding #2 (`19-auditor.md`) and the new FMT-BLANK-022 split-declaration example (`20-spec-author.md`). My prompt carried no intended fix, suspected cause, or hoped-for verdict.

## Tests
| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `MemberGapDirectiveBlankLineTests.DirectiveRunAcrossRegionGetsBlankLineBehindEndIf` — `}` / `#if NEVER … #endif` / `#pragma` / `#region R` / `#pragma` / member | FMT-BLANK-026, FMT-BLANK-021 | `AssertRuleResult` (LF and CRLF, second pass) | pass (behavior already implemented) |
| `FieldGroupBlankLineTests.BlankLineBehindSplitCommentedDeclarationIsRemovedBeforeFieldOfSameGroup` — spec example, same-group side | FMT-BLANK-022 | `AssertRuleResult` | pass |
| `FieldGroupBlankLineTests.BlankLineBehindSplitCommentedDeclarationIsKeptBeforeFieldOfOtherGroup` — spec example, `static` field behind | FMT-BLANK-022 | `AssertRuleResult` | pass |

The expected value of the region test is derived from FMT-BLANK-026: the run, regions aside, is both `#pragma` lines. The line above it is `#endif`, which ends, so the separation point and the blank line go behind the `#endif`. FMT-BLANK-013 frames the region. It agrees with the auditor's probe `/tmp/aud/fmt4/r1.cs`.

Falsification: in a scratch worktree (`/tmp/ti21`, since removed, nothing committed) I changed the branch `else if (SyntaxTriviaUtilities.IsRegionDirective(trivia) == false)` in `BlankLineEditor.FindCodeStartLineIndex` to a plain `else`. With that change the new region test fails, and the other 22 tests of the class still pass. So the test now holds the region-skipping branch.

I did not mutate the split-declaration tests. The spec author's run of `main` (a315c7b8) on the same input keeps the blank line, so the same-group test would fail there. The other-group side is unchanged from `main`, and it holds the FMT-BLANK-021 side of the condition.

## Not covered, and why
- Coverage first:
  - `FieldDeclarationSplitTests.SpecExampleOrdinaryCommentInFrontAndCommentInsideTheFirstValueDoNotKeepTheDeclarationUnsplit` (FMT-STRUCT-030) pins a similar same-group output. Its next declaration, however, is itself split and carries a comment inside its value. It is not the FMT-BLANK-022 example, so the example got its own test.
  - No existing test held the other-group side.
- Other region shapes beside a run (`#pragma`/`#region`/member, `#region`/`#pragma`/member, and the others the auditor traced) give the same output with or without the branch. They cannot falsify it, so they got no tests.
- Documentation-comment variants of the split case (`///` in mode `None` splits; in mode `Parse` FMT-STRUCT-030 leaves the declaration unsplit) go through the same comment check as the ordinary `//` case. The unsplit mode-`Parse` side is already pinned by the FMT-STRUCT-030 tests in `FieldDeclarationSplitTests`. I added no new cell.

## Commands
```shell
SQUAD_ROLE=test-implementer REIHITSU_TIMING_LOG=/home/user/Reihitsu/sdd/work/blank-lines-members-types/timing.log scripts/test.sh --project formatter --filter "FullyQualifiedName~MemberGapDirectiveBlankLineTests|FullyQualifiedName~FieldGroupBlankLineTests|FullyQualifiedName~FieldDeclarationSplitTests"   # 85 passed
SQUAD_ROLE=test-implementer REIHITSU_TIMING_LOG=/home/user/Reihitsu/sdd/work/blank-lines-members-types/timing.log scripts/test.sh --project formatter        # 10638 passed (requested by the lead)
SQUAD_ROLE=test-implementer REIHITSU_TIMING_LOG=/home/user/Reihitsu/sdd/work/blank-lines-members-types/timing.log scripts/test.sh --project architecture     # 331 passed
```

## Follow-up candidates
_None._
