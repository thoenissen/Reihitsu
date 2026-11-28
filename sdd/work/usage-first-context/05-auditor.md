Role: auditor
Commit: 18bc3d18f3793057822a83c35f6c16b3a4ea531b
Verdict: pass

The prompt carried no intended fix, suspected cause, or hoped-for verdict.

## Scope
Full audit. Head `18bc3d18f3793057822a83c35f6c16b3a4ea531b` (checked out, clean tree); base `origin/main` = `git ls-remote origin refs/heads/main` = `6bb4a8ada5888d81908115acd2116edb94b2bf17`, an ancestor of the head. The diff against the base is `scripts/usage.sh`, `scripts/README.md`, and `sdd/work/usage-first-context/`. That matches `02-implementer.md`. `scripts/lane-check.sh tooling` confirms the lane. `git diff --check` is clean.

Issue thoenissen/Reihitsu#2006 (`agent-filed`), Done when:
1. The Markdown table shows the first context per spawn and the cache write split into 5m and 1h, per spawn and per tier. This holds: the spawn table has *Cache write 5m*, *Cache write 1h*, and *First context*, and the tier table and the total row have *Cache write 5m* and *Cache write 1h*.
2. `scripts/README.md` describes the new columns. This holds: the *Context growth* bullet names *First context*, and new bullets cover *Cache writes by lifetime* and the per-tier and total split in `--json`.
- Column order: every old column keeps its name and relative order, and the new columns are only insertions. This satisfies the issue's request to keep the order stable apart from the additions.
- Note template and evaluation script: `squad/notes/README.md` and `squad/lead.md` name no table column. `rg` finds no evaluation script in the repository, so nothing else needed an update. No note was touched.

Evidence:
- `scripts/usage.sh` on this session exits 0. Every row of the spawn table has 17 cells, and every row of the tier table and the total has 9. On every row, 5m plus 1h equals *Cache write*.
- I checked every response with usage in every transcript of this session (main and subagents). Each one's `cache_creation_input_tokens` equals the sum of `ephemeral_5m_input_tokens` and `ephemeral_1h_input_tokens`.
- I built a transcript set in the scratchpad: one main transcript with two tiers, one of whose responses has no `cache_creation` object, and one subagent transcript with no response. The report exits 0. *First context* and *Context growth* repeat on both tier rows of the spawn, as documented. The spawn without a response prints no row, as on `main`. The `--json` `by_model[]` and `total` sums match the table.

## Findings
| # | Severity | Location | Failure class | Repeats | Scope relation | What goes wrong | Suggested change |
|---|---|---|---|---|---|---|---|

_N/A — no confirmed finding._

## Guard scope
| Decision | Inspected span | Counterpart predicate | Agreement | Verdict |
|---|---|---|---|---|

_N/A — the diff adds or changes no predicate, guard, or exemption. The only conditional it adds is the null check on `first_context_tokens`, the same form as the existing check on `context_growth_tokens`, and both come from the same `context_of` branch._

## Policy ownership
| Policy | Owners found by rg | Verdict |
|---|---|---|
| Lifetime split of cache writes | `scripts/usage.sh` `summarize` (`cache_write_5m_tokens`, `cache_write_1h_tokens` from `usage.cache_creation.ephemeral_*`) is the one computation. `by_model` and `total` only sum its per-model fields, and `cols` only prints them. `rg 'ephemeral_|cache_write_5m|cache_write_1h'` finds no other owner. | ok, one owner |
| First context of a spawn | `scripts/usage.sh` `context_of` (`first_context_tokens`). The table prints the field and does not compute it again. | ok, one owner |
| Table column set | `scripts/usage.sh` header lines and `cols`. They are described in `scripts/README.md` *The usage report* and in the script's header comment, and both descriptions match the code. | ok |

## Assertion adequacy
| Test | Invariant | Falsifying observation | Helper | Verdict |
|---|---|---|---|---|

_N/A — the diff adds or changes no test, and `scripts/usage.sh` has no tests in any test project (lead decision 1)._

## Failure classes dismissed
- FC-001, FC-002, FC-003, FC-044: no guard or predicate was added. The one new null branch has the same boundary as its existing sibling.
- FC-004, FC-005, FC-019, FC-020, FC-021: no C# trivia or directive edit. The change is a Bash/jq script and Markdown.
- FC-006, FC-022 to FC-029, FC-036: no C# rewrite, rename, or formatter entry point.
- FC-007, FC-008, FC-009, FC-018, FC-030: no code fix.
- FC-010 to FC-014: no formatter phase or analyzer.
- FC-038 to FC-043: no unsupported shape or precheck.
- FC-015: checked above; one owner.
- FC-016: checked. Every sibling surface of the split has it: spawn row, tier row, total, and in `--json` per model of a spawn, `by_model`, and `total`.
- FC-017, FC-033, FC-034, FC-035: no test.
- FC-031: checked. The header comment (lines 27–38) and `scripts/README.md` describe the new columns. The comments on `responses_def`, `turns_of`, `context_of`, and `summarize` describe code the diff does not change, and they stay accurate.
- FC-032: no compiled change, and the cleaner's Release build is trusted.
- FC-037: no `.cs` file changed.

## Architecture findings
_None._

## Hints
- A response whose usage carries `cache_creation_input_tokens` but no `cache_creation` object shows 0 in both *Cache write 5m* and *Cache write 1h*, so the two parts do not add up to *Cache write*. My constructed transcript confirms this, and `--json` behaves the same way on `main`. No transcript of this session has such a response, so I could not confirm that a current session produces this input. The README's phrase "its two parts" holds for every transcript observed.
- The `"-"` branch of the *First context* cell can never print. A spawn without a response has no model rows, so it prints no row at all. The *Context growth* cell has the same branch on `main`, so the new cell behaves like its existing sibling.

## Follow-up candidates
_None._
