# RH3201: removing a comment at the start of a line keeps the line's indentation

| | |
|---|---|
| Status | Accepted |
| Date | 2026-12 |
| Affected requirements | RH3201-008 |

## What

RH3201 gets a new requirement, RH3201-008. It covers a reported comment with only spaces and tabs in front of it on its line and something other than spaces and tabs behind it on the line where it ends, either code or another comment. The code fix removes the comment and the spaces and tabs between it and what follows. The spaces and tabs in front of the comment stay. What followed the comment then starts in the column where the comment started, on the line where the comment started. A comment in column 0 has no indentation in front of it, so what follows it stays in column 0, as it does today.

Until now, the fix also removed the indentation in front of such a comment. The code behind it moved to column 0, or to column 1 when a space separated the comment from the code.

## Why

SHARED-FIX-006 requires every code fix to change only the code its diagnostic is about and to leave the layout of the code around it as it was. Today's output breaks it: the fix moves code that it does not otherwise touch out of its indentation, as thoenissen/Reihitsu#1606 reports. No RH3201 requirement stated what the fix removes in this shape: RH3201-005 covers a comment that is alone on its line and a comment that follows code, and RH3201-007 covers a comment between code and the next token. RH3201-008 refines SHARED-FIX-006 for RH3201: the maintainer decided that the code keeps the indentation of the line the comment started on, and that the whitespace between the comment and what follows it goes with the comment.

## Visible output changes

### Code fix — a comment at the start of an indented line, with code behind it

```csharp
class C
{
    void M(int x)
    {
        /**/x++;
    }

    void N(int x)
    {
        /* */ x++;
    }

    void O(int x)
    {
        /*
        */x++;
    }
}
```

Before:

```csharp
class C
{
    void M(int x)
    {
x++;
    }

    void N(int x)
    {
 x++;
    }

    void O(int x)
    {
x++;
    }
}
```

After:

```csharp
class C
{
    void M(int x)
    {
        x++;
    }

    void N(int x)
    {
        x++;
    }

    void O(int x)
    {
        x++;
    }
}
```

### Code fix — a comment at the start of an indented line, with another comment or a second empty comment behind it

These shapes follow the reason of the maintainer's answer: the comment is removed, and nothing else on the line moves.

```csharp
class C
{
    void M(int x)
    {
        /**/ // note
        x++;
    }

    void N(int x)
    {
        /**/ /**/x++;
    }

    void O(int x)
    {
        /**//**/x++;
    }
}
```

Before (applying the fix until no diagnostic is left):

```csharp
class C
{
    void M(int x)
    {
 // note
        x++;
    }

    void N(int x)
    {
x++;
    }

    void O(int x)
    {
x++;
    }
}
```

After:

```csharp
class C
{
    void M(int x)
    {
        // note
        x++;
    }

    void N(int x)
    {
        x++;
    }

    void O(int x)
    {
        x++;
    }
}
```

### Unchanged neighbours

A comment in column 0 still leaves its code in column 0 (`/**/x++;` becomes `x++;`). With code in front of the comment, the existing behavior is kept, and the run writes it down as a clarification of RH3201-005 and RH3201-007: `return 1/**/+a;` becomes `return 1+a;`, `return 1 /**/+a;` becomes `return 1 +a;`, and `return /**//**/a;` becomes `return a;`. A comment in front of the reported comment on its line counts as code there: fixing only the second comment of `        /**/ /**/x++;` leaves `        /**/ x++;`, as it does today, and fixing the first comment then gives `        x++;` (RH3201-008).

No rule page changes. `documentation/rules/RH3201.md` describes the normal case, which stays the same.

## Decisions

### The code keeps the indentation of the line the comment started on (answer 1A)

The maintainer chose option A. The code keeps the indentation of the line the comment started on, and a space between the comment and the code is removed with the comment. The neighbouring shapes shown with the question keep today's output: column 0 stays column 0, `return 1/**/+a;` becomes `return 1+a;`, and `return 1 /**/+a;` becomes `return 1 +a;`.

### A comment in front of the reported comment counts as code

In RH3201-005 and RH3201-007, another comment in front of the reported comment on its line counts as code. This writes down today's output; it is a clarification, not a change. Either reading of the single fix of the second comment in `        /**/ /**/x++;` ends in `        x++;` once both comments are fixed.

## Alternatives considered

- **Keep today's output, with the code in column 0 or column 1** — rejected by the maintainer (option B). The fix would move code it does not otherwise change.
- **Withhold the fix for a comment at the start of a line with code behind it** — rejected by the maintainer (option C). Keeping the indentation is a cheap, local rewrite, so there is no reason to leave the diagnostic without a fix.
- **Keep the space between the comment and the code as well** — rejected. It would shift the code one column to the right of its indentation.
- **Remove the space in front of the second of two comments with it** (`        /**/ /**/x++;` becoming `        /**/x++;` when only the second comment is fixed) — rejected. It changes today's output, and the first comment's fix reaches `        x++;` either way.
