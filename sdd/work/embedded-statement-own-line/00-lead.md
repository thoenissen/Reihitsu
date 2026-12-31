# Lead — embedded-statement-own-line

- Issue: thoenissen/Reihitsu#2233 (`agent-filed`; goals are proposals, except the recorded maintainer decisions below)
- Branch: `claude/issue-2233-embedded-statement-own-line`; draft PR #2567
- Lane: behavior-change — requested new diagnostics and a new rule
- Roles: all of the lane (spec author, skeptic, test implementer, implementer, cleaner, spec checker, auditor, validator); none skipped
- Started by the coordinator session (`@parent`), which hands out rule IDs and shared requirement numbers

## Intake check (on `f3add54`)

The goal does not hold yet. Fixtures run with `scripts/apply-fix.sh --diagnostics-only` and `scripts/format.sh`:

- `while (b) if (x) { } else if (y) { M(b, y, x); }`: only RH5403 reports, once, on the last block. RH5103, RH5204, RH5402, RH5405, RH5406, RH5407 report nothing.
- `while (a) if (c > 0) { c--; }`: only RH5403 reports, on the block.
- One-line unbraced bodies of `while`, `do`, `for`, `foreach`, `lock`, `using`: none of the seven rules reports. RH5405 reports the one-line bodies of `if` and `else`.
- Whole-document formatting now braces the unbraced body of every one of these statements and puts each brace on its own line (thoenissen/Reihitsu#2412, merged after the issue was written; `sdd/changes/2026-12/brace-embedded-statements.md`). The issue's expected layout, with an unbraced `while` body, is no longer what whole-document formatting writes for these inputs. FMT-BREAK-073 still applies to bodies that stay unbraced.

That change doc records that RH5405 and RH5406 are not widened to the bodies the formatter braces. It concerns missing braces; the issue asks for a report on line placement.

## Maintainer clarifications in the issue

- Item 1 is decided as a **new rule**: an embedded statement that shares its owner's header line is reported, for more than an `if` on a `while` line; its fix moves the statement to its own line, one level deeper than its owner. The rule has to work for a body that is not braced.
- The RH5403 fix result on `while (a) if (c > 0) { c--; }`, which keeps the `if` on the `while` line with the braces under the `if`, stays.
- A fix that goes through the formatter gets no special handling for the shape; its output is what the general mechanism gives. Otherwise `{` stands under the `else` of an `else if`, or under the `if` of a plain `if`.
- Open: items 2 and 3 (new rule or widening per item), and whether the new rule also covers the unbraced bodies of `if` and `else`.

These are recorded in an agent-written issue text, so they are summaries, not quotes.

## Maintainer answers

_None yet._

## Decisions taken

| # | Stage | Question | Decision | Why | Why nothing visible is in question | Commit |
|---|---|---|---|---|---|---|

## Follow-up candidates

- `catch`, `finally`, and the `while` of a `do` behind a closing brace as new rules (`01-spec-author.md`) — undecided; depends on the answer to question 5.

## State

Batch 1 (the spec author's shape questions 1 to 5 of `01-spec-author.md`, option labels unchanged) is posted in the chat and waits for the maintainer's answers. No spec is written yet. Next: record the answers under `Maintainer answers`, then the spec author writes the full draft. Rule IDs RH5120 and RH5121 are placeholders; the coordinator is asked for the final ones before the test implementer starts.
