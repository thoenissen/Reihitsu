Role: spec checker
Commit: 4c4c5f8
Verdict: findings

My prompt carried no intended fix, suspected cause, or hoped-for verdict. Both issues (thoenissen/Reihitsu#2229, thoenissen/Reihitsu#2230) share one diff and are checked together.

## Findings
| # | Check | Location | What does not match | Owner |
|---|---|---|---|---|
| 1 | 2, 5 | `src/Reihitsu.Cli/README.MD`, the paragraph "A line that fits is never wrapped or joined …" | "only one that holds code which always spans several lines gets one element per line" is false for a comment: FMT-BREAK-100 also keeps a line break for a gap with a comment, directive, or disabled text, and for a line break inside a comment or string. Checked at 80 with the built CLI: `var entry = (first, // the first one⏎second);` stays one element per line, though it holds no such code. The `for` sentence before it ("A header that is too long, or that holds code which always spans several lines") leaves out the same comment case, which FMT-BREAK-099 names (the change doc's decision names "a comment that forces a line break"). Both sentences need the comment case | spec author |

## Checked
1. Change doc: ok. Required and present, `Accepted`, no task list; its affected requirements are exactly the requirement sections the diff changes; the decisions record the answers, the final ones for `for` headers, tuples, indexes, and array sizes; replaced answers appear only as history and rejected alternatives. All items with a `Before` and `After` were run at 80 (items 1 to 22 and 25 to 28): `main` (1787428) gives each `Before`, the head each `After`. Item 23 (code fixes) is left to its tests, item 24 has no code.
2. Specs match the diff: finding 1 (user text of the CLI; no requirement is affected). No statement of a replaced answer found in the specs, `AGENTS.md`, `CONTRIBUTING.md`, `scripts/README.md`, `sdd/formatter-architecture.md`, documentation comments, or test comments. No `csharp` block of `sdd/specs/` or `documentation/` that `main` leaves unchanged and that is an output is changed by the head's formatter (compared per block at the stated or default length).
3. IDs: ok. FMT-BREAK-089 to 101 and FMT-INDENT-042 are in the ledger; FMT-BREAK-086 is retired in place; no line removed.
4. Code owners: ok (architecture tests); `specs/README.md` agrees.
5. User documentation: finding 1. No rule page changes and none needs to.
6. Open questions: ok. Every output question has an answer or follows an answered one (decisions 2, 3, 17, 18); follow-up candidates of the handovers are in `00-lead.md`.
7. `scripts/test.sh --no-build --project architecture`: "Passed!  - Failed:     0, Passed:   367, Skipped:     0, Total:   367".
8. Tags: ok. The one added test without a tag, `WrapByWidthNestingCostTests.NestedCodeOverTheMaximumLineLengthTakesNoMoreRunsWhenItIsNestedDeeper`, verifies no requirement. The new example of FMT-BREAK-059 is in a changed test that already carries its tag.
9. `sdd/work/`: ok, only this run's.
