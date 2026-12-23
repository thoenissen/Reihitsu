Role: test implementer
Commit: 0a2d678b (production code unchanged); the split is in the commit that adds this file
Verdict: tests written

Repair round 1, decision 15: `PartialMemberDocumentationTests` is split by subject. No test, row, expected value, or requirement tag is added, lost, or changed.

## Tests
All files are in `tests/Reihitsu.Analyzer.Test/Documentation/`.

| Class | Content | Rows | Lines in the file |
|---|---|---|---|
| `PartialMemberDocumentationTests` | the rules about elements and summaries, 36 methods | 153 | 2673 |
| `PartialMemberInheritdocTests` (new) | the RH8203 tests, 13 methods | 82 | 854 |
| `PartialMemberDocumentationTestsBase` (new, abstract) | what both classes use: `VerifyRule`, `PrepareSource`, `CreateTest`, `Separators`, `SeparatorDocumentation`, `SeparatorPlaceholder` | none | 149 |

The RH8203 row of `VerifyCompleteCommentOnBothPartsSatisfiesEveryRule` stays in the first class with the other rows of that method.

Proof that nothing is lost:

- The text between `#region Tests` and `#endregion // Tests` of the two classes, joined in order, equals that of the old class character for character.
- 235 rows before, 235 after. The sorted lists of `dotnet test --list-tests`, which name each test with its arguments, are identical before and after.
- 49 test methods, 116 `[Requirement]`, 103 `[DataRow]`, and 9 `[DynamicData]` lines before and after, with the same text.

Only the visibility of the shared members (`protected` instead of `private`) and their indentation differ, and the documentation comments of the classes.

## Not covered, and why
_N/A: no behavior changes._

## Commands
```shell
scripts/build.sh
scripts/test.sh --project analyzer --filter "FullyQualifiedName~PartialMemberDocumentationTests|FullyQualifiedName~PartialMemberInheritdocTests"
scripts/test.sh --project architecture
```

`scripts/build.sh` (Release): succeeds, 0 warnings, 0 errors; RH2111 is gone. Moved classes: 235 passed, 0 failed. Architecture: 367 passed, 0 failed.

The filter `PartialMemberDocumentationTests` of earlier handovers no longer reaches the RH8203 tests; add `PartialMemberInheritdocTests`.

## Follow-up candidates
_None._
