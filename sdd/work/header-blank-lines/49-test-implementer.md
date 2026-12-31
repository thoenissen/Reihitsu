Role: test implementer
Commit: 98e045e19b66de1c742e154de56fd1bbeddb2c2e
Verdict: tests written

## Tests
| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `CommentLedFirstTokenAnchorTests.LambdaBlockAlignsToLambdaBehindCommentThatLeadsTheLine` (corrected, no new test) | FMT-INDENT-028, FMT-INDENT-030 | `AssertRuleResult` | pass |

The fixture read `M());` / `};`; input and expected value now read `M();` / `});` (decision 32). The input parses without an error. The expected columns are unchanged: the lambda's `(` stands in column 20 behind the comment, both braces align to it (FMT-INDENT-028, measured at the final column, FMT-INDENT-030), and the statement starts one level deeper, in column 24.

## Search for other fixtures with text the parser skips
No other fixture of this kind was found, so nothing else was changed.

- Static: a throwaway program outside the repository parsed each of the 17194 string literals of `tests/Reihitsu.Formatter.Test` that hold a line break, and listed those with skipped-tokens trivia: 551, run after the correction. 31 parse without an error, all in `UnsupportedSkippedTextTests`, which test the refusal. The other 520 parse with an error. Most hold a visible marker character that the test replaces. The rest were grouped by file and skipped text, and those that looked like whole files were opened: each is a template with a placeholder (`{WHITESPACE}`, `@@`), a data-row fragment, or a part of a concatenated text.
- Run: the whole formatter project passes, so no test that asserts through `FormatterPass` is refused.
- Limit: a text that a test builds at run time (interpolation, concatenation, replacement) was not parsed on its own. The run finds such a text only where the helper asserts that the formatter did not refuse it.

## Results
| Run | Passed | Failed |
|---|---|---|
| `CommentLedFirstTokenAnchorTests` | 20 | 0 |
| Reihitsu.Formatter.Test, whole | 15460 | 0 |
| Reihitsu.ArchitectureTests | 375 | 0 |

`scripts/format.sh --force` on the changed file: 0 of 1 files formatted.

## Not covered, and why
No matrix: the round corrects one fixture, and no condition of the production code changes.

## Commands
- `scripts/test.sh --project formatter --filter "FullyQualifiedName~CommentLedFirstTokenAnchorTests"`
- `scripts/test.sh --no-build --project formatter`
- `scripts/test.sh --project architecture`

## Follow-up candidates
_None._
