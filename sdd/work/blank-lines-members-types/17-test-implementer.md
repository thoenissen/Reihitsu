Role: test implementer
Commit: (this commit)
Verdict: tests written

My prompt carried no intended fix, suspected cause, or hoped-for verdict.

Scope: after the merge of `origin/main` (fdad815f: #2307 spacing, #2308 max line length, #2310 trivia-free), run the formatter, analyzer, CLI, and tooling test projects in full (as the lead asked), and update the expectations the run's requirements make stale.

## Run results (Release, head 32176066 before this commit)

| Project | Result |
|---|---|
| formatter | Failed 1 / Passed 10634 |
| analyzer | Failed 0 / Passed 16944 |
| cli | Failed 0 / Passed 639 / Skipped 1 |
| tooling | Failed 4 / Passed 468 |

All five failures come from tests main added (#2307, #2310) whose inputs hold two undocumented instance fields of one group with an authored blank line between them, which FMT-BLANK-022 (C1 A, Q6 A) now removes. None is a code defect; no failure is left unexplained.

After this commit: formatter `ModifierTupleTypeSpacingTests` 5/5, tooling 472/472, architecture 331/331.

## Tests
| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `Formatter.Test/Regression/Spacing/ModifierTupleTypeSpacingTests.SpecExampleModifierInFrontOfATupleTypeGetsOneSpace` | FMT-SPACE-038 (unchanged tag) | `AssertRuleResult` | input unchanged (the FMT-SPACE-038 spec example); expected output drops the two blank lines between `public (int, int) G;`, `public (int, int)[] A;`, `public (int, int)? O;` — three undocumented instance fields of one group (FMT-BLANK-022); the modifier spacing it checks is unchanged — pass (was red) |
| `Tooling.Test/Unit/TriviaFreeCommandAcceptedGapTests.ExecuteAsyncDoesNotAcceptAnAuthoredBlankLineOutsideStatementsArmsAndCollectionElements` (first row) | none (tool) | trivia-free command | fixture `TypeMembersSource` (`int a;` blank `int b;`) replaced by `EnumMembersSource` (`enum E { A, ⏎⏎ B }`); gap class `blank-missing in EnumDeclaration` — pass (was red) |
| `TriviaFreeCommandAcceptedGapTests.ExecuteAsyncFailsAFileWithAnAcceptedGapAndADifferingGap` | none (tool) | trivia-free command | `MixedSource`: the two fields replaced by the same enum, next to the block's blank line; differing class `blank-missing in EnumDeclaration`, accepted `blank-missing in Block` — pass (was red) |
| `Tooling.Test/Unit/TriviaFreeCommandMeasurementTests.ExecuteAsyncReportsADifferingGapWithItsKindFileAndExample` | none (tool) | trivia-free command | `DifferingSource` is the enum; asserts `blank-missing in EnumDeclaration`, `C.cs`, and the example fragment `trivia-free input:` / `,B` — pass (was red) |
| `TriviaFreeCommandMeasurementTests.ExecuteAsyncWritesThePassRateIndependentlyOfTheCurrentCulture` | none (tool) | trivia-free command | same `DifferingSource`; `passed: 1 / 2` again — pass (was red) |

Why the tooling fixtures change and not their assertions' subject: each test needs a blank line the formatter keeps as written and does not insert, outside the accepted positions. Under FMT-BLANK-022 a blank line between two fields of one group is removed from the written file, so A equals B and the file passes; the fixture's own comment anticipated this ("Should the formatter start to decide this gap, the test needs another gap …"). An enum member gap is such a gap: FMT-BLANK-021 and the spec's non-goals (blank-lines.md line 14) leave blank lines between enum members as written. Checked with `scripts/trivia-free.sh` on the fixture: one `blank-missing in EnumDeclaration` differing gap, fragment `,B`. A class-member gap the formatter keeps as written without a directive does not exist under the run (every member gap is now inserted or, inside a field group, removed; `#pragma`/`#nullable` gaps exclude the file for directives), so the class changes from `ClassDeclaration` to `EnumDeclaration`. The skipped-file tests in `TriviaFreeCommandMeasurementTests` (lines 233–261) also use `DifferingSource`; with the enum it differs again, so they once more prove the skip rather than passing trivially.

## Not covered, and why
- No new matrix cells: the change is test-only and follows FMT-BLANK-022; no production condition moved.
- Main's new tests that still pass were not searched for blank lines between one field group that they keep by accident; a test that passes asserts outputs consistent with the run.

## Commands
```shell
scripts/test.sh --project formatter --filter "FullyQualifiedName~ModifierTupleTypeSpacingTests"
scripts/test.sh --project tooling
scripts/test.sh --project architecture
```

## For the spec author (18)
- `sdd/specs/formatter/horizontal-spacing.md`, FMT-SPACE-038 example (around line 2626): the output still shows blank lines between `G`, `A`, `O`; under FMT-BLANK-022 they are removed. The test now expects the run's output.
- `scripts/README.md` line 163 lists "between two type members" as a place where an authored blank line is not accepted; under the run no such differing gap arises there any more (the formatter inserts or removes it). Wording, not behavior; the enum-member gap is the remaining example.

## Follow-up candidates
_None._
