# Reihitsu 1.8.0

This release gives more constructs a fixed layout in the formatter. Enum members get their own lines, attribute lists are placed the same way whatever their target or content, and the remaining wrapped declaration heads are joined. Layout code fixes now change only the line breaks of what they report and keep the code inside as written, and the parameter-list fixes lay out the whole list the way the formatter does. RH3002 reports redundant parentheses in many more places, and RH7103 understands C# 14 instance operators.

> **Heads-up:**
> - **Roslyn 5.13.0 required.** The analyzer package is now built against Roslyn 5.13.0 (it was 5.12.0). An IDE or .NET SDK with an older compiler does not load it. Update Visual Studio or the .NET SDK to a version that ships Roslyn 5.13 or newer.
> - **New output.** Reformatting with 1.8.0 produces a one-time diff. The most common change is every enum member on its own line. `extern alias` directives, `using` directives, and `[assembly: …]`/`[module: …]` lists that share a line are split. A lambda's attribute lists join the lambda's line. `param:` and `typevar:` lists on a declaration get their own line. Wrapped declaration heads such as `class⏎C`, `namespace⏎N`, and `ref⏎int` are joined. Commit the diff as its own change.
> - **More files are refused as unsupported.** `reihitsu-format` leaves a file unchanged and exits with code `2` (unless you pass `--suppress-unsupported`) when it holds a comment or directive in one of the new places listed under *Formatter*.
> - **More reports.** RH3002 and RH7103 report code they did not report before (see *Changes to existing rules*).

## Changes to existing rules

- **RH3002** reports redundant parentheses in the remaining positions: `using` resources, `checked(…)`/`unchecked(…)`, query clauses, collection elements and spreads, array and `stackalloc` sizes, `goto case`, anonymous-object members, and around a simple operand in `?:` conditions, prefix `&`/`*`/`^`, ranges, in front of `switch` and `with`, and in postfix `++`/`--`/`!` (`(a)++` → `a++`). It still leaves pairs whose removal would change the meaning, such as `[(..xs)]`, `select (x)`, and a query in front of `into`. Analysis of deeply nested code is also much faster.
- **RH7103** treats an operator as static only when it is declared `static`. C# 14 compound-assignment, increment, and decrement operators written without `static` are instance members, so a static operator behind them is now reported, and the fix moves it in front.
- **Attribute rules (RH5501–RH5531)** no longer report a lambda's own attribute lists (`Func<int, int> f = [A] (int x) => x;`). RH5523, RH5524, and RH5529 no longer report a `param:` or `typevar:` list on a declaration that is not a parameter or type parameter.
- **RH5527, RH5528, RH5530, RH5531** no longer report an attributed accessor list that the formatter keeps on a one-line property with a multi-line initializer. RH5531 asks for `[A] [B]` to be merged there.

## Safer code fixes

- **Layout fixes keep the code they move.** The fixes of RH5101, RH5102, RH5110, RH5303–RH5308, RH5403, RH5404, and RH5417 change only the line breaks and delimiters of what they report. The code inside each part stays as written: `1+2` is no longer turned into `1 + 2`, expression bodies are no longer converted, and declaration headers are kept. Comment and directive lines above a moved part move with it, and nested reports are fixed in one Fix All.
- **Parameter lists:** the RH5105, RH5106, RH5107, RH5108, and RH5109 fixes lay out the whole list the way the formatter does: the first parameter behind `(`, the rest aligned under it, and the list on one line when it fits. They are not offered when the list holds a comment, a directive, or disabled text. The RH5419 fix joins an indexer's parameter list only where the formatter does.
- **Members on a shared line:** fixes that move a member off a line it shares with another member write the same line break in every case. They use spaces instead of tabs, separate members across a comment, and give a closing `}` left on the member's line its own line. Fix All now gives the same result as the single fixes in one pass. RH3209/RH3210 are now offered across a one-line comment gap, and the empty-type fixes (RH5412–RH5416, RH5418) are offered for a type behind another type's `}`.
- **Statement blank lines:** the fixes of the statement blank-line rules (RH5001–RH5021, RH5029) put the blank line behind leading preprocessor directives. These fixes, RH3208, and RH5103 give a moved statement the column of its enclosing block and are now offered inside object initializers and anonymous objects. RH5103 no longer copies the previous line's indentation.
- **RH3004** is offered where an anonymous method is the operand of a cast, a binary operator, or `!`, and wraps the lambda in parentheses: `(Func<int, int>)((int x) => x + 1)`. It is withheld where the lambda would bind differently. A comment behind the `}` no longer keeps the block body. RH3004 and RH7004 are now offered for moved code that holds multi-line raw, verbatim, or interpolated strings or `/* */` comments.
- **RH3005** moves a multi-line operand as one piece. It is withheld when both operands span lines or an operand's lines would land too far left.
- **RH3103** keeps the code behind the rewritten type as written (directives, comments, line endings).
- **RH7101** splits a combined field even when another member of the type holds a shape the formatter refuses.
- **RH5113** is offered for a declaration that holds a refused comment, and in a file with a syntax error outside the declaration.
- **Smaller fixes:** RH3201 keeps the indentation of the code behind a removed empty comment. RH7501 drops the blank line in front of the moved `break`. RH5403 lays out an `else if` under its `else`. The empty-type fixes are offered with a comment or directive between `}` and `;` (`class A { } // note⏎;` → `class A; // note`). The attribute separate-line fix is offered when only the list's own type is missing a brace.
- **Fixes withheld on refused shapes:** fixes whose result would hold one of the newly refused shapes (see *Formatter*) are not offered there; the diagnostic stays.

## Formatter

- **Enums:** every enum member gets its own line, whatever the line length (`enum E { A, B }` → one member per line). A leading comma moves behind the member before it, and an attribute list in front of a later member starts its own line. Members in an inactive `#if` branch stay as written.
- **File header:** `extern alias` directives, `using` directives, and `[assembly: …]`/`[module: …]` lists each start their own line when they share one (`using System;using System.IO;` → two lines), also inside a namespace.
- **Attribute lists:**
  - A lambda keeps its attribute lists on its line, and several lists are merged: `[A]⏎(int x) => x` → `[A] (int x) => x`, `[A] [B] (int x) => x` → `[A, B] (int x) => x`.
  - Line breaks inside an attribute list's brackets are joined: `[return⏎:Obsolete]` → `[return: Obsolete]`.
  - `param:` and `typevar:` lists on a declaration are laid out like every other list, on their own line and one attribute per list: `[typevar: A] class D<T>` → `[typevar: A]⏎class D<T>`.
  - An attribute list with a comment or directive between its brackets is placed like every other list: `[A /* c */] void N()` puts the list on its own line. The attribute placement fixes are now offered for such a list.
  - An attributed accessor list stays on a one-line property even when its initializer spans lines: `X P { [A] get; set; } = new X⏎{ … }`.
- **Joins:**
  - a type's keyword and name (`class⏎C`, `record struct⏎R`), `namespace⏎N`, a using declaration's `using⏎var`, `ref⏎int` and `scoped⏎ref`, and a pattern's designation (`o is { }⏎r`, `a is []⏎l`);
  - a parameter list whose only break stood behind a parameter's attribute list: `void P([A]⏎int a, int b)` → `void P([A] int a, int b)`.
- **Semicolons:** the `;` behind a declaration's `}` is kept when another build configuration needs it (disabled text or a conditional directive around it), and an empty type there keeps its braces.
- **One pass:** type-parameter lists such as `class C<[A(int⏎.MaxValue)] T,⏎U>` and index lists that hold a lambda with attribute lists are formatted in one pass.
- **Unsupported syntax:** the formatter leaves the file unchanged and reports it when it holds a comment or directive:
  - between a declaration's type and its name (`public int /* c */ P { get; set; }`), or inside a declaration's type;
  - behind `delegate`, `event`, `implicit`, `explicit`, `operator`, or `checked` in a declaration;
  - between an indexer's `this` and `[`, or in front of a parameter list's `(`;
  - between a type declaration's keyword and its name, or between `namespace` and its name;
  - inside a `ref` or `scoped` type, or in front of a pattern's designation;
  - a directive behind a using declaration's `using`;
  - in front of the `{` of a plain auto-accessor list (`int Q /* q */ { get; set; }`).

## Bug fixes

- The RH2004 fix adds `public` to an operator or conversion operator without an access modifier. Before, it added `private`, which does not compile.
- The RH3103 fix is no longer offered for a comment behind the type on its line; it used to produce `int /* c */? /* c */ _n`.
- The attribute-list split fix is no longer offered for a list with a syntax error, where it could merge the last attribute into the next token.
- Formatting a long parameter list with leading commas is no longer quadratic in the list's length.

## Upgrading

```shell
dotnet add package Reihitsu.Analyzer --version 1.8.0
dotnet tool update -g Reihitsu.Cli --version 1.8.0
```

Make sure your IDE or .NET SDK ships Roslyn 5.13 or newer. Run the formatter once over your code base and commit the result as its own change, then check the files it reports as unsupported.
