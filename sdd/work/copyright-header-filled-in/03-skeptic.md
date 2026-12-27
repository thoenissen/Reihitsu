Role: skeptic
Commit: d14a60a3
Verdict: proceed

The requirement is right as it stands. Four statements of the draft need a change before the tests are derived (*Changes the draft needs*); none of them changes an output the maintainer decided.

## Changes the draft needs

1. **Change doc, change 1, leaves out configurations that work today.** `None of these fix results compiles` holds for its five rows, not for the class RH0001-006 now rejects. A `/* */` header that holds a directive or a whole piece of code between its comments is accepted today, its fix result compiles, and it becomes an error:

   | `copyright` section | Today: `apply-fix.sh RH8402`, LF and CRLF | After |
   |---|---|---|
   | `{ "copyrightText": "/* a */\n#pragma warning disable CS1591\n/* c */" }` | `fixed` | error |
   | `{ "copyrightText": "/* a */\n#nullable enable\n/* c */" }` | `fixed` | error |
   | `{ "copyrightText": "/* a */\n#region x\n#endregion\n/* c */" }` | `fixed` | error |
   | `{ "copyrightText": "/* a */\n#if X\nb\n#endif\n/* c */" }` | `fixed` | error |
   | `{ "copyrightText": "/* a */ using System; /* c */" }` | `fixed` | error |
   | `{ "copyrightText": "/* {x} */", "x": "A */\n#nullable enable\n/* B" }` | `fixed` | error |

   The `#nullable` configuration also passes the CLI today: `scripts/format.sh --check` on a directory with it writes `0 of 1 file(s) need formatting.` and exits with 0; it will exit with 2. `sdd/README.md`, *Change docs*, wants every visible change listed, so the class belongs in the doc: a header with a directive or code that compiles. The doc's `Why` ("so the result did not compile") and the sentence "This rejects a few configurations that worked (change 3)" need the same correction.

   Answer 1A decides the output: its rule says that only comments, white space, and line breaks may stand in the header. Its stated reason, that today's fix result does not compile, does not hold for these rows, and the maintainer was not shown a working configuration that 1A takes away. The lead should record it as *Decisions taken* row 2 does for 3A, and name it in the PR under `Review notes`.

2. **Change doc, change 3, is a list, not the cause.** Its heading names "an empty or differently styled line". The cause is: a line of the filled-in `//` header does not start with `//`. The heading misses the indented line: `"// {x}"` with `"A\n  // B"` is `fixed` today and becomes an error, as answer 3A gives.

3. **RH0001-006, `Why:`, states something false.** "The two forms leave out headers of comments that the formatter changes" does not hold. These headers stay valid, and the formatter changes each of them (*Follow-up candidates*): `"  // a"`, `"\n// a"`, `"/* a */\n  // b\n/* c */"`, `"/* a */\n\n\n/* c */"`. The forms leave out some of these headers. The same claim about the rejected alternative "Accept every header that holds only comments" is true as written ("some of these headers").

4. **RH0001-006 does not say what white space is at the start and end of the header.** Two definitions are in use: Unicode white space (FMT-CLEAN-012, and today's check) and what C# reads as white space, which also holds U+FEFF and U+001A. They differ visibly: U+FEFF followed by `// a` is an error today (`--diagnostics-only RH0001`: 1 diagnostic), U+00A0 followed by `// a` is accepted (none). Answer 3A keeps today's forms, so the sentence should name FMT-CLEAN-012's definition (and `Uses` FMT-CLEAN-012). Between two comments, C# decides (second bullet): `/* a */`, U+FEFF or U+001A, `/* c */` is `fixed` today and stays valid.

## Premise

Real. A caller reaches it: a `reihitsu.json` read by `ConfigurationManager`, then RH8402 and its code fix in an IDE or `dotnet format`. `ConfigurationManager.IsSupportedCopyrightHeader` receives the raw `copyrightText`; for the `/* */` form it looks at the first and last two characters only. The fix writes `CopyrightHeaderTemplateResolver.ResolveHeader`. Reproduced on this commit, besides the author's rows: value `"A\u2028B"`, and nested values (`"// {a}"`, `a` = `{b}`, `b` = `X\nY`), both `invalid-result`.

The file-name case is real too: RH8402 with `"// {fileName}"` gives `invalid-result` for a name holding U+2028, U+2029, U+0085, or a lone `\r`, when the header is inserted and when it replaces `// Copyright Old`. With `"/* {fileName} */"` all of them are `fixed`.

## Mechanism and candidates

The check and the fix decide on different texts, and for `/* */` the check reads the ends of the text instead of the comments in it. A configuration fails when the filled-in header holds a character that C# reads as neither comment, white space, nor line break.

Candidates come from the forms (`//`, `/*`), the sources of text (`copyrightText`, a value, a value inside a value, `{fileName}`), and the kinds of trivia C# can read between two comments; see below.

## Breaking inputs

Classes: FC-001, FC-003, FC-015, FC-016, FC-009 (a fix offered that must be withheld), FC-017. No matrix of *Matrices for every change* applies: no token is removed, no node is handled, and the text judged is a configured header. FC-046: the header is read once per configuration or file.

"Today" is `apply-fix.sh RH8402` on `namespace N;`, or `--diagnostics-only RH0001` for the reported ones. No existing test pins a row unless named.

| Header, filled in | From | Today | After |
|---|---|---|---|
| `/* a */ /*/` | text | `invalid-result` | error: the second comment is not closed, though the text ends with `*/` |
| `/*/ a /*/` | text | `fixed` | valid: one comment |
| `/**/` | text | `fixed` | valid |
| `/** <a */`, `/// <a` | text | `fixed` | valid: a documentation comment with broken XML is still a comment |
| `/* a */ // c */` | text, or `/* {x} */` with `A */ // c` | `fixed` | valid: starts with `/*`, ends with `*/`, comments only |
| `/* a */`, `<<<<<<< x`, `/* c */` on three lines | text | `invalid-result` (CS8300) | error: C# reads a conflict marker, neither code nor directive |
| the directive and `using` rows above | text, value | `fixed` | error |
| `// A`, `B` separated by U+2028 | value | `invalid-result` | error; written directly it is pinned by `HeaderLineWithoutCommentBehindALineTerminatorIsReported` |
| `// X`, `Y` | value inside a value | `invalid-result` | error; with the settings in the other order the header is `// {b}`, valid |
| `// A`, two blank lines | `"// {x}\n"`, `"A\n\n"` | `fixed` | valid (line breaks at the end) |
| `A`; empty | `{header}` | 1 diagnostic each | 1 diagnostic each |
| `{header}` without a setting | text | 2 diagnostics | 2 diagnostics |
| `{header}` with the setting `1` | text | 3 diagnostics | 3 diagnostics |
| `// {fileName}`, and `// {x}` with `x` = `{fileName}` | file `A`+U+2028+`B.cs` | `invalid-result` | reported, no fix; also in front of an old header (RH8402-006) |
| `/* {fileName} */` | the same file | `fixed` | fix offered |
| `// {fileName}` | file `Plain {x}.cs` | `fixed` | fix offered: a brace in the name is no placeholder |

The `#!` position (RH8402-008) with such a name was not run: the runner answers `parse-error` for a `#!` fixture. The tests have `ApplyFileBasedProgramToTestProject` for it.

## Surfaces

| Surface | Must change / must stay / not involved |
|---|---|
| RH0001 (`ConfigurationManager`) | must change |
| RH8402 analyzer | must stay |
| RH8402 code fix | must change: withheld by file name |
| Fix All (RH8402) | must stay; the withheld file is left, the others are corrected |
| `reihitsu-format` | output changes through RH0001 only (CLI-027); no code or spec change |
| Formatter, `Reihitsu.Core`, Playground (reads no `reihitsu.json`) | not involved |
| Rule pages, message text | must stay |
| Tests | RH0001, RH8402 |

## Refuse option

- **Withhold the RH8402 fix for every header that is no comment, RH0001 unchanged.** It needs the same check and saves only its use in RH0001, a few lines. The maintainer chose otherwise (1A).
- **File name:** withholding is already the refusal. The check is the one RH0001-006 needs, so its cost is one condition where the fix registers. No smaller option gives correct results: a check for a line terminator in the name would also refuse `/* {fileName} */`.
- Declaring a shape unsupported: not an option, no formatted code is involved.

## Output questions

_None._ The directive and code rows (item 1) are decided by the rule of 1A, the indented line (item 2) by 3A.

## Internal choices

- **Items 1 to 4 above** as wording changes of the draft: recommended before the tests.
- **RH8402-005 withholds by the form, too**, not only where the result would not compile: `"// {fileName}\n// c"` with a name ending in U+2028 gives an empty line and compiles, and gets no fix. "SHARED-FIX-003 already demands it" is therefore true for most of the class only. Recommended: keep the one check; the input is rare.

## Issue goals

- "No accepted configuration makes the RH8402 fix write anything but comments as the header": keep; met by RH0001-006 and the paragraph in RH8402-005.
- "RH0001-006 states the check", "tests cover the three configurations": keep.
- "The existing RH8402 fix must not write code from a header": keep; that is the file-name case.

## Architecture findings

None exists today. The change creates one shared decision, "is this filled-in text a comment header", used by `ConfigurationManager` and the RH8402 code fix. Today it is a private method of `ConfigurationManager`. A second copy in the code fix would be the finding (FC-015); `Reihitsu.Analyzer` is visible to `Reihitsu.Analyzer.CodeFixes`, so one owner is possible. The same holds for filling in the placeholders, which `CopyrightHeaderTemplateResolver.ResolveHeader` owns.

## Follow-up candidates

- **RH8402: an accepted header that the formatter changes is reported and inserted again after every format.** `"  // a"`: format gives `// a`, RH8402 reports it, and the fix gives

  ```csharp
    // a
  // a
  namespace N;
  ```

  The same was observed for `"\n// a"`, `"/* a */\n  // b\n/* c */"`, and `"/* a */\n\n\n/* c */"`: format the file, then `apply-fix.sh RH8402`, LF and CRLF. Pre-existing, and kept by answer 3A. It drops or alters no user text; each round adds a header. Corpus: no corpus hit (`src/` searched for a `reihitsu.json` with a `copyrightText`; for `thoenissen/Scruffy` this rests on the issue text, which was not checked), so it is one for the deferred register.

No prompt text carried an intended fix, a suspected cause, or a hoped-for verdict.
