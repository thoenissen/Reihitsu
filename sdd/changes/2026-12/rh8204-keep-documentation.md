# The RH8204 fix is withheld where a documentation comment would not stay one

| | |
|---|---|
| Status | Draft |
| Date | 2026-12 |
| Affected requirements | RH8204-004 (new), RH8204-003 (changed: refers to RH8204-004 for the withheld fix) |

## What

The code fix of RH8204 (Do not use placeholder elements) replaces a `<placeholder>` element with its content. It is no longer offered when removing the tags would bring characters together that end the documentation comment or make it an ordinary one: a `/` behind the `///` of a line, a `*` behind the opening `/**`, or a `/` behind a `*` in a `/** */` comment. The diagnostic is still reported. Every other RH8204 fix is offered as before, with the same result.

## Why

RH8204-003 required the replacement whatever the content. It turned `///` into `////` and `/** */` into `/***/`, both ordinary comments, and the compiler then dropped the documentation above them from the generated documentation file. In a `/** */` comment the fix could also write a `*/` in the middle of the text, and the code no longer compiled. Both are damage that SHARED-FIX-003 rules out for every fix.

## Visible output changes

LF and CRLF give the same output. In every case, the fix is no longer offered, the diagnostic stays, and the code stays as it is written.

### 1. RH8204 · a line of a `///` comment

```csharp
class P
{
    /// <summary>Waits</summary>

    ///<placeholder>/ text</placeholder>

    /// <remarks>Slow</remarks>
    void Wait()
    {
    }
}
```

Before, the fix gives the following, in which the summary no longer documents `Wait`:

```csharp
class P
{
    /// <summary>Waits</summary>

    //// text

    /// <remarks>Slow</remarks>
    void Wait()
    {
    }
}
```

After: reported, and no code fix is offered.

The same holds when the `/` stands behind the element, as in `///<placeholder/>/ text`, and when a tag that is removed starts a later line, as in `///</placeholder>/ text`.

### 2. RH8204 · the opener of a `/** */` comment

```csharp
class P
{
    /// <summary>Waits</summary>

    /**<placeholder></placeholder>*/

    /// <remarks>Slow</remarks>
    void Wait()
    {
    }
}
```

Before, the fix gives the following, in which the summary no longer documents `Wait`:

```csharp
class P
{
    /// <summary>Waits</summary>

    /***/

    /// <remarks>Slow</remarks>
    void Wait()
    {
    }
}
```

After: reported, and no code fix is offered.

The same holds for a `*` in the content, as in `/**<placeholder>* text</placeholder> */`, which became `/*** text */`.

### 3. RH8204 · the end of a `/** */` comment

```csharp
class P
{
    /** <summary>Saves a<placeholder>*</placeholder>/ b</summary> */
    void Save()
    {
    }
}
```

Before, the fix gives the following, which does not compile:

```csharp
class P
{
    /** <summary>Saves a*/ b</summary> */
    void Save()
    {
    }
}
```

After: reported, and no code fix is offered.

The same holds for a `/` in the content behind the `*` that starts a line, as in ` *<placeholder>/ text</placeholder>`.

### 4. RH8204 · unchanged next to the boundary

| Input | Fix before and after |
|---|---|
| `/// <placeholder>/ text</placeholder>` | `/// / text` |
| `///<placeholder>* text</placeholder>` | `///* text` |
| `/// a*<placeholder>/ b</placeholder>` | `/// a*/ b` |
| `/** <placeholder></placeholder>*/` | `/** */` |
| `/** a<placeholder>*</placeholder>*/` | `/** a**/` |

## Decisions

### The fix is withheld by what the compiler reads, not for the two reported inputs

The two reported inputs have one cause: removing a tag joins two characters that mean something else together. The same cause ends a `/** */` comment early, which breaks the build, so RH8204-004 covers all three pairs. The input is rare, so the fix is withheld and the tags are removed by hand.

### What the fix leaves decides, unlike for a removed element

SHARED-DOC-028 withholds the RH8107 and RH8202 fixes for a `/` or `*` behind the element, whatever stands in front of it, because a removal also takes the spaces around the element. The RH8204 fix takes the tags alone, so the characters on both sides of a removed tag are exactly those that meet, and looking at them gives the exact answer. RH8204-004 is therefore a requirement of its own, and SHARED-DOC-028 is unchanged.

## Alternatives considered

- **Withhold the fix only for the two reported inputs** — rejected: the fix would still write code that does not compile for a `/** */` comment.
- **Insert a space between the characters that would meet** — rejected: the fix would change text it is required to keep as written.
- **Apply SHARED-DOC-028 to RH8204** — rejected: it does not look at the content the fix keeps, and it would withhold harmless fixes, such as the one for `Reads <placeholder>text</placeholder> / writes`.
- **Withhold the fix for every `/` or `*` next to a tag** — rejected: it would withhold harmless fixes, such as those of section 4.
