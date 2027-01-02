# Run: header-reported-after-format

- Issue: thoenissen/Reihitsu#2608. Draft PR: thoenissen/Reihitsu#2632. Branch: `claude/issue-2608-header-reported-after-format`, from `main` at `fdd8624`.
- Started by another session (the coordinator, `@parent`); no clarification of the maintainer was given in this session's chat.
- Lane: behavior-change. Reason: the issue names an output question (RH0001 rejects such a header, or RH8402 compares and writes it as the formatter lays it out).
- Roles: spec author, skeptic, test implementer, implementer, cleaner, spec checker, auditor, validator; the issue manager when there are candidates. Skipped: none.

## Intake check

The goal does not hold on `main`; the run goes on. Each of the four settings of the issue was run with the header already in the file: `scripts/format.sh` on the file with its `reihitsu.json`, then `scripts/apply-fix.sh RH8402 <dir> --config <file>` on the formatted file, and `--diagnostics-only RH0001`.

| `copyrightText` | After the formatter | RH8402 on that file, LF and CRLF | RH0001 |
|---|---|---|---|
| `"  // a"` | `// a` | reported; the fix writes the header a second time | not reported |
| `"\n// a"` | `// a`, no blank line before it | the same | not reported |
| `"/* a */\n  // b\n/* c */"` | `// b` without indentation | the same | not reported |
| `"/* a */\n\n\n/* c */"` | one blank line | the same | not reported |

The issue's claim about a text that ends with several blank lines was not run here; the spec author's runs confirm it (`01-spec-author.md`, row 1.6).

## Maintainer answers

- Question 1, neither option: a project whose configured header does not fit the formatter cannot use the formatter or the corresponding rules; nothing is built for it. Questions 2 to 5 were not named, and the standing offer was not accepted. The answer states a rule of its own, so it is being confirmed, together with what it means for questions 3 and 4 and for the issue.

## Decisions taken

| # | Stage | Question | Decision | Why | Why nothing visible is in question | Commit |
|---|---|---|---|---|---|---|
| 1 | Skeptic, table check | Does row 1.11 (the formatter moves the header's last comment with a sorted using directive) need a question of its own? | No; the row stays in the table as unchanged | FMT-USING-009 demands the output, and RH8402-003 and RH8402-005 demand the report and the fix | An unchanged requirement decides it | – |
| 2 | Skeptic, table check | Does the spec state the header's layout by its cause or as the issue's list? | By its cause | The list misses the tab between two comments (row 1.5) | Row 1.5 asks the output | – |
| 3 | Spec author | One change doc for all answers? | Yes | They share the cause | Only the place of the record differs | – |

## Follow-up candidates

_None._

## Next step

All role work is stopped. Asked back in the chat: does everything stay as on `main` (questions 1, 3, and 4; 2 and 5 fall away), and is the run ended without a change? When confirmed: close the draft PR thoenissen/Reihitsu#2632, leave the branch, and leave closing the issue to the maintainer.
