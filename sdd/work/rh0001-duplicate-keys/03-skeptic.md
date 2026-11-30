Role: skeptic
Commit: 4a24fac773ae8c73bdcacbf9a509d5b35ee44d8b
Verdict: proceed

My prompt carried no intended fix, suspected cause, or hoped-for verdict. The issue comment under the maintainer account carries the agent footer, so I treated it as a proposal. 01-spec-author.md checked its cost claim, and the code confirms it.

## Premise

The premise is real and reachable. The caller is any user's `reihitsu.json` passed as an `AdditionalFiles` item. `ConfigurationManager.GetConfiguration` (`src/Reihitsu.Analyzer/Data/ConfigurationManager.cs`) serves RH0001 (`OnCompilation`), RH4009, RH8402 (the analyzer and its code fix), and `ConfiguredLimitUtilities` (RH2008, RH2009, RH2111). The CLI and the formatter do not read the file.

The code confirms the facts 01/02-spec-author.md established. Four loops read property names: the root loop (lines 135–180), `ParseCopyright` (264–289), `ParseDesign` (425–481), and `ParseNaming` (546–578). None of them remembers a name. A section is reused through `??=` (262, 423, 544), so a repeated section merges into the first. `ParseCopyright` calls `ValidateCopyrightConfiguration` once per occurrence (291). I re-ran a few inputs with a scratch probe outside the repository. It runs `CompilationWithAnalyzers` with RH0001, RH2008, RH4009, and RH8402 from the Debug build of the analyzer, which has the same analyzer sources as this commit, over `namespace A; class C { void N() { 3 statements } }`, with one `reihitsu.json`:

| Input | Today's output |
|---|---|
| `{ "design": 1, "design": { "maximumMethodLines": 2 } }` | RH0001 "The 'design' section must be a JSON object."; RH2008 "This member has 3 lines of code, which exceeds the limit of 2." |
| `{ "naming": { "allowedNamespaceDeclarations": "B", "allowedNamespaceDeclarations": ["B"] } }` | RH0001 "… must be a JSON array."; RH4009 reported (the later `["B"]` is in effect) |
| `{ "copyright": { "copyrightText": "// X" }, "naming": { "allowedNamespaceDeclarations": ["B"] }, "design": { "maximumMethodLines": 40, "maximumMethodLines": 80 } }` | RH4009 and RH8402 reported; no RH0001 |
| `{ "copyright": { "copyrightText": 1, "copyrightText": "// A" } }` (loader only) | only "The 'copyright.copyrightText' setting must be a string." on `1` |

Is the spec wrong instead? No requirement with a good `Why:` argues against the maintainer's 1A/2A. RFC 8259 section 4 supports the change.

Conflicts I found. Neither needs a new output question:

1. **RH0001-002 against RH0001-009.** RH0001-002 says "All problems of a well-formed file MUST be reported, not only the first." RH0001-009 says a later section's settings "MUST NOT be read, validated". This is open question (c), already queued by the lead. If (c) is answered as the spec author drafted it, RH0001-002 needs a reference to RH0001-009 as its exception. That is wording, not output (see *Internal choices*). If (c) is answered the other way, RH0001-009's section clause changes instead.
2. **RH8402-001 (unchanged).** It says "with any problem in the configuration, nothing is reported". `RH8402…Analyzer.OnCompilationStart` returns when `Errors` is not empty. So once a repeat is reported, a repeated name in *any* section turns RH8402 off for the project, `design` and `naming` included (row 3 above: RH8402 reports today, and does not after the change). The unchanged requirement demands this, so it is not in question. But the change doc's *Visible output changes* mentions RH8402 only for the two `copyright` inputs. It should say that a repeated name anywhere silences RH8402 and its code fix.

The change doc is missing visible changes that follow from RH0001-009's "also when a later occurrence holds a valid value and the first does not". The maintainer's 2A covers them, and the spec text decides them, but the change doc should list them:
- `{ "design": 1, "design": { "maximumMethodLines": 2 } }`: after the change, RH2008 uses its default of 60, so `N` is no longer reported (row 1). This is the section-level twin of the listed `0, 40`.
- `{ "naming": { "allowedNamespaceDeclarations": "B", "allowedNamespaceDeclarations": ["B"] } }`: after the change, RH4009 has no list and reports nothing (row 2).
- `{ "copyright": { "copyrightText": 1, "copyrightText": "// A" } }`: after the change, the first occurrence leaves `copyrightText` unset. RH0001 then also reports "The 'copyright.copyrightText' setting is required and must not be empty." on the section, plus the repeat (row 4). This follows from RH0001-006 and RH0001-009.

No P11 or FC-013/FC-014 aspect: the input is JSON, and no formatter phase is involved.

## Mechanism and candidates

_N/A_ as a bug mechanism. This is a behavior change. The dispatch that decides it, taken from the code: the root loop's `switch` (`copyright`, `design`, `naming`, default "Unknown configuration section"); `ParseCopyright` (`copyrightText`, `fileName` reserved, every other name a placeholder); `ParseDesign`'s `switch` (five limits, default unknown); `ParseNaming`'s `switch` (`allowedNamespaceDeclarations`, default unknown). Names inside a value that `SkipValue` passes over are not read by any loop: the content of an unknown section or setting, a wrong-typed object value, and an object entry of the `allowedNamespaceDeclarations` array. These are the members of open question (b).

## Breaking inputs

Failure classes that reach the change:
- **FC-016**: four separate loops read names. A repeat check missing from one of them (for example the root loop, or `ParseCopyright`, which has no `switch`) is the expected miss, so every loop needs its own cell.
- **FC-002**: the qualifiers "known", "after its first", "after JSON unescaping", and "case-sensitive" must each become a condition.
- **FC-003**: both sides of each boundary.
- **FC-017**: assert the value in effect through a consuming rule, not only the RH0001 diagnostics. Assert the exact location, not just the message.
- **FC-033 and FC-022**: the escaped-name fixture. In a regular C# string literal, `e` is decoded by the C# compiler, so the JSON would hold a plain `e` and the test would pass without exercising JSON unescaping. The JSON must reach the analyzer holding the six characters `e`: use a raw string literal or `\\u0065`, and assert the span over the escaped spelling. `GetPropertyNameSpan` uses the raw `ValueSpan` length, so the span covers `allowedNamespaceDeclarations` as written.
- **FC-031**: the XML documentation of the changed `Parse*` methods and of `GetConfiguration`.

Matrix *Picking the last element* (FC-003, FC-026) applies, because RH0001-009 picks the first occurrence by position. Cells: one occurrence (pinned by the existing valid-configuration tests); two occurrences; three occurrences with three different values (for example 40, 50, 80), so that the middle occurrence cannot be mistaken for the picked one. Assert that the second and third are reported and that 40 is in effect. The spec's three-occurrence example says only "the third is reported too". The test needs distinct values. No other matrix of *Matrices for every change* applies: there are no C# tokens, trivia, node types, documentation comments, or `SyntaxFactory` nodes.

Class matrix for "a name written twice in one object":

| Axis | Members |
|---|---|
| Object | root; `copyright`; `design`; `naming`; an object inside a skipped value (question (b)) |
| Name | known section or setting; unknown; reserved `fileName` (question (a)); differs only in case; equal only after unescaping |
| First occurrence | valid; invalid value; section not an object |
| Later occurrence | valid; invalid value; section not an object; section holding its own problem (question (c)) |
| Count | 2; 3 |
| Observer | RH0001 diagnostics and locations; value in effect (RH2008/RH2009/RH2111, RH4009, RH8402 header); RH8402 on or off |

Today every known-name cell fails against RH0001-008/009, because no repeat is reported. Unknown and case-differing cells already behave as specified. No existing test pins any cell: no test file holds a repeated JSON name on one line or across lines (`rg -U -P` over `tests/`). The repository's own `reihitsu.json` has no repeat (checked with a duplicate-detecting JSON load), so self-hosting stays clean.

Candidate inputs for the test implementer (each "none found" unless a test is named):
1. Each object with a known name written twice, on the second name: `naming.allowedNamespaceDeclarations`; one `design` limit; `copyright.copyrightText`; `copyright.company` (a placeholder); the sections `copyright`, `design`, and `naming` at the root. That is seven cells, at least one per loop.
2. Three occurrences with distinct values (see the matrix above).
3. The escaped second name, written byte-exact (FC-033). Assert the location span over the escaped spelling.
4. A non-ASCII character before the repeated name, for example `"copyrightText": "// © {company}", "company": "A", "company": "B"`. The conversion itself is pinned by `RH0001…Tests.NonAsciiCharacterBeforeErrorDoesNotShiftLocation`. The new diagnostic's location still has to be asserted in its own test.
5. First valid, later invalid: `40, 0` → only the repeat, 40 in effect (RH2008).
6. First invalid, later valid, for a setting: `0, 40` → range error plus repeat, default 60. For a section: `{ "design": 1, "design": { "maximumMethodLines": 2 } }` → "must be a JSON object" plus repeat; RH2008 does not report `N` (default 60).
7. `naming` first invalid: `"B"` then `["B"]` → array error plus repeat; RH4009 reports nothing.
8. `copyrightText` 1 then `"// A"` → "must be a string", "is required and must not be empty" on the section, and the repeat.
9. A later section that is not read: an unknown setting inside it, and `"design": 1` after a section (only after question (c) is answered).
10. The `copyright` section written twice: the missing placeholder on the first section, plus the repeat.
11. Neighbours already decided (unchanged output, but none pinned with a repeat): `naming.x` twice; `Copyright` twice; `maximumMethodLines`/`MaximumMethodLines`; `company`/`Company` valid; `["A", "A"]` valid.
12. RH4009 uses the first list: `["A"]` then `["B"]`.
13. RH8402 silenced by a repeat in another section. The mechanism is pinned by `RH8402…Tests.ConfigurationWithProblem` and `ConfigurationWithInvalidDesignSetting` (any RH0001 problem silences RH8402). No new RH8402 test is needed under `coverage-first.md`, once the RH0001 tests show that the repeat is a problem.
14. SHARED-LIMIT-001's three new configurations with RH2008 (examples in 02-spec-author.md).

## Surfaces

| Surface | Must change / must stay / not involved |
|---|---|
| `ConfigurationManager` (`Reihitsu.Analyzer/Data`) | must change |
| `RH0001ConfigurationFileMustBeValidAnalyzer`, `ConfigurationLoadResult`, `ConfigurationValidationError` | must stay |
| Consumers: RH4009, RH8402 analyzer and code fix, `ConfiguredLimitUtilities` (RH2008/RH2009/RH2111) | must stay; their inputs change through the loader |
| Resource texts (RH0001 message format) | must stay; the two new problem texts are literals in `ConfigurationManager` |
| RH0001 code fix, Fix All | not involved (RH0001 has none) |
| Formatter, CLI, `Reihitsu.Core` | not involved |
| Specs: RH0001, SHARED-LIMIT-001 | changed by the spec author; RH0001-002 wording depends on (c) |
| RH8402 spec | must stay (RH8402-001 already decides the consequence) |
| Change doc | must change: add the RH8402 silencing and the three first-invalid inputs from *Premise* |
| Rule page `documentation/rules/RH0001.md` | changed by the spec author; title and examples unchanged, so package metadata is not involved |
| Tests | RH0001 tests must grow; RH2008 and RH4009 tests for the value in effect |

## Refuse option

- **Do nothing; the spec states that the later value wins (the issue's B).** Cost: spec text only. The maintainer already rejected it by answering 1A and 2A.
- **Requested change.** Cost: one set of names per object in four existing loops, plus skipping a repeated occurrence's value with the existing `SkipValue`. That is a few dozen production lines, no new type, no new mechanism. The input class is rare, but the check is cheap and every user can reach it.
- **Declaring a shape unsupported.** Not an option: it applies to C# shapes the formatter's precheck refuses, and this input is JSON that no formatter path reads.
- **Narrower option (settings only, sections merge).** Answered against (1A covers sections).
- **Existing helper.** None applies: `Reihitsu.Core` holds Roslyn syntax utilities, not JSON reading.

## Output questions

_None new._ Questions (a) `copyright.fileName` repeated, (b) a name repeated inside a value that is not read, and (c) 2A applied to a repeated section are already queued from 02-spec-author.md. My view, for the lead's batch:
- (a) and (b): I agree with recommendation A. Both match the maintainer's rule that a name with no effect at any occurrence gets only its own diagnostic.
- (c): I agree with the spec author's reading, which follows from "ignored as a whole". To meet *Both sides of a boundary*, the batch should also show `{ "design": { "maximumMethodLines": 40 }, "design": { "maximumTypeLines": 1, "maximumTypeLines": 2 } }`. Under the drafted reading it reports only "The 'design' section appears more than once." on the second `"design"`, and nothing inside the second section.

## Internal choices

- **RH0001-002 wording** (if (c) is answered as drafted): add "except inside an occurrence RH0001-009 ignores" to "All problems of a well-formed file MUST be reported", or have RH0001-009 name itself as the exception. Recommend the reference in RH0001-009, so RH0001-002 stays general. No visible difference between the two.
- **Change doc completeness**: add the RH8402 silencing and the three inputs listed in *Premise*. All three are decided by unchanged requirements or by 2A. Recommend adding them, so the maintainer reviews a complete list.
- The current spec states the three-occurrence example only for `allowedNamespaceDeclarations` with today's output. Recommend that the test use distinct values (see *Breaking inputs*). No spec change is needed.

## Issue goals

The issue is `agent-filed`.
- **"First, the 'before' is confirmed by a test."** Drop it as a separate test. The scratch probes in 01-spec-author.md and above confirm the premise by running it. In a behavior change, a characterization test of the old output would be rewritten in the same run. The new RH0001-008/009 tests fail on `main`, and that is the evidence. No visible output changes.
- **The issue's recommendation B and its claim that A "needs a JSON reader that sees duplicates, which the current parse does not give"** are stale and wrong: `Utf8JsonReader` already streams every name. The maintainer answered A.
- **The scope "within one section"** was widened by the maintainer's 1A to root sections. That is covered by the answer.
- **"For A, implemented with a covering test"**: keep.

## Architecture findings

_None._ There is one component (`ConfigurationManager`), but the same policy will be stated in four loops. That is an FC-016 risk for the tests (one cell per loop), not a structure decision shared between components.

## Follow-up candidates

- **A lone UTF-16 surrogate escape anywhere in `reihitsu.json` crashes every configuration-reading analyzer.** This is out of this issue's class, because it is not about repeated names. It is reachable through any user's file. `GetString()` throws `InvalidOperationException`, but `GetConfiguration` catches only `JsonException`. Observed with the probe above:

  `{ "naming": { "x\uD800": 1 } }` (file holds the six characters `\uD800`): AD0001 from RH0001, RH2008, RH4009, and RH8402, each "threw an exception of type 'System.InvalidOperationException'" ("Cannot read incomplete UTF-16 JSON text as string with missing low surrogate."). The same holds for a lone surrogate in a section name (`"x\uDC00y"`), a placeholder value, and an `allowedNamespaceDeclarations` entry.

  No spec decides the output. Output question for the follow-up:

  **RH0001 · Configuration file must be valid: a lone surrogate escape in `reihitsu.json`**

  Input:
  ```json
  { "naming": { "allowedNamespaceDeclarations": ["\uD800"] } }
  ```
  Before (`main`): AD0001 from RH0001, RH2008, RH4009, and RH8402. None of them runs.

  After, A (recommended): RH0001 "The configuration file contains invalid JSON syntax." at the escape. The file is not validated further, and the other rules use their defaults, as for any malformed file.

  After, B: RH0001 reports the setting or entry that holds the escape, with its usual problem text, and the rest of the file is validated.

  Why A: one diagnostic at the offending text, the same outcome as every other file the reader cannot turn into strings.
