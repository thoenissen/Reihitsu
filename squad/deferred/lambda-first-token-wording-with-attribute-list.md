# FMT-BREAK-011 names a lambda's first token without an attribute list in front

| | |
|---|---|
| Kind | cleanup |
| Component | FMT-BREAK-011 in `sdd/specs/formatter/line-breaks-lists-expressions.md` |

## Input

FMT-BREAK-011 says the opening parenthesis of a parenthesized lambda is its first token unless a modifier or a return type stands in front of it. An attribute list in front of the lambda (`[A] (int x) => x`) also makes `[` its first token, and the requirement does not say so.

## Output today

Wording only: no difference in output was found. No user code is damaged; no corpus hit.

## Sightings

| Date | Run | Pull request |
|---|---|---|
| 2026-12-18 | attribute-list-line-breaks | #2325 |
