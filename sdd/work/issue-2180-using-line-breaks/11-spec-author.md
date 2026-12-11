Role: spec author
Commit: 3f6ae5b
Verdict: spec written

My prompt carried no intended fix, suspected cause, or hoped-for verdict beyond the audit finding's own suggested change, which I treated as a suggestion and re-derived. Repair round 1, finding #2 of `09-auditor.md`: no requirement changes, only the cited reasons.

## Changed requirements
- FMT-USING-003 — One directive per line — clarified. The boundary paragraph now gives a separate reason for each gap at the block's edges. The gap in front of the block is the trailing trivia of the token in front of the block plus the first directive's leading trivia. FMT-PIPE-030 changes nothing outside the block, and the first directive's leading trivia stays at the top of the block (FMT-USING-009, FMT-USING-012). The gap behind the block is the block's ending (FMT-USING-007).
- FMT-BREAK-064 — clarified. Its paragraph "This requirement belongs to this phase…" now says the code fixes keep the gap in front of the block and the gap behind it "for the reasons FMT-USING-003 states", so the reason is stated in one place. FMT-USING-007 is no longer referenced in `line-breaks.md`, so I removed it from that spec's `Uses` row; the architecture test requires this.
- Change doc `sdd/changes/2026-12/header-element-line-starts.md`, *What*: the same miscitation ("the gaps at the block's edges … (FMT-USING-007)") is corrected the same way. The cited reason was wrong; no decision or visible output changes. The sentences at lines 175 and 180 are about the block's ending only, and they are correct as they stand.

## Examples for the tests
_None._ No new examples. The leading-edge behavior is already pinned by `ReihitsuFormatterUsingDirectivesTests.UsingDirectiveSharingTheExternAliasesLineStaysThere`, which reorders the first directive away from the top and keeps `extern alias X;using System;`.

## Examples checked
_None changed._ `scripts/test.sh --project architecture`: 282 passed, 0 failed, after the `Uses` fix.

## Output questions
_None._

## Internal choices
- I cited FMT-USING-009 and FMT-USING-012 next to FMT-PIPE-030 rather than FMT-PIPE-030 alone, as the auditor suggested. FMT-PIPE-030 only keeps the `;`'s trailing trivia. The first directive's leading trivia is inside the block, and it stays at the top under FMT-USING-009/012 when the reorder moves that directive.
- In `line-breaks.md`, I referenced FMT-USING-003 instead of repeating the citations, so the reason has a single owner. The alternative was to list FMT-USING-009 and FMT-USING-012 in the line-breaks `Uses` row.

## Follow-up candidates
_None._
