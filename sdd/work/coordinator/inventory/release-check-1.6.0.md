# Release-readiness check — Reihitsu 1.6.0

I checked a detached worktree of `origin/main` at `786e3984` (44 commits since `v1.5.0` / `5af53bd`). It was built with `scripts/build.sh` (Release, 0 warnings, 0 errors). For comparison, I built the `v1.5.0` CLI in a second worktree. Probes ran through the built CLI (`reihitsu-format`) and `scripts/apply-fix.sh` on small inputs in the scratchpad. A differential corpus run used the same four repositories as the 1.4.0 check: shallow clones of Newtonsoft.Json (`52fa3ae`), serilog (`43105b3`), AutoMapper (`79d10de`), and command-line-api (`1b0c04a`), 1,886 `.cs` files. Nothing was committed or pushed.

## 1. Scope

I collected and sorted the scope as `.claude/commands/generate-release-notes.md` sections 1 and 2 describe. I read every PR description of the range and checked the facts in step 6 against the diff. The range has no dependabot or version-bump commits.

**Out of the notes (internal):**

- tests and architecture tests: #1932, #1967, #1975, #1992, #1998;
- scripts and tooling: #1921, #1966, #1993;
- the squad: #1980, #1983;
- working docs: #1964;
- refactors with identical output: #1952, #1965;
- spec-only changes, with no behavior change: #1984, #1991, #2002;
- text only: #1938, the RH7003 page;
- the Playground (#1942), which is not part of the package or the CLI.

**Step-6 facts:**

- **Rule pages.** One page was added: `RH4128.md`. Nine pages were modified: RH4001, RH4009, RH4105, RH4115, RH4117, RH4122, RH4124, RH5202, and RH7003. None was removed or renamed.
- **Package README.** It adds a row for RH4128 (fix ✔, formatter ❌) and new titles for RH4105 and RH4124.
- **CLI.** It has no new option. The `--dry-run` header changes (CLI-024, see 21).
- **Shipped projects.** The `.csproj` files of Reihitsu.Analyzer, Reihitsu.Analyzer.CodeFixes, Reihitsu.Formatter, Reihitsu.Core, and Reihitsu.Cli are unchanged, so there is no new dependency and no target-framework or Roslyn change. `Directory.Build.props` only passes `reihitsu.json` to the repository's own build.

| # | Section | PR(s) | User-visible change |
|---|---|---|---|
| 1 | New rules | #1987 | RH4128 *Local constant names should be in camelCase*. It is a Warning, enabled by default, with a rename fix and Fix All. `_` is exempt |
| 2 | Existing rules | #1987 | RH4115 drops local constants, deconstruction variables, and `_`. RH4117 owns every deconstruction variable. RH4105 also reports query range variables and is retitled *Parameter and query range variable names…*. Every casing fix keeps an anonymous-object member's name (`new { Value = value }`) |
| 3 | Existing rules | #1974 | RH4124 also reports single-letter query range variables and is retitled. RH4122 also reports a single-letter receiver of an `extension(...)` block |
| 4 | Existing rules / fixes | #1934, #1947, #1969 | Casing fixes derive better names: `HTTPClient`→`_httpClient`, and existing `I`/`T_` prefixes are counted. A fix is withheld instead of writing `@class`. Combining marks are accepted. Dictated names (overrides or implementations from another assembly, `DllImport` names, record positional parameters for RH4120) are not reported. A fix is kept where the rename only adds a qualifier such as `this.` |
| 5 | Existing rules | #1973, #1986 | RH4001 skips files with top-level statements, and its fix keeps a 14-digit migration timestamp prefix. RH4009 compares a nested namespace by its full name |
| 6 | Existing rules + formatter | #1923, #1953 | RH5202 reports a raw string whose closing `"""` stands behind tabs, and its fix writes the stripped indentation as spaces. The fix is now also offered for a literal in an argument, element, or pattern position. The formatter writes the same spaces |
| 7 | Existing rules + formatter | #1954 | RH5412–RH5416 and RH5418 report `class C { };`. The fix and the formatter write `class C;` |
| 8 | Existing rules / fixes + formatter | #1968, #1996 | RH7201–RH7207 report out-of-order usings in a block that holds a directive, without a fix. A block led by header directives (`#nullable`, `#pragma`, `#region License`) is fixed and reordered by the formatter, and RH7207 checks its group blank lines |
| 9 | Existing rules + formatter | #1945, #1976 | Below C# 11, no line break is written into a `$"…"` interpolation hole. Layout rules (RH5001–RH5019, RH5021, RH5029, …) do not report there, and the RH3004 and RH3208 fixes are withheld there |
| 10 | Safer fixes | #1940 | The ordering fixes (RH7102, RH7103, RH7107–RH7109, RH7309) are allowed across closed `#pragma warning` and `#nullable` pairs. Any `#if` block in moved code withholds RH7102, RH7103, RH7109, and RH7309 |
| 11 | Safer fixes | #1951, #1997 | The RH2001 fix is withheld for any conditional group next to the property. It is offered where an anonymous member takes the property's name (`new { Value = _value }`), and its Fix All finishes in one pass |
| 12 | Safer fixes | #1955 | The RH5409–RH5411 fix removes a trailing comma in front of `#elif`, `#else`, or `#endif` when no `#if` follows. The formatter keeps the comma |
| 13 | Safer fixes + formatter | #2003 | The brace fixes (RH3202, RH3203, RH3205–RH3208, RH5405–RH5407) are withheld when a brace would split a directive pair. RH7310 is withheld when a comment sits above the region and code below it. The formatter does not brace an `if`/`else` body across a conditional group |
| 14 | Formatter | #1920 | Joins after `return`, `throw`, `await`, `new`, `is`, `not`, `and`/`or`, modifiers, casts, `=>`, `in`, `with`, `:` of a base list, `when`, and more. Wrapped pattern chains get one `and`/`or` per line. Continuation lines get +1 indent, and query clauses align under `from`. `x is(1)` becomes `x is (1)`. New refusals: a comment or directive in any joined gap, including a conditional modifier (FMT-UNSUP-017), and inside omitted type arguments (FMT-UNSUP-018) |
| 15 | Formatter | #1944 | New refusals: a comment or directive behind any assignment operator or a declaration's `=` (FMT-UNSUP-020), behind a switch arm's `=>` (021), or behind an attribute argument's or using alias's `=` (022). FMT-UNSUP-019 is retired. More fixes are withheld on such code |
| 16 | Formatter | #1933, #1946 | A wrapped base list joins its first type onto `:`. A wrapped positional pattern is laid out like a list pattern. Patterns behind `and`, `or`, or `not` are anchored, and the RH5206 fix follows. The blank line in front of a positional pattern's `)` is removed |
| 17 | Formatter | #1985 | Anonymous-method blocks align under `delegate` everywhere. A comment in front of a hole's `}` takes the brace's column. `int⏎(int x) => x` is joined |
| 18 | Formatter | #1995 | Refusal: an active `#region`/`#endregion` inside a member, a type header, or any file with top-level statements (FMT-UNSUP-023), with fixes withheld. Multi-line array initializers put their `{`/`}` on lines of their own, and rows are aligned |
| 19 | Fixes (layout) | #1920 | Fixes that format a node in the middle of a line (RH5302, RH5305, RH5308, expression-body fixes) measure from the line start. RH5419 and RH5401 offer the one-line fix across a modifier line break. The RH5111 fix collapses a wrapped property |
| 20 | Bug fix | #1995 | A single-line interpolated string at the start of a collection inside an argument list is no longer joined onto `[`/`{` |
| 21 | CLI | #1922 | The `--dry-run` diff header uses a path relative to the current directory with `/` (`--- a/src/A.cs`), or the full path without `a/`/`b/` for a file outside it |

**21 scope items.**

## 2. Verdicts

| # | Feature | Verdict |
|---|---|---|
| 1–5 | New RH4128; casing split; RH4124/RH4122; casing derivation; RH4001/RH4009 | good |
| 6 | RH5202 tabs + formatter raw-string tabs | good |
| 7 | `class C { };` | good |
| 8 | Using blocks with directives (report) and header-led blocks (fix and formatter) | good |
| 9 | Interpolation holes below C# 11 | good |
| 10–13 | Fix withholding and offering across directives | good |
| 14–15, 18 | New unsupported shapes FMT-UNSUP-017, -018, -020, -021, -022, -023 | good, with observations O1 and O2 |
| 16–17, 19–20 | Layout changes (base lists, patterns, anonymous methods, lambda return type, arrays, fix layout) | good |
| 21 | `--dry-run` header | good |

**No gap and no blocker in what 1.6.0 ships.** There is one release-step reminder and two observations for the maintainer.

## 3. Evidence: probes

**Refusals.**

- **Messages.** Each refused probe printed `error: <path>(l,c): unsupported syntax: <reason>. The file was left unchanged.` The summary counts the file as skipped, and the exit code is 2.
- **FMT-UNSUP-023, refused:**
  - `#region` in a method body, at (5,9);
  - `#region Setup⏎var a = 1;⏎#endregion` in a top-level file, at (1,1).
- **FMT-UNSUP-023, not refused:** regions around usings, between members, in a nested type, between the members of an extension block, in front of a type's `}`, and an inactive region inside `#if NEVER` in a method. These regions only get the usual name and `#endregion // Name` normalization.
- **FMT-UNSUP-017:**
  - `return /* c */ x;` gives `a comment or directive between return, throw, await, or new and what follows it`;
  - `public⏎#if X … #endif⏎void M()` gives `behind a modifier`.
- **FMT-UNSUP-018:** `typeof(Dictionary<, /* c */>)` is refused.
- **FMT-UNSUP-020:** `y = // c⏎1;` is refused.
- **FMT-UNSUP-021:** `1 => // c⏎2` in a switch arm is refused.
- **FMT-UNSUP-022:** `AllowMultiple = // c⏎true` is refused.
- **Ordinary code is not refused.** None of these is refused: `// c` above `return`, `return x; // after`, `case 1: // one`, an own-line comment in a switch expression, `_ => 0 // last`, `#if DEBUG` around a whole member, `[Obsolete]` on its own line, and `x => x + 1; // trailing`. A clean, already formatted file was not changed apart from the final-newline removal, which v1.5.0 also applies.

**SHARED-FIX-010 and the fix guards.**

| Probe | Result |
|---|---|
| RH5206 on a switch expression with `#region` among its arms | reported, no fix offered |
| RH5302 on a statement whose leading trivia holds a `#region` (the formatted node does not hold it) | fixed, which is correct |
| RH3202 with a `#pragma disable`/`restore` pair around the whole member | fixed |
| RH3202 with the pair split by the `=>` | no fix offered (#2003) |
| RH5405 with a pragma pair around the `if` body | no fix offered |
| RH7310 with a comment above the region and code below it | no fix offered |
| RH7103 with a closed `#pragma` pair in the moved method | fixed |
| RH7103 with `#if DEBUG` in the moved method | no fix offered (#1940) |
| RH2001 with `#endif` in front of the property | no fix offered (#1951) |
| RH2001 on `new { Value }` | gives `new { Value = _value }` (#1997) |

**Rules (`apply-fix.sh`, LF and CRLF, no line-ending drift).**

| Rule | Probe | Result |
|---|---|---|
| RH4128 | `const int MaxValue` | becomes `maxValue`; `_` is not reported |
| RH4115 | a local constant and a deconstruction | not reported |
| RH4115 | `var Class` | reported, no fix offered (no `@class`) |
| RH4117 | `var (First, Second)` | becomes `first`, `second` |
| RH4105 | `from Item … let Twice` | becomes `item`, `twice` |
| RH4106 | `HTTPClient` | becomes `_httpClient` |
| RH4001 | `Program.cs` with top-level statements | not reported |
| RH4001 | `20210501083748_InitialCreate.cs` | renamed to `20210501083748_SomeMigration.cs` |
| RH5202 | tab-indented raw string | the stripped tabs become one space per character; the literal's value is unchanged |
| RH5412 | `class C { };` | becomes `class C;` |
| RH5409 | `High,` in front of `#endif` | becomes `High` |
| RH7203 | block led by `#nullable enable` | reordered |
| RH7203 | `#pragma` among the usings, or an empty `#if`/`#endif` in front of the block | reported, no fix offered |
| RH5001 | inside a `$"…"` hole | no report at `--lang-version 10`; at `latest` it is reported and fixed |

RH4122 and RH4124 have no code fix (apply-fix: "no code fix provider declares"), as the package README states.

**Formatter.**

- **Joins (`f05`).** `public⏎static` gives `public static`. `o is⏎int` gives `o is int`. `return⏎2;` gives `return 2;`.
- **Arrays.** `int[] a = { 1, 2,⏎3, 4 };` gives `int[] a = {` with elements one level in and `}` under `{`. With `new[]`, the `{` goes under `new`. A multi-line multi-dimensional row gets its own brace lines (FMT-BREAK-046, FMT-INDENT-023).
- **Positional pattern (FMT-BLANK-019).** The blank line in front of `)` is removed, and `)` stands under `(`.
- **Base list (FMT-BREAK-042).** `class D :⏎IDisposable,⏎ICloneable` gives `class D : IDisposable,` with `ICloneable` aligned under it. v1.5.0 put both types in column 0.
- **Anonymous method.** The block aligns under `delegate` in a conditional branch. v1.5.0 put it in the statement's column.
- **Lambda return type.** `int⏎(int x) => x` gives `int (int x) => x`.
- **Raw string.** A tab-indented raw string becomes spaces and aligns under the opening quotes.
- **Using block.** A `#nullable enable`-led block is reordered with the directive kept at the top.
- **`if` with a conditional group.** An `if` whose `#if X` group starts in the body and ends behind the `else` stays unbraced.
- **Pattern spacing.** `x is(1)` gives `x is (1)`.
- **C# 10 hole.** At `--lang-version 10`, the block lambda in a hole stays on one line. At `latest`, it is broken.
- **`--dry-run` header.** It now reads `--- a/f02_region_between_members.cs`; v1.5.0 printed `--- a//tmp/…/f02….cs` (CLI-024).

## 4. Evidence: corpus (1,886 files)

**Refusals.** v1.6.0 refuses 147 files; v1.5.0 refused 8.

- The 8 old refusals are unchanged, with the same files and reasons.
- **137 new refusals** come from FMT-UNSUP-023 (`a region directive inside a member`). All are in `Newtonsoft.Json.Tests`, and 136 of them are documentation-sample snippet regions under `Documentation/`, such as:

  ```csharp
  public void SerializeObject()
  {
      #region SerializeObject
      …
  ```

  See O1.
- **2 new refusals** come from FMT-UNSUP-017 (`behind a modifier`), a conditional modifier:
  - `Newtonsoft.Json/…/DefaultSerializationBinder.cs(204)`: `public⏎#if HAVE_…⏎override⏎#endif`;
  - `command-line-api/…/UnconditionalSuppressMessageAttribute.cs(25)`: `#if SYSTEM_PRIVATE_CORELIB⏎public⏎#else⏎internal⏎#endif`.

  See O2.
- There are no refusals for FMT-UNSUP-018, -020, -021, or -022.

**Output differences.** Of the files neither version refuses, 155 differ (AutoMapper 43, Newtonsoft 87, command-line-api 13, serilog 12), in 307 hunks. I read every hunk, and each one is intended by a shipped change:

- **#1920:**
  - `return⏎expr`, `(T)⏎expr`, `x =>⏎expr`, and `foreach (… in⏎expr)` are joined;
  - `:⏎base(…)`, `:⏎this(…)`, a `;` on its own line, and a declarator behind `#endif` get the +1 continuation indent;
  - switch-arm values behind `=>` and operands behind a comment get the continuation indent instead of column 4/8;
  - query clauses align under `from`.
- **#1933:** wrapped base lists are joined onto `:`, and a primary-constructor `: Base(…)` is joined onto the header.
- **#1995:** `new[] { new Item { … }, … }` puts its braces on lines of their own, and so does `new[] {` followed by a wrap.
- **#1996:** `#region License`-led using blocks in Newtonsoft are reordered, and group blank lines are added.
- **#1985:** `new(delegate⏎{` blocks align under `delegate`.

No difference is unexplained, and nothing outside formatting changed.

**Idempotency.** After the 1.6.0 write run, `--check` reports `0 of 1886 file(s) need formatting` (147 unsupported, 3 generated skipped). The output is idempotent.

## Release-step reminder

`Directory.Build.props` still has `<VersionPrefix>1.5.0</VersionPrefix>`, so the built CLI prints `reihitsu-format 1.5.0+786e3984…`. `/bump-version` handles this as an ordinary release step, so it is not a gap.

## Observations for the maintainer (not gaps; specs and the maintainer decided them)

- **O1. Snippet regions inside methods now refuse the whole file.** In the corpus, this is 137 of 1,886 files (7.3%), all in one repository that uses docfx-style `#region SampleName` blocks inside test methods. FMT-UNSUP-023 declares it deliberately (the #1995 review notes record the maintainer's decision), and RH7303 already reports such regions. The CLI keeps exit code 2 for these files unless `--suppress-unsupported` is given, so a CI job that runs `reihitsu-format --check` on such a code base fails after the upgrade. This belongs in the heads-up.
- **O2. A conditional modifier is refused.** The shape is `public⏎#if X⏎override⏎#endif`, or `#if … public #else internal #endif` in front of a declaration. It hit 2 files in the corpus. FMT-UNSUP-017 names this case explicitly as a maintainer decision. The remedy is to write the whole declaration in each branch.

## 5. Findings

None. Every probe and every corpus difference matched its spec. Withheld fixes are supported end states (*Code-fix coverage*), not findings.

## Heads-up lines for the notes

- **Newly refused, files left unchanged and reported.** The cases and their remedies:
  - an active `#region`/`#endregion` inside a method, accessor, initializer, or type header, or anywhere in a file with top-level statements. Remedy: move the region between members, or remove it.
  - a comment or directive in a gap the formatter now joins: behind `return`, `throw`, `await`, `new`, a cast, a lambda's `=>`, `is`, `and`/`or`/`not`, a modifier (also `#if` around a modifier), in front of `with`, `when`, or a base list's `:`. Remedy: move the comment above the statement or behind its line, or put `#if` around whole declarations.
  - a comment or directive behind `=`, `+=`, and other assignment operators, a declaration's `=`, a switch arm's `=>`, or an attribute argument's or using alias's `=`.

  All of these give exit code 2 unless `--suppress-unsupported` is given.
- **One-time formatter diff.** Expect one when upgrading: joined line breaks, +1 continuation indents, query clauses under `from`, base lists joined onto `:`, multi-line array initializers with braces on lines of their own, anonymous-method blocks under `delegate`, reordered header-led using blocks with group blank lines, `x is (1)` spacing, and `class C { };` to `class C;`.
- **New rule, enabled by default.** RH4128 (local constants in camelCase, Warning, with a fix).
- **Rules that report more.** RH4105 and RH4124 (query range variables), RH4122 (`extension(...)` receivers), RH4117 (all deconstruction variables), RH5202 (raw strings behind tabs), RH5412–RH5416 and RH5418 (`{ };`), and RH7201–RH7207 (using blocks with directives).
- **Rules that report less.** RH4115 (constants and deconstruction moved out), casing rules for dictated names, RH4001 for files with top-level statements, and layout rules inside `$"…"` holes below C# 11.
- **Minimum versions and defaults.** No minimum version is raised, and no CLI default changes. The `--dry-run` diff header is now relative, so `git apply` and `patch -p1` can use it.
