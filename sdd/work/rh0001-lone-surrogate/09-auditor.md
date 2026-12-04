Role: auditor
Commit: e7783e9e259579139ac37746809decc39f91ae77
Verdict: pass

My prompt named the issue, slug, lane, head and base SHAs, and the files to read. It carried no intended fix, suspected cause, or hoped-for verdict. `00-lead.md` repeats the skeptic's test-literal trap (a C# `"\uD800"` is a real surrogate, not the JSON escape). That is a fact about the tests. I checked it against the test bytes myself (below) and did not use it as a verdict.

## Scope

- Full audit of head e7783e9e259579139ac37746809decc39f91ae77 against base 293d967ba23ce4befdb0f239fa1401436529cc73.
- State: `git rev-parse HEAD` = e7783e9. `git ls-remote origin refs/heads/main` = 293d967, which `git merge-base --is-ancestor` confirms is merged. The working tree is clean.
- The diff matches the handovers: 2 production files (`src/Reihitsu.Analyzer/Data/ConfigurationManager.cs` and the new `JsonSurrogateEscapeScanner.cs`), 6 test files (31 new `[TestMethod]`s), the spec (`sdd/specs/analyzer/RH0001.md`, `requirement-ids.txt`), the change doc, and `sdd/work/`.
- `scripts/lane-check.sh behavior-change`: "confirmed — claimed behavior-change, diff needs behavior-change".
- Issue thoenissen/Reihitsu#2048 (`agent-filed`) was read through `gh api` (REST).

How I checked: static tracing of the scanner, of `ParseConfiguration`, and of the six consumers (RH0001, `ConfiguredLimitUtilities` for RH2008/RH2009/RH2111, RH4009, RH8402 analyzer and code fix). I also ran 11 extra inputs, none of them in the tests, through the Release `Reihitsu.Analyzer.dll`. It was built at 18:27, after the implementation commit 937576e, and `src` has not changed since. The harness is a copy of `/tmp/rh1harness/run.cs` in `/tmp/aud09/h`. The fixtures in `/tmp/aud09/fx/cases.txt` were written from `chr(92)` and checked with `cat -A`. Every result matches RH0001-010 / RH0001-003:

| `reihitsu.json` | Observed |
|---|---|
| `["😀\uDC00"]` entry (lone low after a pair) | invalid JSON 1:61, len 0 |
| `["\uD800\/"]`, `["\uD800\n"]` (two-byte escape after a high) | 1:49 |
| `[[[[{"a":[{"b":"\uDC00"}]}]]]]` (deep nesting, root array) | 1:17 |
| `{ "aA": "x", "naming": 1, "z": "\uD800" }` (escaped non-surrogate name first, wrong-typed section) | 1:38, only diagnostic |
| issue shape + trailing space | 1:49 |
| issue shape + ` x`, + ` // c`, or with a trailing comma | syntax error at 1:62 / 1:62 / 1:59 (syntax error wins, batch 2 A) |
| `{ "copyright": { "copyrightText": "Ä 😀 \udfff" } }` (non-ASCII, mixed-case pair, then lone low) | 1:51 |

## Findings
| # | Severity | Location | Failure class | Repeats | Scope relation | What goes wrong | Suggested change |
|---|---|---|---|---|---|---|---|

_None._

## Guard scope
| Decision | Inspected span | Counterpart predicate | Agreement | Verdict |
|---|---|---|---|---|
| Does the file hold a string the loader cannot decode? (`JsonSurrogateEscapeScanner.FindUnpairedSurrogateEscape(Utf8JsonReader)`) | Every `String` and `PropertyName` token, from the root token (a root string included) to the end of the document, in document order. This includes tokens `SkipValue`, `SkipRepeatedOccurrence`, `ParseLimit`, and the root-not-object branch never decode | The seven `GetString()` sites in `ConfigurationManager`, which crash on main. RH0001-010 asks for every string (answer 2A) | The scan's span is a superset of the decode sites, as 2A demands. After the scan returns -1, no `GetString()` site can throw: the token types are checked first, and `Encoding.UTF8.GetBytes` produces only valid UTF-8 | holds |
| Is a surrogate escape paired? (private `FindUnpairedSurrogateEscape(ReadOnlySpan<byte>)`) | The raw escaped bytes between the quotes of one token. The pending high state resets per token | STJ's own unescape: a high escape must be directly followed by a `\u` low escape, and a lone low fails. RH0001-010 gives the same definition | Same definition. A pair split across two strings is unpaired in both (tested: `"\uD800", "\uDC00"` → 49). A raw surrogate cannot occur in valid UTF-8, so "directly followed" can only be another `\u` escape | holds |
| Backslash parity | Steps over `\\` and other two-byte escapes as whole units, and over `\uXXXX` as 6 bytes | RH0001-010's "Text that only looks like an escape is not one" | `\\\uD800` → 51, `\\uD800` and `\\\\uD800` valid (tested). `\uD800\/` and `\uD800\n` → 49 (run above) | holds |
| Range boundaries (`D800–DBFF` high, `DC00–DFFF` low) | `codeUnit` comparisons | RH0001-010 range | Both sides tested: `D7FF`/`E000` valid. `D800`, `DBFF`, `DC00`, `DFFF` alone are unpaired. `DBFF`+`DC00` and `DBFF`+`DFFF` are paired | holds |
| `ValueIsEscaped` short-circuit | Skips tokens without a backslash | A token without a backslash holds no escape | Agree | holds |
| Syntax error before the scan (batch 2 A) | `ReadToEndOfDocument` reads a copy of the reader through the whole root value and one token past it before the scan | RH0001-003 "at the position where parsing failed" | Every syntax error throws `JsonException` before the scan, in both orders (tested 1:25 and 1:19; run above with junk, a comment, and a trailing comma) | holds |
| Byte → UTF-16 column | `ConvertErrorSpansToCharacterPositions` (reused, not copied) on the zero-length span | RH0001-002 character positions | `Ä` → 50, raw 😀 / U+10000 → 51, multi-line LF and CRLF → 3:45 (tested) | holds |

## Policy ownership
| Policy | Owners found by rg | Verdict |
|---|---|---|
| What counts as an unpaired surrogate escape | `rg -n -i surrogate src --glob '*.cs' -l`: `JsonSurrogateEscapeScanner.cs` (the definition), `ConfigurationManager.cs` (doc comment only), `Reihitsu.Cli/Abstractions/DefaultFileSystem.cs` (strict UTF-8 decoding comment), and `Reihitsu.Playground/PlaygroundHighlighter.cs` (span width). The last two are about other decisions | one owner |
| Reading `reihitsu.json` (STJ use) | `rg -l "JsonDocument\|Utf8JsonReader\|JsonSerializer\|System.Text.Json" src --glob '*.cs'`: `ConfigurationManager.cs`, `JsonSurrogateEscapeScanner.cs`. Consumers go through `GetConfiguration`: RH0001, RH4009, and RH8402 analyzers, `ConfiguredLimitUtilities` (RH2008, RH2009, RH2111), and the RH8402 code fix | one owner |
| "The configuration file contains invalid JSON syntax." text | `rg "contains invalid JSON syntax" src`: only the new constant `ConfigurationManager.InvalidJsonSyntaxMessage`, used by the `JsonException` path and the new path | one owner |
| Byte-offset → character conversion | `ConvertErrorSpansToCharacterPositions` / `ByteOffsetToCharacterOffset`, reused | one owner |

## Assertion adequacy
| Test | Invariant | Falsifying observation | Helper | Verdict |
|---|---|---|---|---|
| RH0001 tests (`UnpairedHighSurrogateEscapeInNamespaceEntryIsInvalidJson`, `LoneSurrogateEscapeIsInvalidJson` ×5, `TextBeforeUnpairedSurrogateEscapeShiftsLocationByCharacters` ×5, `FirstUnpairedSurrogateEscapeIsReportedOnce` ×6, `EscapeAfterEscapedBackslashIsUnpairedSurrogateEscape`, and the 15 per-site tests) | Exactly one RH0001 diagnostic, zero-length, at the `\` of the first unpaired escape, with the invalid-JSON message. Nothing else, so no unknown-section, repeated, wrong-type, or root-not-object diagnostic and no AD0001 | AD0001; a second diagnostic; a whole-token span (length ≠ 0); a column off by the escape's position in its string; reporting the later escape of several | `InvalidJsonAt` asserts `WithSpan(line, col, line, col)` and the message. The verifier compares the full diagnostic set | adequate |
| `NamespaceEntryWithoutUnpairedSurrogateEscapeIsValid` ×8, `UnknownSectionWithoutUnpairedSurrogateEscapeIsReported` ×2 | Paired escapes, out-of-range escapes, raw non-BMP, and escaped backslashes are not unpaired escapes, and the file is still validated | Any invalid-JSON diagnostic, or the unknown section missing | `VerifyConfiguration`, full set | adequate (FC-003 valid side) |
| `SyntaxErrorAfter/BeforeUnpairedSurrogateEscapeIsReportedAtSyntaxError` | Syntax error wins in both orders | Diagnostic at 1:17, or two diagnostics | `InvalidJsonAt` | adequate. Passes on main by design: it pins the decided unchanged output (batch 2 A) |
| `UnpairedSurrogateEscapeOnLaterLine…` LF and CRLF | Line/column on a later line after non-ASCII | Wrong line or column under either ending | `InvalidJsonAt` | adequate (FC-017 CRLF) |
| RH2008 `UnpairedSurrogateEscapeLeavesDefaultProductionLimit` ×3, RH2009 `UnpairedSurrogateEscapeKeepsTheDefaultLimit` ×2, RH2111 `UnpairedSurrogateEscapeKeepsDefaultProductionLimit` ×2 | The default limit applies although a valid limit precedes the escape | The configured limit (40 / 10 / 400) takes effect, which adds diagnostics or changes the limit in the message; or AD0001 | `VerifyLines` / `VerifyComplexity` with exact diagnostics | adequate. Each row fails on main |
| RH4009 `ConfigurationWithUnpairedSurrogateEscapeIsInactive` ×2 | No RH4009 although `["A"]` does not allow `TestNameSpace` | RH4009 on the namespace; AD0001 | `VerifyWithConfiguration`, full set | adequate |
| RH8402 `ConfigurationWithUnpairedSurrogateEscapeInCopyrightText`, `…InNamingSection` | Nothing reported on a file without a header | RH8402 diagnostic; AD0001 | `VerifySpecificationFile`, full set | adequate |

Fixture bytes (FC-033): every RH0001/RH2008/RH2009/RH2111/RH4009 fixture is a C# raw string literal, so `\uD800` stays six characters. The two multi-line fixtures and the RH8402 naming fixture are regular literals that write `\\uD800`. No regular `"\uD800"` literal is used.

## Failure classes dismissed

- FC-001, FC-002: the scan covers the whole document, which is wider than every decode site. "Directly followed" is an explicit condition: the pending state is checked against the very next unit (see *Guard scope*).
- FC-003: both sides of the range, pair, parity, case, and syntax-error-order boundaries are tested, and three more were run (above).
- FC-015: one owner per policy (see *Policy ownership*).
- FC-016: every decode site is guarded by the one pre-scan, and every consumer (six analyzers) is tested. The RH8402 code fix gets `Configuration == null`, and its `?.Copyright` returns the document unchanged. It is invoked only on an RH8402 diagnostic, which such a file does not produce.
- FC-017, FC-033, FC-034, FC-035: see *Assertion adequacy*. The issue's own shape is the first test. The expected values come from the spec examples and the RH0001-010 definition (05-test-implementer), and match my independent column counts.
- FC-031: the XML docs of `ParseConfiguration` (summary, `<returns>`), the new scanner, and `InvalidJsonSyntaxMessage` describe the new code. `GetConfiguration`, `ReadToEndOfDocument`, `ConfigurationLoadResult.Configuration`, and `ConfiguredLimitUtilities.GetDesignSection` ("null when … cannot be parsed") stay accurate.
- FC-032: the cleaner's Release build (0 warnings) and the 675/675 six-class run were taken after the last production change. `src` is unchanged since 1f0fdd4.
- FC-004–FC-014, FC-018–FC-030, FC-036, FC-038–FC-044 and every class matrix: there is no Roslyn syntax node, trivia gap, token rewrite, code-fix change, formatter phase, or unsupported shape. The input is `reihitsu.json`, which neither the formatter nor the CLI reads (`rg` in `src`).
- FC-037: not applicable. No change is claimed to be text-only.
- Check 11 (cost of special cases): the scanner (116 lines, a new internal type) serves a rare input, but it is the issue's own fix, and the maintainer's answer 2A requires scanning every string. No code fix or formatter construct could be withheld instead. The cheaper option (catch `InvalidOperationException`) is the rejected reading 2B. The lead recorded the new type as decision 4, with escalation 9 not applicable. Not a finding.
- Host compatibility of `Utf8JsonReader.ValueIsEscaped` (STJ ≥ 7): the analyzer builds against Roslyn 5.12.0, so every host that loads it carries a far newer System.Text.Json. This adds no load risk.

## Architecture findings

_None._ The decision (can the configuration's strings be decoded) has one owner, `ConfigurationManager` with its scanner. Nothing copies or predicts it.

## Hints

_None._

## Follow-up candidates

_None._
