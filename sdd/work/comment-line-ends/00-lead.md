# Lead: run state

- Slug: `comment-line-ends`
- Issue: thoenissen/Reihitsu#959 (`agent-filed`: its goals are proposals)
- Branch: `claude/youthful-volta-x22qp7` (designated by the session); PR thoenissen/Reihitsu#2496 (draft)
- Lane: behavior change. Reason: requested new formatter output, needs a change doc.
- Roles: spec author, skeptic, test implementer, implementer, cleaner, spec checker, auditor, validator; the issue manager when a candidate is marked `issue`. Skipped: none.

## Intake check

Run with `scripts/format.sh` on `main` (0aabc44); no goal holds yet:

- three trailing spaces survive in `// note   `, `int x; // trailing   `, the first line of `/* a   ⏎ b */`, and `/// Gets the value.   `;
- `/// <summary></summary>` expands to a `/// ` content line with a trailing space;
- `\r\n` inside `/* */` and inside `#if NEVER` disabled text survives in an `\n` file.

## Maintainer clarifications

The issue's comments and the linked decisions (comments 6232535812 on #923, 6232536716 on #915, 6233201915 on #924, and 6322199513 on #959) carry the agent footer. They are agent text, so proposals and not maintainer clarifications.

- They propose: whitespace at a line's end and the line terminator are not comment content; the ownership split the issue lists; string literals stay protected.
- Comment 6322199513 asks for an RH8305 regression test, because its fix delegates to the formatter.
- Whitespace at the end of lines inside disabled text: the issue's allowance names it, its ownership list assigns only the line terminators. Open.

## Maintainer answers

None yet.

## Decisions taken

| # | Stage | Question | Decision | Why | Why nothing visible is in question | Commit |
|---|---|---|---|---|---|---|

## Follow-up candidates

None yet.

## State

- Next step: spec author, then skeptic, then the batch of output questions.
