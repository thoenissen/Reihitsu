Role: test implementer
Commit: b92c0d3cde24e3539938824547f6b7ec9d54f0bf
Verdict: tests written

My session carried background lines ("declare the shape unsupported in this work", "as recommended"). I did not use them.

## Tests

F = `Reihitsu.Formatter.Test/Unit/ReihitsuFormatterFieldSplitTests.cs` (entry point `FormatNodeInDocumentWithContextAsync`; `AssertSplitsTarget` runs LF, CRLF, and a second pass). A = `Reihitsu.Analyzer.Test/Formatting/RH7101DoNotCombineFieldsCommentAndDirectiveTests.cs` (the fix; LF and CRLF). "Expected now" is the result on HEAD, whose production code is that of e1d71dc. Every expected output is the output of e1d71dc~1.

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| F `SplitFieldBehindACommentAndARemovedSemicolonKeepsItsPlace` (first spec example) | FMT-PIPE-029, FMT-PIPE-017 | `AssertSplitsTarget` | fails |
| F `SplitFieldBehindARemovedSemicolonStartsTheNextLine` (second spec example) | FMT-PIPE-029 | `AssertSplitsTarget` | passes |
| F `ValueOfASplitFieldThatKeepsItsPlaceStaysAligned` | FMT-PIPE-029, FMT-PIPE-017 | `AssertSplitsTarget` | fails |
| F `MemberBehindASplitFieldThatKeepsItsPlaceStartsTheNextLine` | FMT-PIPE-029, FMT-PIPE-017 | `AssertSplitsTarget` | fails |
| F `SplitFieldOnOneLineBehindACommentAndARemovedSemicolonKeepsItsPlace` | FMT-PIPE-029 | `AssertSplitsTarget` | passes |
| F `SplitFieldBehindASemicolonRemovedWithItsLineBreakStartsTheNextLine` (boundary: no line break is left in the gap) | FMT-PIPE-029 | `AssertSplitsTarget` | passes |
| F `SplitFieldKeepsItsPlaceInEveryGapWithALineBreakInFrontOfTheRemovedSemicolon`, 8 rows | FMT-PIPE-029, FMT-PIPE-017 | `AssertSplitsTarget` | all 8 fail |
| A `SpecExampleFieldBehindACommentAndARemovedSemicolonKeepsItsPlace`, 2 rows | FMT-PIPE-029, FMT-PIPE-017 | `VerifyCodeFixWithEndOfLine` | both fail |
| A `SpecExampleFieldBehindARemovedSemicolonStartsTheNextLine`, 2 rows | FMT-PIPE-029 | `VerifyCodeFixWithEndOfLine` | both pass |
| A `ValueOfAFieldThatKeepsItsPlaceStaysAligned`, 2 rows | FMT-PIPE-029, FMT-PIPE-017 | `VerifyCodeFixWithEndOfLine` | both fail |
| A `FieldKeepsItsPlaceInEveryGapWithALineBreakInFrontOfTheRemovedSemicolon`, 8 rows | FMT-PIPE-029, FMT-PIPE-017 | `VerifyCodeFixWithEndOfLine` | all 8 fail |
| A `FixAllKeepsThePlaceOfEveryFieldBehindARemovedSemicolon`, 2 rows | FMT-PIPE-029, FMT-PIPE-017 | `VerifyFixAllInOneIterationWithEndOfLine` | both fail |

The 8 rows, the same in both files: `/* c */` in front of the `;` on its line; `/* c */` behind the brace; a comment over several lines behind the brace; `//` on its own line; `#pragma` in front of the `;`; an empty class; a struct; an enum.

## Results

| Code | Formatter class | Analyzer class |
|---|---|---|
| HEAD | 11 failed, 39 passed | 14 failed, 163 passed |
| e1d71dc~1, in a separate worktree with both test files copied in | 50 passed | 1 failed, 176 passed |

- The failures on HEAD are exactly the new cases marked above. In the failure messages I read (both files, attribute-list cases and Fix All), the only difference is that the second line of the attribute list stands two columns too far left. `scripts/apply-fix.sh RH7101` on HEAD and on e1d71dc~1 shows the same two columns for the value case.
- The one failure on e1d71dc~1 is not a new test: `FieldInFrontOfAMemberBehindADocumentationCommentThatSpansLinesIsReportedWithoutFix`, from 1933fec, asserts the refusal that e1d71dc adds.
- `scripts/test.sh --project architecture`: 368 passed.
- After the e1d71dc~1 run I replaced `Split('\n').Last()` by `Split('\n')[^1]` in the two row tests, which a Release build demands. The HEAD numbers are from after that edit. The worktree is removed.

## Not covered, and why

- The withheld fix when the target stands on one line behind `/* d */`, or when no line break is left in the gap: `scripts/apply-fix.sh` gives `no-fix-offered` on both commits. The condition is SHARED-FIX-017, which this repair does not change; `ACommentInFrontOfTheDeclarationOnItsLineWithholdsTheFix` pins it for a comment in front of the declaration on its line. Both inputs are tested at the entry point.
- A member behind the target that keeps its place: 07 found no such input, and I did not search for one.
- Interfaces, records, unions, and extension blocks in front of the target: 07 names class, struct, and enum. FMT-STRUCT-031 removes the `;` behind the others too; I did not run them.

## Commands

```shell
scripts/test.sh --project formatter --filter "FullyQualifiedName~ReihitsuFormatterFieldSplitTests"
scripts/test.sh --project analyzer --filter "FullyQualifiedName~RH7101DoNotCombineFieldsCommentAndDirectiveTests"
```

## Follow-up candidates

_None._
