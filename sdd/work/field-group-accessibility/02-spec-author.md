Role: spec author
Commit: 92fdf9b (specs and formatter as on that commit, plus this handover's own diff)
Verdict: change doc written

The change doc is `sdd/changes/2026-12/field-groups-by-accessibility.md` (`Status: Draft`).

## Changed requirements

- FMT-BLANK-022 — Two fields of one group are not separated by a blank line — changed: a group is the kind of the declaration and its accessibility. The statement, the `Why:`, and the examples are updated.

Examples and references that follow, with no changed statement:

- RH5404-003 — one example added; its statement already demands the result.
- FMT-STRUCT-030 — the output of its second example keeps the blank line between `Y` and `_first`.
- PLAY-019 — the first example's output has a blank line between `_step` and `Next`.
- `shared/ordering-accessibility.md` — its introduction names FMT-BLANK-022 as a user of the accessibility; `Uses` updated there, in `formatter/blank-lines.md`, and in `analyzer/RH5404.md`.

No requirement was added, so `requirement-ids.txt` and `specs/README.md` do not change. No rule page and no resource text changes.

## Examples for the tests

- FMT-BLANK-022, every example: the five kinds; the six accessibilities; no modifier, in a class and in an interface; the removed blank lines; the split declarations; the directives, inside a group and between two.
- RH5404-003, the example with the fields `A`, `_b`, and `_c`.
- FMT-STRUCT-030, second example; PLAY-019, first example.

Existing tests whose expected text holds two neighbouring fields of one kind and different accessibility without a blank line, found by a line-based search in the formatter, CLI, Playground, self-hosting, and tooling test projects and in `Reihitsu.Analyzer.Test/Formatter`; none of them was run against changed code, and the search does not see fields written on one line or over several:

- `Regression/BlankLines/FieldGroupBlankLineTests.cs`, lines 36 to 61, 258, and 316 to 320
- `Regression/Spacing/DeclaredNameSpacingTests.cs`, line 510
- `Regression/Structural/FieldDeclarationSplitTests.cs`, line 971
- `Unit/Precheck/UnsupportedVariableDeclarationTests.cs`, line 210

All four are in `Reihitsu.Formatter.Test`.

## Examples checked

The change is not built, so its outputs cannot be produced yet. Every block of FMT-BLANK-022 and of the change doc, the changed RH5404-003, FMT-STRUCT-030, and PLAY-019 blocks was written to a file of its own outside the repository. `scripts/compile-fixture.sh` and `scripts/format.sh` ran on all 45 files, and each formatted file was compared with its original.

- FMT-BLANK-022 — all inputs and outputs compile. Formatting an output today changes nothing but removing blank lines between fields of different accessibility.
- FMT-BLANK-022, the directive example — an earlier run with the `private` fields as `private static` gives the same blank lines today.
- Change doc — compiles; every "Before: unchanged" is unchanged today, and every *Before* block is today's output.
- RH5404-003 — compiles. `scripts/apply-fix.sh RH5404` gives today the change doc's *Before*; with `_b` and `_c` as `private static`, it writes the blank line behind `A` and none between `_b` and `_c`, as the example shows.
- FMT-STRUCT-030, second example — parsed only, input and output: `error CS0103: The name 'Offset' does not exist in the current context`, as before this change. The rest matches as above.
- PLAY-019 — compiles; only the new blank line differs from today's output.
- `scripts/test.sh --project architecture`: 368 passed, 0 failed.

Stale examples were searched with a line-based script over every `csharp` block of `sdd/specs` and `documentation`. The remaining hits are inputs, examples of analyzer rules, or results of fixes that do not format the gap, such as RH7102-005 and RH7109-005.

Code fixes: RH5404 is the one that changes. `scripts/apply-fix.sh RH7101` on `public int A, B; private int _c;` and on the same input with `private static int _c` writes no blank line in front of `_c` in either case, as RH7101-004 states, so it does not change.

## Output questions

_None._ Two outputs were not shown to the maintainer in batch 1; each is decided by a requirement that does not change:

- **Split declaration** — FMT-BLANK-022 reads the split fields as written, and FMT-BLANK-021 keeps a blank line between two groups. The example with `private static int s_first` shows the same case today.
- **RH5404 fix** — RH5404-003 gives the gaps around a member that cannot keep its code the layout formatting the document gives.

Both are listed in the change doc, under *The fields of a split declaration* and *Code fixes*.

## Internal choices

- FMT-BLANK-022 is changed in place instead of retired and replaced: it is still the one decision which fields form a block. Alternative: a new requirement for the accessibility.
- SHARED-ORDACC-001 and SHARED-ORDACC-002 keep "An ordering rule MUST"; FMT-BLANK-022 states that the formatter counts the same way. Alternative: widen the shared requirements to the formatter.
- RH5404-003 gets an example for the changed fix result. Alternative: only the change doc shows it.
- The change doc is filed under 2026-12. If the merge falls into January 2027, it moves to `2027-01/`, and its `Date` and the link under `Depends on` change with it.

## Follow-up candidates

_None._
