Role: implementer
Commit: 81ea105
Verdict: tests pass

The finding was a real quadratic cost in production code, not measuring noise. It is fixed. The prompt carried no intended fix or suspected cause.

## Cause

`XmlDocumentationExpander.GetExpandedDocumentationOfSymbol` read the compiler's XML with `XElement.Parse`. That method adds each element to its parent when the element starts, and `XContainer` walks from the parent to the root for every node it adds, so the time grows with the square of the nesting depth. The compiler's own XML, the walk over the written text, and the test helper are linear.

- On `origin/main`, RH8030 never read the XML of this input: any nested element made the summary count as not empty. The run made it reach `IsDocumentationDiscarded`, so the cost is new for RH8030.
- The defect itself is older. On `origin/main` the same `IsDocumentationDiscarded` call has the same growth, and RH8031 reaches it (last table).

## Changes
| File | What changed | Requirement |
|---|---|---|
| `src/Reihitsu.Analyzer/Core/XmlDocumentationExpander.cs` | `ParseDocumentation` replaces `XElement.Parse`: it reads with `XmlReader` and adds an element to its parent only when the element ends, so the parent has no ancestors to walk | FC-046; no output changes |

## Measurements

Release, probe outside the repository, one process at a time, median in ms, each run on a fresh tree and compilation as in `AnalysisCostVerifier`. Input of the failing test under CRLF; LF differs little.

| Depth | 250 | 500 | 1000 | 2000 | 4000 | 8000 | 8000 / 1000 |
|---|---|---|---|---|---|---|---|
| RH8030, `origin/main` (reports nothing) | 0.71 | 1.09 | 2.02 | 3.95 | 7.26 | 14.09 | 7.0 |
| RH8030, before | 1.07 | 2.04 | 5.54 | 14.77 | 42.82 | 157.67 | 28.5 |
| RH8030, after | 1.05 | 1.72 | 3.14 | 6.42 | 12.39 | 24.92 | 7.9 |

Parts, before the fix unless stated:

| Part | 1000 | 2000 | 4000 | 8000 | 8000 / 1000 |
|---|---|---|---|---|---|
| Roslyn and helper: an analyzer that does nothing | 2.18 | 4.14 | 7.18 | 14.88 | 6.8 |
| This repository: `GetSummariesWithoutText` | 0.21 | 0.45 | 0.90 | 1.81 | 8.6 |
| Roslyn: `GetDocumentationCommentXml` | 0.85 | 1.78 | 3.60 | 7.59 | 8.9 |
| .NET: `XElement.Parse` of its result | 1.68 | 7.71 | 31.48 | 132.31 | 79 |
| `IsDocumentationDiscarded` (the two rows above) | 2.63 | 9.76 | 36.37 | 140.40 | 53 |
| `IsDocumentationDiscarded`, after | 0.94 | 2.01 | 4.04 | 8.38 | 8.9 |

Why the test failed only sometimes: the true ratio was about 28, above the bound of 20. The LF half runs first, while the base input is still being compiled by the JIT, so its base time was about four times too high and hid the growth. CRLF passed when a slow base sample did the same.

### The cost class, Release

The ratio compared with the bound of 20 (the smaller of processor and wall-clock), lowest to highest; 5 runs before, 8 after.

| Test | LF before | CRLF before | LF after | CRLF after |
|---|---|---|---|---|
| `NestedElementsWithoutTextAreAnalyzedInLinearTime` | 9.7 to 12.9 | 16.6 to 26.5 (3 of 5 failed) | 6.6 to 8.1 | 6.5 to 12.0 |
| `NestedElementsWithoutTextOnExtensionDeclaration...` | 5.4 to 8.7 | 6.0 to 10.0 | 2.5 to 6.2 | 3.0 to 4.1 |
| `ManySummariesWithoutText...` | 4.5 to 9.0 | 3.6 to 5.6 | 4.2 to 9.1 | 3.4 to 6.8 |
| `ManyIncludeElementsOfOneDeclaration...` | 3.9 to 8.8 | 6.1 to 8.4 | 5.3 to 7.9 | 4.3 to 8.8 |
| `ManyIncludeElementsOfOneSummary...` | 6.3 to 9.0 | 5.3 to 9.1 | 5.7 to 10.9 | 6.1 to 9.7 |
| `ManyDescriptionsWithIncludeElement...` | 4.5 to 7.9 | 5.5 to 8.5 | 4.4 to 8.1 | 5.9 to 10.2 |
| `ManyDeclarationsWithIncludeElement...` | 6.6 to 9.7 | 10.2 to 11.1 | 6.1 to 12.6 | 9.2 to 11.5 |

All 8 runs after the fix passed; the highest ratio is 12.6. `ManyDeclarationsWithIncludeElement...` is the closest to the bound, and the only one steadily above 8 under CRLF; its parts were not measured.

### Same tree as before

A temporary program compared `ParseDocumentation` with `XElement.Parse(..., LoadOptions.PreserveWhitespace)`: names, attributes, namespace declarations, text, CDATA, XML comments, processing instructions, white space, and the exception type. No difference in 26 hand-written inputs (12 of them malformed) and in the documentation of every declaration under `src` (7438).

## Policy owners

Reading the compiler's XML: `rg -n "XElement\.(Parse|Load)|XDocument\.|XmlReader" src` finds `XmlDocumentationExpander` only. Every rule that reads expanded documentation goes through it.

## Production diff size

`git diff --shortstat origin/main...HEAD -- src`, this round included: 12 files changed, 522 insertions(+), 141 deletions(-). This round: 1 file, 119 insertions(+), 1 deletion(-), no new type.

## Deleted special cases

_N/A._

## Tests run

- `scripts/build.sh`: 0 warnings, 0 errors. `scripts/format.sh` on the changed file: `Formatted 0 of 1 file(s).`
- `scripts/test.sh --project analyzer`, filter of `05-test-implementer.md` plus RH8105, RH8107, RH820x: 1391 passed, 0 failed.
- `scripts/test.sh --project cost --no-build --filter "FullyQualifiedName~DocumentationTextAnalysisCostTests"`: 7 passed, 8 times.
- `scripts/test.sh --project architecture`: 368 passed, 0 failed.

## Disputed tests or scope

- **The fix has a cost of its own, for the lead to accept or reject.** `XElement.Add` compares each attribute with those already on the element, which `XElement.Parse` does not. Many attributes on one element therefore now cost their square: reading an element with 10 attributes takes 0.004 ms both ways, with 1000 it takes 1.2 ms instead of 0.26, with 8000 it takes 81 ms instead of 3.3. RH8030 on `<summary a0='v' a1='v' ...></summary>` goes from 2.7 to 4.1 ms at 1000 attributes and from 21 to 98 ms at 8000. I found no public API that adds attributes without that comparison; avoiding it needs an `XmlReader` wrapper type.
- **The comment on `BaseExtensionDepth` is wrong**, and so is the matching line in `05-test-implementer.md`, *What the compiler writes*: the compiler writes deep nesting in linear time; `XElement.Parse` was the slow part. The depth of 250 was chosen to stay below it, so the extension test could not see this defect. RH8031 at depth 1000 and 8000, CRLF, same probe:

| | 1000 | 8000 | Ratio |
|---|---|---|---|
| `origin/main` | 6.81 | 212.49 | 31 |
| before | 8.65 | 190.33 | 22 |
| after | 5.75 | 45.29 | 7.9 |

  The test implementer can raise the depth to 1000 and correct the comment. I changed no test.

## Architecture findings

_None._

## Follow-up candidates

_None._
