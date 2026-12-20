# Process review state

Last finished review: none. Open review: 2026-12-19 (base `origin/main` 55c8d14).

## Prices

Taken 2026-12-19 from https://platform.claude.com/docs/en/about-claude/pricing, USD per million tokens.

| Tier | Alias | Input | Output | Cache read | Cache write 5m | Cache write 1h |
|---|---|---|---|---|---|---|
| large | `opus` | 4 | 20 | 0.20 | 5 | 8 |
| medium | `sonnet` | 2 | 10 | 0.10 | 2.50 | 4 |
| small | `haiku` | 0.10 | 0.50 | 0.01 | 0.125 | 0.20 |

The small tier costs five times as much for prompts over 100,000 tokens; the reviews ignore that surcharge.

## Kept notes

_None._

## Open expectations

_None._

## Status

- Status 2026-12-20: answers 1–3, 5–8, 10 recorded; 4 and 9 asked back and explained again.
- Status 2026-12-19: findings and proposals P1–P7 written to `reviews/2026-12-19.md`; ten questions posted to the maintainer.
- Status 2026-12-19: review started; figures, text digest, and register review delegated.

## Next

File the issues for groups 1 (P1+P3), 2 (P2), 4 (P5), 5 (P6), 6 (P7) unless already recorded in `reviews/2026-12-19.md`; wait for answers 4 and 9; then group 3 (P4), the register issues, and the notes PR (section 7).
