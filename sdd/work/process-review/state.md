# Process review state

Last finished review: 2027-01-02 (base `origin/main` 3d24ba7e; 164 notes up to and including PR #2591).

## Prices

Taken 2026-12-19, rechecked unchanged 2027-01-02, from https://platform.claude.com/docs/en/about-claude/pricing, USD per million tokens.

| Tier | Alias | Input | Output | Cache read | Cache write 5m | Cache write 1h |
|---|---|---|---|---|---|---|
| large | `opus` | 4 | 20 | 0.20 | 5 | 8 |
| medium | `sonnet` | 2 | 10 | 0.10 | 2.50 | 4 |
| small | `haiku` | 0.10 | 0.50 | 0.01 | 0.125 | 0.20 |

The small tier costs five times as much for prompts over 100,000 tokens; the reviews ignore that surcharge.

## Kept notes

_None._

## Open expectations

Baselines are behavior runs since 2026-12-27 unless stated.

- #2593: median validator time per run 27 → ≤ 16 min; default runs cut off and restarted 18 in 164 → 0; CI repairs from analyzer self-hosting rows 3 in 154 → 0.
- #2594: runs with three or more stops 15 of 43 → ≤ 1 in 5; median questions 6 → ≤ 4; idle share of the summed span (all runs) 38 % → ≤ 20 %; median re-spawns 7 → ≤ 5; PRs rejected after publishing stay 0.
- #2595: median active time of runs with a repair round 3:07 → ≤ 2:30 h (with #2593); repairs caused by a validator failure 10 in 154 → ≤ 4 in 100; count validator runs voided by a parallel repair audit.
- #2596: runs with two or more repair rounds 17 of 43 → ≤ 1 in 4; median audits per run 2.0 → ≤ 1.5 (carried over from #2343); runs repaired for an incomplete change-doc list 20 in 164 → ≤ 4 in 100.
- #2597: Tooling project alone in the sandbox ~3.5–7.5 → ≤ 3 min; CI full test step 13.5 → ≤ 11 min (carried over from #2342).
- #2598: notes with a complete timing log 82 % → ≥ 95 % (carried over from #2345); one layout.

## Status

- Status 2027-01-02: #2593 (PR #2600) waits for the maintainer's answer in its own session about a fourth repair round; #2595 and #2597 still wait for its merge. Register entries were evaluated and deleted by PR #2627.
- Status 2027-01-02: #2594 merged (PR #2601). #2593 is open (draft PR #2600); #2595 and #2597 wait for it.
- Status 2027-01-02: notes PR #2599 merged. Squad sessions started: #2593 https://claude.ai/code/session_01DjPkKv348EuXUyRBNPSREU, #2594 https://claude.ai/code/session_01DjPkKwsnpzDJvd6gjuTbvf. Not started: #2595, #2596, #2597, #2598 (shared files, order under *Next*).
- Status 2027-01-02: review closed (`reviews/2027-01-02.md`): issues #2593–#2598, notes PR #2599; register unchanged until the maintainer evaluates it after the milestone. The maintainer asked for sessions on the new issues at once.
- Status 2027-01-02: issues #2593–#2598 filed, notes PR #2599 opened, model comparison written to `reviews/2027-01-02.md`; question 11 (register) still open.
- Status 2027-01-02: answers 1–10 and 12 recorded in the review file; 11 (register) open and asked again.
- Status 2027-01-02: figures, digests, findings, and proposals P1–P9 written to `reviews/2027-01-02.md`; twelve questions posted to the maintainer.
- Status 2027-01-02: review started; figures, text digest, and register review delegated.
- Status 2026-12-20: review 2026-12-19 closed (`reviews/2026-12-19.md`): issues #2341–#2346; notes PR #2347; register: no issues (maintainer's answer), all entries stay.
- Status 2026-12-20: issues #2341–#2345 filed for groups 1, 2, 4, 5, 6.
- Status 2026-12-20: answers 1–3, 5–8, 10 recorded; 4 and 9 asked back and explained again.
- Status 2026-12-19: findings and proposals P1–P7 written to `reviews/2026-12-19.md`; ten questions posted to the maintainer.
- Status 2026-12-19: review started; figures, text digest, and register review delegated.

## Next

The maintainer asked on 2027-01-02 for sessions on #2593–#2598. Start the rest as their predecessors merge, since they change the same files:

1. after #2593 and #2594: #2595 (`squad/lead.md`, `repairs.md`, `roles/implementer.md`, `roles/validator.md`), and after #2593: #2597 (`scripts/test.sh`, `scripts/README.md`, tests);
2. after #2595 and #2597: #2596 (`roles/implementer.md`, `scripts/README.md`);
3. after #2596: #2598 (`squad/lead.md`, `scripts/README.md`).

Then `/process-review` once new notes have merged; check the open expectations of every issue above that has merged by then. The comparison base for model effects is the switch of 2026-12-21.
