# RH3108 reports the semicolon behind a declaration's closing brace

| | |
|---|---|
| Status | Accepted |
| Date | 2027-01 |
| Affected requirements | RH3108-001 to RH3108-007 (new rule); FMT-STRUCT-031; RH5110-003; RH5404-004; SHARED-DIAG-008; wording only: the non-goals of RH3102 |
| Depends on | [A semicolon behind a declaration's closing brace is removed](../2026-12/type-semicolon-removal.md), [A semicolon behind a closing brace that another build reads differently stays](../2026-12/type-semicolon-other-builds.md) |

## What

A new rule, RH3108 "Declarations must not have a semicolon behind their closing brace", in the category Clarity, with severity warning and on by default, reports the semicolon behind the closing brace of a class, struct, interface, record, record struct, union, enum, extension block, or namespace. Its code fix, with Fix All, removes the semicolon.

The formatter, whose boundary the rule uses, keeps one more semicolon that another build can need: the one behind an extension block with a conditional directive directly in front of it. The two code fixes that lay out an extension block, those of RH5404 and RH5110, keep it too.

Not changed: every other output of the formatter, the options and messages of the command-line tool, the Playground page, what every existing rule reports, and every other result of the existing code fixes.

## Why

The formatter removes this semicolon (FMT-STRUCT-031), but no rule reported it, so a project that runs only the analyzers never heard of it. RH3102 reports empty statements and RH5113 judges the line of a semicolon that ends a declaration; the semicolon behind a closing brace is a different construct and gets a rule of its own ([P11](../../README.md#the-formatter-may-do-more-than-the-analyzers-p11)).

## Visible output changes

The texts of the new rule:

```text
Title and message: Declarations must not have a semicolon behind their closing brace
Code fix:          Remove semicolon
```

Before the change, none of the marked semicolons is reported, and no fix is offered. In each entry, the first block is the input with the new diagnostics marked; the second block, where there is one, is what the code fix writes.

### The semicolon is reported and removed

```csharp
class C
{
    int _x;
}{|RH3108:;|}

enum E
{
    A
}
{|RH3108:;|}
```

```csharp
class C
{
    int _x;
}

enum E
{
    A
}
```

The same holds for a struct, an interface, a record, a record struct, a union, an extension block, and a namespace with braces. A semicolon in place of the braces, such as `class F;` or `namespace N;`, is not reported.

### An empty type is reported beside RH5412 to RH5416 and RH5418

```csharp
class {|RH5412:D|}
{
}{|RH3108:;|}

enum H
{
}{|RH3108:;|}
```

```csharp
class {|RH5412:D|}
{
}

enum H
{
}
```

RH5412 reports `D` with C# 12 or later, before and after the change, and its fix still gives `class D;`.

### A semicolon that another build may need is not reported

In a build that defines neither `DEBUG` nor `X`:

```csharp
class E
{
#if DEBUG
    int _x;
#endif
    int _y;
};

class A
{
    int _x;
}
#if X
class D
#endif
;

class P
{
#pragma warning disable CS0169
    int _x;
#pragma warning restore CS0169
}{|RH3108:;|}
```

The semicolons of `E` and `A`, which formatting the document keeps, are not reported. The one of `P` is reported and removed.

### A comment or a directive in front of the semicolon

In a build that does not define `X`:

```csharp
class A
{
    int _x;
}
// c
{|RH3108:;|}

class B
{
    int _x;
} // c
{|RH3108:;|}

class C
{
    int _x;
}
#if !X
{|RH3108:;|}
#endif
```

is reported, and no code fix is offered.

### Another declaration behind the semicolon

```csharp
class A
{
    int _x;
}{|RH3108:;|} class B
{
    int _x;
}
```

```csharp
class A
{
    int _x;
} class B
{
    int _x;
}
```

### Something behind a semicolon that starts its line

```csharp
class A
{
    int _x;
}
{|RH3108:;|} class B
{
    int _x;
}
{|RH3108:;|} /// <summary>C</summary>
class C
{
    struct S
    {
        int _x;
    }
    {|RH3108:;|} int _y;
}
```

```csharp
class A
{
    int _x;
}
class B
{
    int _x;
}
/// <summary>C</summary>
class C
{
    struct S
    {
        int _x;
    }
    int _y;
}
```

### The formatter keeps the semicolon of an extension block below a conditional directive

In a build that does not define `X`:

```csharp
class @extension
{
    public @extension(object c)
    {
    }
}

static class S
{
#if X
    static object C = null;
    static object _o = new
#endif
    extension(C)
    {
    };
}

class C
{
    int _x;
}
```

Before, formatting the document removed the semicolon behind the extension block:

```csharp
class @extension
{
    public @extension(object c)
    {
    }
}

static class S
{
#if X
    static object C = null;
    static object _o = new
#endif
    extension(C)
    {
    }
}

class C
{
    int _x;
}
```

which does not compile in the build that defines `X` (CS1002). After the change, formatting leaves the input unchanged, and RH3108 does not report the semicolon.

### The fix of RH5404 keeps the same semicolon

The extension block is written on one line, in a build that does not define `X`:

```csharp
class @extension
{
    public @extension(object c)
    {
    }
}

static class S
{
#if X
    static object C = null;
    static object _o = new
#endif
    {|RH5404:extension|}(C) { };
}

class C
{
    int _x;
}
```

Before, the fix removed the semicolon behind the extension block:

```csharp
class @extension
{
    public @extension(object c)
    {
    }
}

static class S
{
#if X
    static object C = null;
    static object _o = new
#endif
    extension(C)
    {
    }
}

class C
{
    int _x;
}
```

which does not compile in the build that defines `X` (CS1002). After the change, the fix keeps it:

```csharp
class @extension
{
    public @extension(object c)
    {
    }
}

static class S
{
#if X
    static object C = null;
    static object _o = new
#endif
    extension(C)
    {
    };
}

class C
{
    int _x;
}
```

The same holds where the fix formats the class around the extension block and lays out the block with it, because one of the later lines of the block would otherwise start left of the class:

```csharp
static class {|RH5404:S|} {
#if X
    static int _a;
#endif
          extension(C value)
    {
        public int P => 1;
    }; }

class C
{
    int _x;
}
```

Before:

```csharp
static class S
{
#if X
    static int _a;
#endif
    extension(C value)
    {
        public int P => 1;
    }
}

class C
{
    int _x;
}
```

After:

```csharp
static class S
{
#if X
    static int _a;
#endif
    extension(C value)
    {
        public int P => 1;
    };
}

class C
{
    int _x;
}
```

### The fix of RH5110 keeps the same semicolon

The fix lays out the body of the extension block, because the line of its closing brace starts left of the block. In a build that does not define `X`:

```csharp
static class S
{
#if X
    static int _a;
#endif
    extension<T>(T value) {|RH5110:where|} T : class
    {
        public int P => 1;
};
}
```

Before, the fix removed the semicolon behind the extension block:

```csharp
static class S
{
#if X
    static int _a;
#endif
    extension<T>(T value)
        where T : class
    {
        public int P => 1;
    }
}
```

After the change, the fix keeps it, although no build needs this one:

```csharp
static class S
{
#if X
    static int _a;
#endif
    extension<T>(T value)
        where T : class
    {
        public int P => 1;
    };
}
```

Where the fix of RH5110 does not lay out the body, it keeps the semicolon before and after the change.

## Decisions

### A new Clarity rule

The maintainer decided that the semicolon gets a rule of its own in the range Clarity, as a warning, on by default, with the texts above and for the complete list of declarations above. The semicolon is unnecessary code, like an empty statement (RH3102) or an empty pair of attribute parentheses (RH3107); where it stands does not matter.

### An empty type is reported like any other

The maintainer decided that the semicolon of an empty type is reported beside the diagnostic for its braces and that the new fix removes only the semicolon. The report then depends neither on the C# version nor on another rule, and each fix changes only what its own rule reports.

### The formatter's boundary for other builds

The maintainer decided that a semicolon the formatter keeps for another build is not reported, because removing it can break that build. The price is a semicolon that no build needs but that stays unreported when an `#if` stands inside the declaration. Where a directive stands in the syntax tree can differ between builds, so the same semicolon can be reported in one build and not in another, as formatting removes it in one and keeps it in the other. SHARED-DIAG-008 allowed a rule to stay silent at a directive only for a reason that holds in every build; it now also allows it where the change the diagnostic asks for can break another build and the analyzed build's syntax tree does not rule that out. No other rule's report changes.

### An extension block below a conditional directive keeps its semicolon

The formatter's boundary rested on the statement that a type declaration parses only as a type declaration. That is not true of an extension block: `extension(C) { }` is also the end of an object creation of a type named `extension`, so a build that compiles `new` in front of it needs the semicolon. The semicolon therefore stays when a conditional directive stands in the leading trivia of the block's first token. The condition belongs to FMT-STRUCT-031, so the formatter, the new rule, and the code fixes that format the block share it. It also keeps a semicolon that no build needs; telling the two apart would mean reading disabled text. The shape is rare, no file of the corpus holds it, and leaving it as written is decided by [*Special cases do not grow the source*](../../policy.md#code-fix-coverage).

### No fix behind a comment or a directive

The maintainer decided that the semicolon is reported there and no code fix is offered. The shape is rare, and one plain condition is enough.

### A following declaration is not given a line of its own

The maintainer decided that the fix leaves a declaration that follows the semicolon on the closing brace's line there, because the diagnostic is about the semicolon only. This departs from the issue, which asks for a fix result equal to formatting the whole document.

### What follows a semicolon that starts its line keeps that line

The maintainer decided that what stands behind a semicolon that starts its line stays on that line, in the semicolon's column, and that a semicolon alone on its line goes with its line. The following declaration did not share the closing brace's line before, so the fix does not put it there. The same holds for a documentation comment of the next declaration and for the closing brace of the declaration around it. Blank lines in front of the semicolon's line stay, because no fix changes the blank lines around the code its diagnostic is about (SHARED-FIX-006).

## Alternatives considered

- **The rule in the range Layout** — rejected: the finding is that the semicolon exists, not where it stands.
- **No rule** — rejected: a user of the analyzers alone would not learn of the semicolon.
- **Silence where RH5412 to RH5416 or RH5418 report the type** — rejected: the report would depend on the C# version and on another rule.
- **A fix that turns an empty type into a semicolon declaration** — rejected: that is the fix of the rules for empty types.
- **Reporting a semicolon that another build may need, without a fix** — rejected: the report would ask for a change that can break that build.
- **A fix that keeps a comment in front of the semicolon** — rejected: it needs exceptions for documentation comments, regions, and conditional groups, for a rare shape.
- **A fix that gives a following declaration its own line** — rejected: the diagnostic says nothing about that line.
- **Joining what follows a semicolon that starts its line to the closing brace's line** — rejected: it turns two lines into one that formatting the document splits again.
- **Withholding only the new fix for an extension block below a conditional directive** — rejected: the boundary would be stated twice, and the formatter would still break the other build.
- **Declaring that extension block unsupported** — rejected: it would refuse whole files and make no special case unnecessary.
