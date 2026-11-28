Role: implementer
Commit: see `git log -1` (the commit that adds this handover)
Verdict: tests pass

The prompt carried no intended fix or verdict beyond the issue; worked from the issue and `00-lead.md`.

## Changes
| File | What changed | Requirement |
|---|---|---|
| `scripts/usage.sh` | Per-spawn table gains *Cache write 5m*, *Cache write 1h* (after *Cache write*) and *First context* (before *Context growth*); tier table and total gain *Cache write 5m*, *Cache write 1h*. `by_model` and `total` in the report (and so in `--json`) gain `cache_write_5m_tokens` and `cache_write_1h_tokens`, summed from the per-model fields that already existed. Header comment describes the new columns. | #2006 Done when 1 |
| `scripts/README.md` | *The usage report*: *Context growth* bullet names the *First context* column; new *Cache writes by lifetime* bullet; `--json` bullet says where the lifetime split appears. | #2006 Done when 2 |

Column order: every existing column keeps its relative order and name; *Cache write* (the whole write) is kept rather than replaced, so notes written before the change and after it share every old column name and an evaluation by column name reads both. The new columns are only insertions.

`squad/lead.md` and `squad/notes/README.md` name no columns of the table (they refer to the script's output and to `context_growth_tokens`/`last_response_at`), so they are unchanged. No evaluation script exists in the repository (`rg 'Cache write'` outside `squad/notes/` finds only `scripts/usage.sh`), so none was updated. No note under `squad/notes/` was touched.

## Policy owners
`rg -n 'cache_write_5m|ephemeral_5m|first_context' scripts squad .claude` — the only owner of the lifetime split and of the first context is `scripts/usage.sh` (`summarize` and `context_of`); the table reuses those fields, no second computation.

## Production diff size
No `src` change (`git diff --shortstat origin/main...HEAD -- src` is empty). `scripts/usage.sh`: about 15 lines changed; no new type.

## Deleted special cases
_N/A._

## Tests run
The script has no tests in the repository. Verified against this session's transcript (`~/.claude/projects/-home-user-Reihitsu/1c3c2521-....jsonl`, lead plus this implementer's subagent transcript):
- `bash -n scripts/usage.sh` — OK (shellcheck is not installed here).
- `scripts/usage.sh` — exit 0; spawn table has 17 header cells, 17 separator cells, 17 cells per row; tier table 9/9/9. Lead row: Cache write 67.845 = 5m 0 + 1h 67.845, First context 62.226; implementer row: 40.368 = 40.368 + 0, First context 24.896. Tier and total rows: 108.213 = 40.368 + 67.845.
- `scripts/usage.sh --json` — `by_model[]` and `total` carry `cache_write_5m_tokens`/`cache_write_1h_tokens` matching the sums above; per-spawn `first_context_tokens` equals the table's *First context*.
- `scripts/lane-check.sh tooling` — confirmed.

## Disputed tests or scope
_None._ (The `--json` `by_model`/`total` objects gain two fields; additive, and needed to print the per-tier split.)

## Architecture findings
_None._

## Follow-up candidates
_None._
