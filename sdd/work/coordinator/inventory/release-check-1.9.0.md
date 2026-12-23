# Release check 1.9.0

Read-only check. Nothing in the repository or on GitHub was changed; this file is the only output.

## 1. Checked commit

- Checked: `51ea99d0f8a590fc65969ff8d18b7fa299d61a20` (`origin/main`, "Formatter: wrap long lines at operators, conditional expressions, patterns, collections, and base lists (#2431)").
- Previous tag: `v1.8.0` = `5007f25fe2f64766bfc5b16d104cb4e2f40f73fe`, an ancestor of the checked commit. The checkout is not shallow.
- Both were built with `scripts/build.sh` (Release, .NET 11.0.101). The build passed on both.
- Milestone 17 has 81 closed issues. One issue is still open: the umbrella #2176 (wrap lines by width), whose last done-when this check answers in section 5. The range has 64 squash-merged PRs (no dependabot PRs and no version bump). None of them is on the milestone, so the range itself is the source, as `/generate-release-notes` §1 says.

## 2. Scope (sorted by `/generate-release-notes` §1–2)

No rules were added, removed, or renamed (`git diff --name-status v1.8.0..51ea99d0 -- documentation/rules` lists only modifications). No target framework or dependency changed in the shipped projects. `Reihitsu.Cli` gained a project reference to `Reihitsu.Analyzer`, so RH0001 checks `reihitsu.json`. Both packable projects write their package only when `GenerateNuGetPackagesOnBuild` is not `false`, and the release workflow is unchanged.

### Goes into the notes

**Main theme: wrapping by width**
- #2308: `reihitsu.json` gets `formatting.maximumLineLength` (1..2147483647, default 150). RH0001 validates the new section. The CLI gets `--max-line-length <n>`: the last value wins, and with it no `reihitsu.json` is read. Code fixes pass no limit and never wrap a line because of its length.
- #2423: a line over the limit is wrapped at member-access chains (2 or more calls), argument lists, parameter lists, and `orderby` orderings, outermost first and fully. A multi-line primary-constructor parameter list puts the base list on its own `:` line, also within the limit.
- #2431: more places to wrap: binary and logical operators (the operator leads the line), `? :`, `or`/`and` patterns, collection expressions, list, positional and property patterns, array initializers, and base lists. A construct the author broke in part is broken completely once one of its lines is too long. `for` headers are one line, or one part per line. Tuples and the left side of a deconstruction stay on one line, also over the limit. A comparison with `null`, `true`, `false`, or a number, a single-element construct, a tuple type, and an operator in an index or an array size are never broken.

**Other formatter output**
- #2307 spacing: no space in front of an argument list or element access, none between `typeof`/`default`/`sizeof`/`checked`/`unchecked` and `(`, none around `::`. One space inside one-line initializer and property-pattern braces. One space behind a modifier in front of a tuple type, and in front of a switch expression's `switch`. A tight range `..`. One space behind `when`. A function pointer's `<>` and an explicit interface member's dot are tight.
- #2425: no space in front of declaration, type, and attribute brackets (`int [] a` becomes `int[] a`, `void N ()` becomes `void N()`). One space behind a spread or slice `..` (`[..arr]` becomes `[.. arr]`).
- #2375: one space behind a label's colon (`J:M(x);` becomes `J: M(x);`, `case 1:;` becomes `case 1: ;`). `ref (int, int)`. RH6003 no longer reports `case 1: ;` or `L: ;`.
- #2309 blank lines: between members, between field groups (const, static, instance, events), behind usings and a file-scoped namespace, and between braced switch sections. A blank line between two undocumented fields of one group is removed.
- #2378: a deconstruction declaration counts as a local declaration. RH5029 and RH5021 report more, and the formatter adds the blank line.
- #2402: `orderby` orderings are joined on one line. `int⏎? n`, `int⏎* p`, and `List⏎<int>` are joined, and so are a generic method call's type arguments.
- #2382: `yield⏎return`, `goto⏎case`, `using⏎static` and similar keyword splits are joined. So are a range's or spread's `..` and a declaration's or directive's `;` that stood alone on its line.
- #2383: an unbraced `while`/`for`/`foreach`/`using`/`lock`/`fixed`/`do` body moves to its own line. A statement behind a label is laid out from the label.
- #2376: the `=>` of every kept expression-bodied member is laid out the same way, and goes below a `where` clause or a `: base(...)`/`: this(...)` initializer.
- #2374: `a[1 ..⏎..2]` gives `a[1.. ..2]`, no longer the unparsable `....`. The RH3002 fix had the same defect and is fixed too.

**New refusals (exit code 2, file unchanged; `--suppress-unsupported` turns them into warnings)**
- #2402: a comment, directive, or disabled text in front of the `?`, `*`, or `<` of a type.
- #2382: a comment or directive in the keyword gaps and `..` gaps above, and a comment in front of a declaration's `;`.
- #2308: when any nearest `reihitsu.json` has an RH0001 problem in any section (an unknown section or setting, an invalid value) or cannot be read, the whole run stops before any file is read: `Error: <path>: <problem>`, exit 2. Probe: `{ "unknownSection": {…} }` passes on v1.8.0 and gives exit 2 at the checked commit. Remedy: fix the file, or pass `--max-line-length`, which skips reading `reihitsu.json`.

**Code fixes**
- Withheld on newly refused shapes: RH3209, RH3210, RH5401, RH5408, RH5110 (#2382, #2402). Also RH5403 and RH3208 with a comment directly in front of a label (#2383), and RH5110 with a tab in front of kept multi-line code (#2376). The diagnostic is still reported.
- Now offered: RH5401 and RH5419 where only a wrapped `;` or a type gap kept the member on several lines (#2382, #2402).
- Changed output: RH5403 lays out from the label (#2383). RH5110 puts the `=>` below the last constraint clause (#2376). Fixes that format through the formatter write the new spacing, blank lines, and `for`/tuple layout. They never wrap by length.

**Documentation users see (one sentence at most)**
- Rule pages: #2367 drops withheld-fix sentences, #2415/#2426 state which declarations count as private, and #2428 removes exception lists. CLI and package READMEs describe the wrap (#2423, #2431). "No rule changes."

### Stays out
- Scripts and tooling: #2433, #2419, #2427, #2391, #2388, #2368, #2411, #2369, #2310 (trivia-free accepted gaps), #2420, #2392, #2413.
- Tests: #2373, #2351, #2394, #2396, #2385, #2401, #2400, #2404, #2405, #2408, #2384.
- Specs, sdd, and the register: #2437, #2438, #2435, #2406, #2407, #2409, #2364, #2365.
- Squad and `.claude`: #2347, #2348, #2349, #2350, #2352, #2354, #2432.
- Refactoring, dead code, build and CI: #2393, #2434, #2366, #2395, #2377, #2424, #2387, #2386, #2414 (Playground unchanged).

## 3. Probes

Inputs are under `scratchpad/rc/probes`. Each was run through the checked CLI with `--max-line-length 80` and at the default limit, and compared with the v1.8.0 CLI. The specs are in `sdd/specs/formatter/line-breaks.md`. Every row matched its spec unless the row says otherwise.

| # | Input (over 80 unless noted) | Result | Spec |
|---|---|---|---|
| 1 | `source.Where(…).Select(…).OrderBy(…).ToList()` | breaks behind the first call, aligned at the dot | FMT-BREAK-082 |
| 2 | `Register(a, b, c, d)` | one argument per line, under the first | FMT-BREAK-083 |
| 3 | method with 4 parameters | one parameter per line | FMT-BREAK-083 |
| 4 | `from c in cs orderby a, b, c select c` on one line | orderings stacked; `select` stays behind the last ordering (see Finding 1) | FMT-BREAK-088 |
| 5 | `a && b && c \|\| d`, `a + b + c + d` | the operator leads each line | FMT-BREAK-089 |
| 6 | `x ? F(u) : G(u, c)` | `?` and `:` lead their lines | FMT-BREAK-091 |
| 7 | `is string or int or …` | one combinator per line | FMT-BREAK-092 |
| 8, 12, 13, 10 | collection expression, list pattern, positional pattern, property pattern | one element per line, closing delimiter on its own line | FMT-BREAK-093 |
| 9 | `new int[] { … }` | one element per line | FMT-BREAK-095 |
| 11 | class with 5 base types | stacked under the first | FMT-BREAK-096 |
| 26 | primary constructor plus base arguments | parameter list breaks first, then `: Base(…)` on its own line | FMT-BREAK-081/087 |
| 22 | long `for` header | one part per line | FMT-BREAK-099 |
| 25 | `case Person { … } p when …:` | the pattern breaks before the guard, and the section gets braces | FMT-BREAK-098 |
| 15 / 16 / 17 | lines of exactly 80, 79, and 81 characters | 80 and 79 unchanged, 81 wrapped | FMT-BREAK-077 |
| 18 | long string literal with no break point | unchanged | FMT-BREAK-077 |
| 20 | long tuple | unchanged | FMT-BREAK-100 |
| 21 | `a.B.C.D.Value == null` | unchanged | FMT-BREAK-090 |
| 23 | long attribute | unchanged | FMT-BREAK-084 |
| 24 | `arr[arr.Length - 1]` | unchanged | FMT-BREAK-101 |
| 19 | ordinary documented class | unchanged, the same as v1.8.0 | — |
| 27 | `[..arr]`, `int [] b = new int [3]`, `[1, ..var rest]`, `void N ()` | `[.. arr]`, `int[] b = new int[3]`, `[1, .. var rest]`, `void N()`; `arr[..1]` stays tight | FMT-SPACE (#2425) |
| default 150 | all 27 probes | identical to v1.8.0 output, except probe 27 (spacing) | — |
| idempotency | `--check` after the write, at 80 and at 150 | exit 0; a second write gives byte-identical output | — |
| config | nearest `reihitsu.json` (60 in `a/`, 150 at the root) | `a/sub` wrapped at 60, `b/` and the root unchanged | CLI-026 |
| override | `--max-line-length 80` | wraps everywhere, including below the 60 file | CLI-025 |
| invalid | `maximumLineLength: 0`, an unknown setting, an unknown section | `Error: <path>: …`, exit 2; with `--max-line-length`, exit 0 | CLI-027 |
| CLI values | `--max-line-length 0` and `abc` | "Invalid value … Expected a whole number of 1 or more.", exit 2 | CLI-025 |
| other formatter changes | unbraced `while`/`foreach`/`do`, `orderby n,⏎-n`, `int⏎?`, `List⏎<int>`, `Empty⏎<int>()`, `yield⏎return`, `J:M2(1)`, `case 1:;break;`, deconstruction, field groups, members | all as in the PR summaries; v1.8.0 kept them | #2383, #2402, #2382, #2375, #2378, #2309 |

Code fixes, run with `scripts/apply-fix.sh` under LF and CRLF:
- RH3202: an expression body that becomes a 160-character statement is not wrapped. A code fix never wraps (SHARED-FIX, #2308).
- RH3002: `[..(a)]` gives `[..a]`. RH3002 (the code-fix requirement at spec line 1393) inserts a space only where the tokens would merge. The formatter would then write `[.. a]`. This matches the spec, so it is not a finding.
- RH5403 with a label: `L: if (a) { … }` lays out the braces under the label (#2383).
- RH5029 and RH5021 (`--diagnostics-only`): both report `var (b, c) = t;`.
- RH6003: `case 1: ;` and `L: ;` are not reported.
- RH5401: my fixture `int⏎? Value => 1;` did not reproduce (`no-diagnostic`). Not investigated further; nothing is concluded from it.

## 4. Corpus

Shallow clones: `thoenissen/Scruffy` 6ec38e3 (1057 `.cs` files, its own `reihitsu.json` with a `design` section only), `serilog/serilog` f951c20 (823), and `jbogard/MediatR` 1fad4c7 (160). Each was written with the v1.8.0 CLI and with the checked CLI (`--force`, default limit), and the two outputs were diffed.

| Corpus | v1.8.0 changed | checked changed | refusals | files differing | hunks (classified) |
|---|---|---|---|---|---|
| Scruffy | 0 / 960 | 152 / 960 | none on either | 152 | 436 width wraps, 5 tuple joins |
| serilog | 732 / 815 | 741 / 815 | 8 unsupported on both, the same files | 207 | 217 width wraps, 140 blank lines (#2309), 26 spacing (`{ … }` initializer braces, `[.. x]`) |
| MediatR | 139 / 160 | 141 / 160 | 1 unsupported on both, the same file | 42 | 84 width wraps, 75 blank lines, 8 spacing (`M<T>(x)`), 1 operator-chain completion |

- **Token check.** No hunk in any corpus changes a token: whitespace only.
- **Idempotency.** `--check` with the checked CLI after its own write run reports `0 of N file(s) need formatting` in all three corpora. The skip counts are unchanged: no new syntax errors and no new skips.
- **Expected differences.** Width wraps (argument and parameter lists, chains, `==` against `typeof(…)`, completion of a partly wrapped `+` chain in MediatR `LicenseAccessor.cs`), blank lines between properties and between field groups, `[.. x]`, `{ a, b }`, `Name<T>(x)`.
- **Spec-conformant but visible: tuple joins.** Scruffy has 5 author-wrapped tuples (for example `GuildExportService.cs:677`, `DiscordMessageStatisticsPage.razor.cs:688`) that are joined into lines of up to about 230 characters. The maintainer decided this in FMT-BREAK-100. Heads-up.
- **Spec-conformant but visible: disabled branches.** The active branch is wrapped, the inactive `#if` branch keeps its long line (serilog `MessageTemplateProcessor.cs:30/32`). The formatter never touches disabled text.
- **Suspicious.** None found.
- **Remaining over-long lines in the checked output.** The heuristic break-point detector (`scratchpad/rc/tools/bp/bp.cs`) found 701/404/118 lines over 150 characters (v1.8.0 output: 975/647/199). In formatted files, none of them has a break point. The 71 flagged lines are all in files the formatter did not format: refused files (serilog `RequestLoggingMiddleware.cs`, `ObjectArgumentValue.cs`, `RollingFileSink.cs`, `LoggerConfigurationExtensionsTests.cs`, MediatR `ServiceRegistrar.cs`) or generated protobuf files.

## 5. Formatter completeness

Run with `scripts/trivia-free.sh` and its default corpora on the checked commit:

- `src/`: passed 953 / 1018 (93.6 %), 2 excluded for directives.
- Scruffy (6ec38e3f7408): passed 848 / 953 (89.0 %), 1 generated, 7 excluded for directives.
- **`TRIVIA-FREE: 1801 / 1971 passed (91.4 %), 6082 accepted gaps`**
- v1.8.0, as kept: `TRIVIA-FREE: 10 / 1868 passed (0.5 %)` (src 5/983, Scruffy 5/885).

Same tool on both sides: the checked tool changed the measurement with #2310 (accepted gaps). To compare like with like, I also measured the v1.8.0 tag with the checked commit's `scripts/trivia-free*`, `scripts/lib`, and `src/Reihitsu.Tooling`. This needed `FileSelection.cs`, `LanguageVersionValue.cs`, `Diagnostics/ToolLanguageVersionOption.cs`, and the `InternalsVisibleTo("Reihitsu.Tooling")` line copied into the v1.8.0 CLI. These are helper types only; the v1.8.0 formatter itself was unchanged. Result: `TRIVIA-FREE: 10 / 1939 passed (0.5 %), 5695 accepted gaps` (src 5/986, Scruffy 5/953). **The jump to 91.4 % is the formatter's work in this release, not the new acceptance rule.**

The largest remaining differing classes are authored layout against derived layout:
- `blank-missing in EnumDeclaration` (136 in src, 274 in Scruffy).
- `blank-missing in Block` and `break-missing in LogicalAnd/Conditional/LogicalOr/SimpleMemberAccess` in Scruffy: the author's wraps and blank lines that the formatter keeps.
- `indent in ObjectInitializer/AnonymousObjectCreation` in Scruffy.

A spot check of `indent in LogicalOrExpression`, `break-extra in SimpleMemberAccessExpression`, and `break-extra in EqualsExpression` showed the same pattern each time. The authored form fits because its author wrapped an inner construct. The trivia-free form wraps the outermost break point instead. Both follow FMT-BREAK-077/079 ("wraps on lines that fit are kept"), so neither is a defect.

**Umbrella #2176.** I rebuilt the formatter output of the measurement: the trivia-free form M of every measured file, formatted with `FormatSyntaxTree` at 150, using the tool's own `TriviaFreeMinifier` and `TriviaFreeCommentRemover`. That gives 1018 + 953 files, matching the measured counts. They hold 1107 lines over 150 characters: 351 in 140 src files and 756 in 124 Scruffy files. I classified every line with the break-point detector, which encodes the break-point list of FMT-BREAK-077 and the exclusions 084/085/090/094/097/100/101, and checked about 45 lines by hand:

| Reason | src | Scruffy |
|---|---|---|
| An element or operand on a line of its own in an already broken construct, too long by itself (deep column; for example a parameter with a default value, a lambda whose body has only single-argument calls) | 155 | 434 |
| Long string literal, interpolated string, or verbatim SQL text | 36 | 174 |
| Tuple expression or tuple type (FMT-BREAK-097/100), for example switch arms `X x => (x.A, x.B, x.C)` | 48 | 16 |
| Other with no break point: chains with one call (`await RunSubElement<A, B>().ConfigureAwait(false)`), a single base type with long type arguments, nested single-argument calls, single-subpattern recursive patterns | 112 | 132 |
| **Has a break point** | **0** | **0** |

**YES: the trivia-free measurement shows no over-long line where a break point exists.** This holds for every line by the detector and for every line in the hand-checked sample. The detector is a heuristic re-implementation of the spec list, not the formatter's own logic. It caught every planted case in a sanity file (an argument list, a chain with 3 calls) and correctly treated a tuple as no break point.

## 6. Self-hosting

`scripts/format.sh --check src tests` on the checked commit, at the default limit (the root `reihitsu.json` has only `design.maximumTypeLines`): **`0 of 2437 file(s) need formatting`, exit 0. It passes.** The worktree stayed clean.

## 7. Verdict

| Feature | Verdict | Evidence |
|---|---|---|
| `maximumLineLength`, `--max-line-length`, RH0001 `formatting` section | good | probes for config, override, invalid values, and the exact limit |
| Wrap: chains, argument and parameter lists, `orderby` (#2423) | good | probes 1–4 and 17; corpus |
| Wrap: operators, `? :`, patterns, collections, initializers, base lists, `for`, tuples (#2431) | good | probes 5–13, 20–26; corpus; #2176 YES |
| Never wrapped (literal comparison, single element, tuple type, index operator, attribute, interpolation) | good | probes 18, 20, 21, 23, 24 |
| Idempotency | good | probes; 3 corpora `--check` give 0 files |
| Spacing (#2307, #2425, #2375) | good | probe 27; corpus spacing hunks |
| Blank lines (#2309, #2378) | good | probe q1; 215 corpus hunks |
| Joins (#2402, #2382, #2376, #2383, #2374) | good | probe q1 |
| Code fixes (never wrap, RH3002, RH5403, RH6003, RH5029, RH5021) | good | apply-fix runs |
| One-line query clauses after an `orderby` wrap | gap, minor and spec-conformant | Finding 1 |
| Formatter completeness | good | 0.5 % → 91.4 % on the same tool |

No blockers.

**Heads-up lines for the notes**
- The first format with 1.9.0 re-wraps every line over 150 characters, and changes blank lines, spacing, and joins. On Scruffy, which v1.8.0 leaves unchanged, 152 of 960 files change. Set `formatting.maximumLineLength` in `reihitsu.json`, or pass `--max-line-length`, to choose another limit.
- A `reihitsu.json` that RH0001 objects to in any section (an unknown section or setting, an invalid value) now stops `reihitsu-format` with exit code 2 before any file is read. Fix the file, or pass `--max-line-length`, which skips it.
- Tuples, and the names of a deconstruction, are joined onto one line even when that line exceeds the limit. Long tuples written over several lines become long lines.
- New refusals (exit code 2, file unchanged, or a warning with `--suppress-unsupported`): a comment or directive in front of the `?`, `*`, or `<` of a type; a comment or directive inside the keyword pairs (`yield return`, `goto case`, `using static`, …) or around a joined `..`; a comment in front of a declaration's `;`. The matching code fixes are withheld there.
- Code fixes still never wrap a line because of its length.

## 8. Findings

1. **Gap (spec-conformant, follow-up candidate): a one-line query keeps its later clauses behind the last ordering after an `orderby` wrap.** Input, at `--max-line-length 80`:
   ```csharp
   var ordered = from customer in customers orderby customer.LastName, customer.FirstName, customer.Id select customer;
   ```
   Actual:
   ```csharp
   var ordered = from customer in customers orderby customer.LastName,
                                                    customer.FirstName,
                                                    customer.Id select customer;
   ```
   Expected by the spec: the same. FMT-BREAK-088 breaks only between orderings, FMT-BREAK-048 keeps a clause keyword on its neighbour's line, and query clauses are not a break point in the FMT-BREAK-077 list. Every spec example starts each clause on its own line. A reader would expect `select customer` on its own line, aligned under `from`. This does not affect #2176's done-when, since a break point is used up. It is rare in practice: none of the 3 corpora had it. Proposal: B (roadmap).

No blockers. No defects against a spec requirement were found in the probes, the corpus, the trivia-free output, or self-hosting.
