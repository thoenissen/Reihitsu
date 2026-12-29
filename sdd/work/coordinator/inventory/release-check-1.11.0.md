# Release check 1.11.0

Read-only check. Nothing in the repository or on GitHub was changed. Worktrees were detached under a scratch directory outside the repository and removed afterwards.

## 1. Checked commit

- **Checked:** `f6e47bf30f4831f7dc0ecf2c3faddac2066ed0af` (`origin/main`, "RH8309: withhold the fix where it would move an attribute value whose quote is not closed (#2532)").
- **Previous tag:** `v1.10.0` (`09564af0`), an ancestor of the checked commit. The range holds 17 squash merges, #2508 to #2532. No dependabot or version bump commits are in it.
- **Shipped project files:** no `.csproj` of Analyzer, CodeFixes, Formatter, Core, or Cli changed. Roslyn and .NET minimums are unchanged.
- **CLI options:** unchanged; `--help` is identical to 1.10.0. The CLI README gains a *Generated files* section (#2510).

## 2. Scope

Rule files changed between the tag and the checked commit (`git diff --name-status v1.10.0 f6e47bf3 -- documentation/rules`):

- **Added:** `RH8310.md`.
- **Modified:** RH6005, RH8001–RH8010, RH8031, RH8035, RH8036, RH8108, RH8401, and `general-notes.md`.
- No rule was removed or renamed.

### Goes into the notes

#### New rule

| ID | Title | Code fix | Fix All | Formatter corrects | PR |
|---|---|---|---|---|---|
| RH8310 | Content after opening tag of nested XML element must be on same line as closing tag | ✔ | ✔ | ✔ | #2523 |

Warning, on by default. The fix has its own title, "Normalize nested XML documentation element text layout".

#### Changes to existing rules

- **Documentation rules judge the documentation the compiler produces (#2511).** RH80xx, RH81xx, RH82xx, RH8306, and RH8309:
  - Malformed XML (`/// <summary>a & b</summary>`) documents nothing, so the "must be documented" rules report the declaration.
  - A `///` comment detached from a later `///` comment by an ordinary comment or a directive does not count.
  - Comments separated only by blank lines are one documentation; RH8309 reports at most once per declaration.
  - Tag names are exact: `<Summary>` and `<x:summary>` are not a summary (RH8204 still accepts any spelling of `<placeholder>`).
  - A partial type has one documentation and one report; documentation in generated parts does not count.
  - RH8031 counts `<inheritdoc>`, included files, later comments, and merged extension blocks.
- **Parameters and text by what the reader sees (#2524).**
  - RH8032, RH8033, RH8101, RH8108: `<PARAM>` or a namespaced `<param>` describes no parameter. RH8101 no longer reports `__arglist`.
  - RH8030, RH8031, RH8104, RH8106, RH8111: empty markup (`<para/>`), XML comments, processing instructions, and invisible characters are no text. Every empty summary is reported.
  - RH8306: an XML comment or processing instruction inside a property summary is no gap between words.
  - Nothing is reported by these ten rules in a part marked `[GeneratedCode]`; a nested part of a marked part counts as generated.
- **RH8401 (#2509).** Reports every `///` comment that documents nothing, also when it holds XML (method body, behind code, in front of a local function or accessor, behind an attribute list, detached by a remark). The fix writes `//`.
- **RH8402.**
  - Reports text behind the header on its last line, such as `// </copyright> extra` (#2512).
  - Expects the header behind a `#!` line, and the fix writes it there (#2519).
  - U+0085, U+2028, and U+2029 count as line breaks (#2512).
- **RH0001 (#2526, #2512).** Checks the header after its placeholders are filled in. It must be only comments, every line `//`, or `/*` … `*/`. A `{header}` placeholder that becomes a comment when filled in is now accepted. Nested placeholders are filled in whatever the order of the settings.
- **Whitespace rules (#2508).**
  - RH5601 reports a tab in front of a later `///` line.
  - RH6004 and RH7302 accept `# region` / `# endregion`.
  - RH6005 reports anything but exactly one space behind `operator`. Its title is now "Operator keyword must be followed by exactly one space".
  - RH6021 reports more than one space, or a tab, around a base-list or constructor-initializer colon.
- **RH5601 and directive text (#2517).** A tab in the text of a directive other than `#region`/`#endregion` (comment, `#warning`/`#error` message, quoted string, unknown pragma, text behind `#:`/`#!`) is no longer reported.
- **Region descriptions starting with `//` (#2525).**
  - RH7301 accepts `#region // Fields` with `#endregion // // Fields` and now offers its fix for a mismatch.
  - RH7306 also reports the `#region` line.
  - RH7308 recognizes `// Methods`, and RH7311 reports a duplicate `// …` description.
- **RH8305 and RH8307 (#2513).** RH8305 no longer reports `<x:summary …>` or `<summary xmlns="urn:x">`. RH8307 reports a wrongly cased or namespaced inline tag whose content spans lines.
- **Directive lines that may be string text in another build (#2528).** RH5601, RH5602, and RH5604 do not report them.

#### Safer code fixes

- **Incomplete tags (#2530).** RH8107, RH8202, and RH8204 offer no fix for an element with an incomplete tag (`<returns>Nothing</returns the file`), or for a start tag directly in front of `*/`. Before, these fixes deleted the text behind the tag.
- **RH8204 (#2527).** No fix where removing `<placeholder>` would join `/` or `*` characters.
- **RH8309 (#2532).** No fix where sorting would move an element with an unclosed attribute quote, typographic quotes included.
- **RH8107 and RH8202 (#2511).** No fix where removing the element could change which comments count as documentation.
- **RH8401 (#2509).** No fix where it could change a declaration's documentation, and none for a comment with XML in a file with a conditional directive.
- **RH8402.** No fix for a file whose own name breaks the header (#2526), or behind `#!` when the old header shares its line with code (#2519).
- **Directive lines in uncompiled code next to `@"`, `@$"`, `"""` (#2528).** No code fix changes them. RH3201, RH7301–RH7303, RH7306, and RH7310 report but offer no fix there, and a rename is not offered where it would change one.
- **Tabs (#2508, #2517, #2528).**
  - A tab in front of a later `///` line now withholds other fixes in the file, like every tab RH5601 reports.
  - A tab RH5601 no longer reports (directive text, string-like directive lines) no longer withholds them.
- **RH5404 family (#2528).** A fix that lays out a construct moves an `#endregion` line with its part.

#### Formatter

- **Region names.**
  - Tabs in `#region`/`#endregion` text become four spaces (#2517).
  - A description starting with `//` is kept (#2525). Before, `#region // Fields` lost its name. Now the result is `#region // Fields` … `#endregion // // Fields`.
- **Directive lines in uncompiled code of a file with `@"`, `@$"`, or `"""` are left as written (#2528).** Before, they were rewritten, which changed the string in the other build.
- **Documentation tag names are case-sensitive and namespace-aware (#2513).**
  - `<Summary>Text</Summary>` on one line stays on one line; before, it was expanded like `<summary>`.
  - `<B>` or a namespaced inline tag is laid out like an unknown element.
- **A tab in front of a later `///` line** of a comment that documents nothing becomes four spaces (#2508).

#### CLI

- **Generated files (#2510).**
  - `generated_code` from `.editorconfig` is followed: `false` formats a `*.g.cs` or `<auto-generated>` file, `true` skips any file.
  - The header marker counts only in lower case and in a `//` or `/* */` comment, so `// <Auto-Generated/>` and `/// <auto-generated/>` files are now formatted.
  - `*.generated.cs` and `TemporaryGeneratedFile_*.cs` are skipped.
  - The prompt threshold counts by the same decision.
- **New exit code `2` cases.**
  - An unreadable `.editorconfig`, or one with an invalid section header (#2510).
  - A `reihitsu.json` whose filled-in header is not only comments (#2526, #2512).

#### Bug fixes

- #2525: the formatter no longer deletes a region name that starts with `//`.
- #2528: the formatter no longer changes the value of a verbatim or raw string in another build.
- #2530, #2527, #2532: the RH8107/RH8202/RH8204/RH8309 fixes no longer delete or corrupt comment text.
- #2526: the RH8402 fix no longer writes code from a header configuration.

### Stays out

| Category | PRs |
|---|---|
| Tests only | #2518 |

The Playground also follows #2510; it ships in neither package nor CLI.

## 3. Probes

The checked CLI and the v1.10.0 CLI (Release builds) ran with `--dry-run`/`--check`, and the checked commit's `scripts/apply-fix.sh` ran every fixture under LF and CRLF. Inputs were under the scratch directory (deleted).

### CLI probes

| # | Input (essence) | 1.11.0 (checked) | 1.10.0 | Spec / PR | Verdict |
|---|---|---|---|---|---|
| C01 | `// <Auto-Generated/>` header | formatted | skipped (generated) | SHARED-GEN-002, #2510 | good |
| C02 | `/// <auto-generated/>` header | formatted | skipped | SHARED-GEN-002 | good |
| C03 | `name.generated.cs` | skipped | formatted | SHARED-GEN-001 | good |
| C04 | `TemporaryGeneratedFile_x.cs` | skipped | formatted | SHARED-GEN-001 | good |
| C05 | `// <auto-generated/>` header | skipped | skipped | SHARED-GEN-002 | good |
| C06 | `generated_code = false` with `Model.g.cs` and a header-marked file | both formatted | both skipped | CLI-007, CLI-028 | good |
| C07 | `generated_code = true` on an ordinary file | skipped | formatted | CLI-028 | good |
| C08 | `[*.cs] true` then `[Model.cs] false` | formatted | formatted | CLI-028 table | good |
| C09 | `.editorconfig` with `[[z-a].txt]` | exit 2, `Error: …/.editorconfig: the file could not be read (Invalid pattern …)` | formatted | CLI-028, #2510 | good (new exit 2) |
| C10 | `reihitsu.json` header `/* a */\n#nullable enable\n/* c */` | exit 2, RH0001 message | formatted | #2526 | good (new exit 2) |
| C11 | `#region // Fields` … `#endregion // Fields` | `#endregion // // Fields`, `#region` line kept | `#region` name deleted | #2525 | good |
| C12 | tab in `#region Fi→elds` | tab replaced on both lines | tab kept | FMT-TAB-002, #2517 | good |
| C13 | `#region   Later` inside `@"…"` under `#if NEVER` | left as written | rewritten (string value changed) | FMT-PIPE-044, #2528 | good |
| C14 | one-line `<Summary>Text</Summary>` | kept on one line | expanded | #2513 | good |
| C15 | multi-line `<Summary>` and `<B>` | laid out like an unknown element | `<B>` kept | #2513 | good |
| C16 | `int a = 1; /// <summary>x</summary>⏎→/// more` in a body | tab → four spaces | tab kept | #2508 | good |
| C17 | `<remarks><para>First⏎second</para></remarks>` | `<para>` laid out on its own lines | same | RH8310-005 (formatter unchanged) | good |
| C18 | `# region Fields` | `#region Fields` / `#endregion // Fields` | same | — | good |
| C19 | ordinary documented class with `=> a; // note` | only the pre-existing body/final-newline changes, the same in both | same | — | good (ordinary code untouched) |
| C20 | file starting with `#!` | skipped for syntax errors | same | pre-existing; the parser needs the file-based-program feature | not a change |

**Idempotency:** I wrote the CLI probes twice. The second write changed nothing. `--check` then reported `0 of 13 file(s) need formatting` (2 skipped as generated, 1 with syntax errors).

### `apply-fix.sh` probes

Each fixture ran under both the LF and the CRLF arm.

| Rule | Fixture | Result | Expected / spec |
|---|---|---|---|
| RH8310 | `<remarks><para>First⏎second</para>` | fixed, 1 iteration, to the formatter's layout | RH8310-001, -005 |
| RH8310 | `<list><item><description>One⏎two</description></item>` | fixed; `<item>` and `<description>` each on own lines | RH8310-001, -004 |
| RH8310 | indented `<list type="table">` with `<term>` and a wrapped `<description>` | fixed, indentation kept; same as the CLI | RH8310-005 |
| RH8310 | `<code>if (x)⏎    M();</code>` nested | fixed (`<code>` itself is reported) | RH8310-003 |
| RH8310 | `See <seealso cref="C">the⏎type</seealso> for more.` | fixed; same as the CLI | RH8310-001 example |
| RH8310 | `<EM>First⏎second</EM>` | fixed | RH8310-003 |
| RH8310 | `</para><para>` adjacent | fixed in 2 iterations, `</para><para>` stays joined (the CLI splits it) | RH8310-005, PR review note |
| RH8310 | `[Obsolete]` member; trailing spaces on the start line | fixed | — |
| RH8310 | ordinary documentation: `<para>` on own lines, one-line `<para>`, one-line `<item>`, wrapped top-level `<param>`, `<see>`/`<c>` | no-diagnostic | RH8310-002 |
| RH8310 | inline `<b>` over two lines; `<para>` inside `<code>`; end tag behind the last content line; top-level `<summary>`; `//` comments | no-diagnostic | RH8310-002, -003 |
| RH8310 | `/** */` comment; comment with an unclosed `<br>`; `///` in a method body | no-diagnostic | RH8310-003 |
| RH8401 | `/// note <c>x</c>` in a method body | fixed to `// note <c>x</c>` | #2509 |
| RH8401 | same, file holds `#if DEBUG` | no-fix-offered | #2509 |
| RH8401 | ordinary documented method with `// note` | no-diagnostic | — |
| RH8204 | `a*<placeholder>/ b</placeholder>`; `<placeholder / the file`; ordinary `<placeholder>the</placeholder>` | first two withheld, the ordinary one fixed to `Reads the file` | #2527, SHARED-DOC-029 |
| RH8107 | `<returns>Nothing</returns the file` and a complete `<returns>` on `void` | incomplete withheld; complete removed | #2530 |
| RH8202 | `<value>x</value the file` and a complete `<value>` | incomplete withheld; complete removed | #2530 |
| RH8309 | `<summary x="1 the text` behind `<returns>`; an ordinary misordered pair | unclosed withheld; ordinary sorted | RH8309-010 |
| RH5601 | tab in front of a later `///` line | fixed to four spaces | #2508 |
| RH5601 | tab in `#pragma … //→comment` and `#warning a→b` | no-diagnostic | #2517, RH5601-002 |
| RH5601 | `#region→A` inside `@"…"` under `#if NEVER` | no-diagnostic (1.10.0: 2 diagnostics) | #2528 |
| RH7301 | `#region A` / `#endregion B` inside `@"…"` under `#if NEVER` | reported, no-fix-offered | #2528 |
| RH7301 | `#region // Fields` / `#endregion // Fields` | fixed to `#endregion // // Fields` | #2525 |
| RH6005 | `operator  +` | fixed to one space; `operator -` untouched | #2508 |
| RH6021 | `class C  :  B` | fixed to `class C : B`; `class D : B` untouched | #2508 |
| RH6004, RH7302 | `# region Fields` / `# endregion` | no-diagnostic | #2508 |
| RH8402 | `// Copyright (c) Example. extra`; missing header; correct header | first two fixed, correct one no-diagnostic | #2512 |
| RH8402 | standard `<copyright file="{fileName}" …>` header, correct | no-diagnostic | — |
| RH8402 | `#!` files | parse-error in the runner (it cannot parse `#!`); not probed | #2519, covered by its tests |
| RH0001 | `/* a */\n#nullable enable\n/* c */`; `// {company}\n// c` with `A\n` | reported | #2526 |
| RH0001 | `"{header}"` with `"// A"`; plain `//` header; standard header | no-diagnostic | #2526 |
| RH8001 | `<summary>a & b</summary>`; `<Summary>Upper.</Summary>` | both reported | #2511 |
| RH8001 | `/// <summary>` then `// Note` then the class; well-formed summary | not reported (an ordinary comment that only follows the documentation does not detach it) | SHARED-COMMENT-001 |
| RH8030 | `<summary><para/></summary>` / `<see cref="A"/>` / text | only the first reported | #2524 |
| RH8101 | `<PARAM name="a">` | reported; `<param name="b">` not | #2524 |
| RH8305 | `<x:summary xmlns:x="urn:x">` | no-diagnostic | #2513 |

No fixture ended as invalid-result, analyzer-failure, not-converged, no-progress, or line-ending-drift.

## 4. Corpus

The corpus was shallow clones (`--depth 1`) of the same repositories as in 1.10.0: thoenissen/Scruffy `0a4f3f0514e6` (the same commit), serilog/serilog `f951c20cbccf`, and jbogard/MediatR `1fad4c7a35c8`. Both CLIs formatted separate copies of each in write mode with `--force`.

| Repo | Exit (1.11 / 1.10) | Files formatted (1.11 / 1.10) | Generated skipped (1.11 / 1.10) | Refused (1.11 / 1.10) | Files differing between versions | `--check` after the 1.11 write |
|---|---|---|---|---|---|---|
| Scruffy | 0 / 0 | 155 / 155 of 965 | 97 / 97 | 0 / 0 | 0 | 0 files need formatting |
| serilog | 2 / 2 | 754 / 754 of 815 | 8 / 8 | 8 / 8 (identical list and messages) | 0 | 0 files need formatting (exit 2 from the 8 refusals) |
| MediatR | 2 / 2 | 141 / 141 of 160 | 0 / 0 | 1 / 1 (identical) | 0 | 0 files need formatting |

- **No output difference.** `diff -r` of the two write results is empty on all three repositories. None of them holds a `//` region description, a tab in a region name, a directive line inside a verbatim string in uncompiled code, a wrongly cased summary tag, or a differently decided generated file.
- **No new refusal, and no new exit 2.** None of the repositories has an `.editorconfig` problem or an RH0001 header problem.
- **Idempotency** holds on all three repositories.

**New and widened rules on real code.** I ran `apply-fix.sh --diagnostics-only` in batches of 80 files over all 2,045 `.cs` files. Every batch parsed, with no analyzer failure.

| Corpus | RH8310 | RH8401 |
|---|---|---|
| Scruffy (1,062 files) | 0 | 0 |
| serilog (823 files) | 0 | 0 |
| MediatR (160 files) | 0 | 0 |

## 5. Formatter completeness

`scripts/trivia-free.sh` with its default corpora on the checked commit:

| Corpus | 1.11.0 (checked) | 1.10.0 (release check) | v1.10.0 on today's corpora |
|---|---|---|---|
| src/ | 990 / 1060 (93.4 %) | 981 / 1050 (93.4 %) | 990 / 1060 (93.4 %) |
| Scruffy @0a4f3f0514e6 | 851 / 958 (88.8 %) | 851 / 958 (88.8 %) | 851 / 958 (88.8 %) |
| **Total** | `TRIVIA-FREE: 1841 / 2018 passed (91.2 %), 6423 accepted gaps` | `TRIVIA-FREE: 1832 / 2008 passed (91.2 %), 6363 accepted gaps` | `TRIVIA-FREE: 1841 / 2018 passed (91.2 %), 6423 accepted gaps` |

The `src/` corpus grew from 1,050 to 1,060 measured files; Scruffy is at the same commit. On today's corpora, v1.10.0's tool and formatter give exactly the checked commit's numbers. The formatter's completeness is unchanged in this release, which fits a release about documentation comments, directives, and generated-file detection.

## 6. Self-hosting

`scripts/format.sh --check src tests` on the checked commit exits 0: `0 of 2667 file(s) need formatting.`

## 7. Verdict

| Feature | Verdict | Evidence |
|---|---|---|
| RH8310 (new) | good | 13 fixture shapes; fix equals the CLI layout; 0 reports on 2,045 corpus files |
| Documentation rules read compiler documentation (#2511) | good | RH8001 probes |
| Parameters and text by what the reader sees (#2524) | good | RH8030, RH8101 probes |
| RH8401 widened (#2509) | good | probes; 0 corpus reports |
| RH8402 text behind header (#2512) | good | probes |
| RH8402 behind `#!` (#2519) | good | not probed (runner cannot parse `#!`); PR tests |
| RH0001 filled-in header (#2526) | good | RH0001 probes, C10 |
| Tabs before later `///`, repeated spaces, `# region` (#2508) | good | C16, RH5601/RH6005/RH6021/RH6004/RH7302 probes |
| Tabs in region names, directive text (#2517) | good | C12, RH5601 probe |
| `//` region descriptions (#2525) | good | C11, RH7301 probe |
| Directive lines that may be string text (#2528) | good | C13, RH5601/RH7301 probes |
| Tag-name case sensitivity in the formatter (#2513) | good | C14, C15, RH8305 probe |
| Generated-file decision in the CLI (#2510) | good | C01–C09; identical generated counts on the corpus |
| Fix withholds: RH8204 (#2527), RH8107/RH8202/RH8204 (#2530), RH8309 (#2532) | good | probes |
| Formatter completeness | good | unchanged on the same corpora |
| Self-hosting | good | exit 0 |
| Idempotency | good | probes and 3 corpora |

No gaps or blockers: 17 good, 0 gap, 0 blocker.

### Heads-up lines for the notes

- **New rule, Warning and on by default.** RH8310 "Content after opening tag of nested XML element must be on same line as closing tag" (fix and Fix All; the formatter already writes this layout). It reported nothing on Scruffy, serilog, or MediatR.
- **Generated files are decided as the compiler does.** `reihitsu-format` now follows `generated_code` in `.editorconfig`. It formats files headed `// <Auto-Generated/>` or `/// <auto-generated/>`, which it skipped before. It skips `*.generated.cs` and `TemporaryGeneratedFile_*.cs`. Remedy for a file that should stay untouched: `generated_code = true` for it in `.editorconfig`.
- **New exit code 2 cases.**
  - An `.editorconfig` that cannot be read or holds an invalid section header stops the run before any file is touched. Remedy: fix or remove the file.
  - A `reihitsu.json` `copyrightText` whose filled-in header is not only comments is now an RH0001 error, for example a directive between `/* */` comments or a value that leaves an empty `//` line. `reihitsu-format` stops with exit code 2. Remedy: make every header line a comment.
- **Documentation rules report code they did not report before.**
  - Malformed XML documentation and `<Summary>`-style tags no longer document a declaration, so RH80xx reports it.
  - Empty markup such as `<para/>` is no text (RH8030, RH8031).
  - `<PARAM>` no longer describes a parameter.
  - RH8401 reports `///` comments with XML that document nothing.
  - RH8402 reports text behind the header's last line.
  - RH5601, RH6005, and RH6021 report more whitespace.
- **One-time formatter diff only in rare shapes:**
  - region names with a tab or a `//` description;
  - a one-line `<Summary>`, now kept;
  - wrongly cased inline tags;
  - a tab before a later `///` line.

  On Scruffy, serilog, and MediatR the output is byte-identical to 1.10.0.
- **More fixes are withheld:**
  - RH8107, RH8202, RH8204, and RH8309 around incomplete tags or unclosed quotes;
  - RH8401 in files with `#if`;
  - region fixes on directive lines in uncompiled code next to a verbatim or raw string.
- **Unchanged:** CLI options, Roslyn and .NET minimums, and shipped dependencies.

## 8. Findings

None. The check found no gap or blocker.

Notes for the notes writer, not findings:

- RH8310's fix leaves two adjacent reported elements joined as `</para><para>` until the file is formatted, as #2523's review notes state. This is intended (RH8310-005); the CLI splits them.
- Leave #2518 (tests only) out. #2510's Playground part needs no mention.
