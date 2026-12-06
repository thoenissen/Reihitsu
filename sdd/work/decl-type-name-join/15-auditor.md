Role: auditor
Commit: 4d1de5001e072c1c215925f83d1eaf1b48beb51b
Verdict: #1829: pass; #2102: pass

Repair round 1 only. My prompt carried no intended fix, suspected cause, or hoped-for verdict, so there was nothing to ignore. Both issues share one production change, one spec diff, and one test set. The repair delta is audited under thoenissen/Reihitsu#1829. The section for thoenissen/Reihitsu#2102 covers only what reaches that issue.

## thoenissen/Reihitsu#1829

### Scope

- Head: 4d1de5001e072c1c215925f83d1eaf1b48beb51b. It is checked out and the tree is clean.
- Base: `origin/main` 8c93e55149cb22f2609f3e702fae0520ad276d88. It matches `git ls-remote origin refs/heads/main` and is an ancestor of the head.
- Repair delta against 5a63513491815c48d85f3d36c9670524eef36d06, the SHA of the first audit (`11-auditor.md`).
- `git diff 5a63513 4d1de50` matches what 12, 13, and 14 describe:
  - two test files: `tests/Reihitsu.Formatter.Test/Regression/LineBreaks/DeclarationTypeNameJoinTests.cs` (3 assertions added, 2 tests renamed, 2 summaries widened) and `tests/Reihitsu.Formatter.Test/Regression/LineBreaks/DeclarationHeadKeywordJoinTests.cs` (1 assertion added);
  - handovers under `sdd/work/decl-type-name-join/`.
- No production file, spec, change doc, or rule page changed. Scope did not grow, so no full re-audit is needed. Every evidence row of `11-auditor.md` (guard scope, policy ownership, dismissed failure classes, fixtures) concerns code that is byte-identical at this head, and I reuse it.
- FC-032: only `sdd/work/` changed after the test commit 32ceae4 (`git diff --stat 32ceae4 HEAD`). So the focused result in 12 and 13 (53 passed, 0 failed) still holds for this tree.

### Previous findings

| # | Status | Evidence |
|---|---|---|
| 1 | closed | All four tests the finding named now also assert `AssertLineBreakIsKept(input, "<front token>", string.Empty)`: `public int` in `BlockCommentOnItsOwnLineKeepsTheLineBreaks`, `DelimitedDocumentationCommentOnItsOwnLineKeepsTheLineBreaks`, and `SingleLineDocumentationCommentOnItsOwnLineKeepsTheLineBreaks`, and `delegate` in `BlockCommentOnItsOwnLineBehindTheDelegateKeywordKeepsTheLineBreaks`. Traced against the helper (`FormatterTestsBase.AssertLineBreakIsKept`, line 365): it uses `Array.FindIndex` on lines whose `TrimEnd()` ends with `front`, and it requires that a next line exists. An empty `behind` always passes the `StartsWith` check. In each fixture, the front token's line is the only line ending with that text. So the falsifying outputs named in 11 (`public int /* c */⏎Get()` and `delegate /* c */⏎int D();`) leave no matching line and fail. 12 also reports that it watched the new check fail on exactly these outputs, using a probe that was deleted. Together with the existing comment → name check, both line breaks around the own-line comment are now observed, under LF and CRLF, with second-pass stability. The blank line in front of the comment stays unpinned (lead decision 5). |

### Findings

| # | Severity | Location | Failure class | Repeats | Scope relation | What goes wrong | Suggested change |
|---|---|---|---|---|---|---|---|

_None._

### Guard scope

_N/A — the repair changes no predicate, guard, or exemption. The rows in `11-auditor.md` still apply to byte-identical production code._

### Policy ownership

_N/A — the repair changes no policy. It is test-only. The rows in `11-auditor.md` still apply._

### Assertion adequacy

| Test | Invariant | Falsifying observation | Helper | Verdict |
|---|---|---|---|---|
| `DeclarationTypeNameJoinTests.BlockCommentOnItsOwnLineKeepsTheLineBreaks` | Both line breaks around an own-line `/* c */` between a method's type and its name are kept (FMT-BREAK-056, FMT-BREAK-001) | The type is joined onto the comment's line, or the comment is joined onto the name | `AssertLineBreakIsKept` twice: (`public int`, empty) and (`/* c */`, `Get()`). Both run under LF and CRLF, with second-pass stability. | adequate |
| `DeclarationTypeNameJoinTests.DelimitedDocumentationCommentOnItsOwnLineKeepsTheLineBreaks` (renamed) | As above, for `/** c */` | As above | As above, with `/** c */` | adequate. The summary now says "both sides", which matches the assertions. |
| `DeclarationTypeNameJoinTests.SingleLineDocumentationCommentOnItsOwnLineKeepsTheLineBreaks` (renamed) | As above, for a `///` comment | As above. A `///` comment ends its line by construction, so the comment → name break is also forced by the trivia. | As above, with `/// </summary>` | adequate. The summary now says "both sides". |
| `DeclarationHeadKeywordJoinTests.BlockCommentOnItsOwnLineBehindTheDelegateKeywordKeepsTheLineBreaks` | Both line breaks around an own-line `/* c */` behind `delegate` are kept (FMT-BREAK-057, FMT-BREAK-001) | `delegate /* c */⏎int D();` | (`delegate`, empty) and (`/* c */`, `int D();`) | adequate |

I re-checked the remaining `AssertLineBreakIsKept` uses in the run's test files for a member of finding #1's class that its enumeration did not name. There are two:
- `DesignationBehindAListPatternKeepsItsLineBreak` (line 1190) has no comment.
- `DelimitedDocumentationCommentBehindTheDelegateKeywordKeepsTheLineBreak` (line 571) has its comment on the keyword's line in the input. The only line break the input has is comment → return type, and the test asserts exactly that, as its summary states.

Neither one is an own-line comment cell. No repeat.

### Failure classes dismissed

- FC-017, FC-019: these are the classes of finding #1. The repair closes them for the own-line cells (see the table above).
- FC-031: the two widened summaries describe the assertions they sit on. No comment elsewhere describes the old shape.
- FC-032: see *Scope*.
- FC-033, FC-034, FC-035: the expected values come from the FMT-BREAK-056 and FMT-BREAK-057 wording. They were not taken from a patched copy. There is no reproduction.
- All other classes: no compiled code changed. The dismissals in `11-auditor.md` apply unchanged.

### Architecture findings

_None._

### Hints

- Renamed tests: 12 renamed two tests. `rg` finds the old names `…OnItsOwnLineKeepsTheLineBreak` only under `sdd/work/` (05, 11), and the lead deletes that directory before publishing. No spec, change doc, or source refers to them.

### Follow-up candidates

_None new._ The candidates in `11-auditor.md` and `00-lead.md` still stand.

## thoenissen/Reihitsu#2102

Shared with thoenissen/Reihitsu#1829. The repair changes none of this issue's own tests. Its comment cells inside variable declarations are refused (FMT-UNSUP-004) or asserted as exact output, as recorded in `11-auditor.md`. The repair reaches this issue only through the shared FMT-BREAK-056 guarantee, which is now fully asserted for own-line comments. No findings.

## Whole run

- Lane: `scripts/lane-check.sh behavior-change --base 8c93e55149cb22f2609f3e702fae0520ad276d88` returns `LANE CHECK: confirmed — claimed behavior-change, diff needs behavior-change`.
- Scope (check 9): the repair edits only the two test files and the run's handovers.
- Comments (check 8): the added lines carry no `TODO` and no tracker number (`git diff 5a63513 4d1de50 -- tests`).
- Visible output (check 10):
  - The added assertions pin the line break in front of an own-line comment. FMT-BREAK-056 and FMT-BREAK-057 ("also on its own line") demand it, under maintainer answer 3A.
  - No expected value outside that changed, and no rule page changed. No `undecided output`.
- Cost of special cases (check 11): no production code changed.
- Commands:
  - `git diff` between 5a63513, 32ceae4, and 4d1de50;
  - `rg` for the old test names and for the helper's uses;
  - `scripts/lane-check.sh behavior-change`.

  I re-ran no tests and wrote no fixtures. The tree that 12 and 13 tested is compiled-identical to this head.
