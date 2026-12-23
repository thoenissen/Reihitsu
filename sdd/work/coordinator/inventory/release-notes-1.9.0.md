# Reihitsu 1.9.0

This release teaches the formatter to wrap long lines. A line over a maximum line length — 150 characters unless you set another in `reihitsu.json` or on the command line — is wrapped at member-access chains, argument and parameter lists, operators, conditional expressions, patterns, collections, initializers, and base lists. The formatter also settles spacing, blank lines, and keyword splits it used to leave as written, so code written without any layout now comes out formatted in most files.

> **Heads-up:**
> - **New output.** Reformatting with 1.9.0 produces a one-time diff: every line over 150 characters is wrapped, and spacing, blank lines between members and field groups, and split keywords are made uniform. Choose another limit with `formatting.maximumLineLength` in `reihitsu.json`, or with `--max-line-length`. Commit the diff as its own change.
> - **A faulty `reihitsu.json` stops the CLI.** When the nearest `reihitsu.json` holds anything RH0001 reports — an unknown section or setting, an invalid value — or cannot be read, `reihitsu-format` stops with exit code `2` before any file is read and names the file and the problem. Fix the file, or pass `--max-line-length`, which skips reading it.
> - **Tuples stay on one line.** A tuple and the names of a deconstruction are joined onto one line even when that line is longer than the limit.
> - **More files are refused as unsupported.** `reihitsu-format` leaves a file unchanged and exits with code `2` (unless you pass `--suppress-unsupported`) when it holds a comment or directive in one of the new places listed under *Formatter*.
> - **Roslyn 5.13.0 is still required.** The current .NET SDK still ships Roslyn 5.12, so keep the compiler toolset reference from 1.8.0 (see *Upgrading*).

## Changes to existing rules

- **RH0001** checks the new `formatting` section of `reihitsu.json`: `maximumLineLength` must be a whole number from 1 upwards.
- **RH5021 and RH5029** treat a deconstruction declaration (`var (a, b) = t;`) as a local declaration and report the missing blank line around it.
- **RH6003** no longer reports the space behind a label's colon in `case 1: ;` or `L: ;`.

## Safer code fixes

- **Fixes never wrap by length.** Code fixes that format through the formatter write the new spacing, blank lines, and layout, but never wrap a line because it is long; that stays with `reihitsu-format`.
- **Now offered:** RH5401 and RH5419 where only a wrapped `;` or a line break inside a type kept the member on several lines.
- **Changed output:** RH5403 lays out a statement behind a label from the label. RH5110 puts the `=>` below the last `where` clause.
- **Withheld:** RH3209, RH3210, RH5401, RH5408, and RH5110 are not offered where their result would hold one of the newly refused shapes. RH5403 and RH3208 are not offered with a comment directly in front of a label, and RH5110 not with a tab in front of kept multi-line code. The diagnostic stays.
- **RH3002** no longer turns `a[1 ..⏎..2]` into the unparsable `a[1....2]`.

## Formatter

- **Maximum line length.** Set it in `reihitsu.json`, or override it per run:

  ```json
  { "formatting": { "maximumLineLength": 120 } }
  ```

  `reihitsu-format --max-line-length 120 src` uses 120 and reads no `reihitsu.json`. The nearest `reihitsu.json` above each file applies.
- **Wrapping.** A line over the limit is wrapped outermost first, and a construct is then broken completely:

  ```csharp
  var r = items.Where(x => x.IsActive && x.Count > 0)
               .Select(x => new Item(x.Id, x.Name, x.Owner))
               .OrderBy(x => x.Name)
               .ToList();
  ```

  - member-access chains with two or more calls, argument lists, parameter lists, and `orderby` orderings;
  - binary and logical operators, with the operator leading the new line; `? :`; `and`/`or` patterns;
  - collection expressions, array and object initializers, list, positional, and property patterns, and base lists. A primary constructor whose parameters span lines puts its base list on its own `:` line.
  - A construct you broke in part is broken completely once one of its lines is too long. A `for` header is one line, or one part per line.
  - Never broken: a comparison with `null`, `true`, `false`, or a number; a construct with a single element; a tuple type; an operator inside an index or an array size. A line without any of these break points stays as long as it is.
- **Spacing:**
  - No space in front of an argument list, an element access, or a declaration's, type's, or attribute's brackets (`void N ()` → `void N()`, `int [] a` → `int[] a`), and none between `typeof`, `default`, `sizeof`, `checked`, `unchecked` and `(`, or around `::`.
  - One space behind a spread or slice `..` (`[..arr]` → `[.. arr]`); a range stays tight (`a[1..^1]`).
  - One space inside one-line initializer and property-pattern braces, behind a label's colon (`J:M(x);` → `J: M(x);`), behind `when`, and in front of a switch expression's `switch`. Function-pointer `<>` and an explicit interface member's dot are tight.
- **Blank lines:** between members, between field groups (constants, static fields, instance fields, events), behind the usings and a file-scoped namespace, and between braced switch sections. The blank line between two undocumented fields of one group is removed. A deconstruction declaration gets the blank lines of a local declaration.
- **Joins:** split keywords such as `yield⏎return`, `goto⏎case`, and `using⏎static` are joined, and so are `int⏎?`, `int⏎*`, `List⏎<int>`, a generic call's type arguments, `orderby` orderings that fit on one line, and a `..` or `;` that stood alone on its line.
- **Bodies and labels:** the body of an unbraced `while`, `for`, `foreach`, `using`, `lock`, `fixed`, or `do` moves to its own line. A statement behind a label is laid out from the label. Every kept `=>` is laid out the same way, and goes below a `where` clause or a `: base(…)` / `: this(…)` initializer.
- **Unsupported syntax:** the formatter leaves the file unchanged and reports it when it holds a comment or directive
  - in front of the `?`, `*`, or `<` of a type;
  - inside a keyword pair such as `yield return`, `goto case`, or `using static`, or around a `..` it would join;
  - a comment in front of a declaration's `;`.

## Bug fixes

- `a[1 ..⏎..2]` is formatted as `a[1.. ..2]` instead of the unparsable `a[1....2]`.

## Upgrading

```shell
dotnet add package Reihitsu.Analyzer --version 1.9.0
dotnet tool update -g Reihitsu.Cli --version 1.9.0
```

Until your .NET SDK ships Roslyn 5.13 or newer, keep the compiler toolset reference, for example in `Directory.Build.props`:

```xml
<PackageReference Include="Microsoft.Net.Compilers.Toolset"
                  Version="5.13.0"
                  PrivateAssets="all" />
```

Run the formatter once over your code base and commit the result as its own change, then check the files it reports as unsupported.
