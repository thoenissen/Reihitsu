Role: test implementer
Commit: 0f23b271
Verdict: tests written

## Tests

Four methods over the RH2010 limit are split by behavior. Every data row, with its expected value and display name, is unchanged (the sorted removed and added `[DataRow]` lines of the diff are identical), and each new method carries the requirement tag of the method it comes from. The helper is unchanged per method, apart from the Core class: Sonar S4144 (an error in this build) refuses two methods with the same two-statement body, so the two assertions (LF, CRLF) moved into the private helper `AssertIsUnsafe`, which `SkippedTextWithoutADirectiveIsUnsafe` uses too.

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `HeaderBlockBlankLineTestsBase.TextSkippedBehindAnEmptyPartOfADeclarationSilencesTheRule` (18 rows, now 9) | SHARED-HEADER-006 | `VerifyNotReported` | passes |
| `HeaderBlockBlankLineTestsBase.SkippedDeclarationWithABlankLineCommentOrDirectiveInTheGapSilencesTheRule` (new, 9) | SHARED-HEADER-006 | `VerifyNotReported` | passes |
| `HeaderElementBlankLineTestsBase.SkippedTextWithoutASyntaxErrorSilencesTheRule` (14 rows, now 3) | SHARED-HEADER-006 | `VerifyNotReported` | passes |
| `HeaderElementBlankLineTestsBase.SkippedTextWithABlankLineOrACommentInTheGapSilencesTheRule` (new, 6) | SHARED-HEADER-006 | `VerifyNotReported` | passes |
| `HeaderElementBlankLineTestsBase.SkippedTextWithAnotherDirectiveInTheGapSilencesTheRule` (new, 5) | SHARED-HEADER-006 | `VerifyNotReported` | passes |
| `UsingDirectiveOrderingSafetySkippedTextTests.SkippedTextInFrontOfTheFirstDirectiveIsUnsafeWhateverStandsAboveIt` (8 of the 12 rows of `SkippedTextInFrontOfTheFirstDirectiveIsUnsafe`) | SHARED-USING-009 | `AssertIsUnsafe` | passes |
| `UsingDirectiveOrderingSafetySkippedTextTests.SkippedTextInFrontOfTheFirstDirectiveIsUnsafeWhateverStandsBehindIt` (the other 4) | SHARED-USING-009 | `AssertIsUnsafe` | passes |
| `UnsupportedSkippedTextTests.EveryTokenOutsideATypeBodyCanOwnTheText` (6 of the 11 rows of `EveryTokenCanOwnTheText`) | FMT-UNSUP-027 | `AssertUnsupportedFor` | passes |
| `UnsupportedSkippedTextTests.EveryTokenInsideATypeBodyCanOwnTheText` (the other 5) | FMT-UNSUP-027 | `AssertUnsupportedFor` | passes |

Executed cases, before and after:

| Classes | Before | After |
|---|---|---|
| Every test selected by RH5050 to RH5053 (the classes derived from the two base classes) | 1018 | 1018 |
| `UsingDirectiveOrderingSafetySkippedTextTests` | 27 | 27 |
| `UnsupportedSkippedTextTests` | 42 | 42 |

## Not covered, and why

No new case: only the form of the tests changes. No suppression and no `.editorconfig` change.

## Commands

- `scripts/test.sh --project analyzer --filter "FullyQualifiedName~RH5050|FullyQualifiedName~RH5051|FullyQualifiedName~RH5052|FullyQualifiedName~RH5053"`
- `scripts/test.sh --project core --filter "FullyQualifiedName~UsingDirectiveOrderingSafetySkippedTextTests"`
- `scripts/test.sh --project formatter --filter "FullyQualifiedName~UnsupportedSkippedTextTests"`
- `scripts/test.sh --project selfhosting --filter "Name~RH2010|Name~RH2008|Name~RH2111"`: Passed: 27 of 27
- `scripts/test.sh --project architecture`: Passed: 375 of 375

## Follow-up candidates

_None._
