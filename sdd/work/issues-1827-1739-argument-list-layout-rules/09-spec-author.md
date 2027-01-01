Role: spec author
Commit: 677bb7f
Verdict: spec written

Repair round 1, on the three findings of `08-spec-checker.md`. The prompt carried no intended fix, suspected cause, or hoped-for verdict. No output and no normative behavior changes.

## Changed requirements

- Finding 1 — `shared/fluent-chain-layout.md`, introduction and *Non-goals*: RH5124 is named as a fix that lays a chain out by the spec (RH5124-005) and as the rule that reports an argument list split from its element (RH5124-001) — clarified.
- Finding 2 — FMT-UNSUP-014, *Why*: the joins that carry only whitespace into the gap include FMT-BREAK-107 — clarified.
- Finding 3 — change doc `2027-01/argument-list-tokens-start-line.md`, *Decisions*: new entry *The titles, messages, and code-fix titles* (answers 1A and 4A; the texts of questions 1 and 4 equal the *Texts* table).

The same omission elsewhere, found by searching the specs and the documentation for FMT-BREAK-039, FMT-BREAK-040, FMT-UNSUP-014, RH5107, RH5115, RH5116, and RH5118, and for the parentheses and commas of argument lists:

- FMT-BREAK-031 — A join writes the minimal separator, and the phase writes no other space — its list of joins includes FMT-BREAK-107 — clarified.
- FMT-BREAK-063 — A line break a join removes counts by the construct around it — its list of joins includes FMT-BREAK-107 — clarified.
- FMT-BREAK-022 — its list of joins whose line break counts includes FMT-BREAK-107 — clarified.
- RH6002, *Non-goals*: a comma that starts a line is RH5125's as well as RH5107's — clarified.

Checked and left: the rule pages (none names a neighboring rule here); FMT-SPACE-034, which does not cover an attribute's list (FMT-SPACE-043 does); the first sentence of the *Why* of FMT-UNSUP-014, because the same paragraph states the attribute's join by FMT-BREAK-107.

## Examples for the tests

_None._ No example was added or changed.

## Examples checked

- FMT-BREAK-063, FMT-BREAK-022, FMT-BREAK-031, for an attribute's argument list: `scripts/compile-fixture.sh` compiles the fixture, and `scripts/format.sh` turns `P([A⏎("x")] (int x) => x, 1)` into one line without a space in the gap, and gives `[null, ([A⏎("x")] (int x) => x)]` one element per line, while the same collection written on one line stays on one line. All three statements hold.
- `scripts/test.sh --project architecture`: `Passed!  - Failed:     0, Passed:   375, Skipped:     0, Total:   375`.

## Output questions

_None._

## Internal choices

_None._

## Follow-up candidates

_None._
