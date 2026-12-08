Role: test implementer
Commit: 510f9f59
Verdict: tests written

My prompt named the worklist (decisions 15–17, the 09 examples, and the `"b"`-left-of-`"a"` case) and said FMT-PIPE-035 decides that column. It carried no suspected cause or hoped-for verdict. The expected values come from FMT-PIPE-035, RH5101-003, RH5404-003, RH5417-003, FMT-PIPE-007, and decisions 15–17 in `00-lead.md`. They are not taken from the code's output.

## Tests

The new tests run under LF and CRLF. The formatter tests also run a second pass and check that it changes nothing.

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `RH5101…Tests.FixMovesAnOperatorLineWithTheJoinedTokenItHangsFromAndKeepsItsOffset` (new; RH5101-003 example, operator line `+"x"`) | RH5101-003, FMT-PIPE-035 | VerifyCodeFixWithEndOfLine | passes |
| `RH5101…Tests.FixKeepsALineWrittenOneColumnRightOfTheJoinedTokenOneColumnRightOfIt` (new; RH5101-003 example, `"b"` one column right) | RH5101-003, FMT-PIPE-035 | VerifyCodeFixWithEndOfLine | passes |
| `RH5101…Tests.FixKeepsALineWrittenOneColumnLeftOfTheJoinedTokenOneColumnLeftOfIt` (new; worklist 3) | RH5101-003, FMT-PIPE-035 | VerifyCodeFixWithEndOfLine | **fails** (LF and CRLF): `"b"` lands in column 24, expected 26 |
| `RH5404…Tests.FixMovesAnOperatorLineWithTheJoinedTokenItHangsFromAndKeepsItsOffset` (new; RH5404-003 example `string _x⏎= "a"⏎+"b"`) | RH5404-003, FMT-PIPE-035 | VerifyCodeFixWithEndOfLine | passes |
| `ReihitsuFormatterLayoutOnlyModeTests.LambdaWrittenUnderAJoinedTokenMovesWithThatTokenTogetherWithItsBlock` (new file; FMT-PIPE-035 lambda example) | FMT-PIPE-035 | new `AssertFormatsArgumentListOfOuterAroundItsArguments` → `FormatNodeInDocumentAsync(document, target, parts, ct)` | passes |
| `ReihitsuFormatterLayoutOnlyModeTests.LineWrittenOneColumnLeftOfAJoinedTokenKeepsItsOffsetToThatToken` (new; worklist 3 at the entry point) | FMT-PIPE-035 | same | **fails**: `"b"` lands in column 24, expected 26 |

### Existing tests changed, and why

**Decision 15.** These tests switch from `VerifyCodeFixWithEndOfLine` to `VerifyEachCodeFixWithEndOfLine`. Their expected outputs stay the same:

- RH5303 `FixOfTheOuterObjectCreationKeepsANestedReportedObjectCreationInAnElement`
- RH5403 `FixOfTheOuterBlockKeepsANestedReportedBlock`
- RH5404 `VerifyNestedEmptyTypeFollowedByASemicolonConvergesToSemicolonDeclaration`
- RH5404 `VerifyFixKeepsTheSemicolonBehindANestedClassWithMembers`
- RH5404 `VerifyClassWhoseOpeningBraceSharesItsLineWithAnExtensionBlockIsFixed`
- RH5404 `VerifyNestedTypeAndItsContainerOnOneClosingLineAreBothReportedAndFixed`
- RH5404 `FixOfTheOuterTypeKeepsANestedReportedType`

**Decision 16.** These RH5404 tests had a document with no line break:

- `FixKeepsTheCodeOfMembersOnTheLineOfTheBraces`
- `FixKeepsAFieldWithSeveralDeclaratorsAsOneDeclaration`
- `FixKeepsTheCodeOfEnumMembers`
- `FixOfTheOuterTypeKeepsANestedReportedType`

Each input, `fixedByOuter` and fixed text now ends with a line break. The line ending FMT-PIPE-007 detects is then the variant's own, and the CRLF variant tests a CRLF document. The test bodies and outputs are otherwise unchanged. I chose this over dropping the CRLF row so that the CRLF variant stays meaningful.

**Decision 17.**

- RH5404 `VerifyIssueIsDetectedAndFixed` and `VerifyFixPlacesEveryMemberOnItsOwnLine` now expect `public void Foo() { }` and `public void Bar() { }` kept on one line (RH5404-003: a member keeps its code).
- RH5417 `VerifySingleLineBlockAccessorsAreFixedOntoSeparateLines` no longer expects a blank line between `var a = _x;` and `return a;` (RH5417-003: the blank lines between statements stay as written).
- The summaries say this.

## Results on the current tree (HEAD 510f9f59, production 60529760)

- `scripts/test.sh --configuration Debug --project analyzer` with the filter on RH5101, RH5303, RH5403, RH5404 and RH5417: 514 passed, 2 failed. The 2 failures are the LF and CRLF rows of `FixKeepsALineWrittenOneColumnLeftOfTheJoinedTokenOneColumnLeftOfIt`. All 20 results that 08 disputed now pass.
- `scripts/test.sh --configuration Debug --project formatter` with the filter on `ReihitsuFormatterLayoutOnlyModeTests`: 1 passed, 1 failed (`LineWrittenOneColumnLeftOfAJoinedTokenKeepsItsOffsetToThatToken`).
- `scripts/test.sh --configuration Debug --project architecture`: 282 passed.

Both failures show the difference that 08 *Scope* item 1 and decision 18 describe. The output puts `"b"` in column 24, which is the part's shift of +9. FMT-PIPE-035 requires column 26: `"b"` hangs from `"a"`, which the join moves +11.

## Scenarios (bug fix)

_N/A (behavior change)._

## Not covered, and why

- **The FMT-PIPE-035 lambda example through RH5101.** It is covered at the entry point instead. The RH5101 fix reaches that entry point through `ConstructPartsCodeFixUtilities.FormatAroundPartsAsync` → `ReihitsuFormatter.FormatNodeInDocumentAsync(document, target, parts, ct)` (08 *Notes*), the call the new formatter test makes.
- **The left-of-anchor case for the other rules that reach a join** (RH5102, RH5303–RH5305, RH5308, RH5403, RH5404, RH5417). The anchor decision for a later line is made in `KeptPartLayout`, and decision 18 moves it into the indentation phase. Either way it is one owner, reached through the same entry point for every rule. The formatter-level test pins it once.
- **The six FMT-PIPE-035 examples that existed before 09.** They are not written as entry-point tests in this pass, because the worklist names only 09's examples. 06 covers each one through a fix test.

## Commands

```shell
scripts/test.sh --configuration Debug --project analyzer --filter "FullyQualifiedName~RH5404|FullyQualifiedName~RH5303|FullyQualifiedName~RH5403|FullyQualifiedName~RH5417|FullyQualifiedName~RH5101"
scripts/test.sh --configuration Debug --project formatter --filter "FullyQualifiedName~Reihitsu.Formatter.Test.Unit.ReihitsuFormatterLayoutOnlyModeTests"
scripts/test.sh --configuration Debug --project architecture
```

## Follow-up candidates

_None._
