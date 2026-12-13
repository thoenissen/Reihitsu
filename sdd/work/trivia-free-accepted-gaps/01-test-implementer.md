Role: test implementer
Commit: 24fb1fe
Verdict: tests written

Inputs: thoenissen/Reihitsu#2231 (read through `gh api`, no comments), `00-lead.md`, `scripts/README.md` (*The trivia-free measurement*), `src/Reihitsu.Tooling/TriviaFree*.cs`. Tooling lane: no spec, so no requirement IDs and no `[Requirement]` tags. My prompt carried no intended fix or suspected cause.

All tests go through `TriviaFreeCommand.ExecuteAsync` and assert on the report, not on internal types, so the implementer can shape the classification as it likes.

## Report format the tests pin

The issue fixes only the quotable line. The tests also pin these choices, which the implementer documents in `scripts/README.md`:

- Quotable line: `TRIVIA-FREE: <P> / <N> passed (<rate> %), <G> accepted gaps`, where `<G>` counts gap occurrences over all corpora, not classes or files. It reads `1 accepted gaps` as the issue writes it, without singular handling.
- Each corpus block keeps `differing gap classes: <n>` for failing classes only, and adds a separate list headed `accepted gap classes: <n>` (an unindented line). Its entries use the same `  <kind> in <owner>: <k> occurrence(s) in <f> file(s)` line as the differing list. The tests check only the header and the entry lines, so where the list goes, and whether its entries carry files and examples, is left open.
- A file whose only differing gaps are accepted counts as passed in `passed: <P> / <N>` and in the quotable line.
- The line limit is 150 and includes it: a line of 150 characters fits and 151 does not. Length counts the indentation but not the line ending, and it is the length of the line in B (the trivia-free output) that holds the joined gap.

## Tests

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `TriviaFreeCommandAcceptedGapTests.ExecuteAsyncAcceptsAnAuthoredBlankLineBetweenStatementsArmsOrCollectionElements` (8 rows: `Block`, `SwitchExpression`, `CollectionExpression`, `CollectionInitializerExpression`, each LF and CRLF) | FC-003 (accepted side), CRLF | `TriviaFreeCommand.ExecuteAsync` over `TemporaryDirectoryFixture` | fail |
| `…ExecuteAsyncDoesNotAcceptAnAuthoredBlankLineOutsideStatementsArmsAndCollectionElements` (3 rows: between two fields, `ClassDeclaration`; between two object-initializer members, `ObjectInitializerExpression`; behind `[` before the first element, `CollectionExpression`) | FC-003 (rejected side), FC-002 ("between two" elements is a condition of its own, not just the owner kind), FC-016 (sibling initializer) | same | fail (only on the new report lines) |
| `…ExecuteAsyncCountsEveryAcceptedGap` (two accepted gaps in one block give `2 accepted gaps` and `2 occurrence(s)`) | — | same | fail |
| `…ExecuteAsyncFailsAFileWithAnAcceptedGapAndADifferingGap` (the file fails, the accepted gap is still counted, and each class appears only in its own list) | FC-003 | same | fail |
| `…ExecuteAsyncAcceptsAnAuthoredWrapOnlyWhereTheJoinedLineFitsTheLimit` (B line of 97 and 150 accepted, 151 and 187 rejected; the 150 and 151 rows run under LF and CRLF) | FC-003 boundary, CRLF (`\r` must not count) | same | fail |
| `…ExecuteAsyncAcceptsNoGapOfAnotherKindForFittingTheLimit` (short-line `indent` gaps stay differing next to an accepted short `break-missing`) | FC-002 (the kind is a condition) | same | fail |
| `…ExecuteAsyncSumsTheAcceptedGapsOverAllCorpora` (three corpora: 1 + 2 + 0 gives `3 accepted gaps`) | — | same | fail |
| `TriviaFreeCommandMeasurementTests.ExecuteAsyncReportsADifferingGapWithItsKindFileAndExample` (changed) | existing test of a changed output | same | fail |

Changes to existing tests in `TriviaFreeCommandMeasurementTests.cs`: `DifferingSource` was a blank line between two statements of a block. That gap is now accepted, so it is now a blank line between two fields (`blank-missing in ClassDeclaration`, trivia-free example `int a;int b;`). The differing-gap test now asserts the class name, the new example, and `, 0 accepted gaps`. With the old source, `ExecuteAsyncWritesThePassRateIndependentlyOfTheCurrentCulture` would have become 2 / 2. With the new source it stays 1 / 2 and is unchanged. The other tests that use `DifferingSource` only put it in files that are skipped. The existing `Contains("TRIVIA-FREE: <P> / <N> passed (<rate> %)")` assertions in `TriviaFreeCommandArgumentTests` and `TriviaFreeCommandMeasurementTests` still match the longer line as a prefix and are left as they are.

Observed on the unchanged tree: all 22 tests above fail, and the other 350 tooling tests pass. Each new test fails first on its `TRIVIA-FREE: … accepted gaps` assertion. Before writing the tests, I ran every fixture through the current command and checked that it produces exactly the gap class the test names:
- the 150/151 rows give a B line of exactly 150/151 characters;
- both written lines of every wrap fixture stay at 122 characters or less, so A's lines always fit;
- `MixedSource` gives 2 × `blank-missing in ClassDeclaration` and 1 × `blank-missing in Block`;
- `IndentNextToShortWrapSource` gives `indent in ObjectInitializerExpression` ×2, `indent in ObjectCreationExpression` ×1, and `break-missing in ArrayInitializerExpression` ×1.

## Not covered, and why

- **The condition "A's line holding the gap's construct fits the limit", rejected side.** I found no input where A's line at a `break-missing` gap is longer than 150 while B's line is not. Shapes I tried:
  - a long first argument line followed by a wrapped short one, plain and with a one-line collection initializer before the wrap: the formatter joined the wrap in A, so the file passed;
  - continuation alignment under the first argument: B's joined line is always at least as long as either A line.

  Every wrap fixture keeps A's lines at 122 characters or less, so an implementation that ignores A passes these tests. An implementation that checks A's lines is not contradicted either.
- **`blank-missing in ArrayInitializerExpression`.** It cannot be produced today. The trivia-free form puts array-initializer elements on one line (`new[] {1, 2 }`, and also with lambda or object-initializer elements), so an authored blank line there shows up as `break-missing`, which the line-limit rule decides.
- **The qualifier "between two" at `{`, `}`, and the first or last arm.** For a block, a switch expression, or a collection initializer, the formatter removes a blank line behind `{` (checked: the switch-expression and collection-initializer files passed), and the specs say it also removes one before a closing token. So no differing gap exists there. The qualifier is covered at `[` of a collection expression, where the blank line is kept.
- **A blank line between two statements of a switch section** (owner `SwitchSection`). The issue names only "statements of a block". My fixture could not be measured: the formatter adds braces to the case section, so the output does not parse to the same tokens. Left out rather than pinned either way.
- **`blank-extra` and `break-extra`.** They are never accepted. No test was written for them, because the issue's conditions name only the two `-missing` kinds and the kind test covers a non-accepted kind (`indent`).
- **The limit from `formatting.maximumLineLength` in `reihitsu.json`.** The setting does not exist (no match in `src/`, and the root `reihitsu.json` has only `design.maximumTypeLines`), so 150 is the only limit to test.
- **`(no file measured)` with the new suffix.** No existing test asserts that line, and the change does not touch the rate. Left out.
- **Failure classes.** The rest of the catalog cannot reach this change: FC-004 to FC-014, FC-018 to FC-030, and FC-038 to FC-046 cover formatter phases, code fixes, rewrites, and the precheck, while this change only reclassifies gaps that the tooling already measured. FC-017 is covered by the exact-line assertions and by testing both line endings. The *Matrices for every change* apply to code fixes, formatter phases, and analyzer rules only.

## Commands

```shell
scripts/test.sh --project tooling --filter "FullyQualifiedName~Reihitsu.Tooling.Test.Unit.TriviaFreeCommandAcceptedGapTests"
scripts/test.sh --project tooling --filter "FullyQualifiedName~Reihitsu.Tooling.Test.Unit.TriviaFreeCommand"
```

## Follow-up candidates

- Formatter: an array initializer formatted from trivia-free input gets uneven spacing inside its braces, `new[] {1, 2 }` and `new int[] {new Item00(), new Item01() }` (no space after `{`, one space before `}`). Seen in the report's "formatted from it" example for `int[]c=new[]{1,2};`. Not checked against a spec.
- Formatter: in an array initializer whose elements hold object initializers, the trivia-free form joins the second element onto the first element's closing-brace line (`}, new Item`) and indents its initializer from there. Today that is a `break-missing` gap within the limit, which this run's rule accepts. Not checked against a spec.
