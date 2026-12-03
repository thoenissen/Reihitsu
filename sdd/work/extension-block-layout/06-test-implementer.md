Role: test implementer
Commit: 6dfd05f
Verdict: tests written

Follow-up round for the lead's decision 9 in `00-lead.md`: one test for the new not-reported example of RH5404-004 (commit 5c4b468). The prompt carried no intended fix, suspected cause, or hoped-for verdict. The expected value comes from the spec example, and the test passes on this head, as it should for behavior the spec states as it stands.

## Tests
| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `RH5404ElementMustNotBeOnSingleLineAnalyzerTests.VerifySingleLineExtensionBlockFollowedByASemicolonIsNotReported` | RH5404-004 | `Verify(source)` | passes |

File: `tests/Reihitsu.Analyzer.Test/Formatting/RH5404ElementMustNotBeOnSingleLineAnalyzerTests.cs`. The fixture is the spec example verbatim (`static class X { extension(int value) { public int Doubled => value * 2; }; }`).

## Scenarios (bug fix)
_Not a bug fix._

## Not covered, and why
- The reported side of the new example pair (`static class Y`, no semicolon) is not added. Coverage-first: the same shape is already pinned by `VerifySingleLineExtensionBlockIsFlaggedAndFixed` (LF and CRLF) and the RH5404-001 example test, both on the same `OnDeclaration` path.
- Coverage-first check for the not-reported side: `rg "extension\(.*\};" tests` found only `tests/Reihitsu.Formatter.Test/Regression/LineBreaks/ExtensionBlockLayoutTests.cs:467`, a formatter regression test, which does not run the analyzer. No analyzer test pinned it before.
- No CRLF variant: the test asserts that there is no diagnostic, and the analyzer's guard is on the `SemicolonToken`, not on line endings. No code fix is involved.

## Commands
```shell
scripts/test.sh --project analyzer --filter "FullyQualifiedName~Reihitsu.Analyzer.Test.Formatting.RH5404ElementMustNotBeOnSingleLineAnalyzerTests.VerifySingleLineExtensionBlockFollowedByASemicolonIsNotReported"
scripts/test.sh --project architecture
```
Results on this head: 1 passed, and 282 passed for architecture.

## Follow-up candidates
_None._
