# Run fmt-blank-019-empty-brackets

- Issue: thoenissen/Reihitsu#1819 (`agent-filed`: yes; its goals are proposals)
- Branch: `claude/magical-davinci-p1uew1`; pull request: thoenissen/Reihitsu#2408
- Slug: `fmt-blank-019-empty-brackets`
- Lane: tests
- Maintainer clarifications: none (the issue has no comments)

## Intake check

Checked against `main` at 6890905.

- Text goal, FMT-BLANK-019 states one outcome for the empty brackets: `sdd/specs/formatter/blank-lines.md`, FMT-BLANK-019, already names `[⏎⏎]` as a construct with no element whose blank line is removed.
- Behavior: `scripts/format.sh` on a collection expression with one and with two blank lines between its brackets, and on a list pattern with one, removed every blank line; the closing bracket stays on its own line.
- Test goal: `SpecExampleRemovesBlankLineInConstructWithNoElement` (`PositionalPatternClosingParenthesisBlankLineTests.cs`) covers the list pattern and the positional pattern clause. The lead found no test for a collection expression with no element and no comment; the tests in `FirstCommentBehindOpeningTokenTests.cs` hold a comment.

Reason for the lane: the requested behavior holds and one of its two constructs has no test found.

## Roles

- Runs: skeptic, test implementer, cleaner, spec checker, validator.
- Skipped: spec author (the spec text already holds; no spec change is planned); implementer and auditor (not in the lane).

## Maintainer answers

_None._

## Decisions taken

| # | Stage | Question | Decision | Why | Why nothing visible is in question | Commit |
|---|---|---|---|---|---|---|
| 1 | Intake | The issue proposes a spec change `main` already holds | No spec change unless a role shows a gap; tests lane | FMT-BLANK-019 already names the case | The output stays as it is | – |
| 2 | Skeptic | The issue's wording "kept only where a comment or element stands behind the opening bracket" | Dropped | It is wrong for a comment glued to the closing bracket (FMT-BLANK-018) | No spec or output changes | – |
| 3 | Skeptic | New focused test, or extend the spec example's test | New focused test tagged FMT-BLANK-019 | The existing test mirrors the spec example | Test structure only | – |

## Follow-up candidates

- `register` (rare shape, damages no user code, no corpus hit; Scruffy not available): FMT-BLANK-019 and FMT-BLANK-008 disagree on the blank line between an opening bracket and a property pattern (`01-skeptic.md`).

## Next step

Test implementer done (`02-test-implementer.md`). Next: cleaner (`03-cleaner.md`), spec checker, validator.
