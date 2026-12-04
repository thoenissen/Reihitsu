Role: skeptic
Commit: 5a9eca1
Verdict: output question

The premise holds and the maintainer's answers 1A and 2A stand. Two things block the tests:

- The spec author's open output question (an escape and a syntax error in one file) is still open. I endorse its recommendation A below.
- The spec and the change doc must be amended first. Every example that is meant to show a correctly paired escape was decoded into a raw character on the way, so the spec does not show the boundary it claims to show, and one stated column is wrong for the bytes on the page (*Internal choices*, item 1).

Nothing in my prompt carried an intended fix, a suspected cause, or a hoped-for verdict.

Note on this file: every JSON escape below was written through a placeholder and checked with `rg`. Every backslash below is a literal byte.

## Premise

The issue is real. The caller is any project that has `reihitsu.json` as an `AdditionalFiles` item. Its path runs through `ConfigurationManager.GetConfiguration` (`src/Reihitsu.Analyzer/Data/ConfigurationManager.cs`), which six analyzers call: RH0001, RH4009, RH8402, and, through `ConfiguredLimitUtilities`, RH2008, RH2009, and RH2111. The RH8402 code fix calls it too (`RH8402FileMustStartWithConfiguredXmlStyleCopyrightHeaderCodeFixProvider.ApplyCodeFixAsync`). The issue names only four analyzers.

Mechanism, from the code: `GetConfiguration` catches only `JsonException`. `Utf8JsonReader.GetString()` throws `InvalidOperationException` on a string whose escapes decode to invalid UTF-16. `ParseConfiguration` calls `GetString()` on root property names, on property names in `copyright`, `design`, and `naming`, on `copyrightText` and placeholder values, and on `allowedNamespaceDeclarations` string entries. Every one of these sites already checks the token type first, so the only exception left is invalid UTF-16. `SkipValue` (`JsonDocument.ParseValue`) and `ReadToEndOfDocument` (`Skip`) do not decode strings. `GetInt32` is not used (`TryGetInt32`).

Run with the spec author's harness `/tmp/rh1harness/run.cs`. It loads the Release `Reihitsu.Analyzer.dll` built at b8d4556; this run has changed only Markdown since. The C# source is `namespace A;\n\nclass C\n{\n}\n`, and each JSON line is passed as `reihitsu.json`. The fixtures were written with Python from `chr(92)` and their bytes checked with `cat -A`. Command: `PATH=$HOME/.dotnet:$PATH dotnet run run.cs -- /tmp/skfx/cases.txt`.

| `reihitsu.json` (bytes as written) | Observed on `main` |
|---|---|
| `{ "naming": { "allowedNamespaceDeclarations": ["\uD800"] } }` | AD0001 from RH0001, RH2008, RH2009, RH2111, RH4009, and RH8402 (`InvalidOperationException`) |
| `["\uD800\uD800\uDC00"]` entry | AD0001 ×6 ("Cannot read invalid UTF-16 ...") |
| `["\uD83D\uDE00\uD800"]` entry | AD0001 ×6 |
| `["` + raw U+1F600 + `\uD800"]` entry | AD0001 ×6 |
| `["` + raw U+10000 + `\uD800"]` entry | AD0001 ×6 |
| `["\\\uD800"]` entry (escaped backslash, then a real escape) | AD0001 ×6 |
| `["\uD800\\uDC00"]` entry | AD0001 ×6 |
| `["\uD800\u0041"]` entry | AD0001 ×6 ("Cannot read invalid UTF-16 ...") |
| `["\uDC00"]` entry | AD0001 ×6 |
| `["\uDbFf"]` entry (mixed-case hex) | AD0001 ×6 |
| `{ "Copyright": "\uD83D\uDE00" }` | RH0001 1:4 "Unknown configuration section 'Copyright'." only |
| `["\uD83D\uDE00"]`, `["\ud83d\ude00"]`, `["\uDbFf\uDc00"]`, `["\uDBFF\uDFFF"]` entries | no RH0001, RH4009 runs (reports `namespace A`), no AD0001 |
| `["\uD7FF", "\uE000"]` entry | no RH0001, RH4009 runs, no AD0001 |
| `["` + four backslashes + `uD800"]` entry (two escaped backslashes) | no RH0001, RH4009 runs, no AD0001 |
| `"\uD800"` (root string) | RH0001 1:2 len 6 "The configuration root must be a JSON object." No crash |
| `{ "design": { "maximumMethodLines": 40 }, "Copyright": [ { "a": "\uD800" } ] }` | RH0001 1:44 "Unknown configuration section 'Copyright'." only. No crash |
| `{ "Copyright": "\uD800",, }` (`/tmp/rh1harness/mixed.txt`) | RH0001 1:25 invalid JSON syntax |
| `{ "formatting": 1,, "Copyright": "\uD800" }` | RH0001 1:19 invalid JSON syntax |

Severity: the crash disables six rules, but only for a file that holds a hand-written `\u` surrogate escape that is not part of a pair. This is a rare input. The fix is cheap and lives in one component, so making the change is proportionate. It is not a regression: no earlier code caught `InvalidOperationException`.

## Mechanism and candidates

Mechanism: a JSON string whose `\u` escapes decode to invalid UTF-16 (a surrogate escape that is not part of a high-then-low pair) passes the reader's syntax check. It then throws `InvalidOperationException` from `GetString()` at any decode site, and `GetConfiguration` does not catch that exception.

Dispatch: `ParseConfiguration` → `ParseSection` (`switch` on the section name: `copyright`, `design`, `naming`, default) → `ParseCopyright`, `ParseDesign`, `ParseNaming`, `ParseAllowedNamespaceDeclarations`. The decode sites are the seven `GetString()` calls listed under *Premise*. The non-decoding paths are `SkipValue`, `SkipRepeatedOccurrence`, `ParseLimit`, `ReadToEndOfDocument`, and the root-not-object branch. Under answer 2A, those paths must also report the escape.

Class axes and members. Each member was run on `main` above or is derived from the spec definition. Every member is reachable through a user's file.

- Position of the escape: property name; string value; array entry; nested in an unknown section's object or array; repeated occurrence; wrong-type value; root string; root array. All are reachable.
- Kind of lone escape: lone high at the end of the string; high followed by a non-surrogate escape (`\u0041`); high followed by another high (`\uD800\uD800\uDC00`); high followed by an escaped backslash (`\uD800\\uDC00`); lone low; low followed by high. All crash today where they are decoded.
- Hex case: upper, lower, mixed (`\uDbFf`). All crash when alone and are valid when paired.
- Backslash parity before `u`: odd means a real escape (`\\\uD800` crashes); even means not an escape (four backslashes + `uD800` is valid).
- Boundaries of the range: `D7FF` and `E000` are not surrogates (valid). `DBFF`/`DC00` is the high/low split; `\uDBFF\uDFFF` is valid.
- Text before the escape on the same line: ASCII; a BMP non-ASCII character (`Ä`); a raw non-BMP character (2 UTF-16 units); an escaped pair (12 characters).
- Line: line 1; a later line under LF; a later line under CRLF.

## Breaking inputs

Failure classes that reach the change: FC-003 (both sides of every boundary above), FC-016 (sibling decode sites and sibling callers, including the RH8402 code fix), FC-017 and FC-033 (LF only; a test literal that normalizes the escape away, see the trap below), FC-034 (the issue's own shape, not a cousin), and FC-031 (the XML summary of `GetConfiguration` and `ParseConfiguration` names only `JsonException`). None of the *Matrices for every change* applies: no Roslyn node, trivia gap, or token rewrite is involved.

**Test-literal trap (FC-033):** in a regular C# string literal, `"\uD800"` is a real lone surrogate character, not the six-character JSON escape. `Encoding.UTF8.GetBytes` turns it into U+FFFD, so such a test passes on `main` and reproduces nothing. The JSON must carry the backslash in a regular literal (`"\\uD800"`), or a raw string literal.

Existing coverage: `tests/Reihitsu.Analyzer.Test/Analyzer/RH0001ConfigurationFileMustBeValidAnalyzerTests.cs` has no surrogate or `\u`-escape test, and `rg` finds none in the analyzer tests. Every candidate below is "none found".

Candidates for the test implementer, with the column the spec decides. Columns are 1-based, in UTF-16 characters, on line 1 unless stated. "Today" means AD0001 ×6 unless stated.

1. The issue's shape: `{ "naming": { "allowedNamespaceDeclarations": ["\uD800"] } }` → col 49. Also `["\uDC00"]`, `["\ud800"]`, and `["\uDbFf"]` → col 49.
2. `["A\uD800B"]` → 50. `["Ä\uD800"]` → 50. A raw U+1F600 then `\uD800` → **51** (two UTF-16 units). `["\uD83D\uDE00\uD800"]` → 61.
3. `["\uDC00\uD800"]` → 49. `["\uD800\uD800\uDC00"]` → 49 (the later pair is valid). `["\uD800\u0041"]` → 49. `["\uD800\\uDC00"]` → 49.
4. Backslash parity: `["\\\uD800"]` → **51** (the third backslash). Four backslashes + `uD800` → valid, no RH0001.
5. Valid side of each boundary: `["\uD83D\uDE00"]`, `["\ud83d\ude00"]`, `["\uDBFF\uDFFF"]`, `["\uD7FF", "\uE000"]`, and `{ "Copyright": "\uD83D\uDE00" }` (unknown section only). All run on `main` and match the spec.
6. Name and value sites: `{ "naming": { "x\uD800": 1 } }` → 17. `{ "copyright": { "copyrightText": "// \uD800" } }` → 39. A placeholder value, `{ "copyright": { "copyrightText": "// {company}", "company": "\uD800" } }` → not counted by the spec; a decode site the spec examples do not cover.
7. Sites RH0001 does not decode today (2A): `{ "Copyright": "\uD800" }` → 17. `{ "formatting": 1, "Copyright": { "\ud800": 1 } }` → 36. `{ "design": { "maximumMethodLines": "\uD800" } }` → 38. `[ "\uD800" ]` → 4. Root string `"\uD800"` → **2**: today it gives "root must be a JSON object" at 1:2 len 6, which the spec's "including the root value" changes, and no spec example shows it. Nested `{ "design": { "maximumMethodLines": 40 }, "Copyright": [ { "a": "\uD800" } ] }` → **66**, and RH2008 uses 60 even though a valid setting comes before the escape. Today it gives the unknown section at 1:44 and RH2008 uses 40.
8. Repeated occurrence: `{ "design": { "maximumMethodLines": 40, "maximumMethodLines": "\uD800" } }` → 64. RH2008 uses 60 (SHARED-LIMIT-001 through RH0001-003).
9. Multi-line, under LF and under CRLF: `{` / `  "naming": {` / `    "allowedNamespaceDeclarations": [ "Ä", "\uD800" ]` / `  }` / `}` → **line 3, col 45** in both.
10. The other consumers run without AD0001 and treat the file as unparseable: RH4009 reports nothing (RH4009-00x: not valid JSON), RH8402 checks nothing (RH8402-002), and RH2009 and RH2111 use their defaults. The RH8402 code fix reads the loader only on an RH8402 diagnostic, which no such file produces, so it needs no test.
11. Mixed with a syntax error: open output question below. Today the syntax error wins in both orders (1:25, 1:19), because `ReadToEndOfDocument` throws before any string is decoded.

## Surfaces

| Surface | Must change / must stay / not involved |
|---|---|
| `ConfigurationManager` (`Reihitsu.Analyzer/Data`) | Must change. Also its XML docs (FC-031) |
| `RH0001ConfigurationFileMustBeValidAnalyzer` | Must stay. It reports what the loader returns, zero-length spans included |
| RH2008, RH2009, RH2111 (`ConfiguredLimitUtilities`), RH4009, RH8402 analyzers | Must stay. Behavior follows the loader |
| RH8402 code fix | Must stay. Its `Configuration?.Copyright == null` branch already returns the document unchanged |
| Resources | Must stay. No new message |
| Rule page `documentation/rules/RH0001.md` | Must stay (agree with the spec author) |
| Specs: RH0001 | Changed, needs the amendment below. RH4009, RH8402, SHARED-LIMIT: must stay, covered through RH0001-003 |
| Tests | Must change: RH0001 tests, plus one consumer test (RH2008 default) |
| Formatter, CLI, `Reihitsu.Core`, Fix All | Not involved. Neither the CLI nor the formatter reads `reihitsu.json` (`rg` in `src`) |

## Refuse option

Withholding a fix and leaving a construct as written do not apply: RH0001 has no code fix and no formatter phase is involved. Declaring a shape unsupported does not apply either. It is a formatter precheck over C# input, and `reihitsu.json` never reaches the formatter.

The nearest cheaper option: catch `InvalidOperationException` next to `JsonException` and report invalid JSON syntax at the token (or at 1:1). That covers only the sites RH0001 decodes, so the output still depends on whether the section is known (reading 2B). It also reports at the string, not at the `\`. The maintainer rejected both with 1A and 2A, so this is not open.

The cost of the decided change: a pass over every string token that finds the first unpaired surrogate escape and its `\` offset. That means a small escape scan with backslash parity, plus a run of the existing byte-to-character conversion. It needs no new type and is well under the escalation-9 size. The input class is rare, but the scan is the issue's own fix. No helper in `src/Reihitsu.Core` decodes JSON escapes (`rg "surrogate|Utf8Json" src/Reihitsu.Core`: none), so no existing helper is an option.

## Output questions

**1 · RH0001 · Configuration file must be valid — an unpaired surrogate escape and a syntax error in the same file**

This is the spec author's question from `02-spec-author.md`, and I endorse its recommendation. It is restated here so the lead can batch it. The `json` blocks hold the six characters `\uD800`.

Input, `reihitsu.json` (the escape comes before the syntax error):

```json
{ "Copyright": "\uD800",, }
```

and the reverse order:

```json
{ "formatting": 1,, "Copyright": "\uD800" }
```

with any source file:

```csharp
namespace A;

class C
{
}
```

Before (`main`, run): "The configuration file contains invalid JSON syntax." at line 1, column 25 in the first file and at column 19 in the second.

After, A (recommended): unchanged, column 25 and column 19.

After, B: column 17 (the `\`) in the first file, and column 19 in the second.

Why A: it is today's output, and it holds for every mixed file, because the syntax check reads the whole document before any string is decoded.

## Internal choices

1. **The amendment the spec and change doc need before tests.** Every example that is meant to carry an escaped pair was written as a raw character (bytes `F0 9F 98 80` for U+1F600 and `F0 90 80 80` for U+10000), because the tool decoded the escape on the way. `squad/README.md`, *Rules for every role*, requires byte-exact escapes. The affected places are:
   - `sdd/specs/analyzer/RH0001.md` line 330: "`["\uD800` + U+10000 + `"]` reports at the first `\uD800` (column 49), whose next escape is not a low surrogate". As written there is no next escape. The intended input is `["\uD800\uD800\uDC00"]`, column 49.
   - Same line: "`[` + U+1F600 + `\uD800]` reports at the `\` of the last escape (column 61)". With the bytes as written, the location is column **51** and there is only one escape. The intended input is `["\uD83D\uDE00\uD800"]`, which gives column 61.
   - Lines 359 and 362: "`{ "Copyright": "` + U+1F600 + `" }` ... is a pair" and the `allowedNamespaceDeclarations` example. These show a raw character, not a paired escape, so the paired-escape side of the boundary has no example. The intended inputs are `"\uD83D\uDE00"`. The output is unchanged and was run on `main` (*Premise*).
   - `sdd/changes/2026-12/rh0001-unpaired-surrogate-escape.md` lines 13 and 69: same defect.

   Recommendation: replace them with the escaped forms. Keep one raw non-BMP example only if its column is stated in UTF-16 units (51). None of this changes a visible output the maintainer decided: answer 2A says "a correctly paired escape stays valid", and the escaped pair is valid on `main`. The maintainer's batch-1 boundary example (`01-spec-author.md`, question 2) was also a raw character. The words of the answer are unambiguous, so I do not ask again.
2. **Spec wording: hex case.** "four hexadecimal digits, in upper or lower case" can be read as excluding mixed case such as `\uDbFf`, which the reader treats as a surrogate (run above). Recommend "in any mix of upper and lower case". No visible effect.
3. **Spec example: root string.** RH0001-010 says "including the root value", but its only root example is an array. `"\uD800"` as the whole file changes from "root must be a JSON object" (1:2, len 6) to invalid JSON syntax at column 2. Recommend adding it as an example. This is covered by 2A, so it is not a new question.
4. **Spec example: an escape after a valid limit.** Candidate 7's nested case shows that a valid setting before the escape does not take effect. That may read as conflicting with SHARED-LIMIT-001's "A problem RH0001 reports elsewhere MUST NOT keep a valid setting from taking effect". It does not conflict, because the file counts as unparseable (RH0001-003), but an example in RH0001-010 would stop a reader from drawing that conclusion. Optional.

## Issue goals

- "none of the four analyzers fails with AD0001": change it to the six analyzers (add RH2009 and RH2111). The RH8402 code fix shares the loader and is covered with it. No visible effect beyond what 1A and 2A already decide.
- "The fix lives in `ConfigurationManager`": a prescribed solution. It is the only owner of the decision, so keep it, but as a fact and not as a goal. No visible effect.
- Option A's "at the escape": the maintainer confirmed it as the `\` of the first unpaired escape. No change.
- "with a covering test": keep it. The tests must use byte-exact escapes (trap above).

## Architecture findings

_None._ The decision (decode configuration strings) has one owner, `ConfigurationManager`. Its seven decode sites share one hazard inside one component. No other component copies or predicts it.

## Follow-up candidates

_None._
