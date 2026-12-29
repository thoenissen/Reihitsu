# RH5204 reports a misindented line whatever token it starts with

| | |
|---|---|
| Status | Accepted |
| Date | 2026-12 |
| Affected requirements | RH5204-001, RH5204-002 (changed), RH5204-004, RH5204-006 (clarified) |

## What

RH5204 judged a line by the kind of token it starts with: it reported a member or a statement that starts with a keyword or a modifier, and passed over the same line where it starts with a type, an identifier, or an attribute list. Now what the token starts decides, not what kind of token it is. The rule reports every misindented line that stands at a scope level of its own:

- **Members, accessors, and statements**, whatever token they start with, top-level statements included.
- **Attribute lists** of a type, a member, an accessor, a local function, and the file (`[assembly: …]`, `[module: …]`), and the line behind the last list of a type, a member, an accessor, or a local function.
- **`using` directives**, in the file and in a namespace, and extern alias directives.
- **The `while` of a `do` statement** on a line of its own.
- **Comment lines** above any of these, and a comment line at the end of the file, which belongs in the first column.

Braces, `else`, `catch`, `finally`, and switch labels are reported as before. A continuation line, such as a wrapped argument, is still not reported, nor is a line in the block body of a lambda or an anonymous method.

A line that holds a string literal is judged like any other line. RH5204 passed over it so far, although only a line that starts inside a literal is exempt (RH5204-004).

The code fix moves each newly reported line as it moves the others: only that line, and nothing else on it or around it (RH5204-006).

## Why

The scope around a line decides its level. `int _a;` in the wrong column hides the structure of the file as much as `private int _a;` does, so reporting only one of them makes the rule depend on something its title does not name. The skipped lines are a gap inside the construct the rule already covers ([P11](../../README.md#the-formatter-may-do-more-than-the-analyzers-p11)), and the formatter already moves each of them to the column the rule now asks for.

## Visible output changes

*Before* is the result on `main`. In each case, the code fix now writes *After*. No formatter output changes, so no other code fix changes its result.

### 1. Members, accessors, and statements that do not start with a keyword or a modifier, and attribute lists

Input:

```csharp
using System;

  [Obsolete]
    class C
{
      int _a;

  [Obsolete]
      public int _b;

      [Obsolete]
    int P
    {
          [Obsolete]
      get;
    }

    void M(int x, int y)
    {
          M(1, 2);
      var z = 1;
          (x, y) = (y, z);
    }
}
```

Before: not reported.

After: each of the eleven misindented lines is reported.

```csharp
using System;

[Obsolete]
class C
{
    int _a;

    [Obsolete]
    public int _b;

    [Obsolete]
    int P
    {
        [Obsolete]
        get;
    }

    void M(int x, int y)
    {
        M(1, 2);
        var z = 1;
        (x, y) = (y, z);
    }
}
```

### 2. Comment lines above such a line

Input:

```csharp
class C
{
      /// <summary>P</summary>
    int P { get; set; }

      // Q
    bool Q { get; }

    void M()
    {
      // call
        M();
    }
}
```

Before: not reported.

After: the three comments are reported.

```csharp
class C
{
    /// <summary>P</summary>
    int P { get; set; }

    // Q
    bool Q { get; }

    void M()
    {
        // call
        M();
    }
}
```

### 3. `using` directives and the attribute lists of the file

An extern alias directive and a `[module: …]` list are reported alike.

Input:

```csharp
using System;
  using System.Text;

  // for the assembly
  [assembly: CLSCompliant(false)]

namespace N
{
  using System.IO;

    class C
    {
        void M(int x, int y)
        {
            M(1,
                  2);
        }
    }
}
```

Before: not reported.

After: both `using` directives, the comment, and the `[` are reported. The wrapped argument `2` is not.

```csharp
using System;
using System.Text;

// for the assembly
[assembly: CLSCompliant(false)]

namespace N
{
    using System.IO;

    class C
    {
        void M(int x, int y)
        {
            M(1,
                  2);
        }
    }
}
```

### 4. The `while` of a `do` statement

Input:

```csharp
class C
{
    void M(bool a)
    {
        do
        {
            a = false;
        }
          while (a);

        do
        {
            a = false;
        }
          // repeat
        while (a);
    }
}
```

Before: not reported.

After: the first `while` and the comment above the second one are reported.

```csharp
class C
{
    void M(bool a)
    {
        do
        {
            a = false;
        }
        while (a);

        do
        {
            a = false;
        }
        // repeat
        while (a);
    }
}
```

### 5. A comment line at the end of the file

Input:

```csharp
class C
{
}
  // end of file
```

Before: not reported.

After: the comment is reported.

```csharp
class C
{
}
// end of file
```

### 6. A line that holds a string literal

Input:

```csharp
class C
{
      private string _a = "a";

    [System.Obsolete("b")]
    void M(string s)
    {
          M("c");
          return; // "d"
    }
}
```

Before: only `return` is reported; the two lines above it with a literal on them are not.

After: `private` and `M` are reported as well. Where the literal spans several lines, such as a raw string, only the line it starts on moves; the later lines of the literal keep their columns (RH5204-006).

```csharp
class C
{
    private string _a = "a";

    [System.Obsolete("b")]
    void M(string s)
    {
        M("c");
        return; // "d"
    }
}
```

## Decisions

### A line's indentation does not depend on its first token

The maintainer decided it as a gap of the rule's own construct: RH5204 reports a misindented line that starts with a type, an identifier, an attribute list, or a `///` comment, as it does for one that starts with a keyword. It covers cases 1 and 2. The requirement states the principle instead of a list of token kinds, so a statement that starts with a parenthesis or an operator is covered as well, and so are the attribute lists of a type. It takes the parts that stand at a scope level from FMT-INDENT-034, which names them for the formatter, and adds only what that requirement does not name, so the list of those parts is stated once.

### `using` directives, extern aliases, and the attribute lists of the file are lines of the rule

The maintainer chose to report and fix them, with the comment lines above them (case 3). Each stands at a scope level like a member does. The maintainer's list is complete for lines that belong to no member and start no statement: `using` directives, also inside a namespace, extern aliases, `[assembly: …]` and `[module: …]` lists, and the comment lines above them. A `;` that conditional code keeps behind a type's closing brace is not on it and stays unreported.

### The `while` of a `do` statement is a line of the rule

The maintainer chose to report and fix it, with a comment line above it (case 4). A misplaced `else`, `catch`, or `finally` is reported already, and this `while` stands at its statement's level in the same way.

### A comment at the end of the file belongs in the first column

The maintainer chose to report and fix it (case 5). A comment in front of code or of a closing brace is reported already, and the formatter moves this one to the first column too.

### A literal on a line does not exempt the line

Case 6 needs no new decision about what is intended. Everything around a literal is code (SHARED-DIAG-003), and RH5204-004 exempts only a line that starts inside one, so the lines were unreported against the specs. The change corrects it with the rest, because a member attribute, a call, or an `[assembly: …]` list often holds a string and would otherwise stay unreported. RH5204-004 now shows both sides.

## Alternatives considered

- **Add only the line starts the report names** — a type, an identifier, an attribute list, and a `///` comment — rejected: a list of token kinds misses members, such as a statement that starts with `(` or `++`, and the reason of the decision covers them all.
- **Check only the lines of namespaces, types, members, and statements** — rejected by the maintainer: `using` directives, extern aliases, and the attribute lists of the file stand at a scope level as well.
- **Report every line the formatter indents, continuation lines included** — rejected: a continuation line's column follows from the construct it continues, which the alignment rules check.
