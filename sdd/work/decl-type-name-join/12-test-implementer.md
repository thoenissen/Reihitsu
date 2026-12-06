Role: test implementer
Commit: 32ceae482a4c82062211fdf8dd87a0cbdfceae98
Verdict: tests written

Repair round 1, finding #1 of `11-auditor.md`. My prompt carried no intended fix, suspected cause, or hoped-for verdict beyond naming the finding; the auditor's suggested change was treated as a suggestion. The repair is derived from FMT-BREAK-056 and FMT-BREAK-057 ("a comment in the gap keeps its line breaks, also on its own line"), which for an own-line comment means two observable breaks: front token → comment, and comment → name. Test-only; no production code touched.

## thoenissen/Reihitsu#1829

### Tests

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `DeclarationTypeNameJoinTests.BlockCommentOnItsOwnLineKeepsTheLineBreaks` (added front-line assertion) | FMT-BREAK-056, FMT-BREAK-001 | `AssertLineBreakIsKept(input, "public int", string.Empty)` + existing `AssertLineBreakIsKept(input, "/* c */", "Get()")` | pass |
| `DeclarationTypeNameJoinTests.DelimitedDocumentationCommentOnItsOwnLineKeepsTheLineBreaks` (renamed from `…KeepsTheLineBreak`, summary widened to both sides, front-line assertion added) | FMT-BREAK-056, FMT-BREAK-001 | as above, comment `/** c */` | pass |
| `DeclarationTypeNameJoinTests.SingleLineDocumentationCommentOnItsOwnLineKeepsTheLineBreaks` (renamed from `…KeepsTheLineBreak`, summary widened, front-line assertion added) | FMT-BREAK-056, FMT-BREAK-001 | as above, comment ends with `/// </summary>` | pass |
| `DeclarationHeadKeywordJoinTests.BlockCommentOnItsOwnLineBehindTheDelegateKeywordKeepsTheLineBreaks` (added front-line assertion) | FMT-BREAK-057, FMT-BREAK-001 | `AssertLineBreakIsKept(input, "delegate", string.Empty)` + existing comment → `int D();` check | pass |

Why this shape: the front-line check requires a line that *ends* with the token in front of the gap (`public int` / `delegate`), so a type joined onto the comment's line (`public int /* c */`) fails it. `behind` is empty so the blank line the blank-line phase may write in front of the comment stays unpinned (lead decision 5: undecided, dropped). Together with the existing comment → name check, both line breaks are observed. Both checks run under LF and CRLF and the helper asserts second-pass stability.

Watched to fail for the right reason: a temporary probe class (deleted, never committed) fed `public int /* c */⏎    Get()` and `delegate /* c */⏎    int D();` — the outputs the auditor named as falsely passing. The existing comment → name check passed on both; the new front-line check failed with `A line must end with 'public int'` / `A line must end with 'delegate'` under LF.

### Scenarios (bug fix)

Not applicable — repair round for a weak assertion, no reproduction.

### Not covered, and why

- The blank line in front of an own-line comment is deliberately not asserted (lead decision 5).
- No other cell needed strengthening: the auditor lists the directive and same-line comment cells as exact-output (`AssertRuleResult`), and `DelimitedDocumentationCommentBehindTheDelegateKeywordKeepsTheLineBreak` / `DesignationBehindAListPatternKeepsItsLineBreak` have no own-line comment.

## thoenissen/Reihitsu#2102

Shared with thoenissen/Reihitsu#1829: this issue's comment cells inside variable declarations are refused (FMT-UNSUP-004, `AssertUnsupportedFor`) or exact-output (`foreach (var /* c */⏎z`), so the repair reaches it only through the shared FMT-BREAK-056 guarantee. No test of its own changed.

## Whole run

- Renames: `DelimitedDocumentationCommentOnItsOwnLineKeepsTheLineBreak` → `…KeepsTheLineBreaks`, `SingleLineDocumentationCommentOnItsOwnLineKeepsTheLineBreak` → `…KeepsTheLineBreaks`. Earlier handovers (05, 11) still name the old names; no spec or source references them.
- Requirement tags unchanged.
- Formatted with `scripts/format.sh` (0 of 2 files changed).

### Commands

```shell
scripts/test.sh --project formatter --filter "FullyQualifiedName~DeclarationTypeNameJoinTests|FullyQualifiedName~DeclarationHeadKeywordJoinTests"
```

Result: 53 passed, 0 failed.

### Follow-up candidates

_None._
