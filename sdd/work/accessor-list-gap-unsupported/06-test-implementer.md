Role: test implementer
Commit: the commit that adds this file (production code as of 55cf9ca, specs as of b970f1c)
Verdict: tests written

The prompt carried no intended fix, suspected cause, or hoped-for verdict. This pass carries out decision 5 of `00-lead.md`.

## Tests
| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `CommentBeforeBraceBlankLineTests.RemovesBlankLineBetweenCommentAndEveryNamedBraceOrBracket` — the member `int P⏎// accessor⏎⏎{⏎get;⏎}` is deleted from `EveryNamedBraceOrBracketInput`, and its output is deleted from `EveryNamedBraceOrBracketExpected`. The other nine constructs and their expected output are unchanged, and "an accessor list" is dropped from the summary. Tags unchanged. | FMT-BLANK-020, FMT-INDENT-006 | AssertRuleResult | pass |
| `UnsupportedAccessorListGapCommentTests.EveryTriviaInTheGapIsUnsupported`, new row "Comment on a line of its own above a blank line" (`int P⏎// c⏎⏎{⏎get;⏎}`, reported `// c`). This is the input the deleted member held: an own-line `//`, a blank line between it and `{`, a multi-line get-only auto list. Summary extended. | FMT-UNSUP-025 | AssertUnsupportedFor (LF and CRLF) | pass |

**What the removal loses, and where the run covers it.** The removed member was a refused input: a comment on its own line in the gap of a get-only auto list, with a blank line between the comment and `{`. The run already covered every part of that input on its own:
- `EveryTriviaInTheGapIsUnsupported` "Comment on a line of its own" covers an own-line `//` with no blank line.
- `GapOfEveryKindOfPropertyAndIndexerIsUnsupported` "Get-only auto property" covers get-only.
- `AutoPropertyTrailingCommentTests.CommentOnOwnLineBeforeAccessorListIsUnsupported` covers an own-line comment in front of the list.

No test held all of these together with the blank line, so I added the row above to cover the exact case.

Red-for-the-right-reason check: with `src` from 48c7acb (before the implementation) and the new partial file moved aside, the new row failed in `AssertUnsupportedFor` (line 527, `Assert.AreEqual(text, output)`). The formatter rewrote the input instead of refusing it. On the same tree, the reduced `CommentBeforeBraceBlankLineTests` passed 35 of 35. I then restored `src` to HEAD, and `git status` shows only the two test files changed.

## Scenarios (bug fix)
_N/A (behavior change)._

## Not covered, and why
- **FMT-BLANK-020 on an accessor list's `{` that is still formatted.** No test now pins FMT-BLANK-020 between an own-line comment and the opening brace of an accessor list that is not refused, such as a list with a body or an attributed accessor. `rg -i accessor` over `tests/Reihitsu.Formatter.Test/Regression/BlankLines` and the RH5025 formatter tests finds no such case. Decision 5 asks only to remove the member, so I did not add one. The expected output of such a case (`int P⏎⏎// c⏎{ … }`, which puts a blank line above the comment) touches the open follow-up candidate about events, where a blank line also lands above the comment. That makes it a visible value for the lead to decide, not one I should pick.

## Commands
```shell
scripts/test.sh --configuration Debug --project formatter --filter "FullyQualifiedName~CommentBeforeBraceBlankLineTests|FullyQualifiedName~UnsupportedAccessorListGapCommentTests"
scripts/test.sh --configuration Debug --project formatter
```
Full formatter project on this head: `Passed! - Failed: 0, Passed: 9673, Total: 9673`. That is the implementer's 9672 plus the new row. `scripts/format.sh` on both files: `Formatted 0 of 2 file(s).`

## Follow-up candidates
_None._ The gap above is for the lead to decide within the run, and it sits next to the existing event follow-up candidate in `00-lead.md`.
