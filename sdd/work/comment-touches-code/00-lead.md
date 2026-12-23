# Lead — comment-touches-code

- Issue: thoenissen/Reihitsu#1160, `agent-filed` (goals are proposals; the maintainer decisions it summarizes are listed below)
- Branch: `claude/awesome-allen-alvahi`; draft PR thoenissen/Reihitsu#2451
- Slug: `comment-touches-code`
- Lane: behavior change — a new rule with a code fix, and a formatter change, with a change doc
- Roles: all of the lane; none skipped

## Intake check

Goal does not hold yet. RH6025 is the next unused ID (RH6024 is the last one). `scripts/format.sh` on `main` (`dedcf31`):

| Input | Output on `main` |
|---|---|
| `class G :/* c */ B` | unchanged |
| `int x = 1;// c` | unchanged |
| `a/* c */+ b` | `a/* c */ + b` |
| `M(/* c */1, 2)` | `M(/* c */ 1, 2)` |
| `M(a/* c */, b)` | unchanged |
| `M(a,/* c */b)` | `M(a,/* c */ b)` |
| `M(a, b/* c */)` | unchanged |
| `M(a, b)/* c */;` | the file is refused: unsupported syntax, a comment in front of the `;` of a statement |

## State of the related work

- thoenissen/Reihitsu#1078 is closed; its change is on `main` (`sdd/changes/2026-12/spacing-next-to-comments.md`): no spacing rule reports a gap that touches a comment.
- thoenissen/Reihitsu#2445 is merged (`sdd/changes/2026-12/space-behind-bracket-comment.md`, FMT-SPACE-045). The issue text still calls it open.

## Maintainer clarifications (from earlier decisions)

- A new spacing rule: a comment that shares a line with code is separated by whitespace from the token directly before and after it (thoenissen/Reihitsu#1108, Q1).
- Exceptions, named with "such as", so not known to be complete: a comment directly behind `(`, and a `,` directly behind a comment. No error from this rule or RH6002: `M(a, /* c */ b)`, `M(a /* c */, b)`, `M(/* c */ a, b)`.
- Whether other tokens (`[`, `<`, `)`, `;`, ...) are exceptions too is open and has to be asked.

## Maintainer answers

None yet.

## Decisions taken

| # | Stage | Question | Decision | Why | Why nothing visible is in question | Commit |
|---|---|---|---|---|---|---|

## Follow-up candidates

None yet.

## Progress

- Audited SHA: none
- Last step: spec author handed over shape questions 1 to 6 (`01-spec-author.md`), asked in the chat as batch 1
- Next: record the answers above, then continue or respawn the spec author for the full draft
