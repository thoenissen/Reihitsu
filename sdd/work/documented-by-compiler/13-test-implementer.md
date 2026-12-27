Role: test implementer
Commit: 75ff010dca4db1151fd2f3561087763cc86a9bc2, with the uncommitted merge of 46e2083
Verdict: tests written

Nothing was built, run, or formatted: the tree does not compile until the code conflicts are resolved. The prompt carried no suspected cause or hoped-for verdict.

## Tests

`RH8305SummaryElementMustSpanAtLeastThreeLinesAnalyzerTests` is the only test file both sides changed. All tests of `main` stay in it. The run's changes to it:

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `VerifySummaryInMalformedCommentIsReported` (run, kept; now after `main`'s tests) | RH8305-001, SHARED-DOC-025 | `Verify` | not run |
| `VerifySpecificationExampleElementsThatAreNoSummaryAreNotReported` (`main`, source unchanged) | RH8305-002, SHARED-DOC-023, SHARED-DOC-024 (tag added) | `Verify` | not run |
| `VerifyOtherSummariesDoNotProduceDiagnostics` (back to `main`'s version) | RH8305-002 | `Verify` | not run |

The run had added `<x:summary xmlns:x="urn:x">` and `<summary xmlns="urn:x">` on one line, and a SHARED-DOC-023 tag, to `VerifyOtherSummariesDoNotProduceDiagnostics`. `main`'s specification example pins the same two shapes with the same result, and `<Summary>` too, so the additions are dropped and the tag moved there with its new number.

### Renumbered tags

In the 22 test files that carry the run's tags, SHARED-DOC-023 to -027 became SHARED-DOC-024 to -028. The count per requirement is unchanged: 20, 15, 17, 8, 10. No comment in `tests/` named one of the numbers. The 28 SHARED-DOC-023 tags in `tests/` are exactly those of `main`.

### Helpers

No test calls `GetName`, `GetDocumentationTagName`, or `IsInDefaultNamespace` of `XmlDocumentationElementOrderingUtilities`, the run's copies, so no test moved. The two `GetTagName…` tests in `XmlDocumentationElementOrderingUtilitiesTests` call a helper that is already on `main`, and stay. If `GetTagName` is removed as well, they do not compile; `DocumentationCommentUtilitiesTests.GetElementNameReadsTheTagOfTheElement` pins an element with an end tag and an empty element for `GetElementName`.

## Not covered, and why

- No new test: the merge changes no output on either side.
- The run's tests with an element in an XML namespace carry SHARED-DOC-024 only, although that requirement now refers to SHARED-DOC-023 for the namespace. `main`'s tests cover SHARED-DOC-023.

## Commands

To run after the code is resolved:

- `scripts/format.sh tests/Reihitsu.Analyzer.Test/Documentation/RH8305SummaryElementMustSpanAtLeastThreeLinesAnalyzerTests.cs`
- `scripts/test.sh --project analyzer --filter "FullyQualifiedName~Test.Documentation|FullyQualifiedName~Test.Formatter.Documentation|FullyQualifiedName~Test.Core"`
- `scripts/test.sh --project core --filter "FullyQualifiedName~Documentation"`
- `scripts/test.sh --project formatter --filter "FullyQualifiedName~DocumentationComment"`
- `scripts/test.sh --project architecture` (checks the tags against the requirement ledger)

## Follow-up candidates

_None._
