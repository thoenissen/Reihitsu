Role: test implementer
Commit: a8eb06c
Verdict: tests written

One test for the `E` example of SHARED-REGGROUP-008 (decision 11, maintainer answer 6). The production change is already in the tree, so the test is green from the start. No existing test changed.

## Tests
| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `RH7302RegionsShouldStartWithAUpperCaseLetterPrescribedNameTests.ExcludedRegionNamedAfterABaseTypeOfAnExcludedBaseListIsReported` | SHARED-REGGROUP-008 | `Verify(source)` | green |

Sensitivity check: with only the `#if FEATURE` and `#endif` around `: myBase` removed from the input, the test fails with "expected 1 actual 0" diagnostics. The excluded base list is therefore what decides the result. The input was restored afterwards.

## Not covered, and why

- `D` of the same example: pinned by `RegionInAnExcludedTypeBelongsToTheCompiledTypeAroundIt`.
- RH7306 and RH7307 with an excluded base list: no test; 08-spec-author.md reports a manual run of both, LF and CRLF, for this example. The work was limited to the RH7302 example.
- CRLF: not tested here; no layout is involved, and 08-spec-author.md reports the same example under LF and CRLF.

## Commands

```shell
scripts/test.sh --project analyzer --filter "FullyQualifiedName~RH7302RegionsShouldStartWithAUpperCaseLetterPrescribedNameTests"
scripts/test.sh --project architecture
```

Results: 45 of 45 pass; architecture 367 of 367 pass. `scripts/format.sh` changed nothing in the test file.

## Follow-up candidates

_None._
