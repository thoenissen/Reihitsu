# Run: pattern-combinator-line

- Issue: thoenissen/Reihitsu#1930 (`agent-filed`; its goals are proposals). No comments, so no clarifications by the maintainer. Milestone 1.12.0.
- Branch: `claude/issue-1930-pattern-combinator-line`, from `f3add54`; pull request #2566 (draft, claim).
- Intake check: the diagnostic does not exist on `main`, so no script can report it. The formatter part holds today: `scripts/format.sh` turns the issue's input into the issue's desired output. No accepted change doc found that decides against the rule.
- Lane: behavior change / new rule. Reason: the issue asks for a new analyzer rule with a code fix. Every role runs; none is skipped.
- The issue states that the maintainer still has to decide whether the rule exists; that is asked with the first batch of output questions.
- Rule ID: the coordinator (`@parent`) assigns it, before the test implementer starts.

## Maintainer answers

Batch 1 (questions 1 to 4 as in `01-spec-author.md`, 5 and 6 as below): the maintainer chose the recommended option, A, for all six.

1. The rule exists: a warning, enabled by default, with a Fix All code fix; it covers `and` and `or` wherever a pattern stands (behind `is`, in a `case` label, in a switch-expression arm, inside another pattern; complete list). A chain on one line is not reported.
2. A combinator alone on its line is reported, and the fix joins it with its pattern. Not reported: the combinator the formatter itself leaves alone above the `{` of a multi-line pattern.
3. A combinator that starts its line in another column than the formatter's is reported.
4. A combinator in the middle of a line is reported when its chain is wrapped at another combinator.
5. A combinator that ends its line with a comment behind it (`x is 1 or // one`, `2` on the next line) is reported, and no code fix is offered.
6. A wrapped chain in a `for` header or a tuple is reported, and the fix writes it on one line (`x is 1 or 2`), as the formatter does.

## Decisions taken

| # | Stage | Question | Decision | Why | Why nothing visible is in question | Commit |
|---|---|---|---|---|---|---|
| 1 | spec author | The spec author's full draft: continue the first agent or spawn fresh? | Fresh | Context growth about 102 thousand and a cold cache | Process only | - |
| 2 | spec author | A combinator alone above the `(` of a multi-line parenthesized pattern | Not reported, like the one above `{` | Follows maintainer answer 2, whose reason (the formatter itself writes it) gives one output. List it in the PR as an answered-pattern case: input and output | Answered pattern of answer 2 | e5083bc |
| 3 | skeptic | Finding 1 (architecture finding): the fix cannot put the combinators under the `is` when the tested expression spans lines | Refuse the class by its cause: withhold the fix when the `is` is not on the line on which the tested expression starts; no new formatter fact. Name the class under the PR's `Review notes` | Cheap syntactic check; the shape is rare (no such chain in `src/`) | Withholding for a rare input class (`sdd/policy.md`, *Code-fix coverage*) | pending |
| 4 | skeptic | Architecture finding: the analyzer needs the FMT-BREAK-022 condition that `PatternLineStartUtilities` in the formatter owns | One owner: share the condition through `Reihitsu.Core` where the spec needs it, no copy in the analyzer; expected well below 100 lines | A copy would be a second owner (FC-015) | Internal structure, no output changes | pending |
| 5 | skeptic | Requirement wording: RH5309-007 states its cause (the formatter refuses the node); "in a `for` header and in a tuple" uses the joined-construct condition of FMT-PIPE-024 once; RH5309-004 refers to "wrapped" as FMT-BREAK-017 means it; FMT-BREAK-017 names the single `not` in front of a multi-line pattern | As the skeptic recommends | States causes, not lists | Wording of today's formatter behavior and of answered cases | pending |
| 6 | skeptic | Amend the draft before or after batch 2? | After, in one pass with the answers | The answers change the same requirements; no question depends on the amendment | Order of work only | - |

## Follow-up candidates

- A combinator behind a double `not` in front of a multi-line pattern stays in the middle of a line in formatter output (`03-skeptic.md`). No damage, no corpus hit: `register`.

## State

- Skeptic done: `03-skeptic.md`, commit f441f4d.
- Batch 2 is with the maintainer, numbered 1 to 5 in the message. Mapping to the handovers: 1 = question 3 (skeptic's version, B recommended); 2 = question 1 (skeptic's version, A recommended); 3 = question 2 (`02-spec-author.md`; A for the tuple only, B recommended); 4 = question 5 (skeptic, A recommended); 5 = question 4 (texts, with the skeptic's correction "with the pattern in front of it", A recommended).
- Next: record the answers; a fresh spec author amends the draft (answers plus decisions 3 to 5); rule ID from the coordinator; test implementer.
