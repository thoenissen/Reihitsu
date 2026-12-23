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

Batch 1 (questions 1 to 6 of `01-spec-author.md`, with the option labels used there): the maintainer chose the recommended option for questions 1 to 5, and option C, not the recommended A, for question 6.

| Question | Answer |
|---|---|
| 1 — `[`, `<`, `)`, `]`, `>` | A: every opening and closing bracket is an exception, like `(` |
| 2 — `;` | A: exception, like `,`; the `;` of an empty statement behind a label is none |
| 3 — tokens written without a space next to code | A: the side on which the token takes no space next to code is an exception |
| 4 — `~`, a label's `:`, a cast's `)` | A: `~` and a label's `:` are exceptions, a cast's `)` is not |
| 5 — interpolation braces and format colon | A: exceptions |
| 6 — a comment behind a comma that takes no space | C: such a comma is treated like the comma of an argument list: `$"{a, /* c */ 5}"`, `int[, /* c */]`. This replaces, for a comment behind the comma, the earlier decision of thoenissen/Reihitsu#2445 that `{a,/* d */3}` stays tight |

## Decisions taken

| # | Stage | Question | Decision | Why | Why nothing visible is in question | Commit |
|---|---|---|---|---|---|---|
| 1 | spec | `int/* c */*`, `delegate/* c */*<int>`, `class/* c */?`, `P/* c */(1, 2)` as a positional pattern | exceptions: `int /* c */*`, `P /* c */(1, 2)`; listed in the PR | answered pattern 4A: the tight form is the usual one | the answer's reason gives one output | 80fae67 |
| 2 | spec | `v[1../* c */]` | `v[1.. /* c */]`; listed in the PR | answered pattern 3A: without an operand, `..` ends its value | the answer's reason gives one output | 80fae67 |
| 3 | spec | `-/* c */-a` | `-/* c */ -a`; listed in the PR | answered pattern 3A: a prefix operator takes no space | the answer's reason gives one output | 80fae67 |
| 4 | spec | Where the exceptions are stated | one shared spec, SHARED-TOUCH, for the rule and the formatter | one statement of the rule | spec structure only | 80fae67 |

## Follow-up candidates

None yet.

## Progress

- Audited SHA: none
- Last step: full spec draft (`02-spec-author.md`, 80fae67)
- Open output question for batch 2: the texts of RH6025 (`02-spec-author.md`, question 1)
- Next: skeptic (`03-skeptic.md`), then batch 2, then test implementer
