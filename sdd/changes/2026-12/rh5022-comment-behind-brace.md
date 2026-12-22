# RH5022 reports the blank line below an opening brace with a comment behind it

| | |
|---|---|
| Status | Draft |
| Date | 2026-12 |
| Affected requirements | RH5022-001, RH5022-003, RH5022-004, RH5022-005 (new) |

## What

RH5022 reports the blank line directly below an opening brace also when a comment stands behind the brace on its line. Until now it reported the line only when nothing but whitespace followed the brace. The kind of comment does not matter: a `//` comment, a delimited comment, also one that spans lines, a documentation comment, or several of them. The code fix deletes the run of blank lines, as it does behind a brace without a comment, and the comment stays on the brace's line.

One blank line stays unreported: behind a brace with a comment, the one whose run is directly followed by an active `#region` or `#endregion` directive, because SHARED-BLANK-005 requires it.

The formatter does not change; it already removes and keeps exactly these lines.

## Why

The blank line sits directly below the brace and separates nothing, whether or not a comment stands behind the brace. The formatter removes it (FMT-BLANK-007), so analyzer and formatter disagreed, and the mirrored rules already look past such a comment: RH5024 reports the blank line above `} // note`, and RH5025 the one above `{ // note`.

## Visible output changes

RH5022, a comment behind the brace:

```csharp
class C
{
    void M(int a)
    { // note

        a++;
    }

    void N(int a)
    { /* a
         b */

        a++;
    }
}
```

Before: not reported. After:

```csharp
class C
{
    void M(int a)
    { // note
{|RH5022:
|}        a++;
    }

    void N(int a)
    { /* a
         b */
{|RH5022:
|}        a++;
    }
}
```

After the code fix:

```csharp
class C
{
    void M(int a)
    { // note
        a++;
    }

    void N(int a)
    { /* a
         b */
        a++;
    }
}
```

Unchanged, on the other side of the boundary — a region directive behind the blank line; it is not reported before or after:

```csharp
class C
{ // note

    #region R

    int _x;

    #endregion // R
}
```

## Decisions

### Every comment behind the brace counts

The requirement is decided by the line break that ends the brace's line, not by the kind of the comment: when only whitespace and comments stand in front of it, the brace ends its line. A line break inside a delimited comment's text ends no line of code, so the line below a comment that spans lines is the line below the brace.

### The blank line a region directive needs stays

SHARED-BLANK-005 requires a blank line between a brace line with a comment and a region directive, and RH5031 reports a missing one. RH5022 therefore does not report that line; otherwise the two code fixes would undo each other. Behind a brace without a comment, SHARED-BLANK-005 requires no blank line, and RH5022 keeps reporting it.

## Alternatives considered

- **Leave the line unreported and state the exclusion in RH5022-001** — rejected: the analyzer would stay silent on a blank line of the rule's own construct that the formatter removes.
- **Exempt a brace line with a comment from SHARED-BLANK-005 as well, so RH5022 needs no exception** — rejected: it would change what RH5031 reports and what the formatter writes, which nobody asked for.
- **Report only a `//` comment behind the brace** — rejected: the reason holds for every comment, and the formatter treats them alike.
