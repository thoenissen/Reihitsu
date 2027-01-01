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

Batch 2 (numbered as in the message; the handover question behind each in parentheses): the maintainer chose the recommended option for all five, 1B, 2A, 3B, 4A, 5A.

1. (question 3, skeptic's version) B: the fix formats the code inside the patterns of the chain as well.
2. (question 1, skeptic's version) A: a combinator in the middle of a line next to a pattern that spans several lines is reported. Complete list of patterns that count: a property, list, positional, or parenthesized pattern that spans several lines, also behind one `not`. Not reported: the same on one line, and such a chain in a tuple or a `for` header.
3. (question 2) B: in a tuple or a `for` header, a combinator that starts its line in the right column, followed by its pattern, is not reported. A misplaced one there is reported and fixed to one line, as answered in batch 1.
4. (question 5, skeptic) A: a combinator alone above the brace of a multi-line pattern is not reported in a tuple or a `for` header either. With `{ A: 1 }` on one line below it, it is reported; in a `case` label it is reported above a multi-line brace too.
5. (question 4) A: the texts as drafted, with the Description ending "aligned with the `is` keyword or, where there is none, with the pattern in front of it".

## Decisions taken

| # | Stage | Question | Decision | Why | Why nothing visible is in question | Commit |
|---|---|---|---|---|---|---|
| 1 | spec author | The spec author's full draft: continue the first agent or spawn fresh? | Fresh | Context growth about 102 thousand and a cold cache | Process only | - |
| 2 | spec author | A combinator alone above the `(` of a multi-line parenthesized pattern | Not reported, like the one above `{` | Follows maintainer answer 2, whose reason (the formatter itself writes it) gives one output. List it in the PR as an answered-pattern case: input and output | Answered pattern of answer 2 | e5083bc |
| 3 | skeptic | Finding 1 (architecture finding): the fix cannot put the combinators under the `is` when the tested expression spans lines | Refuse the class by its cause: withhold the fix when the `is` is not on the line on which the tested expression starts; no new formatter fact. Name the class under the PR's `Review notes` | Cheap syntactic check; the shape is rare (no such chain in `src/`) | Withholding for a rare input class (`sdd/policy.md`, *Code-fix coverage*) | d64d939 |
| 4 | skeptic | Architecture finding: the analyzer needs the FMT-BREAK-022 condition that `PatternLineStartUtilities` in the formatter owns | One owner: share the condition through `Reihitsu.Core` where the spec needs it, no copy in the analyzer; expected well below 100 lines | A copy would be a second owner (FC-015) | Internal structure, no output changes | d64d939 |
| 5 | skeptic | Requirement wording: RH5309-007 states its cause (the formatter refuses the node); "in a `for` header and in a tuple" uses the joined-construct condition of FMT-PIPE-024 once; RH5309-004 refers to "wrapped" as FMT-BREAK-017 means it; FMT-BREAK-017 names the single `not` in front of a multi-line pattern | As the skeptic recommends | States causes, not lists | Wording of today's formatter behavior and of answered cases | d64d939 |
| 6 | skeptic | Amend the draft before or after batch 2? | After, in one pass with the answers | The answers change the same requirements; no question depends on the amendment | Order of work only | - |
| 7 | spec author | `} or null or Q` behind a multi-line property pattern: is the second `or` reported too? | Yes, both `or` are reported | Follows answer 4 of batch 1 and answer 2 of batch 2, whose reason (the formatter gives the combinator a line of its own in a wrapped chain) holds for the second `or` alike and gives one output. List it in the PR: input and output | Answered pattern | d64d939 |
| 8 | test implementer | Three fix examples of the spec (RH5309-006 second pair `b`; RH5309-007 last pair `b` and the `N(…)` line) show a fix that SHARED-FIX-017 withholds | The spec is wrong, the tests stay: amend the examples and the sentence in RH5309-006 | SHARED-FIX-017 is unchanged and applies in addition to other requirements about comments | An unchanged requirement decides the output | 627a632 |
| 9 | implementer | The change doc lies under `2026-12`, and the run publishes in January 2027 | Move it to `sdd/changes/2027-01/` and change its date, by the spec author, before the spec checker | `sdd/README.md`: by the month of the merge | File location only | pending |

## Follow-up candidates

- A combinator behind a double `not` in front of a multi-line pattern stays in the middle of a line in formatter output (`03-skeptic.md`). No damage, no corpus hit: `register`.
- The line-break phase, run alone on formatted output with a tuple whose pattern holds a comment, leaves a trailing space (FMT-PIPE-027; `05-test-implementer.md`). Whole output is stable, no damage; the corpus was not searched for the shape, so it counts as rare: `register`.

## State

- Batch 2 answered. The coordinator assigned RH5309 to this run (the draft number, so nothing is renumbered); no other run holds a lower RH53## number, and there is no merge to wait for. If the run ends up not using it, tell the coordinator.
- Spec amended and change doc `Accepted`: `04-spec-author.md`, commit d64d939. Its output question 1 is decided as decision 7.
- Tests written: `05-test-implementer.md`, commits a316cd7 and 0354499.
- Decision 8 carried out: `06-spec-author.md`, commit 627a632.
- Implementer done: `07-implementer.md`, commit c411b58; its focused tests and the architecture tests pass.
- Escalation 9 is with the maintainer: decision 4 named only the FMT-BREAK-022 condition, and the implementer also moved two more formatter facts into new types in `Reihitsu.Core` (`PatternChainUtilities`, `JoinedConstructScopeUtilities`; 189 lines, mostly moved code). Options: A keep (recommended), B a copy in the analyzer, C no report for a combinator in the middle of a line (drops answer 4 of batch 1 and answer 2 of batch 2).
- Next: record the answer; then the spec author for decision 9, the cleaner, the spec checker, and the auditor.
