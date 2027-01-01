# RH3108 reports the semicolon behind a declaration's closing brace

| | |
|---|---|
| Status | Draft |
| Date | 2027-01 |
| Affected requirements | RH3108-001 to RH3108-007 (new rule); wording only: FMT-STRUCT-031, the non-goals of RH3102 |
| Depends on | [A semicolon behind a declaration's closing brace is removed](../2026-12/type-semicolon-removal.md), [A semicolon behind a closing brace that another build reads differently stays](../2026-12/type-semicolon-other-builds.md) |

## What

A new rule, RH3108 "Declarations must not have a semicolon behind their closing brace", in the category Clarity, with severity warning and on by default, reports the semicolon behind the closing brace of a class, struct, interface, record, record struct, union, enum, extension block, or namespace. Its code fix, with Fix All, removes the semicolon.

Not changed: the formatter's output, the command-line tool, the Playground page, and every existing rule and code fix.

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

Where the semicolon starts the line, the result is the same, because the line break in front of the semicolon goes with it:

```csharp
class A
{
    int _x;
}
{|RH3108:;|} class B
{
    int _x;
}
```

## Decisions

### A new Clarity rule

The maintainer decided that the semicolon gets a rule of its own in the range Clarity, as a warning, on by default, with the texts above and for the complete list of declarations above. The semicolon is unnecessary code, like an empty statement (RH3102) or an empty pair of attribute parentheses (RH3107); where it stands does not matter.

### An empty type is reported like any other

The maintainer decided that the semicolon of an empty type is reported beside the diagnostic for its braces and that the new fix removes only the semicolon. The report then depends neither on the C# version nor on another rule, and each fix changes only what its own rule reports.

### The formatter's boundary for other builds

The maintainer decided that a semicolon the formatter keeps for another build is not reported, because removing it can break that build. The price is a semicolon that no build needs but that stays unreported when an `#if` stands inside the declaration.

### No fix behind a comment or a directive

The maintainer decided that the semicolon is reported there and no code fix is offered. The shape is rare, and one plain condition is enough.

### A following declaration is not given a line of its own

The maintainer decided that the fix leaves a following declaration where removing the semicolon puts it, because the diagnostic is about the semicolon only. This departs from the issue, which asks for a fix result equal to formatting the whole document.

### One removal for every position of the semicolon

The fix always removes the semicolon together with the whitespace and line breaks in front of it, whatever follows. That a semicolon at the start of its line, with a declaration behind it, gives the same result as one on the brace's line follows from the maintainer's answers: the line break in front of the semicolon goes with it, the fix is offered whenever only whitespace and line breaks stand there, and the following declaration gets no line of its own.

## Alternatives considered

- **The rule in the range Layout** — rejected: the finding is that the semicolon exists, not where it stands.
- **No rule** — rejected: a user of the analyzers alone would not learn of the semicolon.
- **Silence where RH5412 to RH5416 or RH5418 report the type** — rejected: the report would depend on the C# version and on another rule.
- **A fix that turns an empty type into a semicolon declaration** — rejected: that is the fix of the rules for empty types.
- **Reporting a semicolon that another build may need, without a fix** — rejected: the report would ask for a change that can break that build.
- **A fix that keeps a comment in front of the semicolon** — rejected: it needs exceptions for documentation comments, regions, and conditional groups, for a rare shape.
- **A fix that gives a following declaration its own line** — rejected: the diagnostic says nothing about that line.
