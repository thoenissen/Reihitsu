# Release-readiness check — Reihitsu 1.8.0

## 1. Checked commit

I checked a detached worktree of `origin/main` at `55c8d1499a9e7f38752742406d6dda381984d8f0` (*Place attribute lists with a comment or directive between their brackets like every other list (#2337)*, 2026-12-19). It is 74 commits after `v1.7.0` (`7de0d644`). `scripts/build.sh` built it in Release with 0 warnings and 0 errors.

For comparison I made a second worktree of the tag `v1.7.0`. `scripts/build.sh` cannot restore that tag any more: NuGet audit now flags its `System.Text.Json` 11.0.0 (NU1903, which the Release build treats as an error; #2196 moved to 11.0.1). So I built only `src/Reihitsu.Cli` with `-p:NuGetAudit=false`, with 0 warnings and 0 errors. The audit flag changes nothing in the build output.

I ran the probes on small inputs in the scratchpad through:

- the built CLI (`--dry-run`, and a write run followed by `--check`, under LF and CRLF);
- `scripts/apply-fix.sh`, in code-fix mode and in `--diagnostics-only` mode, under LF and CRLF.

For the differential corpus run I used the same four repositories as the 1.7.0 check, as fresh shallow clones: Newtonsoft.Json (`52fa3ae`), serilog (`f951c20`), AutoMapper (`6fb123e`), and command-line-api (`3e1964c`). Together they hold 2,485 files. Nothing was committed or pushed, and nothing changed on GitHub.

## 2. Scope

I collected and sorted the scope as `.claude/commands/generate-release-notes.md` sections 1 and 2 describe:

- The cloud checkout was shallow, so I ran `git fetch --unshallow`.
- `v1.7.0` is an ancestor of the checked commit.
- I read the `Summary` of every PR in the range through `gh api` and checked the step-6 facts against the diff.

**Out of the notes (internal), 32 PRs:**

- **Squad, agent instructions, and process:** #2161, #2162, #2260, #2298, #2299, #2312, #2314, #2334.
- **Scripts, CI, and build configuration:** #2163, #2185, #2259, #2321, #2326, #2328, #2333.
  - #2330 (*Publish to nuget.org via trusted publishing*) is a release-workflow change. Users install the same packages from the same feeds, so it stays out, as the command's *CI* row says. It could get one closing sentence at most.
  - #2335 (*Replace the rulesets with .editorconfig rule severities*) changes the repository's own build. The rulesets were never shipped, and the package carries no `.editorconfig`, so users are not affected.
- **Tests only:** #2214, #2261, #2263.
- **Spec and rule-page wording only, no behavior change:** #2184, #2215, #2257, #2258, #2276, #2322.
- **Refactors with identical output:** #2200, #2212 (`Reihitsu.Core` is not a public API, see `sdd/policy.md` *Supported inputs*), #2256.
  - #2211 removes two code-fix title strings that nothing read. No user sees a difference.
- **Playground:** #2213 (measurements only).
- **Dependency bump #2196:** `System.Text.Json` 11.0.0 → 11.0.1 in `Reihitsu.Analyzer`. It is `PrivateAssets="All"`, the package suppresses its dependencies, and the DLL is not packed under `analyzers/dotnet/cs`, so users get nothing from it.

**Step-6 facts:**

- **Rule pages.** No page was added, removed, or renamed. 14 pages were modified: RH3004, RH5025, RH5102, RH5103, RH5105, RH5106, RH5107, RH5108, RH5109, RH5404, RH5513, RH5514, RH5531, and RH7501.
- **Package README.** It is unchanged: no title and no coverage column changed.
- **CLI.** `src/Reihitsu.Cli` and its `README.MD` are unchanged: no option, no message, and no exit-code change. New refusal *reasons* come from the formatter (items 13–14 below).
- **Shipped projects.** The minimum Roslyn version rises. `RoslynVersion` in `Directory.Build.props` went from 5.12.0 to 5.13.0 (#2338). Every shipped project references `Microsoft.CodeAnalysis.CSharp` / `.Workspaces` through it, so the package now needs a compiler host with Roslyn 5.13.0 or newer. This is a heads-up.
  - Target frameworks are unchanged (netstandard2.0 for the analyzer, code fixes, formatter, and core; net11.0 for the CLI).
  - The per-project `EnforceCodeStyleInBuild` lines were removed in favor of the root props (#2328). That is build configuration only.

**42 user-visible PRs, sorted into 22 scope items:**

| # | Section | PR(s) | User-visible change |
|---|---|---|---|
| 1 | Formatter | #2281 | Every enum member gets its own line (`enum E { A, B }` → one member per line). A leading comma moves behind the member before it. An attribute list in front of a later member starts its own line. Inactive `#if` members stay as written. RH5404 and RH5110 fix results follow |
| 2 | Formatter | #2246 | `extern alias`, `using` directives, and `assembly:`/`module:` attribute lists each start their own line when they share one (`using System;using System.IO;` → two lines). This holds in the file, in a block namespace, and behind a file-scoped namespace's `;` |
| 3 | Formatter + rules + fixes | #2325 | A lambda keeps its own attribute lists on its line, and several lists of one target are merged (`[A]⏎(int x) => x` → `[A] (int x) => x`, `[A] [B] (…)` → `[A, B] (…)`). Line breaks inside an attribute list's brackets are joined (`[return⏎:Obsolete]` → `[return: Obsolete]`, `[A⏎]` → `[A]`). No attribute rule (RH5501–RH5531) reports a lambda's own list any more |
| 4 | Formatter + rules | #2323 | An accessor list with an accessor attribute stays on the declaration's line when the declaration is on one line after formatting, whatever its initializer (`X P { [A] get; set; } = new X⏎{…}`). It also stays when the formatter joins the head late (`int this[[A]⏎long a] { [B] get; }` → one line). RH5527, RH5528, RH5530, and RH5531 follow the formatter, and RH5531 asks for `[A] [B]` to be merged there |
| 5 | Formatter + rules + fixes | #2329 | `param:` and `typevar:` lists on a declaration are laid out like every other list: on their own line and split one attribute per list (`[typevar: A] class D<T>` → two lines). RH5523, RH5524, and RH5529 no longer report such a list on a non-parameter owner |
| 6 | Formatter + fixes | #2337 | An attribute list with a comment or directive between its brackets is placed like every other list (`[A /* c */] void N()` → the list on its own line). The placement fixes (RH5501–RH5527, RH5530) are now offered for such a list. A field or event field with such a list stays refused, as before |
| 7 | Formatter | #2167, #2226 | A parameter list whose only break stood behind a parameter's attribute list is joined (`void P([A]⏎int a, int b)` → one line), also for `[A]⏎[B] int x` → `[A, B] int x`. Type-parameter lists such as `class C<[A(int⏎.MaxValue)] T,⏎U>` are joined in one pass, and index lists with lambda attribute lists are judged consistently |
| 8 | Formatter | #2319 | Joins: a type's keyword and name (`class⏎C`, `record struct⏎R`), `namespace⏎N`, `using⏎var w`, `ref⏎int`/`scoped⏎ref`, and a pattern's designation (`o is { }⏎r`, `a is []⏎l`) |
| 9 | Formatter | #2262 | The `;` behind a declaration's `}` is kept when another build configuration needs it: disabled text or a conditional directive with its partner outside the gap. An empty type there keeps its braces |
| 10 | Fixes (layout delegated to the formatter) | #2169, #2277, #2316 | The layout fixes of RH5101, RH5102, RH5303–RH5308, RH5403, RH5404, RH5417, and RH5110 change only the line breaks and delimiters of what they report. Code inside each part stays as written (`1+2` is no longer `1 + 2`, an expression body is no longer converted, fields are no longer split). Comment and directive lines above a kept part move with it. Nested reports are fixed in one Fix All |
| 11 | Fixes (shared-line members) | #2182, #2245, #2317 | Fixes that move a member off a shared line write one line break: spaces, not tabs; comment gaps separated; Fix All in one pass; any order of single fixes gives the Fix All result. A closing `}` left on the changed member's line gets its own line. RH3209/RH3210 are offered for a one-line comment gap. Empty-type fixes are offered behind a preceding type's `}`. RH2001 keeps the lines behind the property as written |
| 12 | Fixes (parameter lists) | #2197, #2255, #2296, #2198 | RH5105, RH5106, RH5107, RH5108, and RH5109 lay out the whole parameter list as the formatter does: first parameter behind `(`, the rest aligned, `)` on the last line, a list put on one line when it fits. They are withheld for a comment, directive, or disabled text in the list. The RH5107 comma move is now linear, which also makes formatting faster. RH5419 joins an indexer list only where the formatter does |
| 13 | Formatter (new refusals) | #2278 | Unsupported, with the file left unchanged and reported: a comment or directive between a declaration's type and its name; behind `delegate`/`event`/`implicit`/`explicit`/`operator`/`checked`; between `this` and `[`; in front of a parameter list's `(`; or inside a declaration's type. Fixes whose node holds the shape are withheld (RH5111, RH5419, RH3202, RH5110, RH7101, RH2001, …) |
| 14 | Formatter (new refusals) | #2318, #2319 | Unsupported: a comment, directive, or disabled text in front of the `{` of a plain auto-accessor list (`int Q /* q */ { get; set; }`). Also unsupported: comments and directives in the gaps item 8 joins (type keyword–name, `namespace`, a using declaration's `using` (directives only), a pattern's designation, and `ref`/`scoped` types wherever they stand) |
| 15 | Existing rules + fixes | #2249, #2190 | RH3002 reports redundant parentheses in the remaining positions: `using` resources, `checked(…)`, query clauses, collection elements and spreads, array sizes, `goto case`, anonymous members, `?:` conditions, prefix `&`/`*`/`^`, range operands, before `switch`/`with`, and postfix operands. It keeps the guards (`[(..a)]`, `select (x)`, `into`). Analysis is now linear in nesting depth |
| 16 | Existing rules + fixes | #2186, #2188 | The RH2004 fix adds `public` to operators and conversion operators (it used to add `private`, which does not compile). RH7103 counts C# 14 instance operators (`+=`, `++`, `--` without `static`) as instance members, so a static operator behind them is reported and moved |
| 17 | Fixes | #2189, #2223, #2280 | RH3004 is offered in cast, binary, and `!` operand positions, wrapping the lambda (`(Func<int,int>)((int x) => x + 1)`, `(() => s)!`). A rewrite that would change binding is withheld. A comment behind `}` no longer keeps the block body. RH3004 and RH7004 are offered for moved code that holds multi-line raw, verbatim, or interpolated strings or `/* */` comments |
| 18 | Fixes | #2282, #2247 | RH3005 moves a multi-line swapped operand as one piece. It is withheld when both operands span lines, when an operand would land left, or in a file with a syntax error. RH3103 keeps the code behind the rewritten type as written and is withheld for a comment behind the type on its line |
| 19 | Fixes | #2324 | The RH7101 split no longer depends on refused shapes elsewhere in the type. It stays withheld for a shape in the declaration itself, on its line, or in the type's own tokens |
| 20 | Fixes | #2165, #2279 | The statement blank-line fixes (RH5001–RH5021, RH5029) put the blank line behind leading directives. They, RH3208, RH5103, and RH5011 use one column rule for a moved statement and are now offered inside initializers. RH5103 no longer copies the previous line's indentation |
| 21 | Fixes | #2166, #2168, #2199, #2201, #2222, #2224, #2225 | Changes to individual fixes: <ul><li>attribute separate-line fix offered when only the list's own type lacks a brace; the split fix withheld for a list with a syntax error;</li><li>RH3201 keeps the indentation behind an empty comment;</li><li>RH7501 drops the blank line in front of the moved `break` and is withheld in a few comment and code shapes;</li><li>RH5113 offered for refused shapes and in files with an unrelated syntax error;</li><li>RH5403 lays out `else if` under `else`;</li><li>empty-type fixes RH5412–RH5416 and RH5418 offered with trivia between `}` and `;` (`class A; // note`)</li></ul> |
| 22 | Package (dependency) | #2338 | Roslyn 5.12.0 → 5.13.0: a raised minimum compiler version for the analyzer package |

## 3. Probes

The probe files are under `/tmp/claude-0/s/320969930101/scratchpad/{fmt,fix,fix2,fix3,fix4,fix5,diag}`. I deleted them with the worktrees.

### Formatter (CLI `--dry-run`, compared with the v1.7.0 CLI)

| Probe | 1.8.0 result | Spec | Verdict |
|---|---|---|---|
| `enum E{A,B,C}`; `A, B, // b⏎C⏎, D`; `A, [Obsolete] B,`; `#if NEVER⏎X, Y,⏎#endif`; `C, /* c⏎ */ D` | One member per line. `B, // b` keeps its comment. The leading `, D` moves behind `C`. `[Obsolete]` gets its own line. Inactive members stay. `D` gets its own line behind `*/`. v1.7.0 gave `A, B, C` on one line | FMT enum (#2281) | good |
| `extern alias X;extern alias Y;⏎using System;using System.IO;[assembly: …][module: …]⏎namespace N;using Z = …; // keep` | Each directive on its own line, and `// keep` stays on its line. v1.7.0 split only the usings and left `using System.IO;[assembly:…]` and `namespace N;using Z` | header-element-line-starts | good |
| `X P { [A] get; set; } = new X⏎{…}` | List stays on the property's line, and the initializer is aligned under `new` | FMT-BREAK-024 | good |
| `int this[[A]⏎long a] { [B] get; }` | `int this[[A] long a] { [B] get; }`. v1.7.0 expanded it | #2323 | good |
| `int P { [B] get => 1; }` (accessor with a body) | Expanded over several lines, the same as v1.7.0 | FMT-BREAK-024 (auto accessors only) | good |
| `void P2([A]⏎int a, int b)`, `[A]⏎(int x) => x`, `[A] [B] (int x) => x` | `void P2([A] int a, int b)`, `[A] (int x) => x`, `[A, B] (int x) => x` | FMT-BREAK-027, -062 | good |
| `[return⏎:Obsolete]`, `[Obsolete⏎]` | `[return: Obsolete]`, `[Obsolete]` | #2325 | good |
| `[typevar: A] class D<T>`, `[param: B, C, F] [return: R] void M`, `[param: B] set => …` in a multi-line accessor list | `[typevar: A]⏎class D<T>`; four lists on four lines; `[param: B]⏎set` | FMT-BREAK-027/-032 | good |
| `[A /* c */] void N() { }`, `[A, // c⏎ B] int Q => 1;` | The list on its own line, with the comment kept inside it; the declaration on the next line | FMT-BREAK-069 | good |
| `namespace⏎N`, `public class⏎C`, `using⏎var w`, `ref⏎int r`, `o is { }⏎p`, `a is []⏎l`, `record struct⏎R(int X)` | All joined | #2319 | good |
| `class C<[A(int⏎.MaxValue)] T,⏎U>` | `class C<[A(int.MaxValue)] T, U>;` in one pass | #2226 | good |
| `class C⏎{⏎}⏎#if DEBUG⏎;⏎#endif`, and `class E {}⏎#if NEVER⏎int x;⏎#endif⏎;` | Braces and `;` kept in both; the plain `class D {…};` still loses its `;` | #2262 | good |
| `public int /* c */ Get()`, `int this /* c */ [int a]`, `void M /* c */ (int a)`, `List</* c */int> X()` | Refused with the four new #2278 reasons. v1.7.0 formatted them (comment kept) | FMT-UNSUP-017, -024 | good |
| `int Q /* q */ { get; set; }` | Refused: `a comment or directive in front of the { of an accessor list`. v1.7.0 expanded the list | FMT-UNSUP-025 | good |
| `class /* c */ C {}`, `o is { } /* c */ r` | Refused (`… between a type declaration's keyword and its name`, `… in front of the designation of a pattern`) | FMT-UNSUP-017 | good |
| `System./* c */Int32 X()` | Refused with the existing reason, the same as v1.7.0 | — | good |
| `public(int A,int B)P{get;}` | `public(int A, int B) P { get; }`: no space between the modifier and the tuple type, the same as v1.7.0 (see O3) | — | not a regression |
| `--check` over `src/` of the checked commit | `0 of 985 file(s) need formatting` | — | good |

**Idempotency.** After a write run over the 16 formatter probes of the first batch, `--check` reports `0 of 16 file(s) need formatting (8 unsupported)`. A CRLF copy gives the same result, with no line-ending drift: every line still ends in CRLF.

### Code fixes (`apply-fix.sh`, LF and CRLF)

Every arm of every run gave the same status under LF and CRLF. There was no `invalid-result`, no `line-ending-drift`, no `not-converged`, no `no-progress`, and no `analyzer-failure`.

| Rule | Probe | Result | Verdict |
|---|---|---|---|
| RH5105 | `void M⏎    (int a,⏎    int b)` | `void M(int a,⏎       int b)` (aligned) | good |
| RH5106 | `int b⏎    )` | `int b)` aligned under `int a` | good |
| RH5107 | leading commas `(int a⏎, int b⏎, int c)` | commas at line ends, parameters aligned | good |
| RH5108 | `M(⏎int a,⏎int b)` | `M(int a,⏎       int b)` | good |
| RH5109 | `(int a, int⏎b, int c)` | one line: `(int a, int b, int c)` | good |
| RH5109 | `int b = 1 +⏎2` (a parameter that spans lines) | one parameter per line; the parameter moves as one piece (−7 columns) | good |
| RH5404 | `class C { int M() { return 1+2; } int  _y; }` | braces and members on their own lines; `{ return 1+2; }` and `int  _y;` kept as written | good (#2169) |
| RH5404 | `int _a; enum E { A, B } }` | enum expanded one member per line | good (#2281) |
| RH5404 | a member starting on the `{` line with a multi-line raw string, a verbatim string, a `/* */` comment, and `#region`/`#endregion` | fallback layout (later lines would land left). The raw string moves with its closing quotes, so its value is unchanged; the verbatim string's second line stays at column 0 | good |
| RH5404 | `class C { int A() => 1;⏎#region R⏎    int _x;⏎#endregion⏎}` | `#region R` stays at column 0 (kept above a kept part, shift 0), while `#endregion` is laid out to column 4 behind a blank line (see O2) | good, per spec |
| RH5404 | `int A() => 1; } class D { int B() => 2;` | both types expanded, in 2 iterations | good |
| RH5403 | `if (a) { M(a,b); } else if (b) { … } else { }` | braces laid out, `else if` under `else`, `M(a,b)` kept | good (#2224, #2316) |
| RH5417 | `int P { get { return 1+2; } }`, and an accessor with `// c` | expanded; `1+2` kept; `// c` stays behind its statement | good |
| RH5110 | `class C<T> where T : class { … }` (brace on the clause's line) | `no-fix-offered` | good (RH5110 spec: brace on the last clause's line) |
| RH5110 | `class C<T, U> where T : class where U : struct⏎{` | each `where` on its own line; the body `int  X` kept | good (#2316) |
| RH5102 | `N(1, x =>⏎{ return x+1; }, 2)`, `N(1,⏎x => x, 3); N(4, y =>⏎y, 5);` | one argument per line; the lambda block is laid out by fallback (`x + 1`); `y =>⏎y` joined | good |
| RH3202 | `int M() => 1; int N() => 2;` | both converted, each on its own lines | good |
| RH5111 | `int P { get; set; }⏎    = 1;` | `int P { get; set; } = 1;` | good |
| RH5111 | `int /* c */ P { get; set; }⏎= 1;` | `no-fix-offered` (#2278 shape) | good |
| RH5113 | `int /* c */ _a⏎    ;` | `int /* c */ _a;` (offered despite the refused shape) | good (#2222) |
| RH7101 | `int _a, _b;` plus `int Q /* q */ { get; set; }` elsewhere in the type | split; `Q` untouched | good (#2324) |
| RH7101 | `int /* c */ _a, _b;` | `no-fix-offered` | good |
| RH5404 | `class C { int Q /* q */ { get; set; } int _x; }` | `no-fix-offered` (#2318 shape) | good |
| RH3004 | `(Func<int,int>)delegate (int x) {…}`, `N(delegate () { return 1; } /* c */)`, `delegate () { return 1; }!` | `(Func<int, int>)((int x) => x + 1)`, `N(() => 1 /* c */)`, `(() => 1)!` | good (#2189, #2280) |
| RH3004 | block body with a multi-line verbatim string | offered; the string's second line keeps column 0. The result is what the formatter gives (checked with `--dry-run`: only unrelated lines change) | good (#2223) |
| RH7004 | `using var s …;` followed by a multi-line verbatim string | `using (…) { … }`; the string's second line keeps column 0 | good (#2223) |
| RH3005 | `0 < Get(x,⏎_a)` | `Get(x,⏎    _a) > 0`, with the continuation moved with the operand | good (#2282) |
| RH3103 | `Nullable<int>⏎#pragma …⏎_n;` | `int?`; the directive lines are kept | good (#2247) |
| RH3103 | `Nullable<int> /* c */ _n;` | `no-fix-offered` | good |
| RH2004 | `static C operator +`, `static implicit operator int`, `int M()` | `public static …` twice, `private int M()` | good (#2186) |
| RH7103 | `public static C operator +` behind `public void operator +=` | reported, and moved in front | good (#2188) |
| RH3002 | `checked((a + 1))`, `(b) ? 1 : 2`, `[(a), .. (xs)]`, `(a)++`; `[(..xs)]` | all fixed (`checked(a + 1)`, `b ? 1 : 2`, `[a, .. xs]`, `a++`); `[(..xs)]` not reported | good (#2249) |
| RH3201 | `        /**/x++;` | `        x++;` | good (#2199) |
| RH5419 | `int this[⏎int a, /* c */ int b] => a;` | `int this[int a, /* c */ int b] => a;` | good (#2198) |
| RH5412 | `class A⏎{⏎} // note⏎;` | `class A; // note` | good (#2225) |
| RH7501 | `M(2);⏎⏎break;⏎}` in a section block | `break;` under the block's `}`, with the blank line dropped | good (#2201) |
| RH5103 | `if (a > 0)⏎    a--; a++; a += 2;` | `a += 2;` in the method body's column | good (#2279) |
| RH5008 | a `return` in a lambda block inside an anonymous object | offered (it used to be withheld); the statement goes one level below the line of `{` | good (#2279) |

### Rules (`apply-fix.sh --diagnostics-only`)

| Rule | Probe | Result |
|---|---|---|
| RH5527, RH5528, RH5530, RH5531 | `X P { [A] get; set; } = new X⏎{…}` | not reported (#2323) |
| RH5531 | `X P { [A] [B] get; set; } = new X⏎{…}` | reported; the fix merges to `[A, B]` |
| RH5513, RH5514 | `Func<int, int> f = [A] (int x) => x;` | not reported (#2325) |
| RH5513 | `[A] void N2() { }` (control) | reported |
| RH5523, RH5524, RH5529, RH5513 | `[param: A] void N(int a) { }` | not reported (#2329), although the formatter moves the list onto its own line (see O4) |

No analyzer threw (no AD0001) in any probe.

## 4. Corpus (2,485 files; 10 differ)

**Refusals.** v1.8.0 refuses 154 files, and v1.7.0 refuses 153. The 153 are the same files with the same first reasons in both runs; 137 of them are FMT-UNSUP-023 regions inside members, the Newtonsoft samples. There is **one new refusal**: `AutoMapper/src/AutoMapper/Configuration/MemberConfigurationExpression.cs(14,1)`, `a comment or directive in front of the { of an accessor list` (#2318, FMT-UNSUP-025). The shape is a multi-target property:

```csharp
    bool Ignored
#if NET8_0_OR_GREATER
        => false;
#else
    {
        get;
    }
#endif
```

v1.7.0 formatted that file and left the property as written. v1.8.0 leaves the whole file unchanged and exits 2. That is intended per FMT-UNSUP-025, but it is a real-world hit (see O1). None of the other new refusals (#2278, the rest of #2319) occurs in the corpus. 11 generated files are skipped in both runs.

**Crashes.** None. Both runs end with exit code 2, because of the unsupported files only.

**Output differences.** Besides the newly refused file, 9 files differ: AutoMapper 6, Newtonsoft 1, and serilog 2. There are 18 hunks, and I read every one. All are intended:

- **#2281 enum members, 17 hunks in 8 files.** `One, Two` → `One,⏎Two`, and `One, Two = 2, Three = 4` → three lines (AutoMapper `Enumerations.cs`, `Constructors.cs`, `ForAllMembers.cs`, `NullableEnums.cs`, `EnumConditionsBug.cs`, `EnumToNullableEnum.cs`; Newtonsoft `Issue1574.cs`; serilog `IndexerWildcard.cs`). This is the most visible one-time diff of the release.
- **#2325 lambda attribute list, 1 hunk** (serilog `CallableConfigurationMethodFinder.cs`). `SelectMany([RequiresUnreferencedCode("…")]⏎(a) => a.ExportedTypes⏎.Where(…))` puts the lambda on the attribute's line. The wrapped `.Where` realigns far to the right (column 139). This is intended (FMT-BREAK-027), but the line is long (see O3).

None of the joins of #2246 or #2319 occurs in the corpus.

**Token check.** With all whitespace stripped, the 9 files are identical to the v1.7.0 output. Nothing outside layout changed.

**Idempotency.** After the 1.8.0 write run, `--check` reports `0 of 2485 file(s) need formatting` (154 unsupported, 11 generated skipped).

## 5. Formatter completeness (`scripts/trivia-free.sh`, default corpora)

The default corpora are `src/` of the measured checkout and `thoenissen/Scruffy` at `42aefdfcf994`, the same for both runs. For v1.7.0, I measured a worktree of the tag with the checked commit's `scripts/trivia-free.sh`, `scripts/trivia-free/`, `scripts/CodeStyle.props`, and `src/Reihitsu.Tooling/TriviaFree*.cs` plus `Enumerations/TriviaFree*.cs` copied in. I ran it with `NuGetAudit=false` because of NU1903 (section 1). Its `src/` corpus is the tag's own `src/`.

| | `src/` | Scruffy | Line |
|---|---|---|---|
| **1.8.0 (`55c8d149`)** | 5 / 983 (0.5 %), 42 gap classes, 13,564 occurrences | 5 / 885 (0.6 %), 47 classes, 13,831 occurrences | `TRIVIA-FREE: 10 / 1868 passed (0.5 %)` |
| **1.7.0 (`v1.7.0`)** | 5 / 973 (0.5 %), 42 classes, 12,870 occurrences | 5 / 885 (0.6 %), 48 classes, 13,831 occurrences | `TRIVIA-FREE: 10 / 1858 passed (0.5 %)` |

Neither run refused a file or hit a formatter error, a minifier failure, or invalid output.

The pass rate is unchanged. What moved per class:

- **Closed:** `break-missing in EnumDeclaration` (src 118 → 0, Scruffy 274 → 0; #2281) and `break-missing in CompilationUnit` (src 5 → 0, Scruffy 1 → 0; #2246).
- **Renamed by the same change:** the enum gaps reappear as `blank-missing in EnumDeclaration` (126 / 274). These are the author's blank lines between members, which trivia-free input cannot carry. They are not a formatter decision.
- **Grew with the larger `src/`** (983 vs 973 files): the other `src/` counts (`blank-missing in ClassDeclaration` 4,341 → 4,575, `break-missing in ParameterList` 505 → 575, …).
- **New `space in PropertyDeclaration` (3, in the new file `KeptPart.cs`).** It is pre-existing, and v1.7.0 gives the same output (O3).

The pass rate stays at 0.5 % because nearly every file carries a blank-line or wrap gap that trivia-free input cannot reproduce: `blank-missing` and `break-missing` in long expressions dominate both runs.

## 6. Verdicts

| # | Feature | Verdict |
|---|---|---|
| 1 | Enum members one per line | good |
| 2 | extern alias / using / file attribute line starts | good |
| 3 | Lambda attribute lists, joins inside brackets, attribute-rule exemption | good |
| 4 | Attributed accessor lists on one-line declarations, RH5527/RH5528/RH5530/RH5531 | good |
| 5 | `param:`/`typevar:` lists on declarations | good (O4) |
| 6 | Attribute lists with interior comments; placement fixes | good |
| 7 | Parameter-attribute joins, one-pass type-parameter lists | good |
| 8 | Declaration-head and designation joins | good |
| 9 | Semicolon kept for other build configurations | good |
| 10 | Layout fixes delegated to the formatter (partial write-back, kept parts, kept comment lines, keep-header) | good (O2) |
| 11 | Shared-line member breaks, closing brace on its own line | good |
| 12 | Parameter-list fixes RH5105–RH5109, RH5419 | good |
| 13–14 | New refusals (FMT-UNSUP-017 extended, -024, -025) and their withheld fixes | good (O1) |
| 15 | RH3002 positions and linear analysis | good |
| 16 | RH2004 operator `public`, RH7103 instance operators | good |
| 17 | RH3004 operand positions, brace comment, multi-line strings; RH7004 | good |
| 18 | RH3005 multi-line operands, RH3103 keeps trailing code | good |
| 19 | RH7101 split independent of other members | good |
| 20 | Statement blank-line fixes, RH5103 column rule | good |
| 21 | Single-fix changes (RH3201, RH7501, RH5113, RH5403, empty types, attribute split) | good |
| 22 | Roslyn 5.13.0 | good; heads-up for the notes |

**No gap and no blocker in what 1.8.0 ships.**

**Release-step reminder.** `Directory.Build.props` still has `VersionPrefix` 1.7.0, so the built CLI prints `reihitsu-format 1.7.0+55c8d1499…`. `/bump-version` handles this as an ordinary release step.

**Observations for the maintainer (not gaps):**

- **O1. A new refusal hits real multi-target code.** FMT-UNSUP-025 refuses a property whose expression body and accessor list sit in the two branches of an `#if` (AutoMapper `MemberConfigurationExpression.cs`). v1.7.0 formatted that file, so upgrading turns it into an exit-2 refusal. The remedy is to write the whole property in each branch:

  ```csharp
  #if NET8_0_OR_GREATER
      bool Ignored => false;
  #else
      bool Ignored { get; }
  #endif
  ```

  Alternatively, run with `--suppress-unsupported`.
- **O2. RH5404 can leave a region pair in two columns.** In `class C { int A() => 1;⏎#region R⏎    int _x;⏎#endregion⏎}`, the fix keeps `#region R` at column 0, because it is a directive line above a kept part with shift 0. The gap in front of `}` is laid out, so `#endregion` goes to column 4. Formatting the document afterwards puts both at column 4. This follows the kept-part rule (#2277) and FMT-PIPE-035, and no code is damaged. It is a visible inconsistency of a fix result in a rare shape.
- **O3. Long lines and a modifier–tuple space.** #2325 can produce long lines (serilog, column 139), and the formatter still has no line-length limit. `public(int A,int B)` keeps no space between the modifier and the tuple type in 1.7.0 and 1.8.0 alike. It is a trivia-free completeness gap, not a regression.
- **O4. The formatter moves `[param: A] void N()` and no rule reports it.** Since #2329, the formatter puts a `param:`/`typevar:` list on a declaration on its own line, while every attribute rule ignores such a list. The PR states this on purpose, and the formatter's output stays analyzer-clean. Code written as `[param: A] void N()` is still changed by `reihitsu-format` without a diagnostic in the IDE.

## 7. Findings

None. Every probe and every corpus difference matched its spec and its PR description:

- The output is idempotent on the corpus and on the probes (LF and CRLF).
- No analyzer threw, no CLI run crashed, and no fix gave an invalid result or drifted line endings.
- No change altered tokens: the whitespace-stripped corpus outputs are identical to v1.7.0's.
- Withheld fixes are supported end states (*Code-fix coverage*), not findings.

## Heads-up lines for the notes

- **Minimum compiler raised.** The analyzer package is built against Roslyn 5.13.0 (it was 5.12.0). An IDE or SDK with an older compiler will not load it. Update Visual Studio or the .NET SDK to one that ships Roslyn 5.13 or newer.
- **One-time formatter diff on upgrade:**
  - every enum member on its own line (the most common change in real code);
  - `extern alias`, `using`, and `[assembly:]`/`[module:]` lists that share a line are split;
  - a lambda's attribute lists join the lambda's line and are merged (`[A] [B] (x) => …` → `[A, B] (x) => …`);
  - `param:`/`typevar:` lists on declarations move to their own line and are split;
  - attribute lists with a comment inside move to their own line;
  - wrapped heads such as `class⏎C`, `namespace⏎N`, `using⏎var`, `ref⏎int`, and `is { }⏎x` are joined;
  - an attributed accessor list stays on a one-line property even with a multi-line initializer.
- **Newly refused (file left unchanged and reported; exit 2 unless `--suppress-unsupported`).** A comment or directive in any of these places:
  - between a declaration's type and its name;
  - inside a declaration's type, or a `ref`/`scoped` type;
  - behind `delegate`/`event`/`implicit`/`explicit`/`operator`/`checked`;
  - between `this` and `[`;
  - in front of a parameter list's `(`;
  - between a type keyword and its name, or behind `namespace`;
  - in front of a pattern's designation;
  - a directive behind a using declaration's `using`;
  - in front of the `{` of a plain `{ get; set; }` list.

  The remedy is to move the comment above the declaration or behind its line. For an `#if` that switches a property between `=> …` and `{ get; }`, write the whole property in each branch. One corpus file (AutoMapper) hits this.
- **Code fixes change less.** Layout fixes (RH5101, RH5102, RH5303–RH5308, RH5403, RH5404, RH5417, RH5110) now keep the code inside what they move, so `1+2` stays `1+2` and expression bodies stay. Parameter-list fixes (RH5105–RH5109) lay out the whole list the way the formatter does.
- **Rules that report more:** RH3002 (many more positions, including `(a)++`) and RH7103 (static operators behind C# 14 instance operators).
- **Rules that report less:** RH5513/RH5514 and the other attribute rules (a lambda's own lists, `param:`/`typevar:` lists on non-parameters), and RH5527, RH5528, RH5530, and RH5531 (an accessor list on a one-line property with a multi-line initializer).
- **CLI.** No option, message format, exit code, or default changes. Only new refusal reasons appear.
