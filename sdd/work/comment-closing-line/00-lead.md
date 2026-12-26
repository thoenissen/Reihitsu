# Lead state — comment-closing-line

- Issue: thoenissen/Reihitsu#1572, `agent-filed` (goals are proposals). Draft PR #2506, branch `claude/lucid-euler-o3jqi5`.
- Lane: `behavior-change`. Reason: the issue asks to replace a MUST of SHARED-COMMENT-012, and names constructs whose output would have to change as output questions. Every role runs; none is skipped. If the run ends without a change doc, the lane is changed to the one the lane check names.
- Related, not part of the run: #1864 and #2074 (both `Backlog`, both `agent-filed`) propose the opposite direction: break the line in front of the token. Every comment on #1572, #1864, and #2074 carries the agent footer, so what they report as the maintainer's decision is a proposal, not a recorded answer.
- Deferred register entries on the same principle: `line-start-token-behind-multi-line-comment-tail.md`, `rh5302-rh5308-operator-behind-multiline-comment-tail.md`, `rh5203-argument-behind-multiline-comment-tail-in-alignment-column.md`, `chain-first-link-behind-multiline-comment-tail.md`.

## Intake check

`scripts/format.sh` on `main` at f1eb98c, token directly behind the `*/` of a comment that starts behind the previous element and ends on the token's line:

- Stays behind `*/`: using directive, type member (field), member behind its attribute list, accessor.
- Gets a line of its own: parameter, argument, enum member, collection element.

The goal does not hold yet: SHARED-COMMENT-012 says every such token is broken onto its own line. The issue's statement that the formatter keeps the code in general does not hold either; the constructs differ.

## Maintainer clarifications

None in the chat beyond the issue number.

## Maintainer answers

1. **Question 1 (escalation 10): declare the shape unsupported, in this work (1A).** Questions 2 to 4 of the batch do not apply. What the question showed, and the answer therefore covers:
   - The shape: code on the closing line of a delimited comment (`/* */` or `/** */`) that spans several lines, behind its `*/`, wherever the comment starts and in every position, `/* license⏎*/ using System;` included.
   - Not the shape, formatted as today: code on the line below the `*/`; code behind a comment that starts and ends on one line.
   - The whole file is left unchanged. The CLI reports `error: C.cs(3,13): unsupported syntax: code behind the closing line of a comment that spans several lines. The file was left unchanged.` with exit code 2, for a comment that starts in line 3, column 13. The wording was shown as proposed; the location is the comment's start.
   - Every code fix that lays out its result with the formatter is no longer offered when the code it formats holds the shape. Diagnostics stay as they are.
   - Special cases named as deleted, exact list to be confirmed by the change: the separate placement rules for statements, switch sections, labels, a section's opening brace, and chain links behind such a comment.

## Decisions taken

| # | Stage | Question | Decision | Why | Why nothing visible is in question | Commit |
|---|---|---|---|---|---|---|
| 1 | Shape questions | Is declaring the shape unsupported an option the batch has to name? | Yes; asked as question 1 of the batch, the spec author's questions 1 to 3 follow as 2 to 4 and apply only when it is answered no | `sdd/policy.md`, *Special cases do not grow the source*: rare shape (no corpus hit), exceptions in several requirements, repeated in #1864, #2074, and four register entries | It is asked, not decided | – |
| 2 | Skeptic | Issue goals "code stays on the closing line as a principle" and "one test per construct" | Dropped | Answer 1A replaces them; no construct decides anything for the shape any more | Answer 1A decides the output | – |
| 3 | Skeptic | Where to state that a phase writes a line break behind such a comment | Once, at FMT-UNSUP-005, by its cause; the transform and using requirements point there | Clauses per requirement missed two members | The outputs are asked in batch 2; the placement is wording | – |
| 4 | Skeptic (architecture finding) | Two counts of "a line break stands between two tokens" in the formatter | Fixed in this run inside the formatter: the counting form goes where the change doc already removes it, and the four writing sites use the other form | The counting form causes two of the four defects | Outputs are asked in batch 2 | – |

## Follow-up candidates

- `register` (sighting, 01-spec-author.md): RH5110, RH5206, RH5301, RH5303, RH5305 offer a fix without effect behind such a `*/`; entry `rh5302-rh5308-operator-behind-multiline-comment-tail.md`. Settled instead when the shape is declared unsupported.

## State

Batch 1 answered (1A). Draft (02) and skeptic (03) done. Batch 2 asked in the chat: 1 accessor/get-only conversion, 2 using directive that becomes last, 3 last using directive that moves up without a final line break, 4 unbraced if/else body without a final line break; each A line break (recommended), B leave unconverted. Waiting. Next: a spec author amends the draft (skeptic's four wrong statements, internal choices of 03, answers), then the test implementer.
