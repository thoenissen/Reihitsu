Role: spec checker
Commit: 2bbd2b3
Verdict: consistent

My prompt carried no intended fix, suspected cause, or hoped-for verdict, so there was nothing to ignore.

## Findings
| # | Check | Location | What does not match | Owner |
|---|---|---|---|---|
| _None._ | | | | |

## Checked
1. ok. The change doc `sdd/changes/2026-12/parenthesized-conditionals-and-case-patterns.md` is required (FMT-BREAK-018 and -022 change behavior). It is `Accepted`, has `Visible output changes`, and its `Decisions` section records answers 1C and 2A and round 9 item 18 (b).
2. ok. The spec diff (line-breaks, indentation, pipeline, RH5308) matches the change doc and the diff. Requirements keep the format, with `Why:` and examples. RH5308-001 states today's behavior.
3. ok. No new IDs. `requirement-ids.txt` is untouched, and nothing was retired or renumbered.
4. ok. No owner changed, and `sdd/specs/README.md` is untouched. `scripts/test.sh --project architecture` includes SpecConsistencyTests.
5. ok. No rule page is affected. The RH5308 page is unchanged, and the change doc says the behavior is unchanged.
6. ok. Output questions Q1 and Q2 are answered under `Maintainer answers`. The skeptic's RH5308 question, the tuple/array spec gap, and the item-15 unsupported declaration are under `Follow-up candidates`. None is written into a spec.
7. ok. `scripts/test.sh --project architecture`: `Passed! - Failed: 0, Passed: 282, Skipped: 0, Total: 282`. Every changed or retained requirement has a covering `[Requirement]` test in the diff: FMT-BREAK-013, -017, -018, -022, -041, -044, FMT-INDENT-020, FMT-PIPE-004, FMT-PIPE-024, FMT-UNSUP-017, RH5308-001, -003, -004.
8. ok. I checked the RH3202, RH5205, and RH5308 fix tests and `VerifyOperatorThatDoesNotStartItsLineIsReported`: each carries the tag its row in `05-test-implementer.md` names. The spec author's example for RH5308-001 (`var w`) is covered by the tagged RH5308 test.
9. ok. `git ls-files sdd/work` holds only this run's directory (the lead deletes it before publishing).
