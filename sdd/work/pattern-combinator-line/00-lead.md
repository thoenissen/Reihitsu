# Run: pattern-combinator-line

- Issue: thoenissen/Reihitsu#1930 (`agent-filed`; its goals are proposals). No comments, so no clarifications by the maintainer. Milestone 1.12.0.
- Branch: `claude/issue-1930-pattern-combinator-line`, from `f3add54`; pull request #2566 (draft, claim).
- Intake check: the diagnostic does not exist on `main`, so no script can report it. The formatter part holds today: `scripts/format.sh` turns the issue's input into the issue's desired output. No accepted change doc found that decides against the rule.
- Lane: behavior change / new rule. Reason: the issue asks for a new analyzer rule with a code fix. Every role runs; none is skipped.
- The issue states that the maintainer still has to decide whether the rule exists; that is asked with the first batch of output questions.
- Rule ID: the coordinator (`@parent`) assigns it, before the test implementer starts.

## Maintainer answers

_None yet._

## Decisions taken

| # | Stage | Question | Decision | Why | Why nothing visible is in question | Commit |
|---|---|---|---|---|---|---|

## Follow-up candidates

_None yet._

## State

- Spec author: `shape question` (`01-spec-author.md`, commit 7c10e10); no spec, change doc, or rule page yet.
- Batch 1 is with the maintainer: questions 1 to 4 of `01-spec-author.md`, plus two neighbours from its internal choices: 5 (a comment behind a combinator that ends its line: A reported without a fix, B not reported) and 6 (a chain in a `for` header or a tuple: A the fix writes it on one line, B reported without a fix). Recommended: A for all.
- Next: record the answers, then continue or respawn the spec author (`lead.md`, section 4) for the full draft; then the skeptic, the remaining output questions, and the rule ID from the coordinator.
