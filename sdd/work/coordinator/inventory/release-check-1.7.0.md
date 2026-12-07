# Release-readiness check — Reihitsu 1.7.0

I checked a detached worktree of `origin/main` at `3cb9f17b6190156f57a925634d3b203fcb38a3bc` (59 commits since `v1.6.0` / `6bb4a8a`, tag date 2026-11-28). It was built with `scripts/build.sh` (Release, 0 warnings, 0 errors). For comparison, I built the `v1.6.0` CLI in a second worktree, also 0 warnings and 0 errors. Probes ran on small inputs in the scratchpad through three tools:

- the built CLI (`Reihitsu.Cli.dll`, `--dry-run`, and a write run followed by `--check`);
- `scripts/apply-fix.sh` (LF and CRLF);
- an analyzer-only probe project that references the built `Reihitsu.Analyzer.dll`, with a `reihitsu.json` as `AdditionalFiles`. I used it for rules without a code fix and for RH0001.

The differential corpus run used the same four repositories as the 1.6.0 check, as fresh shallow clones: Newtonsoft.Json (`52fa3ae`), serilog (`271a44a`), AutoMapper (`6fb123e`), and command-line-api (`c2318f0`). The CLI processed 2,352 files. The network allowed every host. Nothing was committed or pushed.

## 1. Scope

I collected and sorted the scope as `.claude/commands/generate-release-notes.md` sections 1 and 2 describe. The history is not shallow, and `v1.6.0` is an ancestor of the checked commit. I read the description of every PR in the range and checked the step-6 facts against the diff.

**Out of the notes (internal), 25 PRs:**

- tests only, with no output change: #2032, #2054, #2057, #2078, #2095, #2125, #2151;
- scripts, CI, and tooling: #2009, #2014, #2138, #2140;
- agent instructions and the squad: #2010;
- refactors with identical output: #2017, #2053, #2112, #2044 (`reihitsu-format` output is unchanged; its only visible change is in the Playground);
- spec-only changes: #2055, #2085, #2086, #2096, #2126, #2133;
- the Playground, which is not part of the package or the CLI: #2071, #2089;
- the dependency bump #2101 (SonarAnalyzer.CSharp in `Directory.Build.props`, `PrivateAssets="all"`). It is the repository's own build analyzer, not a dependency of a shipped project.

**Step-6 facts:**

- **Rule pages.** No page was added, removed, or renamed. 19 pages were modified: RH0001, RH1001, RH1002, RH2001, RH2002, RH2006, RH2007, RH2009, RH2109, RH5111, RH5206, RH5404, RH7102, RH7103, RH7105, RH7106, RH7109, RH7110, and RH8501.
- **Package README.** Only the RH2109 title changed: *Razor @code and @functions blocks should not be used.*
- **CLI.** It has no new option and no new message. The `src/Reihitsu.Cli` diff is the #2044 refactor (skip-reason query), and `README.MD` is unchanged.
- **Shipped projects.** No `.csproj` of Analyzer, CodeFixes, Formatter, Core, or Cli changed, so there is no new dependency and no target-framework or Roslyn change.

| # | Section | PR(s) | User-visible change |
|---|---|---|---|
| 1 | Existing rules | #2018, #2088 | RH1001/RH1002 look through `Nullable<T>` and value tuples (`Dictionary<S?, int>`, `Dictionary<(int, S), int>`), and through parentheses, `!`, and `throw` arms around a comparer. RH1001 reports a hash-based collection expression on its `[`. RH1002 checks `CountBy`, `AggregateBy`, `LeftJoin`/`RightJoin`/`FullJoin`, the immutable and frozen `Create*` factories, and query `group … by`/`join`. A `valueComparer` no longer exempts the call. The builder overloads of `ToImmutableHashSet`/`ToImmutableDictionary` are no longer reported |
| 2 | Existing rules | #2019 | RH7102, RH7103, RH7109, and RH7110 group a member without an accessibility modifier by its default accessibility (private in a class, public in an interface), so they report more. The RH7102/RH7103/RH7109 fixes move a member in front of the first instance member of its new group |
| 3 | Existing rules | #2020, #2068 | RH1003 no longer counts a non-string `x + y` as two parts. RH2006/RH2007 treat `string.Empty` and branches without text as a missing message, but no longer report a nested all-`throw` conditional. RH2002 reports `async void` explicit interface implementations. RH8501 reports `UnconditionalSuppressMessage` and the `<Pending>` justification. RH2109 also reports `@functions` and is retitled |
| 4 | Existing rules | #2069, #2036, #2084 | RH3002 reports parentheses in many more positions: conditions, `switch`/`lock`/`yield return`, `foreach` collections, lambda bodies, arms, `when`, binary/unary/`await` operands, and receivers before `?.`/`?[]`. Pairs whose removal parses differently (`for (await (task);;)`) or could form a generic name (`F(a < b, (x).Length, c > (d))`) are no longer reported. RH3003 reports `""` in a `case … when` clause. RH3001, RH3005, RH3101, RH3105, RH3201, and RH3002 no longer overflow the stack on very long chains |
| 5 | Existing rules | #2034 | RH7105/RH7106 also check enums, destructors, local functions, and accessors |
| 6 | Existing rules | #2035 | RH2001 reports a `field`-keyword property only when its accessors add no logic. It exempts attributed and `partial` properties |
| 7 | Existing rules | #2041, #2080 | RH3106 no longer reports `delegate ()` in an implicitly typed array that needs it. It reports `delegate ()` returned by a lambda typed through a conditional or `switch` |
| 8 | Existing rules | #2042, #2079 | RH0001 reports a repeated section or setting in `reihitsu.json`, and the first occurrence wins. An unpaired surrogate escape is reported as invalid JSON instead of crashing six analyzers (AD0001) |
| 9 | Existing rules | #2043 | RH2009 judges field, property, and event initializers, with each declarator on its own |
| 10 | Existing rules + fixes + formatter | #2067, #2070 | Extension blocks are laid out like types: braces and members on their own lines, and each `where` on its own line. RH5110 reports and fixes extension `where` clauses. RH5404's fix is offered on extension blocks. RH7103/RH7110 order the members of an extension block, and the block's members are compared only with each other. RH5110 skips a declaration with a comment in front of it on its line |
| 11 | Existing rules | #2087 | RH5404 reports a member that shares a line with an opening or closing brace, and `};` no longer exempts a type |
| 12 | Existing rules + fixes + formatter | #2045, #2081 | The `{` of every initializer assigned inside an object initializer stays on the `=` line. RH5111 drops its exemption for nested initializers, so it reports more. RH5111's fix is withheld only for a comment or directive in front of the `=` |
| 13 | Fixes | #2033 | The RH3004 fix keeps `static` (and the modifier order) on the lambda it writes |
| 14 | Formatter | #2056 | The `;` behind a type's, enum's, or namespace's `}` is removed |
| 15 | Formatter | #2094 | A lambda's `=>`, an accessor's `=>`, and a using alias's `=` join their line. New refusal: a comment or directive in front of a lambda's `=>`, also on one line (`x /* c */ => x`) |
| 16 | Formatter | #2100 | Joins in front of a `foreach`'s `in`, inside query clauses, around prefix/postfix operators and relational patterns, a statement's `;`, `.`/`::` in names, and array ranks and `stackalloc`. Spacing: `)in` becomes `) in`, and `select(` becomes `select (`. New refusals: a comment or directive in any of these gaps. In front of a statement's `;`, only a comment is refused, and in front of an expression body's `;` only a comment on methods, constructors, finalizers, and operators |
| 17 | Formatter | #2113, #2116 | `C() :⏎base(…)` becomes `C()⏎    : base(…)`, and `where⏎T` becomes `where T`. A declaration's type and name and the head keywords (`delegate`, `event`, `operator`, `implicit`/`explicit`, `checked`) are joined. `int?Get()` becomes `int? Get()`. A comment in these gaps keeps the break, with no refusal |
| 18 | Formatter | #2121, #2139 | Indexer parameter lists are joined onto one line. A plain `{ get; set; }` stays on one line behind a declaration that stays wrapped |
| 19 | Formatter | #2131, #2152 | One space between a keyword and a verbatim identifier (`where @T`, `is var @v`), behind `operator checked`, and behind every `case` (`case "x"`, `case > 9`, `goto case "x"`) |
| 20 | Formatter | #2132, #2137 | A parenthesized nested conditional is spread one branch per line. `case (1 or⏎2)` keeps its `(` on the label line. Nested conditionals in lists are laid out in one pass. A collection or pattern whose only break is between a type and a name is laid out one element per line |
| 21 | Formatter | #2143, #2147 | An argument list's `)` on its own line joins the last argument (`Foo(a, b⏎)` becomes `Foo(a, b)`). Each switch-expression arm gets its own line. A list split only by a member-access wrap returns to one line, and index lists do so in one pass |
| 22 | Fixes (layout) | all formatter PRs | RH5101, RH5102, RH5110, RH5111, RH5205, RH5206, RH5301, RH5303–RH5305, RH5308, RH5403, RH5404, RH5417, RH5419, RH3202, RH7101, and others write the new layouts. RH5419 now offers its fix for a break between the type and `this`, and for `int I.⏎this[…]` |

**22 scope items from 34 PRs.**

## 2. Probes

### Formatter (CLI `--dry-run`)

All results are LF. A CRLF copy of the probe set gave the same `--check` result and showed no line-ending drift.

| Probe | Result | Verdict |
|---|---|---|
| `foreach (var x⏎in xs)`, `(a, b)in ps` | `foreach (var x in xs)`, `(a, b) in ps` | good (#2100) |
| `let⏎n = …`, `select(x, n)`, `(x > 0)select x` | `let n = …`, `select (x, n)`, `(x > 0) select x`; a clause on its own line stays | good |
| `!⏎b`, `x++⏎;`, `System⏎.Text.StringBuilder`, `int⏎[]`, `x is <⏎5` | `!b`, `x++;`, `System.Text.StringBuilder`, `int[]`, `x is < 5` | good |
| `N() /* c */;` | refused: `a comment in front of the ; of a statement`, exit 2 | good |
| `N()⏎#if DEBUG⏎#endif⏎;` | not refused; `;` stays on its line at the continuation indent (same as v1.6.0) | good |
| `! /* c */⏎b`, `var x /* c */⏎in xs` | refused (`between a prefix operator and its operand`, `in front of the in of a foreach statement`) | good |
| `()⏎=> 1`, `get⏎=> _v`, `using Alias⏎= System.String` | joined; the alias is regrouped below `using System;` | good (#2094) |
| `x /* c */ => x`, `() // c⏎=> …` | refused: `a comment or directive in front of the => of a lambda` | good |
| `C(string s) :⏎base(1)`, `where⏎T : class` | `C(string s)⏎    : base(1)`, `where T : class` | good (#2113) |
| `public⏎static⏎int⏎Get()`, `int⏎x = 1`, `int?Get2()`, `delegate⏎void D()`, `implicit⏎operator` | joined; `int? Get2()` | good (#2116) |
| `public int // c⏎Get()` | break kept, not refused | good (stated in #2116) |
| `int this[int a,⏎int b] { get; }` (interface and class, list over 4 lines) | `int this[int a, int b] { get; }` / `{ get; set; }` | good (#2121, #2139) |
| `Foo(1, 2⏎);`, `Foo(1, 2 // c⏎);` | `Foo(1, 2);`; with the comment, `)` stays on its own line (same as v1.6.0) | good (#2143) |
| `x switch { 1 => 2, 2 => 3, _ => 0 }`, leading-comma arms | one arm per line, comma behind each arm | good |
| `N(e.⏎B, y)` | `N(e.B, y)` | good (#2147) |
| `case"x"`, `case'c'`, `case(1)`, `goto case"x"`, `case>9`, `case/*a*/"x"` | `case "x"`, `case 'c'`, `case (1)`, `goto case "x"`, `case > 9`, `case/*a*/ "x"` | good (#2152) |
| `where@T`, `is var@v`, `is not@string`, `operator checked+` | `where @T`, `is var @v`, `is not @string`, `operator checked +` (v1.6.0 changed only `not @string`) | good (#2131) |
| `a ? (b ? 1 : 2) : 3` | spread one branch per line (v1.6.0 left it) | good (#2132) |
| `case (1 or⏎2):` | `case (` stays on the label line, with elements below; v1.6.0 gave `case⏎(` | good |
| `Inner =⏎new Inner { X = 1 }`, `L =⏎{ 1 }` | `Inner = new Inner⏎{…}`, `L = {` with the elements aligned under the `{` | good (#2045) |
| `class C { … };`, `enum E { … }⏎;` | both `;` removed | good (#2056) |
| `extension<T>(T value) where T : class { …two members… }` | braces and members on their own lines, `where` on its own line; v1.6.0 wrote `… class {⏎…⏎} }`. An empty `extension(int i) {}` stays on two lines | good (#2067) |
| `[Ov(out int⏎z) ? 1 : 0, 2]` | one element per line, `out int z` joined | good (#2137) |
| A clean, formatted file (usings, doc comments, switch expression) | unchanged apart from the final-newline removal, which v1.6.0 also applies | good |
| `--check` over `src/` of the checked commit (967 files) | `0 of 967 file(s) need formatting` | good |

**Idempotency.** After a write run, `--check` over all 20 formatter probes reports `0 of 20 file(s) need formatting` (3 unsupported). The same holds for the CRLF copy.

### Rules (`apply-fix.sh`, LF and CRLF, no line-ending drift, no invalid result)

| Rule | Probe | Result |
|---|---|---|
| RH5110 | `extension<T>(T value) where T : class` | fixed, `where` on its own line, +4; a type's own-line `where` is not reported |
| RH5404 | `extension(int i) { public int Twice => i * 2; }` | fixed, expanded |
| RH5404 | `class J { int _y; int _z;⏎}` | fixed |
| RH5404 | `class C { int _x; };` | fixed to the expanded class without `;` |
| RH5404 | `class C;`, and `int _x; int _y;` between braces on their own lines | not reported |
| RH7103 | static after instance in one extension block | fixed, moved inside the block; static members in a second block with another receiver are not compared |
| RH7103/RH7110 (analyzer) | `private int Hidden` before `public int Twice` in an extension block | RH7110 reported on `Twice` |
| RH7102 | `private int _x; int _a; static int _b; private const int K` | fixed, `K` moved first; RH7102 and RH7110 report modifier-less members |
| RH3002 | `if ((b))`, `while ((x > 0))`, `(x) + 1`, `!(b)`, `(o) as string`, `return (b)` | all fixed in 6 iterations |
| RH3002 | `F(a < b, (x).Length, (z).Length, c > (d + 1))`, `for (await (task); ; )`, `-(2147483648)` | not reported |
| RH3002 | 16 necessary pairs: `(o as string)?.Length`, `(x + y) * 2`, `(flags & F.A) != 0`, `!(o is string)`, `(Func<int>)(() => 1)`, `(await t).Length`, `(-x).ToString()`, `(n ?? 0) + 1`, a conditional in an operand, `x - (y - 1)`, … | not reported, so no false positives |
| RH3003 | `case string t when t == ""` | fixed to `string.Empty`; `case "":` stays |
| RH3106 | `new[] { delegate () { }, delegate () { } }` | the first is fixed, then the second is no longer reported (compiles); `Action b = delegate () { }` fixed |
| RH3106 | `object x = b ? () => delegate () { } : fs;` | fixed |
| RH5111 | `Inner =⏎new Inner⏎{ // c …}` | fix now offered, `Inner = new Inner` with the block aligned |
| RH5111 | `string Endpoint⏎#if DEBUG⏎= "a"; …` | no fix offered (directive in front of `=`) |
| RH3004 | `N(static delegate (int x) { return x + 1; })` | `N(static (int x) => x + 1)` |
| RH7105 | `async static Task L()` (local function) | `static async Task L()` |
| RH5206 | `x switch {⏎1 => 2, _ => 0⏎}` | one arm per line |
| RH5419 | expression-bodied indexer with a split parameter list | `int this[int a, int b] => …` |

### Rules without a fix (analyzer-only project)

| Rule | Probe | Result |
|---|---|---|
| RH1001 | `Dictionary<S?, int>`, `Dictionary<(int, S), int>`, `HashSet<S> h = []` | reported (the declared type, as the spec says for an initialized declaration); `Dictionary<R, int>` with a record is not reported |
| RH1002 | `Distinct(flag ? null : EqualityComparer<S>.Default)`, `CountBy`, `group x by x` | reported; `builder.ToImmutableHashSet()` is not reported |
| RH2006/RH2007 | `Debug.Assert(c, string.Empty)`, `Debug.Fail(flag ? " " : "")` | reported; `"" + string.Empty` is not reported (spec) |
| RH2009 | `Func<int,int> Up = x => {…deep nesting…}, Down = x => x;` | reported on `Up` (complexity 88), not on `Down` |
| RH0001 | `naming.allowedNamespaceDeclarations` twice, and `naming` twice | two diagnostics, on the repeated names, with the spec messages |
| RH0001 | `"\uD800"` | `invalid JSON syntax` at (3,39); no AD0001 |
| RH1003 | `x + y + "a"` / `x + y + "a" + name` | not reported / reported |
| RH2001 | `{ get => field; set => field = value; }` / `set => field = value * 2` | reported / not reported |
| RH2002 | `async void IRun.Run()` | reported |
| RH8501 | `[UnconditionalSuppressMessage(…, Justification = "<Pending>")]` | reported |

No analyzer threw (no AD0001) in any probe.

## 3. Corpus (2,352 files; 46 differ)

**Refusals.** v1.7.0 and v1.6.0 refuse the same 152 files for the same first reasons. 137 of them are FMT-UNSUP-023 regions inside members, the Newtonsoft documentation samples already reported as O1 in the 1.6.0 check. The rest are modifiers, binary operators, `=>`, list commas, and conditionals. There are **no new refusals**: none of the new refusals from #2094 (comment in front of a lambda's `=>`) or #2100 (prefix operator, `foreach` `in`, statement `;`, …) occurs in the corpus. 3 generated files are skipped in both runs.

**Crashes.** None. Both runs end with exit code 2, because of the unsupported files only.

**Output differences.** 46 files differ: AutoMapper 10, Newtonsoft 24, command-line-api 8, serilog 4. There are 113 hunks, and I read every one. All are intended by a shipped change:

- **#2143 (most hunks, about 87 lines).** An argument list's `)` on its own line is joined behind the last argument (`new JArray(1, 2, 3)⏎);` becomes `new JArray(1, 2, 3));`), also behind a multi-line initializer (`}⏎);` becomes `});`).
- **#2100 (21 lines).** A statement `;` on its own line after a fluent chain is joined (`.IncludeBase<…>()⏎;`).
- **#2113 (6).** `:⏎base(…)`/`:⏎this(…)` becomes `: base(…)` on the constructor's continuation line.
- **#2116 (2 serilog files).** `const string⏎MT0 = …` and `readonly ITextFormatter⏎_clef = …` are joined; the wrapped arguments realign under the new `(`.
- **#2132 (2 files).** `? (cond ? 1 : -1)` inside a spread conditional becomes three lines.
- **#2045 (2 files).** `ContentDisposition =⏎{ … }` and `StartInfo =⏎{ … }` become `StartInfo = {` with the members aligned under the `{`, which shifts them far to the right.
- **#2147 (1).** `Create(reader, "…"⏎.FormatWith(…))` was laid out one argument per line by v1.6.0. It now returns to one line, a long one.
- **#2056 (2).** `};` behind an enum becomes `}`.

**Token check.** With all whitespace stripped, the 46 files differ from the v1.6.0 output only in the two removed `;`. Nothing outside layout changed.

**Idempotency.** After the 1.7.0 write run, `--check` reports `0 of 2352 file(s) need formatting` (152 unsupported, 3 generated skipped).

## 4. Verdicts

| # | Feature | Verdict |
|---|---|---|
| 1 | RH1001/RH1002 widening, builder overloads | good |
| 2 | Default-accessibility grouping RH7102/RH7103/RH7109/RH7110 | good |
| 3 | RH1003, RH2006/RH2007, RH2002, RH8501 (RH2109 not probed: Razor) | good |
| 4 | RH3002 positions and guards, RH3003 `case … when` | good |
| 5 | RH7105/RH7106 more declarations | good (RH7105 probed) |
| 6 | RH2001 narrowing | good |
| 7 | RH3106 both directions | good |
| 8 | RH0001 repeats and surrogates | good |
| 9 | RH2009 initializers | good |
| 10 | Extension-block layout, RH5110, RH5404, RH7103, RH7110 | good |
| 11 | RH5404 new shapes | good |
| 12 | Assigned-initializer brace, RH5111 | good (see O1) |
| 13 | RH3004 `static` | good |
| 14 | `};` removal | good |
| 15–17 | New joins (#2094, #2100, #2113, #2116) and their refusals | good |
| 18 | Indexer lists, one-line accessor lists | good |
| 19 | Keyword spacing (`case`, verbatim identifiers, `is`/`not`, `checked`) | good |
| 20–21 | Conditionals, patterns, argument-list `)`, switch arms, member-access lists | good |
| 22 | Fix layouts | good |

**No gap and no blocker in what 1.7.0 ships.** There is one release-step reminder and two observations.

## Release-step reminder

`Directory.Build.props` still has `<VersionPrefix>1.6.0</VersionPrefix>`, so the built CLI prints `reihitsu-format 1.6.0+3cb9f17b6…`, the same version as the v1.6.0 build. `/bump-version` handles this as an ordinary release step.

## Observations for the maintainer (not gaps)

- **O1. Assigned nested initializers move far right.** #2045 keeps `{` on the `=` line and aligns the members under it:

  ```csharp
  StartInfo = {
                  Arguments = args,
                  …
              }
  ```

  This is a visible one-time diff wherever `X =⏎{ … }` was written, which is common in object-initializer-heavy code (2 corpus files). The spec and the PR state it, so it is not a gap, but it belongs in the heads-up.
- **O2. Joined argument lists can produce long lines.** The formatter has no line-length limit, so returning a list to one line (#2147) and joining `)` (#2143) can leave lines of 200+ columns (Newtonsoft `JsonSerializerInternalReader.cs:264`). This is intended and consistent with the specs. It is mentioned only so that the notes do not promise shorter output.

## 5. Findings

None. Every probe and every corpus difference matched its spec and its PR description. The output is idempotent on the corpus and on the probes (LF and CRLF), and no analyzer and no CLI run crashed. Withheld fixes are supported end states (*Code-fix coverage*), not findings.

## Heads-up lines for the notes

- **Newly refused, files left unchanged and reported (exit code 2 unless `--suppress-unsupported` is given).**
  - a comment or directive in front of a lambda's `=>`, also on one line (`x /* c */ => x`);
  - a comment or directive in a gap the formatter now joins: in front of a `foreach`'s `in`, inside a query clause, between a prefix operator and its operand, around a postfix `++`/`--`, a relational pattern, a `.`/`::` in a name, or an array rank;
  - a comment in front of a statement's `;`, or in front of the `;` of a method's, constructor's, or operator's expression body.

  The remedy is to move the comment above the statement or behind its line. None of these occurred in the 2,352-file corpus.
- **One-time formatter diff.** Expect one when upgrading:
  - an argument list's `)` and a statement's `;` on their own line are joined;
  - `:⏎base(…)` moves to `: base(…)`;
  - wrapped declaration heads (`const string⏎Name = …`, `public⏎static⏎…`) and indexer parameter lists are joined;
  - a parenthesized nested conditional is spread;
  - `Prop =⏎{ … }` becomes `Prop = {` with the members aligned under the brace;
  - extension blocks are expanded;
  - `};` behind a type loses its `;`;
  - `case"x"` becomes `case "x"`, and `select(` becomes `select (`.
- **Rules that report more.**
  - RH1001 and RH1002: nullable/tuple keys, collection expressions, more LINQ methods and query clauses;
  - RH7102, RH7103, RH7109, and RH7110: members without an access modifier now count by their default accessibility, and RH7103/RH7110 also check extension blocks;
  - RH3002: many more positions; RH3003: `case … when`;
  - RH5111: nested initializers; RH5404: members on a brace line, and `};`; RH5110: extension `where`;
  - RH2002, RH2006/RH2007, RH8501, and RH2109 (`@functions`);
  - RH2009: field, property, and event initializers;
  - RH0001: repeated settings;
  - RH7105/RH7106: enums, local functions, and accessors.
- **Rules that report less.** RH2001 (field-keyword properties with logic, attributed or `partial` properties), RH1003 (numeric additions), RH3106 (arrays that need `delegate ()`), RH1002 (builder overloads), and RH3002 (pairs the parser would read differently).
- **Behavior change in `reihitsu.json`.** When a section or setting is repeated, the *first* occurrence now wins (previously the later one did), and RH0001 reports the repeat.
- **Minimum versions and defaults.** No minimum version is raised. No CLI option, message, or default changes.
