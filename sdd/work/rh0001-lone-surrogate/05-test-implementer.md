Role: test implementer
Commit: 94d1083
Verdict: tests written

Lane: behavior change. The expected values come from RH0001-010, RH0001-003, the accepted change doc `sdd/changes/2026-12/rh0001-unpaired-surrogate-escape.md`, and the maintainer answers in `00-lead.md` (1A, 2A, batch 2 A). No value was taken from code. The columns of the inputs the spec does not state (the section name, placeholder value, wrong-typed placeholder, non-string entry, repeated section, the edges `\uDFFF`/`\uDBFF`/`\uD800`, and the escape split across two strings) come from a throwaway script, `/tmp/ti05/cols.py`. It applies the RH0001-010 definition (backslash parity, high directly followed by low, UTF-16 columns) to the fixture text. For every example the spec states, it gives the spec's own column. My prompt carried no intended fix, suspected cause, or hoped-for verdict.

All fixtures carry the JSON escape byte-exact. They are C# raw string literals (`"""...\uD800..."""`), so the backslash is a literal character. The two multi-line fixtures are regular literals that write `\\uD800`. The RH8402 naming fixture is a regular literal with `\\uD800`. I checked the written bytes with `rg -n 'uD800'` over every changed file. No fixture uses a regular `"\uD800"` C# literal, the skeptic's trap.

Every invalid-JSON assertion of RH0001-010 uses the new helper `InvalidJsonAt(line, column)`. It asserts a zero-length span (`WithSpan(path, line, column, line, column)`), not `WithLocation`. `WithLocation` ignores the length, and the length is what tells today's whole-value diagnostics apart from the zero-length one the spec decides (FC-017).

## Tests

All tests are in `tests/Reihitsu.Analyzer.Test/`. "Fails now" means it fails on the unchanged head 94d1083. The observed difference is given in brackets. "AD0001" means the verifier saw an AD0001 diagnostic with no location (`was actually in file ""`) and its `InvalidOperationException` from `ConfigurationManager`.

RH0001 tests are in `Analyzer/RH0001ConfigurationFileMustBeValidAnalyzerTests.cs`, under the new region `Tests — unpaired surrogate escapes (RH0001-010)`. Every one uses the helper `Verify` through `VerifyConfiguration`, on `AnalyzerTestsBase<RH0001…>`.

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `UnpairedHighSurrogateEscapeInNamespaceEntryIsInvalidJson` (issue shape, 1:49) | RH0001-003, RH0001-010 | `VerifyConfiguration` + `InvalidJsonAt` | Fails now (AD0001) |
| `LoneSurrogateEscapeIsInvalidJson` ×5: `\uDC00`, `\ud800`, `\uDbFf`, `\uDBFF`, `\uDFFF` → 1:49 | RH0001-010; FC-003 (both range edges, high/low split, case) | same | Fails now (AD0001) |
| `TextBeforeUnpairedSurrogateEscapeShiftsLocationByCharacters` ×5: `A\uD800B` 50, `Ä\uD800` 50, raw 😀 + `\uD800` 51, raw U+10000 + `\uD800` 51, `😀\uD800` 61 | RH0001-010 | same | Fails now (AD0001) |
| `FirstUnpairedSurrogateEscapeIsReportedOnce` ×6: `\uDC00\uD800`, `\uD800𐀀`, `\uD800A`, `\uD800\\uDC00`, `\uD800`, `\uD800", "\uDC00` → one diagnostic at 1:49 | RH0001-010; FC-003 ("directly followed", upper edge of the low range, a pair split across strings) | same | Fails now (AD0001) |
| `EscapeAfterEscapedBackslashIsUnpairedSurrogateEscape` (`\\\uD800` → 1:51) | RH0001-010 | same | Fails now (AD0001) |
| `NamespaceEntryWithoutUnpairedSurrogateEscapeIsValid` ×8: `😀`, `😀`, `􏰀`, `􏿿`, `퟿", "`, raw 😀, `\\uD800`, `\\\\uD800` → no diagnostic | RH0001-010; FC-003 valid side | same | Passes now (must stay) |
| `UnpairedSurrogateEscapeInSettingNameIsInvalidJson` (1:17) | RH0001-010 | same | Fails now (AD0001) |
| `UnpairedSurrogateEscapeInSectionNameIsInvalidJson` (`{ "\uD800": 1 }` → 1:4) | RH0001-010; FC-016 (root-name decode site) | same | Fails now (AD0001) |
| `UnpairedSurrogateEscapeInCopyrightTextIsInvalidJson` (1:39) | RH0001-010 | same | Fails now (AD0001) |
| `UnpairedSurrogateEscapeInPlaceholderValueIsInvalidJson` (1:63) | RH0001-010; FC-016 (placeholder decode site, skeptic candidate 6) | same | Fails now (AD0001) |
| `UnpairedSurrogateEscapeInsideUnknownSectionIsInvalidJson` (1:36) | RH0001-010 | same | Fails now (2 unknown-section diagnostics) |
| `UnpairedSurrogateEscapeInUnknownSectionValueIsInvalidJson` (1:17) | RH0001-010 | same | Fails now (unknown section at 1:4) |
| `UnpairedSurrogateEscapeInWrongTypedLimitIsInvalidJson` (1:38) | RH0001-010 | same | Fails now (whole-number diagnostic, span 38–44) |
| `UnpairedSurrogateEscapeInsideWrongTypedPlaceholderIsInvalidJson` (1:70) | RH0001-010 | same | Fails now (placeholder + wrong-type diagnostics) |
| `UnpairedSurrogateEscapeInsideNonStringNamespaceEntryIsInvalidJson` (1:61) | RH0001-010 | same | Fails now ("must be strings" at 1:53) |
| `UnpairedSurrogateEscapeInRootArrayIsInvalidJson` (1:4) | RH0001-010 | same | Fails now (root-not-object at 1:1) |
| `UnpairedSurrogateEscapeInRootStringIsInvalidJson` (1:2) | RH0001-010 | same | Fails now (root-not-object, span 2–8) |
| `UnpairedSurrogateEscapeInRepeatedSettingIsInvalidJson` (1:64) | RH0001-010 | same | Fails now (repeated setting at 1:42) |
| `UnpairedSurrogateEscapeInRepeatedSectionIsInvalidJson` (`{ "naming": { }, "naming": { "x": "\uD800" } }` → 1:36) | RH0001-010 | same | Fails now (repeated section at 1:19) |
| `UnpairedSurrogateEscapeNestedInUnknownSectionAfterValidSectionIsInvalidJson` (1:66) | RH0001-010 | same | Fails now (unknown section at 1:44) |
| `SyntaxErrorAfterUnpairedSurrogateEscapeIsReportedAtSyntaxError` (1:25) | RH0001-003, RH0001-010 | same | Passes now (must stay) |
| `SyntaxErrorBeforeUnpairedSurrogateEscapeIsReportedAtSyntaxError` (1:19) | RH0001-003, RH0001-010 | same | Passes now (must stay) |
| `UnpairedSurrogateEscapeOnLaterLineIsReportedOnThatLine` (LF, 3:45) | RH0001-010 | same | Fails now (AD0001) |
| `UnpairedSurrogateEscapeOnLaterLineWithCarriageReturnLineFeedIsReportedOnThatLine` (CRLF, 3:45) | RH0001-010 | same | Fails now (AD0001) |
| `UnknownSectionWithoutUnpairedSurrogateEscapeIsReported` ×2: `"😀"`, `"\\uD800"` → unknown section at 1:4 only | RH0001-010 | same | Passes now (must stay) |
| `Design/RH2008…Tests.UnpairedSurrogateEscapeLeavesDefaultProductionLimit` ×3: repeated setting, valid limit 40 then nested escape, valid limit 40 then the issue-shape `naming` escape → `CreateMethodsAround(60)` reports only M61 at limit 60 | RH0001-010, SHARED-LIMIT-001 | `VerifyLines` | Fails now (rows 1–2: limit 40 also reports M60; row 3: AD0001) |
| `Design/RH2009…Tests.UnpairedSurrogateEscapeKeepsTheDefaultLimit` ×2: limit 10 + escape in unknown section / in `naming` → `Score` at 16 vs 15 | RH0001-010, SHARED-LIMIT-001 | `VerifyComplexity` | Fails now (row 1: limit 10 in message; row 2: AD0001) |
| `Design/RH2111…Tests.UnpairedSurrogateEscapeKeepsDefaultProductionLimit` ×2: limit 400 + escape in unknown section / in `naming` → only the 1501-line type at limit 1500 | RH0001-010, SHARED-LIMIT-001 | `VerifyLines` | Fails now (row 1: limit 400 reports both types; row 2: AD0001) |
| `Naming/RH4009…Tests.ConfigurationWithUnpairedSurrogateEscapeIsInactive` ×2: list `["A", "\uD800"]` / list `["A"]` + escape in unknown section → no RH4009 on `TestNameSpace` | RH4009-001, RH0001-010 | `VerifyWithConfiguration` | Fails now (row 1: AD0001; row 2: RH4009 reported against `["A"]`) |
| `Documentation/RH8402…Tests.ConfigurationWithUnpairedSurrogateEscapeInCopyrightText` → nothing reported on a file without header | RH8402-001, RH0001-010 | `VerifySpecificationFile` | Fails now (AD0001) |
| `Documentation/RH8402…Tests.ConfigurationWithUnpairedSurrogateEscapeInNamingSection` (valid spec copyright + escape in `naming`) → nothing reported | RH8402-001, RH0001-010 | `VerifySpecificationFile` | Fails now (AD0001) |

Run on head 94d1083 (Debug): 675 tests selected, 45 failed, 630 passed. The 45 failures are exactly the "Fails now" rows above: 34 RH0001 cases and 11 consumer cases. Every other test of these six classes passes. `scripts/test.sh --project architecture`: 282/282 passed, so RH0001-010 is now covered by tags.

## Scenarios (bug fix)

Not a bug-fix lane. The issue's own shape, `{ "naming": { "allowedNamespaceDeclarations": ["\uD800"] } }`, is `UnpairedHighSurrogateEscapeInNamespaceEntryIsInvalidJson` for RH0001. Its consumer rows reproduce AD0001 on head for RH2008, RH2009, RH2111, RH4009, and RH8402, as listed above.

## Not covered, and why

- **Existing tests whose asserted output changes:** none. `rg -n -i '\\u[dD][89ab][0-9a-f]{2}'` over `tests/` finds only the new tests. The skeptic's search in `03-skeptic.md` found no earlier surrogate-escape test. The existing `SettingNameWrittenWithJsonEscapeIsRepeatedSetting` uses a non-surrogate escape. Its output is unchanged and it passes.
- **RH8402 code fix:** no test. The provider is reached only on an RH8402 diagnostic, and no file with an unpaired escape produces one (change doc *What*, and `03-skeptic.md` candidate 10). The two RH8402 analyzer tests show that no diagnostic is produced.
- **RH8402 with the escape in an unknown section:** I dropped it. Any non-decoded site is itself an RH0001 problem (unknown, repeated, or wrong type), and RH8402 checks nothing on any problem today. Such a test passes on head for a reason unrelated to the change, so it is weak evidence (FC-033). I replaced it with the `naming`-section row, which fails now on AD0001.
- **Matrices for every change:** none applies. No Roslyn node, trivia gap, token removal, documentation comment, or element position is involved. The input is `reihitsu.json`, not C#.
- **Failure classes walked:** FC-003 (both sides of the range, pair, parity, and case boundaries: covered), FC-016 (every decode site — root name, section names in copyright/design/naming, copyright text, placeholder value, namespace entries — and every non-decoding path: unknown section, repeated setting and section, wrong-type value, non-string entry, root array and string; all five consumer analyzers), FC-017 (zero-length span asserted, single-diagnostic count asserted, CRLF next to LF), FC-033 (byte-exact escapes, consumer rows chosen to fail on head), FC-034 (issue shape itself). FC-031 (XML docs of `GetConfiguration` and `ParseConfiguration`) is a production-code concern, which tests cannot pin; it is left to the implementer and auditor. The trivia, directive, rewrite, code-fix, formatter, and unsupported-shape classes (FC-004–014, FC-018–030, FC-036, FC-038–044) cannot reach a JSON configuration loader with no fix and no formatter path.

## Commands

```shell
scripts/test.sh --project analyzer --filter "FullyQualifiedName~UnpairedSurrogate|FullyQualifiedName~LoneSurrogate"
scripts/test.sh --project analyzer --filter "FullyQualifiedName~RH0001ConfigurationFileMustBeValidAnalyzerTests|FullyQualifiedName~RH2008MethodsShouldNotExceedTheLineLimitAnalyzerTests|FullyQualifiedName~RH2009MethodsShouldNotExceedTheComplexityLimitAnalyzerTests|FullyQualifiedName~RH2111TypesShouldNotExceedTheLineLimitAnalyzerTests|FullyQualifiedName~RH4009NamespaceNotAllowedAnalyzerTests|FullyQualifiedName~RH8402FileMustStartWithConfiguredXmlStyleCopyrightHeaderAnalyzerTests"
scripts/test.sh --project architecture
```

The first filter matches every new test method: each name holds `UnpairedSurrogate`, except `LoneSurrogateEscapeIsInvalidJson`.

## Follow-up candidates

_None._
