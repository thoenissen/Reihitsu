# Lead record

- Issue: thoenissen/Reihitsu#2494 (`agent-filed`), draft PR #2497, branch `claude/youthful-tesla-k0gslp`
- Slug: `rh3102-line-break`
- Lane: not claimed yet; provisional `bug-fix`
- Last step finished: intake check. The run ended with the answer to escalation 4; PR #2497 is closed unmerged.

## Intake check (`main` at 0aabc44, `scripts/apply-fix.sh RH3102`, LF and CRLF)

- Both inputs of the issue, and the closing-brace shape: `no-fix-offered`. The issue predates 0aabc44, which added SHARED-FIX-017: RH5104 reports the comment, so no fix that changes its line is offered. The required output (a fix that keeps the line break) contradicts the accepted change doc `sdd/changes/2026-12/comments-withhold-fixes.md`.
- Same shape inside an interpolated string that spans lines, where RH5104 does not report the comment (RH5104-002): the fix is offered and still joins the next statement or the closing brace to the comment's line. The result parses. The directive shape there does not parse as input, with or without the comment.
- No line of `src/` ends with `*/ ;`; `thoenissen/Scruffy` not searched.

## Maintainer answers

- Escalation 4: close the issue without a run. The interpolated-string shape stays as it is.

## Decisions taken

_None._

## Follow-up candidates

_None._ The interpolated-string shape was covered by the answer to escalation 4.
