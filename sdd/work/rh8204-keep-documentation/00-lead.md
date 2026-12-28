# Lead — rh8204-keep-documentation

- Issue: thoenissen/Reihitsu#2520 (`agent-filed`). Branch `claude/fervent-newton-kz50i2`, pull request thoenissen/Reihitsu#2527 (draft).
- Lane: `behavior-change`. Reason: the issue asks to withhold a code fix where RH8204-003 currently requires it, so a requirement and a visible output change.
- Roles run: spec author, skeptic, test implementer, implementer, cleaner, spec checker, auditor, validator, and the issue manager when a candidate is marked `issue`. Skipped: none.
- Intake check (`scripts/apply-fix.sh RH8204`, base 3f38825): the goal does not hold yet. Both inputs of the issue are fixed with LF and CRLF, to `//// text` and `/***/`.
- Maintainer clarifications: none. The one issue comment carries the agent footer.

## State

- Last step finished: spec amendment (03, commit d367bff), change doc accepted. Next: test implementer (04).
- Audited SHA: none. Open worklist: none.

## Maintainer answers

None yet.

## Decisions taken

| # | Stage | Question | Decision | Why | Why nothing visible is in question | Commit |
|---|---|---|---|---|---|---|
| 1 | Spec | Is the class wider than the issue's two inputs? | Yes: also a `/** */` comment that would end early | Same cause; the result does not compile (SHARED-FIX-003) | A fix withheld for a rare input class | b0ef96b |
| 2 | Skeptic | Exact check of the three character pairs, or a simple one? | Simple: withheld when the characters that meet at a removed tag are each `/` or `*`, whatever the comment kind or position | Catches every damaged result of the skeptic's 1140 fixtures; needs no comment kind, line start, or opener position; same approach as SHARED-DOC-028 | It also withholds harmless fixes, but only for the same rare input class; a fix withheld there is not in question (`maintainer.md`) | d367bff |
| 3 | Skeptic | Does RH8204-004 cover malformed XML in the result? | No; the requirement says so | Another mechanism; the comment text is kept | Today's output stays | d367bff |
| 4 | Skeptic | Accept the change doc? | Yes, once the amendment is written | No visible change in question | See 1 and 2 | d367bff |

## Follow-up candidates

- RH8204 fix can leave documentation XML that is no longer well-formed, such as a namespace prefix the removed tag declared (01, 02). `register`: no corpus hit, no user code damaged (the text is kept; the compiler ignores the comment, CS1570), not asked for by the maintainer.
