Role: test implementer
Commit: d9b4462
Verdict: tests written

The two C# 10 outputs `29-spec-author.md` names. No existing test covered either: in `tests/`, an attributed local function in an interpolation stood only in `InterpolatedAttributeListLayoutTests` (whole-document formatter), and the RH5403 and RH5307 classes had it only outside an interpolation or not at all. Production code is untouched.

## Tests

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `RH5403…HeaderTests.VerifyFixJoinsAnOrderByClauseInTheHeaderWithAnAttributedLocalFunctionInAnInterpolationInCSharp10` | RH5403-003, SHARED-FIX-013, FMT-PIPE-035, FMT-BREAK-044, FMT-BREAK-073 | `Verify` with C# 10 | pass |
| `RH5403…HeaderTests.VerifyFixKeepsAnOrderByClauseInTheHeaderWithAnAttributedLocalFunctionInAnInterpolationInCSharp11` | RH5403-003, SHARED-FIX-013, FMT-PIPE-035, FMT-BREAK-073 | `Verify` with C# 11 | pass |
| `RH5403…HeaderTests.VerifyFixJoinsAnIndexListInTheHeaderWithAnAttributedLocalFunctionInAnInterpolationInCSharp10` | RH5403-003, SHARED-FIX-013, FMT-PIPE-035, FMT-BREAK-044, FMT-BREAK-014 | `Verify` with C# 10 | pass |
| `RH5307…AnalyzerTests.VerifyFixJoinsListWithAnAttributedLocalFunctionInAnInterpolationInCSharp10` | RH5307-004, FMT-BREAK-014, FMT-BREAK-044 | `Verify` with C# 10 | pass |

Each runs with LF and CRLF, 8 cases. The C# 11 test goes beyond the request: the FMT-PIPE-035 example states that side in the same sentence, and it is the other side of the version condition (FC-003).

Watched to fail, with `AttributeTargetFormattingRewriter.VisitInterpolation` changed and then restored (`git diff --exit-code -- src` is clean):

- always visiting the interpolation: the 6 C# 10 cases fail on the kept line break;
- never visiting it: the 2 C# 11 cases fail on the joined clause.

Changing `LineBreakListRewriter.VisitInterpolation` fails none of them. It decides only lists with several elements inside the interpolation, which the rows of `27-test-implementer.md` pin.

## Not covered, and why

- The C# 11 side of the two index lists: the version condition is the one the C# 11 `orderby` test pins, in the shared `SpansLinesAfterThisPass`, and `ElementWhoseInterpolationHoldsLineBreaksWrapsTheList` pins it for the formatter's lists.
- Lists with several elements inside the interpolation, through a fix: pinned for the formatter, as above.

## Commands

```shell
scripts/test.sh --configuration Debug --project analyzer --filter "FullyQualifiedName~RH5403StatementMustNotBeOnSingleLineHeaderTests|FullyQualifiedName~RH5307IndexerBracketedArgumentsShouldBeSingleLinedAnalyzerTests"
scripts/test.sh --configuration Debug --project architecture
```

Results: 166 passed; 331 passed. `scripts/format.sh` changed neither file; `scripts/build.sh` (Release): 0 warnings, 0 errors.

## Follow-up candidates

_None._
