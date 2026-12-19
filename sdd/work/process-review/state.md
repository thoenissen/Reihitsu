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

- Status 2026-12-19: findings and proposals P1–P7 written to `reviews/2026-12-19.md`; ten questions posted to the maintainer.
- Status 2026-12-19: review started; figures, text digest, and register review delegated.

## Next

Apply the maintainer's answers to questions 1–10 of `reviews/2026-12-19.md` (section 6 of the command: issues, then section 7: notes PR).
