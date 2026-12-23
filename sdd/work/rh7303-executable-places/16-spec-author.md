Role: spec author
Commit: 531c630
Verdict: spec written

Carries out batch 3, A. `Status` of the change doc stays `Accepted`.

## Changed requirements

- SHARED-FIX-007 — *Removed directive line* — changed: where a directive of any kind ends the file after the removal, its line break goes too. The end of the file is now defined by its cause, the last line that holds more than whitespace. Two examples added, a directive in front of and behind the removed region; the sentence about `#endif` replaced.

Change doc `sdd/changes/2026-12/rh7303-regions-inside-elements.md`: *What* (SHARED-FIX-007), change 20 (input, before, after), *Decisions* (the later answer), *Alternatives considered*.

Checked and left unchanged, because they name no exception for a directive: RH7303-004, RH7310-004, and the rule pages. No other sentence of the spec diff or the change doc became stale through the merge of `main`: "The formatter's output does not change" still holds, since the end-of-file change of `main` belongs to its own change doc.

## Examples for the tests

SHARED-FIX-007, LF and CRLF. Each result ends with the last character shown, without a line break:

| Rule | Lines in front of the removed region at the end of the file | Result ends with |
|---|---|---|
| RH7310 | `}`, blank line, `#pragma warning restore CS1591 // end`, blank line | `// end` |
| RH7310 | `}`, `#if A`, `#endif`, blank line | `#endif` |
| RH7310 | `}`, `#if A`, `int x;`, `#endif`, no blank line | `#endif` |
| RH7310 | `#region Types` around a class, `#endregion // Types`, blank line | `// Types` |
| RH7310 | `#nullable enable`, blank line; the file holds no code | `enable` |
| RH7303 | top-level statements; the region holds the last one and, behind it, `#pragma warning restore CS0168` with a blank line in front of the `#endregion` | `CS0168` |

- At least one input with, and one without, a line break behind the `#endregion`.
- The other side: an empty region in front of `#pragma warning restore CS1591⏎` that ends the file. The line break stays. The same holds for the existing `CodeFixKeepsTheLineBreaksAtTheEdgesOfTheFileThatTheRemovalDoesNotLeave` (RH7303), which stays as it is.

Existing test that asserts the old output: `RH7310EmptyRegionsShouldBeRemovedAnalyzerTests.CodeFixKeepsTheLineBreakOfADirectiveThatEndsTheFile`, data row `Directive` (expects `"\n"` behind `#endif`); its name and summary state the old rule. The row `Comment` stays correct. No other test in the RH7303 and RH7310 classes has a directive that ends the file after the removal.

For the implementer: the summary of `RegionDirectiveBlankLineUtilities.RemoveDirectiveLines` states the old exception ("where only a directive keeps its own"), as its last condition does.

## Examples checked

- `scripts/apply-fix.sh` on the six inputs of the table, LF and CRLF, on the branch and on `origin/main`. Branch: the last directive keeps one line break, so the new output is not built yet; everything else matches. `main`: the RH7310 inputs with a blank line in front of the region keep two line breaks, as change 20 shows under *Before*; the RH7303 input gets no fix.
- The directive behind the region: matches on the branch, with and without a final line break.
- `scripts/compile-fixture.sh`: all RH7310 inputs and the results of the `#pragma` and `#endif` examples compile. The RH7303 input reports only CS8805, because the script compiles a library; its test needs `OutputKind.ConsoleApplication`.
- `scripts/apply-fix.sh --diagnostics-only RH5603` on those two results: no diagnostic.
- `scripts/test.sh --project architecture`: 367 passed, 0 failed.

## Output questions

_None._

## Internal choices

- **A line break behind a directive that follows the removed region stays.** SHARED-FIX-007 removes only what the removal leaves, and the branch and `main` treat such an end this way; for code it is pinned already. Alternative: remove every final line break of the file, which would edit a line the removal does not touch.

## Follow-up candidates

_None._
