Role: test implementer
Commit: e57aee0
Verdict: reproduced

My prompt carried no intended fix, suspected cause, or hoped-for verdict, so I had nothing to set aside.

## Tests
| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `Reihitsu.Analyzer.Test.Resources.CodeFixResourcesTests.EveryCodeFixTitleBelongsToAShippedCodeFixProvider` (new, the reproduction) | none (no spec covers `CodeFixResources`); FC-016 (whole class enumerated), FC-036 (reach through reflection: the test reads both the resx keys and the properties) | `AnalyzerMetadataDiscovery.DiscoverCodeFixProviders()`, a `ResourceManager` on base name `Reihitsu.Analyzer.CodeFixes.CodeFixResources`, reflection over `CodeFixResources` properties | fails: `Code-fix resources no shipped code-fix provider reads: RH4116Title, RH4118Title` (expected count 0, actual 2) |
| `Reihitsu.Analyzer.Test.Resources.CodeFixResourcesTests.AllPropertiesShouldNotBeNullOrEmpty` (existing, unchanged) | — | reflection | passes |

The new test takes the union of the resx keys (invariant resource set) and the static string property names, so an entry left in only one of the two files is also reported. Every name must match `^RH[0-9]+[A-Z]?Title$` and its ID must be one a shipped, `[ExportCodeFixProvider]`-attributed provider lists in `FixableDiagnosticIds`. It also asserts that discovery found at least one provider, so an empty discovery cannot pass vacuously. It carries no `[Requirement]` tag: no requirement under `sdd/specs/` covers `CodeFixResources` (the skeptic searched `sdd/specs`).

## Scenarios (bug fix)
| Scenario | Line ending | Surface | Result | Observed vs expected |
|---|---|---|---|---|
| Code-fix title entries without a code-fix provider, at `e57aee0` | n/a (resource metadata, no layout) | `CodeFixResources.resx` / `CodeFixResources.cs` | reproduced | observed: `RH4116Title`, `RH4118Title` present with no provider; expected: no such entry |

LF/CRLF, counterpart surface, code-fix path, and sibling shape (FC-033) do not apply: the scenario is a set comparison over compiled resource metadata, with no source text, layout, or formatting involved. The sibling class (every other title) is covered by the same test over all 235 entries.

## Not covered, and why
- **Each side of the condition.** The condition is "title ID has a provider". The failing side is the two orphans; the holding side is the other 233 titles, which the same test iterates and which do not appear in the failure message. No separate test.
- **`AnalyzerResources` `RH4116Title`/`RH4118Title`/`MessageFormat` stay** — pinned by `AnalyzerResourcesTests.EveryAnalyzerPublishesTheResourcesItsDiagnosticIdNames` and `AnalyzerPackageMetadataTests`; no new test.
- **RH4116/RH4118 diagnostics unchanged** — pinned by `RH4116TupleElementCasingAnalyzerTests` and `RH4118TupleArgumentNameCasingAnalyzerTests`; no new test.
- **Titles that have a provider stay** — pinned at compile time: each provider references its own property.
- **Failure-class catalog.** Only FC-016 and FC-036 can reach a change that deletes two unreferenced resource entries; both are covered above. No matrix under *Matrices for every change* applies: no token removal, no Roslyn node handling, no code fix or formatter phase, no analyzer-path walk. Formatter idempotency/CRLF, code-fix convergence/Fix All, and naming/Renamer items do not apply.

## Commands
```shell
scripts/test.sh --project analyzer --filter "FullyQualifiedName~Reihitsu.Analyzer.Test.Resources.CodeFixResourcesTests"
```

## Follow-up candidates
_None._
