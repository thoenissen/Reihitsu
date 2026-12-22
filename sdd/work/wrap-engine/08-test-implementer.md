Role: test implementer
Commit: the commit that adds this file (parent ae0d824)
Verdict: tests written

Follow-up for decisions 11 and 12. All tests of the filters below pass; no test fails, is skipped, or is weakened. No production code and no shared helper is changed. The prompt carried no intended fix or hoped-for verdict; the memory was not used.

## Tests

All in `tests/Reihitsu.Formatter.Test/Regression/LineBreaks`, through `AssertRuleResult` (exact text, second pass, and every phase alone, each under LF and CRLF).

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `PrimaryConstructorBaseListTests.ParameterListBreaksInFrontOfTwoBaseTypes` (11a) | FMT-BREAK-081, -086, -087 | `AssertRuleResult` | passes |
| `PrimaryConstructorBaseListTests.ArgumentsOfTheBaseTypeBreakWhenTheirOwnLineIsTooLong` (11a) | FMT-BREAK-081 | same | passes |
| `WrapByWidthConstructTests.ParameterListOfARecordBreaks` (11a) | FMT-BREAK-083 | same | passes |
| `WrapByWidthHeldBackTests.BaseListOfAUnionHoldsItsCaseTypesBack` (11a) | FMT-BREAK-086, -087 | same | passes |
| `PrimaryConstructorBaseListTests.BaseListBehindAParameterListOverSeveralLines`, row `Line break in a comment` (11b): the parameters stay on one line, the base list starts its own | FMT-BREAK-087 | same | passes |
| `WrapByWidthTests.SpecExampleTheOutermostBreakPointBreaksFirst` (11c): the amended example | FMT-BREAK-079, -082 | same, 80 | passes |
| `WrapByWidthTests.SpecExampleALineWaitsForEveryBreakInFrontThatCanMoveIt`, new: third example of FMT-BREAK-077 | FMT-BREAK-077 | same, 80 | passes |
| `WrapByWidthTests.LineBreaksWhenTheLineInFrontOfItBreaksNowhere`, new: both statements of the opposite case in `07-spec-author.md` | FMT-BREAK-077 | same, 80 | passes |
| `WrapByWidthTests.SecondPassLeavesALineBehindSeveralBreaksUnchanged`, new: the reduced generated statement | FMT-BREAK-077, FMT-PIPE-004 | same, 150 | passes |

- **11(a), the inputs changed, not the helper.** The four inputs now have `interface IFirst;` and a blank line in front of the declaration, in the input and in the expected text, so the document holds the line ending the formatter has to detect. `AtTopLevel` adds it, so the other rows of the two classes that use it get it too. The expected layouts are the ones handed over in `05-test-implementer.md`. `FormatterPass.FormatDocumentText` is unchanged, so it hides nothing it did not hide before.
- **The generated statement.** I reduced `var v3` of `06-implementer.md` automatically, keeping only steps after which the second pass at 150 still changed the output of the formatter without the full waiting, and then renamed its identifiers and checked it again. The expected text follows from FMT-BREAK-077, -079, and -088, not from the output.

## Can the tests for the waiting rule fail

Shown in a copy of the repository under `/tmp`, removed since. The copy's `WidthWrapper` had one variant at a time; all 162 tests of the `WrapByWidth` and `PrimaryConstructorBaseList` classes ran against each. The unchanged copy passes all of them.

| Variant of the formatter | What fails |
|---|---|
| A line waits only for the breaks of the same repetition | `SpecExampleALineWaitsForEveryBreakInFrontThatCanMoveIt`, `SecondPassLeavesALineBehindSeveralBreaksUnchanged`; nothing else |
| No line waits | the same two and `SpecExampleALineThatAnotherBreakMovesIntoTheMaximumStays` |
| A line waits also behind a line over the maximum that breaks nowhere | `LineBreaksWhenTheLineInFrontOfItBreaksNowhere`, at its first statement |
| A line waits also behind a line within the maximum | the same test, at its second statement |

- The original `var v3` and the reduced statement both change in the second pass under the first variant, and in the repository's formatter neither does. In the test, the first variant already fails at the exact text of the first pass (`.Trim()` broken).
- The last two variants also fail other tests. They are crude (they throw for a list outside a statement), so I read only the messages of the test named here: its line stays unbroken.

## Scenarios (bug fix)

_N/A._

## Not covered, and why

- A document without any line break that the wrap breaks: `FormatterPass` cannot show the fallback of FMT-PIPE-007 to `Environment.NewLine`, since it formats such a text from its laid-out form. `06-implementer.md` describes that fallback; no test of this run pins it for the wrap.

## Commands

Release build, run after the last change.

| Project | Filter | Result |
|---|---|---|
| formatter | that of `05-test-implementer.md` with `ContinuationJoin` and `BaseTypeList` | 616 of 616 pass (613 before, 3 new) |
| cost | that of `05-test-implementer.md` | 33 of 33 pass |
| CLI | that of `05-test-implementer.md` with `ProgramTests` | 220 of 220 pass |
| analyzer | that of `05-test-implementer.md` | 591 of 591 pass |
| playground | that of `05-test-implementer.md` | 11 of 11 pass |
| architecture | none | 331 of 331 pass |

## Follow-up candidates

_None._
