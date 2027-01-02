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

The issue's claim about a text that ends with several blank lines was not run.

## Maintainer answers

_None._

## Decisions taken

| # | Stage | Question | Decision | Why | Why nothing visible is in question | Commit |
|---|---|---|---|---|---|---|

## Follow-up candidates

_None._

## Next step

Spec author, first pass.
