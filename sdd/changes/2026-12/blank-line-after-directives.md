# The statement blank-line fixes insert the blank line after directives

| | |
|---|---|
| Status | Draft |
| Date | 2026-12 |
| Affected requirements | SHARED-STMT-004, SHARED-STMT-006 |

## What

The code fixes of the rules that ask for a blank line in front of a statement (RH5001–RH5010, RH5012–RH5019, RH5021, RH5029, every rule that uses `shared/statement-blank-lines.md`) insert that blank line behind the last preprocessor directive in front of the statement, above the comments between that directive and the statement, instead of at the start of the gap. They never insert a blank line directly in front of a directive. SHARED-STMT-006 states this; SHARED-STMT-004's bullet on comments directly above the statement points to it.

A statement whose last trivia in front of it is a directive is not reported (SHARED-STMT-003), so the change reaches only a gap in which a directive is followed by at least one comment. A gap without a directive is placed as before.

## Why

A blank line inserted in front of a directive lands inside the region of the directive above — inside an `#else` branch in front of its `#endif` — or separates the directive from the code the author grouped with it. The formatter already places the blank line it inserts in front of a statement behind the last directive (FMT-BLANK-016), and the RH5030 and RH3208 fixes do the same (SHARED-AFTERBRACE-001). The statement fixes were the one place that still put it at the start of the gap, so the same input gave one output after the fix and another after formatting.

The formatter does not undo today's fix output: it keeps a blank line the author wrote in front of a directive, so both outputs are stable. The change is one of consistency and of keeping the blank line out of the conditional region, not a fight between fix and formatter.

## Visible output changes

Each case below holds for every rule listed under *What*; RH5002 stands for them, and RH5008 is shown once. Line endings and the rest of the gap are unchanged.

### 1. Behind a conditional group whose branch the build does not compile

```csharp
class C
{
    void M(int a)
    {
        a++;
#if DEBUG
        a--;
#endif
        // why
        if (a > 0)
        {
        }
    }
}
```

Before:

```csharp
        a++;

#if DEBUG
        a--;
#endif
        // why
        if (a > 0)
```

After:

```csharp
        a++;
#if DEBUG
        a--;
#endif

        // why
        if (a > 0)
```

An empty group (`#if X` directly followed by `#endif`) gives the same before and after: before, the blank line above `#if X`; after, between `#endif` and the comment.

### 2. Behind an `#endif` that closes the branch the previous statement stands in

```csharp
class C
{
    void M(int a)
    {
#if NEVER
        a--;
#else
        a++;
#endif
        // note
        if (a > 0)
        {
        }
    }
}
```

Before — the blank line lands inside the `#else` branch:

```csharp
#else
        a++;

#endif
        // note
        if (a > 0)
```

After:

```csharp
#else
        a++;
#endif

        // note
        if (a > 0)
```

### 3. Inside the branch an `#if` opens

```csharp
class C
{
    void M(int a)
    {
        a++;
#if !NEVER
        // inside
        if (a > 0)
        {
        }
#endif
    }
}
```

Before:

```csharp
        a++;

#if !NEVER
        // inside
        if (a > 0)
```

After:

```csharp
        a++;
#if !NEVER

        // inside
        if (a > 0)
```

### 4. A comment above the directive (the boundary)

```csharp
class C
{
    void M(int a)
    {
        a++;
        // first
#pragma warning disable CS0168
        // second
        if (a > 0)
        {
        }
    }
}
```

Before — the blank line above `// first`:

```csharp
        a++;

        // first
#pragma warning disable CS0168
        // second
        if (a > 0)
```

After — `// first` stays below `a++;`, the blank line goes behind the directive:

```csharp
        a++;
        // first
#pragma warning disable CS0168

        // second
        if (a > 0)
```

RH5020 still reports `// first`; its fix adds the blank line above it. Formatting the input as a whole gives the blank line above `// first` and none behind the directive, because the comment's blank line already separates the statement; formatting the RH5002 result keeps both blank lines.

### 5. RH5008

```csharp
class C
{
    int M(int a)
    {
        a++;
#if NEVER
        a--;
#endif
        // result
        return a;
    }
}
```

Before:

```csharp
        a++;

#if NEVER
        a--;
#endif
        // result
        return a;
```

After:

```csharp
        a++;
#if NEVER
        a--;
#endif

        // result
        return a;
```

No rule page changes: no page of these rules shows a directive, and what is reported and how to fix it are unchanged in the normal case.

## Decisions

### One placement for every blank-line fix in front of a statement

The statement fixes take the placement the RH5030 and RH3208 fixes and the formatter already use, so a directive in the gap is handled alike wherever a blank line is inserted in front of a statement.

### The boundary is the last directive trivia, of any kind

The blank line goes behind the last directive in the statement's leading trivia, whatever the directive is. Comments and disabled text in front of that directive stay as written. No kind of directive is singled out: a region directive inside a member is already reported by RH7303 and refused by the formatter, and it gets the same placement.

## Alternatives considered

- **Keep the blank line at the start of the gap (today's output)** — rejected: it lands inside the region of the directive above, as in case 2, and it differs from the formatter and from the RH5030 and RH3208 fixes.
- **Put the blank line above the first comment of the gap, also when that comment stands above a directive (case 4)** — rejected: the placement would then depend on whether a comment happens to stand above the directive, and FMT-BLANK-016 places the blank line the formatter inserts behind the directive in both shapes.
