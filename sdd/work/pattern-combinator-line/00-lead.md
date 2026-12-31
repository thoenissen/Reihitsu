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

## Follow-up candidates

_None yet._

## State

- Spec author, full draft: `02-spec-author.md`, commit e5083bc; draft number RH5309. Open output questions 1 to 4 there (batch 2, after the skeptic).
- Next: skeptic (`03-skeptic.md`), then any amendment, batch 2, the rule ID from the coordinator, and the test implementer.
