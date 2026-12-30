Role: implementer
Commit: de23c6c569d2ded7b5ded70482b1a8146b1aac6a
Verdict: test disputed

The rule is complete and every RH2010 and RH0001 test passes. One architecture test fails because of a literal in the RH2010 test class, see *Disputed tests or scope*. The production code needs no change for it.

## Changes
| File | What changed | Requirement |
|---|---|---|
| `src/Reihitsu.Analyzer/Rules/Design/RH2010TestMethodsShouldNotExceedTheDataRowLimitAnalyzer.cs` | new analyzer: judges method declarations by the attributes of their symbol, resolved to one of the three data-row classes or a class derived from one | RH2010-001 to RH2010-006 |
| `src/Reihitsu.Analyzer/AnalyzerResources.resx` | title and message format | RH2010-006 |
| `src/Reihitsu.Analyzer/Data/ConfigurationCategoryDesign.cs`, `ConfigurationManager.cs` | setting `maximumTestMethodDataRows`, parsed like the other limits | RH0001-007, RH0001-008 |
| `.editorconfig` | RH2010 set to `none` | escalation 6 |
| `Reihitsu.sln` | rule page listed | – |

The package README row, the rule page, and the index row already existed. Analyzer texts have no wrapper property.

## The open output question

Rows of different frameworks on the two parts of a partial method: the code does option A, without code of its own for it. Run with `scripts/apply-fix.sh --diagnostics-only RH2010`, a limit of 1, LF and CRLF, on the input in 03 (implementing part with `[InlineData]` first in the file): one diagnostic, on the part without a body, ending in "[TestCaseSource].". With the parts in the other order, the result is the same. It follows from the compiler listing the attributes of the part without a body first. The fixture declared the two attribute classes itself; both parts were in one file.

## Policy owners

- Limit and comparison: `rg "ConfiguredLimitUtilities" src` finds one owner, `ConfiguredLimitUtilities`; used.
- The part that carries the diagnostic: `rg "GetReportedPart|SelectReportedPart" src` finds one owner, `PartialMemberUtilities`; used.
- Parsing the setting: `ParseLimit` in `ConfigurationManager`; used.
- What a data row is: `rg -i "datarow|TestCaseAttribute" src --glob '*.cs'` finds the new analyzer and the setting only.

## Production diff size

` 5 files changed, 223 insertions(+)` (with the README row of the spec author). One new type, the analyzer; no new helper with other consumers.

## Deleted special cases

_N/A._

## Tests run

Before the change, in a worktree at 68a365d: the Analyzer test project does not compile, CS0246 for the missing analyzer, as 04 says. After it, in Debug:

| Command | Result |
|---|---|
| `scripts/test.sh --project analyzer --filter "FullyQualifiedName~RH2010\|FullyQualifiedName~RH0001ConfigurationFileMustBeValid\|FullyQualifiedName~Test.SelfHosting\|FullyQualifiedName~AnalyzerResourcesTests"` | 380 passed, 0 failed |
| `scripts/test.sh --project cost --filter "FullyQualifiedName~RH2010"` | 3 passed, 0 failed |
| `scripts/test.sh --project architecture` | 367 passed, 1 failed: `TestSourcesQuoteNoResourceText` |

Not run: `Reihitsu.SelfHosting.Test`, which is not part of a local run of this role, so `EditorConfigSwitchesOffRH2010`, `EditorConfigListsEveryShippedRule`, and the exemption tests are unconfirmed. No Release build was made.

## Disputed tests or scope

- **`RH2010TestMethodsShouldNotExceedTheDataRowLimitAnalyzerTests.cs`, line 1374** (test implementer): the helper `DataRows` writes the whole message as an interpolated literal. `ResourceTextLiteralTests.TestSourcesQuoteNoResourceText` forbids a literal under `tests/` that holds a resource text, and fails with "the literal quotes the resource text '. Split the test method, or supply its cases with ['. Read it through the test base's MessageFormat property or the resource class instead.". `.claude/commands/add-resource-texts.md` states the same convention. The asserted text agrees with the spec and is what the analyzer reports; only the way it is written is at issue. 04 reports 0 architecture failures, with an analyzer that had its resource texts; why that run did not show this one was not established.
- Scope: within the files the handovers name.

## Architecture findings

_None._

## Follow-up candidates

_None._
