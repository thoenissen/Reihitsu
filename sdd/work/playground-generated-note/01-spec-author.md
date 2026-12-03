Role: spec author
Commit: b97fd32
Verdict: change doc written

## Changed requirements

- PLAY-015 — Input marked as generated is shown unchanged with a message — added
- PLAY-009 — Input whose text another build compiles as code is shown unchanged with a message — changed: generated input that holds a hiding carrier shows PLAY-015's message (was: no message); its second example now says so
- PLAY-013 — The message is an alert box — changed: lists PLAY-015's message
- PLAY-014 — Error locations are marked in the input — changed: PLAY-015's message sets no mark; new example line for PLAY-015's first example
- Non-goal "Input marked as generated ... tracked in thoenissen/Reihitsu#976" — removed
- Ledger: PLAY-015 inserted after PLAY-014 in `sdd/specs/requirement-ids.txt`
- Change doc: `sdd/changes/2026-12/playground-generated-note.md`, `Status: Draft`, five visible output changes listed (four changed cases, unchanged neighbours on both sides)

`Uses` needs no change: every ID the new text references (FMT-PIPE-006, FMT-PIPE-033, FMT-UNSUP-001, FMT-UNSUP-002, CLI-008, CLI-021) was already listed. No rule page, no code fix, no formatter output, and no CLI output is affected; step 7 (code fixes formatting the node) does not apply.

## Examples for the tests

PLAY-015 (all four examples, plus its closing sentence on PLAY-009's second example and on the syntax-error neighbour), PLAY-009 (second example: now the PLAY-015 message), PLAY-014 (new line: PLAY-015's first example shows no mark), PLAY-013 (PLAY-015's message is in the alert box).

Existing tests in `tests/Reihitsu.Playground.Test/HomePageTests.cs` whose asserted outcome for generated input (no message box) the changed requirements make stale: `SpecExampleGeneratedInputWithHiddenCodeIsShownUnchangedWithoutMessage`, `SpecExampleGeneratedInputIsShownUnchangedWithoutMessage`, `GeneratedInputWithHiddenCodeAndAnUnsupportedShapeShowsNoMessage`, `GeneratedInputWithAnUnsupportedShapeShowsNoMessage`, and `GeneratedInputWithHiddenCodeRemovesTheMessageAndTheMarksOfTheFormatBefore` (check what it asserts about the box). `ErrorListTests.GeneratedInputWithASyntaxErrorListsTheError` stays valid.

`scripts/test.sh --project architecture` at b97fd32: 281 passed, 1 failed — `EveryRequirementOfAnEnforcedSpecIsCovered`: `PLAY-015: no test covers it`, expected until the test implementer tags a test. The spec-structure and consistency tests pass.

## Examples checked

Fixtures in `/tmp/play976/` (outside the repository); `scripts/format.sh` run on a copy twice, `scripts/compile-fixture.sh` on input and output directories.

- PLAY-015 example 1 (generated, unformatted): format.sh leaves it unchanged (`Skipped ... generated`); compiles.
- PLAY-015 example 2 (generated, already formatted): unchanged; compiles.
- PLAY-015 example 3 (marker behind `using System;`): format.sh output equals the example's output byte for byte except the file has no trailing newline (the input had one; the formatter's end-of-file handling, unchanged by this run); second run idempotent; input and output compile.
- PLAY-015 example 4 (generated + `int /* c */ a = 1;`): unchanged, skipped as generated, no unsupported report; compiles.
- PLAY-009 example 2 (generated + hiding carrier): unchanged, skipped as generated; compiles.

The Playground's message itself was not run (not built yet); the format result above is what `PlaygroundFormatter.Format` passes through, since it calls `ReihitsuFormatter.GetDocumentSkipReason`/`FormatSyntaxTree` on the same parse (PLAY-005).

## Output questions

_None_ beyond the change doc's `Visible output changes`, which the lead turns into output questions: the wording "The input is marked as generated and was left unchanged." (the issue's and the maintainer's example wording), and its reach to already-formatted generated input and to generated input with an unsupported shape. The hiding-carrier case (change 3) is already decided by the maintainer, as `00-lead.md` and the issue record.

## Internal choices

- The issue proposes that "the wording lives in the resources". `Reihitsu.Playground` has no resource file; PLAY-006, PLAY-008, and PLAY-009 state their texts in the spec and `Home` writes them as literals. Recommendation: the new text follows them; no resource file is started for one text. Alternative: a new resource file holding all four texts (larger, out of the issue's scope). Recorded in the change doc's Decisions.
- PLAY-015 is a separate requirement placed after PLAY-014 (next free ID), not next to PLAY-005/PLAY-006 as the issue suggests; IDs are sorted by number and the file keeps them in order.
- "The message MUST disappear on the next format of input that is not marked as generated" is phrased that way instead of PLAY-006/009's "next successful format", because with this change a format of generated input shows a message too; PLAY-006/008/009's sentences were left as they are, since a generated input's format replaces their message with PLAY-015's, which they already allow.

## Follow-up candidates

_None._
