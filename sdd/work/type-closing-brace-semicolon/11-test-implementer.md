Role: test implementer
Commit: 1ee7a5b
Verdict: tests written

Repair round 1, decision 12. Only test files change. The prompt carried no intended fix, suspected cause, or hoped-for verdict beyond decision 12 itself and the statement that the tests should pass at this head.

## Tests

Both classes are in `tests/Reihitsu.Analyzer.Test/Formatting/`.

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `RH5110GenericTypeConstraintsShouldBeOnTheirOwnLineAnotherBuildTests.VerifySemicolonOfAnExtensionBlockBelowAConditionalDirectiveStaysWhenTheBodyIsLaidOut` (semicolon on the brace's line, and on a line of its own; each LF and CRLF) | RH5110-003, FMT-STRUCT-031 | `VerifyCodeFixWithEndOfLine` | green |
| `RH5404ElementMustNotBeOnSingleLineAnotherBuildTests.VerifySemicolonOfALaidOutExtensionBlockBelowAConditionalDirectiveStaysInTheFixOfItsClass` (LF and CRLF) | RH5404-003, FMT-STRUCT-031 | `VerifyCodeFixWithEndOfLine` | green |

The inputs and expected results are the blocks of the change doc's `Visible output changes`. The RH5110 row with the semicolon on a line of its own is added: its expected result follows from RH5110-003 (the semicolon stays) and FMT-INDENT-040 (the column of the closing brace).

**Existing tests searched first.** No RH5110 test holds an extension block below a conditional directive. The only such RH5404 test reports the block itself, not the class around it.

**How red was observed.** In a throwaway worktree outside the repository, now removed, with `src/Reihitsu.Core/EmptyTypeDeclarationSemicolonAnalysisUtilities.cs` as on 92b97ee and everything else as on this head. Of the 40 tests of the two classes, 8 failed: the 6 new rows, and the 2 rows of `VerifyOwnSemicolonOfAnExtensionBlockBelowAConditionalDirectiveStaysInTheFix`, which pins the same condition. Each failure is the fix result without the expected semicolon; the rest of the result agrees. On this head all 40 pass, and `--project architecture` passes (375).

## Not covered, and why

- **The other side of both conditions.** Pinned: `SemicolonWithOnlyWhitespaceInFrontOfItGoesWhenTheBodyIsLaidOut` (RH5110), `FixRemovesTheSemicolonOfALaidOutExtensionBlock` (RH5404), and, for a directive in front of another declaration, `ConditionalDirectiveInFrontOfAnotherDeclarationLosesTheSemicolon` (formatter).
- **Each kind of conditional directive in front of the block.** Pinned by `ConditionalDirectiveInFrontOfAnExtensionBlockKeepsTheSemicolon` (formatter); both fixes reach the same `KeepsSemicolonBehindClosingBrace` (`05-test-implementer.md`).
- **The RH5404 example with an empty block.** Its value, the kept semicolon of the reported block, is pinned by the existing RH5404 test named above, whose block has a member.
- **RH5110 on a class around an extension block.** An extension block needs a non-generic static class, which has no constraint clause.

This replaces the entry on the RH5110 fix under *Not covered, and why* in `05-test-implementer.md`.

## Commands

```shell
scripts/test.sh --project analyzer --filter "FullyQualifiedName~RH5110GenericTypeConstraintsShouldBeOnTheirOwnLineAnotherBuild|FullyQualifiedName~RH5404ElementMustNotBeOnSingleLineAnotherBuild"
scripts/test.sh --project architecture
```

## Follow-up candidates

_None._
