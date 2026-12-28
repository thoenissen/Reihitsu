# Lead: excluded-string-region-lines

| | |
|---|---|
| Issue | thoenissen/Reihitsu#2521 (`agent-filed`, no maintainer clarification; its one comment is agent text and only orders the runs, its condition is met) |
| Branch | `claude/magical-ramanujan-bxmsy0` |
| Pull request | thoenissen/Reihitsu#2528 (draft claim) |
| Lane | behavior-change: the issue names an output question about formatter output |
| Roles | spec author, skeptic, test implementer, implementer, cleaner, spec checker, auditor, validator; none skipped |

## Intake check

Run with `scripts/format.sh` on `main` at 3f38825; the goal does not hold yet.

- The issue's input: `#region   Na me` becomes `#region Na me`, `#endregion` becomes `#endregion // Na me`. Reproduced.
- The same file with `#define NEVER`: the lines stay as written.
- A tab in the region name in the same string: replaced with four spaces, and repeated behind `#endregion`.
- The issue's *Also check*: in the same kind of string, `#pragma warning disable X···`, `#if FOO···`, and `#endif···` lose the three spaces at the end of the line, while the disabled text line `x··` keeps its spaces.

## Maintainer answers

Earlier decision, recorded in the issue and in FMT-TAB-002: tabs in region names are replaced also on lines that are string text in another build; the maintainer called the rewriting of such lines a bug of its own, which is this issue.

## Decisions taken

| # | Stage | Question | Decision | Why | Why nothing visible is in question | Commit |
|---|---|---|---|---|---|---|

## Follow-up candidates

_None._

## Audited SHA, open worklist, next step

Next: spec author (01).
