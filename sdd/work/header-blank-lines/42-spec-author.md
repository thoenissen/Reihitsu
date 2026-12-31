Role: spec author
Commit: 3b17c208
Verdict: spec written

Answer 21 and decisions 30 and 31. The prompt carried no intended fix beyond these.

## Changed requirements

- FMT-UNSUP-027 — Text the parser skips is unsupported — added. Reason `text the parser skips`; location: the span of the skipped token, the first one where several follow each other.
- SHARED-USING-009 — title and statement changed (decision 30): skipped text in the trivia of any token of the block decides, other than the leading trivia of the first token of the first directive. The clause about a directive in trailing trivia is gone, since the parser puts one there only together with skipped text.
- SHARED-HEADER-006 — changed: refers to FMT-UNSUP-027 instead of FMT-BLANK-026; the reports are the same. New example: skipped text in another gap of the file does not silence the rule.
- Taken back to `main`: FMT-BLANK-011, FMT-BLANK-023, FMT-BLANK-024, FMT-BLANK-025, FMT-USING-004, SHARED-DIAG-010. FMT-BLANK-021, FMT-BLANK-026, FMT-BLANK-027, and FMT-BLANK-028 lose only their clauses about skipped text.

Also changed: the change doc (visible output changes 15 and 16 rewritten, `Special cases` added, two decisions replaced by three, alternatives) and the `PrecheckPhase` row of `sdd/formatter-architecture.md`.

Checked, unchanged: SHARED-FIX-010, FMT-UNSUP-001 to FMT-UNSUP-007, CLI-019, CLI-020, PLAY-008 (they hold for every shape); FMT-USING-012; the specs of RH7201 to RH7207. No rule page changes: a withheld fix is no reason to change one, and no user documentation lists what the formatter refuses (`src/Reihitsu.Cli/README.MD` describes the outcome only).

## Examples for the tests

FMT-UNSUP-027 (all, and a CLI end-to-end test for the line and exit code of visible output change 15), SHARED-USING-009 (the examples with skipped text), SHARED-HEADER-006 (the new one), and the RH3202 input of visible output change 15.

Tests that pin what was taken back need a new expected value or go: `SkippedTextBlankLineTests`, `UsingDirectiveSkippedTextTests`, and any other test that formats a whole document with skipped text and expects output.

## Examples checked

Not built yet: the precheck's shape and the check of decision 30. "After" was run on a disposable clone of the branch with both added and the special cases under `Deleted` removed; "before" on a clone of `origin/main` (368f1a38).

- All 36 blocks of FMT-UNSUP-027, SHARED-USING-009, SHARED-HEADER-006, and visible output changes 15 and 16 that show skipped text or its other side: `scripts/compile-fixture.sh`: 30 compile. The other 6 have CS1022 about the `)`: three show that syntax error on purpose, and three are the `cref` file, in the spec and in the change doc, and the result of its fix (next line).
- The `cref` example of SHARED-USING-009 compiles with the documentation mode `Diagnose` and has CS1022 with `Parse`; the result of the fix on `main`, parsed again with `Diagnose`, has CS1022. `apply-fix.sh` has no option for the mode, so a test sets it.
- FMT-UNSUP-027: `scripts/format.sh` on the clone gives the reason and each location shown, and formats the other side as shown; a second run changes nothing. With the class `B` behind the text, the RH5404 fix formats `B`, and it is withheld for a class whose `}` owns the text.
- CLI lines and exit codes of visible output change 15 (1 before, 2 after, 0 with `--suppress-unsupported`): run on both clones.
- SHARED-USING-009: a disposable program that asks the analyzers and fixes, modes `Parse` and `Diagnose`: RH7203 and RH7207 report the marked spans; no fix is offered with the text in the block, and the shown one is offered on the other side.
- SHARED-HEADER-006: RH5051 reports the two marked examples and none of the others.
- Decision 31, node-level inputs: RH5110, RH5403, and RH5404 on 30 files with the node behind skipped text, with and without a comment above, below, or on its line, LF and CRLF: the same results on `main`, on the branch, and on the clone. No special case of the blank-line phase is needed for part of the shape.
- `scripts/test.sh --project architecture`: 374 passed, 1 failed: `EveryRequirementOfAnEnforcedSpecIsCovered`, because no test covers FMT-UNSUP-027 yet.

## Output questions
_None._

## Internal choices

- Skipped text in front of the first using directive, at the start of the file, does not make the block unsafe. The unchanged statement of SHARED-USING-009 about a directive there gives the same answer, and the text stays at the top. Alternative: withhold there too.
- FMT-UNSUP-027 asks for the text, not for the absence of an error, so `FormatNode` refuses it in a file with a syntax error as well (FMT-PIPE-012). The fixes tried in such files (RH3202, RH5401, RH5408) are not offered on `main` either.
- `Deleted` names special cases of this change, and says that `main` had none in the formatter.
- The precheck may list the shape at any place: no other shape starts at skipped text, so no two start together.

## Follow-up candidates

Run again on the clone, for the list in `00-lead.md`:

- The empty type that loses its braces above a disabled `;` (`37-implementer.md`, marked `issue`) no longer happens: the formatter refuses the file, and the RH5412 fix is not offered for the type that owns the text. On `main` both damaged the code.
- RH5020 reports a comment above or on the line of skipped text (`33-auditor.md`): the rule does not change, so this still holds. Mark: `register`.
- The conditional directive with skipped text in front of a using block, behind another header element (`35-spec-author.md`): the formatter refuses the file, and the RH7203 fix still reorders the block. No code is damaged, no corpus hit. Mark: `register`.
- The entries about formatter output next to skipped text are answered by the refusal.
