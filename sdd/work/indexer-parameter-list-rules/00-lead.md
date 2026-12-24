# Lead — RH5106 and RH5107 on an indexer's parameter list

- **Issue:** thoenissen/Reihitsu#1650 (`agent-filed`: its goals are proposals; its one comment is agent text too)
- **Slug:** `indexer-parameter-list-rules`; branch `claude/vigilant-cerf-ya2gw4`
- **Lane:** behavior change — the issue names an output question about two rules' diagnostics. Every role of the lane runs; none is skipped.

## Intake check

The goal does not hold on `main` (9d4b0ff). `scripts/apply-fix.sh --diagnostics-only`:

- `int this[int a⏎, int b] => a;` — RH5106, RH5107, RH5105, RH5108, RH5109 silent; RH5419 reports the whole indexer. The same list of a method is reported by RH5107.
- An indexer with an accessor list, `]` on its own line below the last parameter — RH5106 silent, no other of these rules reports it.

`scripts/format.sh` joins both lists onto one line (FMT-BREAK-058), so the issue's "Before" output is outdated, as its comment says. With `// first` behind the first comma, the formatter keeps one parameter per line and puts `]` behind the last parameter. A comment between a parameter and the comma behind it is unsupported syntax: the file is left unchanged.

The specs of RH5105, RH5106, RH5107, RH5108, and RH5109 name an indexer's list as a non-goal today. No change doc was found that records a maintainer decision about it.

## Maintainer answers

First batch (shape questions 1 to 4 of `01-spec-author.md`, same labels) asked on 2026-12-24; waiting.

## Decisions taken

| # | Stage | Question | Decision | Why | Why nothing visible is in question | Commit |
|---|---|---|---|---|---|---|
| 1 | Spec author | One change doc for all rules the answers name, or one per rule | One | They share one cause | Structure of the record only | – |

## Follow-up candidates

None yet.

## Next step

Wait for the maintainer's answers, record them above, then route them to the spec author for the full draft.
