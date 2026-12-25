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

Batch 1, the five questions of `01-spec-author.md` with the same labels. The maintainer chose the recommended option for all five:

1. 1A: every kind of comment loses the whitespace at the end of its lines, wherever it stands, `<code>` sample lines included.
2. 2A: a documentation line with nothing but whitespace behind `///` is written as a bare `///`, whether the author or the formatter wrote it.
3. 3A: in disabled text, the whitespace at line ends goes and foreign line breaks are normalized; everything else stays.
4. 4A: when disabled text anywhere in the file holds `@"`, `@$"`, or `"""` (complete list), all disabled text of the file stays as written; comments still lose the whitespace.
5. 5A: a code fix removes the whitespace from comments inside the construct it formats; disabled text, and comments above the construct, stay as written. The fix is still offered.

## Decisions taken

| # | Stage | Question | Decision | Why | Why nothing visible is in question | Commit |
|---|---|---|---|---|---|---|
| 1 | Spec author | Is declaring disabled text with a verbatim or raw string unsupported an option (escalation 10)? | No, not asked | Such a declaration would delete no special case, and a shape that deletes nothing is not declared (`sdd/policy.md`); the shape is common code | The refusal itself is asked as question 4 | - |

## Follow-up candidates

None yet.

## State

- Done: spec author, verdict `shape question` (e6a63bb).
- Batch 1 answered.
- Next step: a fresh spec author writes the full draft (`02-spec-author.md`), then the skeptic.
