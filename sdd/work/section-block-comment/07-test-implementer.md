Role: test implementer
Commit: a544818 (production code of 159cbbc)
Verdict: tests written

All tests are in `tests/Reihitsu.Formatter.Test/Regression/LineBreaks/SwitchSectionBlockBehindCommentTests.cs` (`SBC`). `AssertRuleResult` checks the first run, the second run, and every phase alone on the output, each for LF and CRLF.

## Tests

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `SBC.BraceStartsTheLineBelowTheCommentsOfTheLabelsLine`, row `Tabs around the comment` (decision 7: four spaces in front of the comment) | FMT-BREAK-103 | `AssertRuleResult` | green |
| `SBC.LaidOutBlockBehindAnEmptyStatementThatHoldsASectionBlockStays` | FMT-PIPE-004 | `AssertRuleResult` | red in the first run |
| `SBC.BlockBehindAnEmptyStatementStaysWhenTheSwitchItHoldsIsLaidOut`, 7 rows: switch on one line; comment behind the `;`; statement behind the switch; switch in an `if`; section block the formatter inserts; section block behind a comment of the label's line; section block behind a comment on its own line | FMT-PIPE-004; FC-010, FC-027 | `AssertRuleResult` | 7 red, in the second run only |
| `SBC.BlockBehindAnEmptyStatementOfASectionThatHoldsASectionBlockStays` | FMT-PIPE-004; FC-027 | `AssertRuleResult` | red in the second run only |
| `SBC.SectionBlockIsPlacedInABlockThatStaysBehindAnEmptyStatement` (`; {` around `case 1: /* a⏎b */ {`) | FMT-BREAK-103, FMT-PIPE-004 | `AssertRuleResult` | red in the second run only |

Each red test fails on the line break in front of the outer `{` behind the `;`.

**Where the expected outputs come from.** The formatter of `origin/main` (c0c1e29) in a separate worktree, since removed: `scripts/format.sh --force`, two runs, LF and CRLF. For every pinned input the two runs give the same text, and so do the two line endings. The class was then run in that worktree: the first three new tests (9 cases) are green there, so the phases run alone keep `main`'s output too. The last test is red there on the inner `{` alone: its expected text is `main`'s output with that one brace moved as FMT-BREAK-103 (answer 2A) states.

The tests carry FMT-PIPE-004, not FMT-BREAK-006 or FMT-BREAK-002: those two disagree on where a `{` behind `;` goes (`06-implementer.md`), and decision 8 settles it by `main`'s output.

## Not covered, and why

- **`; { switch (y) { case 1: A(); break; } }`, whose section has no block, is not stable on `main`:** the first run keeps `; {`, the second moves the `{` to its own line. 159cbbc gives the same two outputs. Not pinned. It is the instability of `; { if (x == 1) { A(); } }`.
- **Further inputs run on both formatters, not pinned:** `;{` without a space, `A(); ; {`, two switches in the block, a second block behind the first, a nested block, a lambda around the switch, a `break` inside the section's block, a second section, an already formatted block in a section, and content that is only partly formatted. All are stable on `main` and move the outer `{` on 159cbbc, in the first or the second run, as the pinned ones do.
- **`while (x > 0) ; { … }`:** the `;` is the loop's body, both formatters give the same stable output, and the block starts its own line.

## Commands

- `scripts/test.sh --project formatter --filter "FullyQualifiedName~SwitchSectionBlockBehindCommentTests"`: 10 failed (the new tests), 29 passed
- The same in the worktree of `origin/main`: 14 failed (the 13 tests `05-test-implementer.md` lists as red, the corrected tab row among them, and the last new test), 25 passed
- `scripts/test.sh --project architecture`: 368 passed
- `scripts/compile-fixture.sh`: the input of every new test compiles

## Follow-up candidates

- `; { switch (y) { case 1: A(); break; } }` needs two runs on `main` (above). No code is damaged; no corpus hit in `src/` (`thoenissen/Scruffy` not searched): `register`, as a sighting next to `; { if (x == 1) { A(); } }`.
