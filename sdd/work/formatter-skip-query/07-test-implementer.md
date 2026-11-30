Role: test implementer
Commit: (this commit; see `git log -1 -- sdd/work/formatter-skip-query/07-test-implementer.md`)
Verdict: #1816: tests written (decision 10 carried out); #1723: no change

The prompt carried no intended fix, suspected cause, or hoped-for verdict beyond decision 10 in `00-lead.md`; nothing was ignored.

## thoenissen/Reihitsu#1816

### Tests

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `Reihitsu.ArchitectureTests.Formatter.PublicApiSurfaceTests.OnlyReihitsuFormatterItsResultTypesAndItsRefusalExceptionShouldBePublicInFormatterAssembly` (changed) | none (no requirement behind the guard; decision 10) | ArchUnitNET `HaveNameMatching` | passes |

The change: the anchored allow-list regex is now `^(ReihitsuFormatter|FormattingResult`1|UnsupportedSyntax|DocumentSkipReason|SyntaxNotSupportedException)$`, and the summary names "the reason the whole-document entry points leave a document unchanged". The regex stays anchored and names exactly one more type, so any other new public type still fails it. The test name is kept: the enum is the result type of the `GetDocumentSkipReason` query, and renaming would churn without changing what is guarded. On the implementer's head before this edit the test failed on `DocumentSkipReason` alone (`06-implementer.md`), which is the closed side; after it, the test passes.

## thoenissen/Reihitsu#1723

_No change._ `GetSyntaxErrors` adds a public member, not a public type.

## Not covered, and why

No new test: decision 10 changes one guard's allow-list. No requirement or visible output is involved.

## Commands

`scripts/test.sh --configuration Debug --project architecture`: `Passed! - Failed: 0, Passed: 281`.
`scripts/format.sh tests/Reihitsu.ArchitectureTests/Formatter/PublicApiSurfaceTests.cs`: `Formatted 0 of 1 file(s).`

## Follow-up candidates

_None._
