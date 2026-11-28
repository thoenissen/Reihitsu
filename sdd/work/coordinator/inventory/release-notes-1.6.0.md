# Reihitsu 1.6.0

This release settles how the formatter lays out continuation lines. Wrapped statements are joined after keywords, operators and modifiers, continuation lines get one extra indent level, and base lists, patterns, query clauses, array initializers and anonymous methods get a consistent shape. The naming rules are split more cleanly: local constants have a rule of their own (RH4128), and query range variables and deconstruction variables are now reported. Many code fixes are now withheld where a preprocessor directive would make their result unsafe. A few fixes that used to be withheld are offered again.

> **Heads-up:**
> - **More files are refused as unsupported.** `reihitsu-format` now leaves a file unchanged and exits with code `2` when it holds an active `#region` inside a method, accessor, initializer or type header, or anywhere in a file with top-level statements. Code bases that keep documentation-snippet regions inside test methods are affected most. It also refuses a file that has a comment or directive in one of the new places listed under *Formatter*. Move the region between members, move the comment, or pass `--suppress-unsupported` to report these files as warnings. A CI job that runs `--check` fails on such files until one of these is done.
> - **New output.** Reformatting with 1.6.0 produces a one-time diff: joined line breaks, deeper continuation lines, query clauses under `from`, base lists joined onto `:`, array-initializer braces on lines of their own, and reordered using blocks that start with a header directive. Commit it as its own change.
> - **New warning.** RH4128 is enabled by default and reports local constants that are not in camelCase. Fix All renames them in one step.

## New rules

| Rule | Title | Code fix |
|---|---|---|
| `RH4128` | Local constant names should be in camelCase | ✔ (Fix All) |

- RH4128 takes over local constants from RH4115, so `const int MaxValue = 1;` is reported once, by the new rule, and becomes `maxValue`. `_` is not reported.

## Changes to existing rules

- **RH4105** also reports query range variables (`from Item in items`, `let Twice = …`) and is now "Parameter and query range variable names should be in camelCase".
- **RH4117** now reports every deconstruction variable, such as `var (First, Second) = pair;`. **RH4115** no longer reports local constants or deconstruction variables.
- **RH4124** also reports single-letter query range variables, and **RH4122** also reports a single-letter receiver of an `extension(...)` block.
- **Casing rules** no longer report names the code cannot choose: overrides and implementations of members from another assembly, `DllImport` names, and positional record parameters for RH4120. Their fixes derive better names, for example `HTTPClient` → `_httpClient`. They keep an anonymous-object member's name by writing `new { Value = value }`.
- **RH4001** no longer reports files with top-level statements, and its fix keeps a migration's 14-digit timestamp prefix (`20210501083748_InitialCreate.cs`). **RH4009** compares a nested namespace by its full name.
- **RH5202** also reports a raw string whose closing `"""` stands behind tabs. Its fix writes the indentation as spaces, and it is now also offered for a literal used as an argument, an element or a pattern.
- **RH5412–RH5416, RH5418** report an empty body followed by `;`: `class C { };` → `class C;`.
- **RH7201–RH7207** report out-of-order usings in a block that holds a directive. A block that starts with header directives such as `#nullable enable`, `#pragma` or `#region License` is fixed, and RH7207 checks its group blank lines. In other blocks with directives, the diagnostic stays but no fix is offered.
- **Below C# 11**, layout rules no longer report inside a `$"…"` interpolation hole, and the RH3004 and RH3208 fixes are not offered there.

## Safer code fixes

- **Brace fixes** (RH3202, RH3203, RH3205–RH3208, RH5405–RH5407): the diagnostic stays, but no fix is offered when adding or removing a brace would split a `#pragma` or `#if` pair.
- **Ordering fixes** (RH7102, RH7103, RH7107–RH7109, RH7309) are now offered across closed `#pragma warning` and `#nullable` pairs. They are not offered when the moved code holds an `#if` block.
- **RH2001** is not offered next to a conditional group. It is now offered where an anonymous-object member takes the property's name (`new { Value = _value }`), and its Fix All finishes in one pass.
- **RH5409–RH5411** remove a trailing comma in front of `#elif`, `#else` or `#endif`.
- **RH7310** is not offered when a comment stands above the region and code below it.
- **Fixes that format code in the middle of a line** (RH5302, RH5305, RH5308 and the expression-body fixes) now measure from the start of the line. RH5419 and RH5401 offer the one-line fix across a line break after a modifier.
- The diagnostic stays, but no fix is offered when the code holds one of the new unsupported shapes (see *Formatter*).

## Formatter

- **Joins:** a line break directly behind `return`, `throw`, `await`, `new`, a cast, a modifier, `is`, `not`, `and`, `or`, `in` or a lambda's `=>` is removed, as is one in front of `with` or `when`: `return⏎x;` → `return x;`, `public⏎static` → `public static`. A wrapped pattern chain puts one `and`/`or` per line.
- **Continuation lines** are indented one level deeper than the line they continue, and query clauses align under `from`:
  ```csharp
  var q = from x in items
          where x.IsActive
          select x;
  ```
- **Base lists** join their first type onto `:` and align the rest under it: `class D :⏎IDisposable,⏎ICloneable` → `class D : IDisposable,` with `ICloneable` below `IDisposable`.
- **Positional patterns** are laid out like list patterns, and the blank line in front of their `)` is removed. `x is(1)` → `x is (1)`.
- **Multi-line array initializers** put their braces on lines of their own:
  ```csharp
  var e = new[]
  {
      1, 2,
      3, 4
  };
  ```
- **Anonymous methods** align their block under `delegate` wherever they stand, and `int⏎(int x) => x` is joined to `int (int x) => x`.
- **Using blocks** that start with a header directive are reordered, with the directive kept at the top.
- **Raw strings** indented with tabs are re-indented with spaces under the opening quotes. The string's value does not change.
- **Empty type bodies:** `class C { };` → `class C;`.
- **Below C# 11**, no line break is written inside a `$"…"` interpolation hole. An `if`/`else` whose `#if` group crosses the `else` is no longer braced.
- **Unsupported syntax:** the formatter leaves the file unchanged and reports it when it holds:
  - an active `#region` or `#endregion` inside a method, accessor, initializer or type header, or anywhere in a file with top-level statements. Regions between members are formatted as before;
  - a comment or directive in a gap the formatter now joins, such as `return /* c */ x;`, or an `#if` around a modifier (`public⏎#if X⏎override⏎#endif`);
  - a comment or directive behind an assignment operator, a declaration's `=`, a switch arm's `=>`, or the `=` of an attribute argument or using alias, such as `y = // c⏎1;`;
  - a comment inside omitted type arguments, such as `typeof(Dictionary<, /* c */>)`.

## CLI

- The `--dry-run` diff header now uses a path relative to the current directory (`--- a/src/A.cs`), so `git apply` and `patch -p1` accept the output.
- The new unsupported shapes are reported with their own messages, for example `unsupported syntax: a region directive inside a member`.

## Bug fixes

- A single-line interpolated string at the start of a collection inside an argument list is no longer joined onto the `[` or `{` in front of it.

## Upgrading

```shell
dotnet add package Reihitsu.Analyzer --version 1.6.0
dotnet tool update -g Reihitsu.Cli --version 1.6.0
```

Run the formatter once over your code base and commit the result as its own change. Then check the files it reports as unsupported: move regions out of members and comments out of the reported gaps, or pass `--suppress-unsupported`. Apply RH4128's Fix All to rename local constants.
