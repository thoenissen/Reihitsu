Role: auditor
Commit: 0793fd7c583fe0f46fc8bc68dba76fa6f9a070d1
Verdict: findings

## Scope

Full audit of head `0793fd7` against base `1ef8528` (`origin/main`, merged; the merge base is `1ef8528`). The tree was clean, and the diff is what the handovers describe. `scripts/lane-check.sh behavior-change`: `LANE CHECK: confirmed`.

The prompt carried no intended fix, suspected cause, or hoped-for verdict. The background messages of the coordinator session that were copied into it were not used; the maintainer's answers are taken from `00-lead.md` and the change doc.

Executed, with fixtures outside the repository:

- **Whole-document fuzz.** 54,667 formatted variants of the raw strings in `tests/` and of `src/`, with comments, documentation, and disabled blocks inserted. Compared: the output with and without whitespace at the line ends, with and without foreign line breaks, under LF and CRLF, at width 60 and 150, and a second pass. One class failed that this change causes: #1. The rest is input the formatter skips by design (FMT-PIPE-006, FMT-PIPE-033), an artifact of the generator, or a defect that `main` has too (*Follow-up candidates*).
- **Node-level fuzz.** 36,377 runs of `FormatNodeInDocumentAsync` and `FormatNodeInDocumentWithContextAsync` on random targets: 0 failures. Checked: text outside the target unchanged, comments inside the target clean, disabled text as written, the same output as the clean variant.
- **Every code fix.** `scripts/apply-fix.sh` for all 202 rules with a fix that have fixtures, 12 fixtures each at most, with and without whitespace at the line ends of comments, under both line endings: 3,474 compared outcomes. For 1,254 pairs a fix was applied in both, and the results are equal apart from whitespace at line ends. Six outcomes differ, all RH8301, which reports the whitespace itself (RH8301 spec). No line-ending drift, no analyzer failure. One RH5308 fixture makes no progress with and without the whitespace, on `main` as well; the deferred register holds it (`rh5302-rh5308-operator-behind-multiline-comment-tail.md`).
- **U+FEFF, U+001A, and U+00A0** at 11 positions of 8 documentation elements, on head and on `main`.
- `scripts/format.sh src tests scripts --check`: 0 of 2,611 files need formatting.

## Findings

| # | Severity | Location | Failure class | Repeats | Scope relation | What goes wrong | Suggested change |
|---|---|---|---|---|---|---|---|
| 1 | medium | `src/Reihitsu.Formatter/Pipeline/DocumentationComments/Utilities/DocCommentElementNormalizer.cs` (`BuildReplacement`, `GetElementContentLines`) with `DocumentationCommentUtilities.GetContentSpan` / `GetSpanWithoutWhiteSpace` (`src/Reihitsu.Core/DocumentationCommentUtilities.cs`) | FC-001, FC-015 | – | PR-introduced | One decision uses two definitions of whitespace. `GetContentSpan` trims with `char.IsWhiteSpace`, so a `U+FEFF` or `U+001A` behind a start tag counts as content beside the tag. The new `TrimLineEnds` follows FMT-CLEAN-012 and removes the character, so its line is dropped as empty. The element is then collapsed although nothing visible stands beside its start tag. Example and members below. | Decide what is content with the whitespace of FMT-CLEAN-012, for example in `GetSpanWithoutWhiteSpace`, which RH8305 and RH8307 share. Add a row with `U+FEFF` behind a start tag to a rebuild test. |

**#1, example.** `<U+FEFF>` marks the character:

```csharp
class C
{
    /// <code><U+FEFF>
    /// The join.
    /// </code>
    int _a;
}
```

Head writes `/// <code>The join.</code>`. Without the invisible character, the element stays on its three lines (FMT-DOC-010). `main` kept the block and gave the character a line of its own. The RH8307 fix reports the element and collapses it in the same way. The output is stable, and no visible text is lost. The change's own tests name `U+FEFF` and `U+001A` as whitespace at a comment line's end (FMT-CLEAN-012, FMT-DOC-011), but never put one behind a start tag. No spec sentence defines "content" for FMT-DOC-009 and FMT-DOC-010 with these characters, which is why this is medium and not a broken requirement.

**#1, members.**

- Failing: `U+FEFF` and `U+001A` as the only text behind the start tag, for `code`, `example`, `para`, `param`, `remarks`, `returns`, and `typeparam`, with one content line below (collapsed onto the start tag's line) or none (`<para></para>` on one line instead of two).
- Holding: `summary`; two or more content lines below; `U+00A0` and every other whitespace character; the character at the end of a content line, on a line of its own, behind the end tag, and in front of the end tag.

## Guard scope

| Decision | Inspected span | Counterpart predicate | Agreement | Verdict |
|---|---|---|---|---|
| Whitespace at a comment line's end | every line of the trivia's full text, `SyntaxFacts.IsWhitespace` (`TrimLineEnds`) | `CleanWhitespaceBeforeEndOfLine` (whitespace trivia the lexer makes) | same characters | ok |
| Content beside a documentation tag | `GetContentSpan`, `char.IsWhiteSpace` | `TrimLineEnds` in the same method | differ for `U+FEFF` and `U+001A` | #1 |
| Disabled text is kept (`KeepsDisabledText`) | all disabled text of the root | line-ending phase, cleanup phase, detection, RH5604: the same helper | same root; no phase in between changes disabled text | ok |
| Disabled text in node-level runs (`NormalizesDisabledText`) | the three node-level contexts | `FormattingContext` default for whole documents, `PipelineTraceCommand` included | agree | ok |
| Which line breaks count (`DetectEndOfLine`) | trivia, tokens, and text that `NormalizeLineEndings` and the line-ending phase can rewrite | `LineEndingNormalizationPhase` | agree in a whole document | ok |
| Trailing comment behind a target | ordinary comments in the trailing trivia, only when the line or the document ends there | `CleanupPhase` inside the target | agree; code behind the comment keeps it as written (decision row 12) | ok |
| Comment compared by SHARED-FIX-017 | comment text without whitespace at its line ends | `TrimLineEnds` | same helper; whitespace behind `*/` stays outside, as the spec states | ok |
| RH8402 header match | file text and configured text, each trimmed after the placeholders are filled in | the fix writes the trimmed text | agree, also for `\r\n`, a lone `\r`, and a header that ends the file | ok |

## Policy ownership

| Policy | Owners found by rg | Verdict |
|---|---|---|
| Text of a comment without whitespace at its line ends | `LineEndingUtilities.TrimLineEnds`; consumers: `CleanupPhase`, `DocCommentElementNormalizer`, `TargetWriteBackUtilities`, `CopyrightHeaderTemplateResolver`, `ReportedCommentLineUtilities`, RH8402 | one owner |
| Line breaks written in text | `LineEndingUtilities.WriteLineBreaks`; consumers: line-ending phase, `TargetWriteBackUtilities` | one owner |
| Openings that keep disabled text | `LineEndingUtilities._multiLineStringOpenings`; the copy in the test helper `ObservedPipeline` is an independent oracle | one owner in production |
| File's line ending | `LineEndingUtilities.DetectEndOfLine`, every consumer included; RH5604 counts through `GetLineBreaksInText` | one owner |
| Bare `///` | `NormalizeDocumentationLinePrefixes` for the documentation-comment phase; `CleanupPhase` for comments that phase leaves as written | justified by FMT-DOC-003, FMT-DOC-013 |

## Assertion adequacy

| Test | Invariant | Falsifying observation | Helper | Verdict |
|---|---|---|---|---|
| `CommentLineEndWhitespaceTests` (14 methods) | no comment line ends in whitespace; inner whitespace and `*/` stay | any kept or lost character, LF and CRLF, second pass, or a phase in front of cleanup that trims | `AssertRuleResult`, `ObservedPipeline` | ok, apart from the row #1 lacks |
| `DisabledTextLineEndTests` | FMT-CLEAN-013 and both sides of FMT-PIPE-043 | any change where an opening stands in disabled text, none where it stands elsewhere | `AssertRuleResult` | ok |
| `ReihitsuFormatterCommentLineEndingTests` | FMT-EOL-005, FMT-EOL-006, FMT-PIPE-007 | one wrong line-break character | exact, escaped comparison, two passes, two entry points | ok |
| `ReihitsuFormatterNodeCommentLineEndTests`, `ReihitsuFormatterNodeTrailingLineEndTests` | only the target and its last line change | a changed character outside the target | exact text, two passes | ok |
| `CommentLineEndCostTests` | linear cost | ratio above 7, or a wrong line | ratio of fastest runs, output compared | ok |
| `PhaseLineEndingOwnershipTests`, `LineEndingNormalizationPhaseTests`, `ReihitsuFormatterLineEndingIndependenceTests` | no foreign line break after the preparation phase | one finding of the observer | observer extended to comments and disabled text | ok; stronger than before |
| `RH5404…CommentLineEndTests`, RH5205, RH5403, RH5405, RH8305 | what a fix cleans, keeps, and withholds | changed text, or a fix that is offered or withheld wrongly | `VerifyCodeFixWithEndOfLine`, `VerifyExactCodeFix`, `VerifyNoCodeFixIsOffered`; Fix All scenario present | ok |
| `RH5604…AnalyzerTests` | the count includes comments and kept text is excluded | a diagnostic too many or too few | verifier with spans; `SkipSuppressionCheck` is explained | ok |
| `RH8402…AnalyzerTests` | whitespace at line ends is not compared, inner whitespace is | a diagnostic on either side | configuration with and without the space | ok |
| Changed expectations in existing tests | the decided output | – | – | each follows decisions 1 to 8 of the change doc or rows 9 to 11 of `00-lead.md`; nothing undecided |

The test edits in `CleanupPhaseTests` and its siblings only pass the new context argument.

## Failure classes dismissed

- Traced or constructed and holding: FC-002, FC-003, FC-004, FC-005, FC-019, FC-020, FC-021 (comments and directives at every gap, fuzz); FC-006, FC-022 (literals keep their text; FMT-PIPE-043 refuses instead of parsing disabled text); FC-007, FC-008, FC-009, FC-010, FC-011, FC-012, FC-030 (fix sweep and second passes); FC-013, FC-014 (RH5602 and RH5604 report less than the formatter changes, allowed by P11; RH8402 and the formatter no longer undo each other); FC-016 (six sibling consumers checked); FC-028 (node-level fuzz); FC-044 (the refusal is a text search, no model of another build); FC-046 (one pass per tree, one pass per text).
- FC-017, FC-031 to FC-035: see *Assertion adequacy*; changed summaries describe the new code; the expected values follow from the specs.
- FC-018, FC-023, FC-024, FC-025, FC-026, FC-027, FC-029, FC-036, FC-045: the change reads trivia text only, no names, types, member kinds, or key/value layout.
- FC-038, FC-039, FC-041, FC-042, FC-043: no unsupported shape is declared or changed. FC-040 is retired.
- FC-037: the diff is not claimed to be text only.

## Architecture findings

_None._ #1 is a local mismatch between two helpers of `Reihitsu.Core`, not two components that own a decision.

## Hints

- `documentation/rules/RH5604.md` says that every line that ends differently is reported. Line breaks inside `/* */` comments and disabled text count now but are still not reported, so a file can show diagnostics on its code lines because of a comment. The sentence was imprecise before this change.
- `KeptDocumentationComments.ChangeText` and the new `TriviaListUtilities.ChangeText` are near-duplicates.
- One summary line in `CleanupPhaseWholeFileTests` is much longer than its neighbors after the edit.

## Follow-up candidates

All exist on `main` with the same result, none damages user code, and none has a corpus file (`no corpus hit`), so they are candidates for the deferred register at most:

- **Second pass changes the output.** The closing brace of a namespace behind `using …; // keep` gets a space in pass 1 and loses it in pass 2 (mangled from `UsingDirectiveOrderingRewriterTests.cs:196`).
- **Second pass changes the output.** The blank line above `#endregion` behind a `/** */` comment is inserted only in pass 2 (mangled from `RH3201DirectiveBehindCommentTests.cs:184`).
- **The CLI reports an error and leaves the file unchanged.** `RawStringLineShifts.ReplaceIndentation` throws `ArgumentOutOfRangeException` for a `///` comment behind a lambda's `{` with further `///` lines below it, in a hole of an interpolated string nested in a raw string (mangled from `HoleAnchorOnUnmovedLineAlignmentTests.cs:819`).
