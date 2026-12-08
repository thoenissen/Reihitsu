# The statement blank-line fixes insert the blank line after the directives that open the gap

| | |
|---|---|
| Status | Accepted |
| Date | 2026-12 |
| Affected requirements | SHARED-STMT-004, SHARED-STMT-006 |

## What

The code fixes of the rules that ask for a blank line in front of a statement (RH5001–RH5010, RH5012–RH5019, RH5021, RH5029, every rule that uses `shared/statement-blank-lines.md`) insert that blank line behind the last preprocessor directive in front of the statement, above the comments between that directive and the statement, instead of at the start of the gap, when a directive opens the gap: when the first trivia in the leading trivia of the statement's first token that is neither whitespace nor a line break is a directive. They then never insert a blank line directly in front of a directive. SHARED-STMT-006 states this; SHARED-STMT-004's bullet on comments directly above the statement points to it.

A statement whose last trivia in front of it is a directive is not reported (SHARED-STMT-003), so the change reaches only a gap in which a directive is followed by at least one comment. A gap that a comment on its own line opens keeps today's placement, above that comment, also when a directive follows it. A gap without a directive is placed as before.

## Why

A blank line inserted in front of a directive lands inside the region of the directive above — inside an `#else` branch in front of its `#endif` — or separates the directive from the code the author grouped with it. For a gap that a directive opens, the formatter already places the blank line it inserts in front of a statement behind the last directive (FMT-BLANK-016), and the RH5030 and RH3208 fixes do the same (SHARED-AFTERBRACE-001). The statement fixes were the one place that still put it at the start of such a gap, so the same input gave one output after the fix and another after formatting.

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

An empty group (`#if X` directly followed by `#endif`) gives the same before and after: before, the blank line above `#if X`; after, between `#endif` and the comment. So does a gap behind a previous statement with a comment at the end of its line, such as `a++; // t`: the comment is that statement's trailing trivia, the directive on the next line opens the gap, and the blank line moves from above the directive to behind it:

```csharp
        a++; // t
#pragma warning disable CS0168

        // c
        if (a > 0)
```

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

### 4. RH5008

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

A gap that a comment on its own line opens, with a directive below that comment, keeps today's output — the blank line above that comment (decision *The boundary is the trivia that opens the gap*).

No rule page changes: no page of these rules shows a directive, and what is reported and how to fix it are unchanged in the normal case.

## Decisions

### The maintainer's answers

Asked before the tests were written, answered "as recommended": cases 1, 2, 3, and 4 (RH5008) as shown above — the blank line behind the last directive, also behind an `#endif` that closes the branch the previous statement stands in and directly behind an `#if` that opens the statement's branch. A gap that a comment on its own line opens, with a directive later in the gap, stays as on `main`: the blank line above that comment.

### The boundary is the trivia that opens the gap

SHARED-STMT-006 applies when the first trivia in the leading trivia of the statement's first token that is neither whitespace nor a line break is a directive. When that trivia is a comment on its own line, the blank line goes above the comment, whatever follows it:

```csharp
        a++;
        // first
#pragma warning disable CS0168
        // second
        if (a > 0)
```

```csharp
        a++;

        // first
#pragma warning disable CS0168
        // second
        if (a > 0)
```

This is what formatting the file gives: the formatter separates `// first` with a blank line above it (FMT-BLANK-011), which already separates the statement, so it inserts none behind the directive. The same blank line clears RH5020 on `// first`, so the gap ends with one blank line whichever of the RH5020 and statement fixes runs first. A comment behind the previous statement on its line is that statement's trailing trivia and does not open the gap.

The RH5030 and RH3208 fixes (SHARED-AFTERBRACE-001) still put the blank line behind the last directive in a gap that a comment opens, so for that shape a statement fix behind a closing brace and the RH5030 fix differ. That is outside this change and left as a follow-up; for a gap that a directive opens, all of them and the formatter agree.

### The boundary is the last directive trivia, of any kind

Where SHARED-STMT-006 applies, the blank line goes behind the last directive in the statement's leading trivia, whatever the directive is. Comments and disabled text in front of that directive stay as written. No kind of directive is singled out: a region directive inside a member is already reported by RH7303 and refused by the formatter, and it gets the same placement.

## Alternatives considered

- **Keep the blank line at the start of the gap (today's output) also when a directive opens the gap** — rejected: it lands inside the region of the directive above, as in case 2, and for that gap it differs from the formatter and from the RH5030 and RH3208 fixes.
- **Put the blank line behind the last directive also when a comment on its own line opens the gap** — rejected by the maintainer: the formatter inserts no blank line behind the directive there, because the blank line FMT-BLANK-011 puts above that comment already separates the statement; RH5020 would still report the comment, and its fix would add a second blank line, so the result would depend on which fix runs first.
- **One placement for every blank-line fix in front of a statement, the RH5030 and RH3208 fixes included** — not taken: with the boundary above, the statement fixes and SHARED-AFTERBRACE-001 differ for a gap that a comment opens, and changing SHARED-AFTERBRACE-001 is outside this change.
