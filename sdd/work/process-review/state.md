# Process review state

Last finished review: 2026-12-19 (base `origin/main` 55c8d14; notes up to and including 2026-12-19, PR #2337).

Open review: 2027-01-02 (base `origin/main` 3d24ba7e; 164 new notes, 218 register entries).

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

- #2341: median implementer spawn 22 min → ≤ 12 min; validator on runs without a compiled change 16–20 min → ≤ 4 min; repair rounds caused by a validator failure ≤ 1 per 10 runs (baseline ~0).
- #2342: full Analyzer test run in the sandbox 12–14 min → ≤ 8 min; CI full test step 15.7 → ≤ 11 min.
- #2343: median auditor spawns per behavior run 2.0 → ≤ 1.5; median re-spawns per run 9 → ≤ 6.
- #2344: auditor cost per spawn on docs, wording, text-only, usings-only runs −50 %.
- #2346: PRs rejected or largely reverted after publishing 1 in 67 runs → 0; lanes widened mid-run 7 of 67 → ≤ 1 per 20 runs; escalation-10 answers as recommended ~62 % → ≥ 85 %; watch questions per run (median 1–2) for growth.
- #2345: run notes with a complete timing log 6 of 9 → all.

## Status

- Status 2027-01-02: answers 1–10 and 12 recorded in the review file; 11 (register) open and asked again.
- Status 2027-01-02: figures, digests, findings, and proposals P1–P9 written to `reviews/2027-01-02.md`; twelve questions posted to the maintainer.
- Status 2027-01-02: review started; figures, text digest, and register review delegated.
- Status 2026-12-20: review 2026-12-19 closed (`reviews/2026-12-19.md`): issues #2341–#2346; notes PR #2347; register: no issues (maintainer's answer), all entries stay.
- Status 2026-12-20: issues #2341–#2345 filed for groups 1, 2, 4, 5, 6.
- Status 2026-12-20: answers 1–3, 5–8, 10 recorded; 4 and 9 asked back and explained again.
- Status 2026-12-19: findings and proposals P1–P7 written to `reviews/2026-12-19.md`; ten questions posted to the maintainer.
- Status 2026-12-19: review started; figures, text digest, and register review delegated.

## Next

File the issues for P1, P2+P3, P4+P6, P5, P7, P9 (check *Issues* in the review file for those already filed); open the pull request that deletes the 164 notes; compare runs before and after the model change behind `opus`; ask question 11 again and apply it.
