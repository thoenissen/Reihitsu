# Reihitsu 1.7.0

This release continues the formatter's work on line breaks: more wrapped constructs are joined back onto one line, argument lists close on the line of their last argument, switch-expression arms each get their own line, and extension blocks are laid out like types. Many existing rules got a sharper scope. The equality, ordering, and redundant-parentheses rules report more of the code they name, and several rules stop reporting code that is correct. A crash on an invalid `reihitsu.json` is fixed.

> **Heads-up:**
> - **New output.** Reformatting with 1.7.0 produces a one-time diff. A `)` or `;` on its own line is joined, and so are wrapped declaration heads and indexer parameter lists. `:⏎base(` becomes `: base(`. Parenthesized nested conditionals are spread, and `Prop = {` keeps its brace on the `=` line. Extension blocks are expanded, `};` behind a type loses the `;`, and `case "x"` and `select (` get their space. Commit the diff as its own change.
> - **More files are refused as unsupported.** `reihitsu-format` leaves a file unchanged and exits with code `2` when it holds a comment or directive in one of the new places listed under *Formatter*. Move the comment above the statement or to the end of its line, or pass `--suppress-unsupported` to report these files as warnings.
> - **More reports.** RH1001/RH1002, RH7102/RH7103/RH7109/RH7110, RH3002, RH5111, RH5404 and others report code they did not report before (see *Changes to existing rules*).

## Changes to existing rules

- **RH1001, RH1002** look through `Nullable<T>`, value tuples (`Dictionary<(int, S), int>`), parentheses, `!` and `throw` arms around a comparer. RH1001 also reports a hash-based collection expression. RH1002 checks `CountBy`, `AggregateBy`, `LeftJoin`/`RightJoin`/`FullJoin`, the immutable and frozen `Create*` factories, and query `group … by` and `join`. A `valueComparer` no longer exempts the call. It no longer reports the builder overloads of `ToImmutableHashSet` and `ToImmutableDictionary`.
- **RH7102, RH7103, RH7109, RH7110** group a member without an accessibility modifier by its default accessibility (private in a class, public in an interface), so they report more. Their fixes move the member to the front of its new group.
- **Extension blocks:** RH7103 and RH7110 order the members of an `extension(...)` block among themselves. RH5110 reports and fixes the `where` clauses of an extension block, and RH5404's fix is offered on extension blocks.
- **RH5404** reports a member that shares a line with an opening or closing brace, and a trailing `};` no longer exempts a type.
- **RH3002** reports redundant parentheses in many more positions: conditions, `switch`, `lock`, `yield return`, `foreach` collections, lambda bodies, switch arms, `when` clauses, operands of binary, unary and `await` operators, and receivers in front of `?.` and `?[]`. It no longer reports a pair whose removal would change how the code parses, such as `F(a < b, (x).Length, c > (d))`.
- **RH3003** also reports `""` in a `case … when` clause.
- **RH5111** also reports nested initializers. Its fix is withheld only when a comment or directive stands in front of the `=`.
- **RH2006, RH2007** treat `string.Empty` and branches without text as a missing message. They no longer report a nested conditional whose branches all throw.
- **RH2002** reports `async void` explicit interface implementations. **RH8501** reports `UnconditionalSuppressMessage` and the `<Pending>` justification. **RH2109** also reports `@functions` blocks and is now "Razor @code and @functions blocks should not be used".
- **RH2009** also counts field, property and event initializers, each declarator on its own.
- **RH7105, RH7106** also check enums, destructors, local functions and accessors.
- **RH0001** reports a section or setting that is repeated in `reihitsu.json`; the first occurrence now wins (before, the later one did).
- **Fewer false reports:** RH1003 no longer counts a non-string `x + y` as two parts. RH2001 reports a `field`-keyword property only when its accessors add no logic, and skips attributed and `partial` properties. RH3106 no longer reports `delegate ()` in an implicitly typed array that needs it, but now reports one returned by a lambda typed through a conditional or `switch`.

## Safer code fixes

- **RH3004** keeps `static` and the modifier order on the lambda it writes.
- **RH5419** offers its one-line fix across a break between an indexer's type and `this`, and for `int I.⏎this[…]`.
- **Layout fixes** such as RH5101, RH5110, RH5111, RH5206, RH5301, RH5308, RH5404, RH5419 and RH3202 write the new formatter layouts.

## Formatter

- **Joins:** a line break that leaves a token alone on its line is removed:
  - in front of a `)` (`Foo(a, b⏎)` → `Foo(a, b)`) or a statement's `;`;
  - around a lambda's or an accessor's `=>`, a using alias's `=`, a `foreach`'s `in`, prefix and postfix operators, relational patterns, `.` and `::` in names, and array ranks;
  - inside query clauses and in front of `base(` behind a constructor's `:`;
  - between a declaration's type and its name, and between the keywords of a declaration's head (`int⏎x = 1;` → `int x = 1;`).
- **Lists:** the wrapped parameter list of an indexer is joined onto one line. A list split only by a wrapped member access returns to one line, and a plain `{ get; set; }` stays on one line behind a declaration that stays wrapped.
- **Switch expressions** put each arm on its own line.
- **Nested conditionals** in parentheses are spread one branch per line.
- **Initializers:** the `{` of an initializer assigned inside an object initializer stays on the `=` line, and its members align under it.
- **Extension blocks** get their braces, members and `where` clauses on lines of their own, like types.
- **Types:** the `;` behind a type's, enum's or namespace's `}` is removed: `class C { };` → `class C { }`.
- **Spacing:** one space behind every `case` (`case "x"`, `goto case "x"`), between a keyword and a verbatim identifier (`where @T`), behind `operator checked`, and in `) in` and `select (`.
- **Unsupported syntax:** the formatter leaves the file unchanged and reports it when it holds:
  - a comment or directive in front of a lambda's `=>`, also on one line (`x /* c */ => x`);
  - a comment or directive in a gap the formatter now joins, such as in front of a `foreach`'s `in`, inside a query clause, around a prefix or postfix operator or a relational pattern, at a `.` or `::` in a name, or in an array rank;
  - a comment in front of a statement's `;`, or in front of the `;` of a method's, constructor's or operator's expression body.

## Bug fixes

- An unpaired surrogate escape in `reihitsu.json` is reported by RH0001 as invalid JSON instead of crashing the analyzers (AD0001).
- RH3001, RH3002, RH3005, RH3101, RH3105 and RH3201 no longer overflow the stack on very long chains.
- Nested conditionals inside lists, and index lists split by a member access, are formatted in one pass.

## Upgrading

```shell
dotnet add package Reihitsu.Analyzer --version 1.7.0
dotnet tool update -g Reihitsu.Cli --version 1.7.0
```

Run the formatter once over your code base and commit the result as its own change. Then check the files it reports as unsupported and move the comments out of the reported gaps, or pass `--suppress-unsupported`.
