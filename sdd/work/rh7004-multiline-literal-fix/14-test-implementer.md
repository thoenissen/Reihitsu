Role: test implementer
Commit: <set in the commit that adds this file; see `git log -1 -- sdd/work/rh7004-multiline-literal-fix/14-test-implementer.md`>
Verdict: tests written

Repair round 1, lead decision 15, for the clause `12-spec-author.md` added to RH7004-007 and RH3004-006 (d7e501a): a tab on a content line of a raw string literal that holds only whitespace withholds neither fix. My prompt named the worklist only. It held no intended fix, suspected cause, or hoped-for verdict to ignore. Expected values are derived from RH3004-006 as amended, not from the code's output. The shift is computed per RH3004-006: braces in the column of the lambda's `(`, the first statement one level inside, every moving line by the same shift. The inputs are the spec author's fixtures `/tmp/sa12/r3in/right.cs` and `left.cs`. A script confirmed that each test's input, with markers expanded and markup stripped, is byte-identical to its fixture. The expected tab lines (42 spaces + tab on the right shift, 29 spaces + tab on the left shift) agree with the outputs the spec author reported from `scripts/apply-fix.sh`.

The clause states today's output of both fixes, so these are tests for existing behavior: they pass on this head, as they must.

## Tests
| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `RH7004UsingDeclarationsShouldNotBeUsedMovedStringsAndCommentsTests.WhitespaceOnlyContentLineOfAMovingRawStringWithATabMovesWithIt` (LF, CRLF): tag `RH7004-007` added next to `RH7004-008`; body unchanged | RH7004-007, RH7004-008 | `VerifyCodeFixWithEndOfLine` | pass |
| `RH3004UseLambdaSyntaxMovedStringsAndCommentsTests.FixMovesAWhitespaceOnlyContentLineWithATabOfARawStringLiteralRightInFrontOfItsWhitespace` (LF, CRLF): first statement on its own line in column 8, braces go to column 30. The shift is +26, so the line of 16 spaces + tab becomes 42 spaces + tab | RH3004-006 | `VerifyCodeFixWithEndOfLine` | pass |
| `RH3004UseLambdaSyntaxMovedStringsAndCommentsTests.FixMovesAWhitespaceOnlyContentLineWithATabOfARawStringLiteralLeftByTheWhitespaceInFrontOfTheTab` (LF, CRLF): first statement in column 23, braces go to column 15. The shift is -4, so the line of 33 spaces + tab becomes 29 spaces + tab, and the shift takes only spaces in front of the tab | RH3004-006 | `VerifyCodeFixWithEndOfLine` | pass |

## Not covered, and why
- The other side of the condition on the RH3004 block-body path, a tab in front of the first character of a moving raw-string line, which withholds the fix: already pinned by `RH3004UseLambdaSyntaxMovedStringsAndCommentsTests.FixWithheldForATabInFrontOfTheLinesOfARawStringLiteralThatMoves` (LF and CRLF). The two new tests sit next to it. For RH7004, the existing tests the earlier passes tagged RH7004-007 pin it.
- A left shift that would reach the tab cannot occur. CS9003 requires a whitespace-only line holding a tab to begin with the closing quotes' indentation, as the spec author checked. That indentation is spaces, or the fix is withheld. The shift never crosses column 0 on the closing quotes' line. So no test is possible.
- A whitespace-only line shorter than a left shift (written empty) is pinned by `FixWritesAWhitespaceOnlyContentLineOfARawStringLiteralThatIsShorterThanALeftShiftEmpty`.
- Fix All, convergence, and comment or directive cells: these are unchanged by a spec clarification without a production change. The class's `GetFixAllScenario` already covers Fix All.
- Line limit (RH2111, 3000): the RH3004 class is now 1115 lines and the RH7004 class 1587.

## Commands
```shell
scripts/test.sh --project analyzer --filter "FullyQualifiedName~RH3004UseLambdaSyntaxMovedStringsAndCommentsTests.FixMovesAWhitespaceOnlyContentLineWithATab|FullyQualifiedName~WhitespaceOnlyContentLineOfAMovingRawStringWithATabMovesWithIt"
scripts/test.sh --project architecture
```
Results on this head: 6 passed, 0 failed (analyzer filter); 282 passed (architecture).

## Follow-up candidates
_None._
