Role: test implementer
Commit: 0bbd451
Verdict: tests written

Repair round 2, the test side of decision 27 (auditor 19, finding 5). I wrote all five tests that spec author 20 names, as the lead decided. My prompt named the change. It carried no suspected cause and no hoped-for verdict. I worked from `00-lead.md`, `19-auditor.md`, `20-spec-author.md`, and my earlier `15-test-implementer.md`.

Expected values come from the change doc, `sdd/changes/2026-12/layout-fix-headers-keep-their-code.md`:
- section 11, the RH5417 input and the sentence about the offered side;
- section 15, the two new multi-line inputs.

Production code is untouched. No production change is planned in this round, and every new test passes on HEAD.

## Tests

All five tests are in `tests/Reihitsu.Analyzer.Test/Formatting/RH5417FunctionAndAccessorBodyBracesMustNotShareLineSignatureTests.cs`. Each runs under LF and under CRLF.

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `VerifyNoFixIsOfferedForAMultiLinePropertyInitializerWithATabInFrontOfALine` (cell a: the `P` member of section 11) | RH5417-003, SHARED-FIX-013 | `VerifyNoCodeFixIsOffered` | passes |
| `VerifyNoFixIsOfferedForATabInFrontOfACommentLineAbovePropertyInitializer` (cell b: the `Q` member of section 11) | RH5417-003, SHARED-FIX-013 | `VerifyNoCodeFixIsOffered` | passes |
| `VerifyATabInFrontOfAOneLinePropertyInitializerOnItsOwnLineWithholdsNothing` (other side: `→=  5;` becomes `} =  5;`) | RH5417-003, SHARED-FIX-013 | `VerifyCodeFixWithEndOfLine` | passes |
| `VerifySpecificationExampleOfAMultiLinePropertyInitializerMovesAsOnePiece` (section 15, first new input: `{` at column 55 becomes column 12, and `1,  2` is kept) | RH5417-003 | `VerifyCodeFixWithEndOfLine` | passes |
| `VerifyAMultiLinePropertyInitializerThatCannotKeepItsLinesIsLaidOut` (section 15, the fallback input: `1,` and `2` each get a line of their own) | RH5417-003, FMT-PIPE-035 | `VerifyCodeFixWithEndOfLine` | passes |

Run results on 0bbd451 (Release):
- RH5417 `SignatureTests`: 32 passed, 0 failed.
- Architecture: 302 passed, 0 failed.

### Mutation check

The two withholding tests depend on the tab. I replaced the tab in each input with four spaces. All four cases then failed with "No code fix may be offered for the diagnostic". I reverted the change before committing.

The two multi-line tests pin different outputs: the kept `1,  2` and the laid-out `1,` / `2`. Each one therefore guards the other side of the FMT-PIPE-035 boundary.

## Scenarios (bug fix)

_N/A — behavior change._

## Not covered, and why

- **Existing tests whose expectation changes: none.** This agrees with the spec author. No existing RH5417 test holds a tab in front of an initializer.
- **The other SHARED-FIX-013 line classes in the initializer part** (a blank line holding a tab, a directive line). No new test, because the code adds no condition for them. The initializer part reaches `ConstructPartsCodeFixUtilities.HoldsTabInFrontOfALineOfAPart` through the same `GetParts` call as the signature and accessor parts (auditor 19). The shared helper owns those arms, and its other callers already cover them (see 15).
- **Indexer, event, and a property without an initializer.** These get no initializer part. A property without an initializer is pinned by the existing accessor tests, for example `VerifySingleLineBlockAccessorsAreFixedOntoSeparateLines`.

## Commands

```shell
scripts/test.sh --project analyzer --filter "FullyQualifiedName~Reihitsu.Analyzer.Test.Formatting.RH5417FunctionAndAccessorBodyBracesMustNotShareLineSignatureTests"
scripts/test.sh --project architecture
```

## Follow-up candidates

_None._
