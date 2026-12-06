# Lead — collection-declaration-join

- Issue: thoenissen/Reihitsu#2128 — `agent-filed` (goals are proposals). Labels: bug, formatter.
- Slug: `collection-declaration-join`
- Branch: `claude/zen-maxwell-2efdtd` (session-designated)
- Draft PR: thoenissen/Reihitsu#2137
- Lane: **bug-fix** — the issue reports an observed-versus-expected difference against FMT-BREAK-022 and FMT-BREAK-056 in `sdd/specs/formatter/line-breaks.md`, which already state the required output (`[Ov(out int⏎z), 2]` and `q is [var⏎y, 2]` become one element per line). No spec change is needed.
- Roles run: skeptic, test implementer, implementer, cleaner, spec checker, auditor, validator.
- Roles skipped: spec author — the bug-fix lane runs it only for a clarification; the spec already decides the output.

## Maintainer clarifications

- The issue text records that the maintainer chose the reading "one element per line, like every other join" for FMT-BREAK-022/056 (agent text, but the spec as merged by thoenissen/Reihitsu#2126 states it).
- The only issue comment is agent text (triage footer): it proposes one run with thoenissen/Reihitsu#2127. The prompt named only #2128, so the run covers #2128 alone; #2127 is already closed.

## Maintainer answers

(none yet)

## Decisions taken

| # | Stage | Question | Decision | Why | Why nothing visible is in question | Commit |
|---|---|---|---|---|---|---|
| 1 | Start | Include #2127 as the triage comment proposes? | No; run #2128 alone | The prompt sets the batch; #2127 is closed | Not a visible output | — |
| 2 | Skeptic | Widen the issue's "Done when" from collection expressions and list patterns to every FMT-BREAK-022 construct (property, positional, parenthesized pattern, complex element initializer) and every FMT-BREAK-056 declaration shape, plus the RH5305 fix result | Yes, take the whole class (01-skeptic.md) | One mechanism; repairing two cells leaves the rest for the next audit | FMT-BREAK-022 and FMT-BREAK-056 (unchanged) demand every cell's output | — |
| 3 | Skeptic | `DeclarationTypeNameJoinTests.DeclarationPatternsInsideOtherPatternsJoinTheirDesignation` asserts one-line output for `var a`, `var b`, `var d` | The test is wrong; the test implementer updates those cases (`var c` stays) | Contradicts FMT-BREAK-022/056 | The unchanged requirements decide the output | — |
| 4 | Skeptic | Follow-up for `/** */` comment in a declaration-expression gap moving to its own line with a blank line | Drop, no follow-up | A doc comment inside an expression is a rare input class (`sdd/policy.md`, *Code-fix coverage*); the code stays intact | No output changes in this run | — |

## Follow-up candidates

(none yet)

## State

- Last step finished: spec checker (`05-spec-checker.md`, consistent, 58b6260). Main c4d23ac, no merge needed; Release build green. No open output questions.
- Next: auditor (`06-auditor.md`) against main c4d23ac.
