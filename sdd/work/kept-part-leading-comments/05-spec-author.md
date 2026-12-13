Role: spec author
Commit: 2105e5f8 (branch head; audited SHA 756deed3)
Verdict: spec written

Scope: repair of auditor finding #1 (`04-auditor.md`), spec text only. No visible output, no requirement ID, and no `Uses` row changes. The prompt carried no intended fix beyond the finding itself.

## Changed requirements

- FMT-PIPE-037 — The layout-only mode keeps the lines above a part with the part — clarified. The paragraph after the list said that no caller asking for the lines above its parts has the phases join a part onto the line in front of it. That was false for RH5101, RH5102, RH5105–RH5109, and RH5307, which join a part behind `(` or `[` or put a list on one line. The sentence now states its premise only for a part with a line above it that holds text (a comment, documentation comment, directive, or disabled text). Such a part starts a line in the result. The cause: a caller whose layout joins a part withholds its fix, or its rule does not report the construct, where a comment or directive stands in front of that part. Disabled text always ends at a directive in the same trivia, so it is covered too. The sentence also says that a part with only blank lines above it may be joined, and that this requirement does not decide those lines (*Blank lines* bullet). This matters because the requirement's definition of lines above includes blank lines, so the auditor's suggested wording "a part that has lines above it" would still have been false for `M(⏎⏎a, b)` under RH5101.

## Examples for the tests

None; wording only.

## Examples checked

No example was added or changed. The claims were checked against RH5101-004, RH5102-004, RH5105-004, RH5107-004, RH5108-004, RH5109-004 (fix withheld for a comment or directive in the list), RH5306-001 and RH5307-002 (not reported then). No requirement-ID reference was added or removed, so the architecture tests were not rerun.

## Output questions

_None._

## Internal choices

- I named the cause (withholding or not reporting for a comment or directive) rather than listing the joining rules. The alternative was to cite each rule's requirement ID, which a future joining rule could make incomplete (role file, Job 6).
- I added the blank-lines-only sentence rather than leaving the auditor's narrower wording. Without it, the premise would still be false under this requirement's own definition of lines above.

## Follow-up candidates

_None._
