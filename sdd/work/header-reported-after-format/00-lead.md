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

_None._

## Decisions taken

| # | Stage | Question | Decision | Why | Why nothing visible is in question | Commit |
|---|---|---|---|---|---|---|
| 1 | Skeptic, table check | Does row 1.11 (the formatter moves the header's last comment with a sorted using directive) need a question of its own? | No; the row stays in the table as unchanged | FMT-USING-009 demands the output, and RH8402-003 and RH8402-005 demand the report and the fix | An unchanged requirement decides it | – |
| 2 | Skeptic, table check | Does the spec state the header's layout by its cause or as the issue's list? | By its cause | The list misses the tab between two comments (row 1.5) | Row 1.5 asks the output | – |
| 3 | Spec author | One change doc for all answers? | Yes | They share the cause | Only the place of the record differs | – |

## Follow-up candidates

_None._

## Next step

Done: spec author, `shape question` with four output questions (`01-spec-author.md`); skeptic, `table checked` (`02-skeptic.md`), which corrects those tables and adds question 5. The first batch, questions 1 to 5 with the skeptic's corrections and the standing offer, was asked in the chat; the recommendation is A for all five. Waiting for the answers. Question 2 depends on 1A, question 5 on 4A.

Then: record the answers, continue the spec author (a fresh agent: the first one is large) for the change doc and the full draft, then a fresh skeptic.
