# Lead — fmt-break-parens-unjoinable

- Issue: thoenissen/Reihitsu#1442 — `agent-filed` (goals are proposals). Labels: enhancement, formatter. Milestone 1.7.0.
- Slug: `fmt-break-parens-unjoinable`
- Branch: `claude/exciting-volta-trncos` (session-designated). Draft PR: thoenissen/Reihitsu#2132.
- Base at claim: `47eb0e4`.
- Lane: **behavior change** — the issue requests changed formatter line-break behavior (items 15, 17, 18) and names a change doc for FMT-BREAK-018/-022/-024/-025.
- Roles: spec author → skeptic → test implementer → implementer → cleaner → spec checker → auditor → validator; issue manager before publishing if there are follow-up candidates. None skipped.

## Context (no maintainer clarifications)

Both issue comments carry the agent footer, so they are agent text, not maintainer clarifications. Summary:
- A comment notes item 18 (parenthesized `case` pattern: `case` alone, `(` on the next line) is still observed on the current formatter.
- A coordinator comment (2026-12-04) planned item 15 to be done with #1830 (linking this issue with `Refs`), and items 17 and 18 in a run of their own that closes this issue. #1830 was closed by #2121, which does not reference #1442; #2121 says a list with a comment, directive, or disabled text between the declaration and its `{` keeps today's output and FMT-BREAK-024 leaves that case undecided. #2116 joins a declaration's type and name and head keywords; #2126 restated which line breaks count for FMT-BREAK-022. Whether item 15 is still open on `main`, wholly or partly, is for the spec author and skeptic to establish on `main` as it is now.

## Maintainer answers

- Batch 1, Q1 (item 15, comment/directive/disabled text in front of an accessor list's `{`): **C** — declare that shape unsupported, in a change of its own (escalation 10). Not built in this run: it becomes a follow-up carrying the answer; this run leaves item 15's open shape at today's output.
- Batch 1, Q2 (item 17, which conditionals count as nested): **A** — only a branch that is itself a conditional, with or without parentheses; a conditional inside an operand or argument (`(b ? 1 : 2) + 1`, `N(b ? 1 : 2)`), the condition, and a lambda body do not count.

## Decisions taken

| # | Stage | Question | Decision | Why | Why nothing visible is in question | Commit |
|---|---|---|---|---|---|---|
| 1 | Spec author | Item 15's scope: re-ask the wrapped-declaration shape (`public⏎int B`)? | No; scope is the trivia gap before `{` only | Already shipped on `main` and decided by the maintainer's #1830 answer | Output on `main` unchanged for that shape | 4c2f781 |
| 2 | Spec author | Item 18 needs an output question? | No; round 9 item 18 (b) decides it, reusing FMT-BREAK-022's existing `case`-introduction condition for `(` | One reading only | Decided by an earlier maintainer decision | 4c2f781 |
| 4 | After batch 1 | Link of #1442 after answer 1C moves item 15's remaining shape to a change of its own | `Closes #1442`; item 15's remainder is a follow-up issue | Coordinator plan: the items 17/18 run closes the issue; the wrapped-declaration half of item 15 already ships | Maintainer chose C | — |
| 5 | After batch 1 | Spec author 01 continue or fresh | Fresh | Context growth ~107k, cache cold | Internal | — |
| 3 | Spec author | Requirement IDs in the change doc | Use the real IDs (FMT-BREAK-018, -022, -024/-025), not the issue's crossed mapping | Issue mapping is wrong | Internal | 4c2f781 |

## Follow-up candidates

- Declare unsupported: a comment, directive, or disabled text between the token in front of an accessor list's `{` and the `{` (properties and indexers, initializer included), as a change of its own — carries the maintainer's answer 1C of this run, with the Q1 input/outputs from `01-spec-author.md`. Source: maintainer answer, batch 1.

## Audited SHA

(none yet)

## Open worklist / next step

- Spec author (01) handed over `shape question` at 4c2f781: item 15 partly open (only trivia between the token before `{` and `{`); item 17 open; item 18 open and decided by round 9 item 18 (b) — no question.
- First batch answered: 1C, 2A.
- Spec author (02) at c41eb83: change doc `sdd/changes/2026-12/parenthesized-conditionals-and-case-patterns.md` (Draft); FMT-BREAK-018/-022 changed, -017/-041/FMT-PIPE-024 text, FMT-INDENT-020 clarified, FMT-INDENT-026 example. Lane check confirmed behavior-change. Offers a batch-2 question on the indentation inside `case not (`/`case 5⏎or (` (A keep FMT-INDENT-026, recommended). Notes `[a ? (b ? 1 : 2) : 3, 4]` reached its layout only on a second pass in its throwaway build — needs an idempotency test.
- Skeptic (03) running.
- Next: batch 2 (change doc visible output changes + spec author's and skeptic's questions), then accept change doc, then test implementer.
