# The RH8204 fix is withheld where a removed tag keeps a `/` or `*` apart from another

| | |
|---|---|
| Status | Accepted |
| Date | 2026-12 |
| Affected requirements | RH8204-004 (new), RH8204-003 (changed: refers to RH8204-004 for the withheld fix) |

## What

The code fix of RH8204 (Do not use placeholder elements) replaces a `<placeholder>` element with its content. It is no longer offered when removing a tag would join two characters that are each a `/` or a `*`, such as the `/` of `///` and a `/` in the content. The diagnostic is still reported. Every other RH8204 fix is offered as before, with the same result. Whether the XML of the result is well-formed is not part of this change.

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

### 4. RH8204 · characters that would be harmless together

```csharp
class P
{
    /// <summary>Reads a*<placeholder>/ b</placeholder></summary>
    void Read()
    {
    }
}
```

Before, the fix gives the following, which stays documentation:

```csharp
class P
{
    /// <summary>Reads a*/ b</summary>
    void Read()
    {
    }
}
```

After: reported, and no code fix is offered.

The same holds for `///<placeholder>* text</placeholder>`, which became `///* text`, and for `/** a<placeholder>*</placeholder>*/`, which became `/** a**/`.

### 5. RH8204 · unchanged next to the boundary

| Input | Fix before and after |
|---|---|
| `/// <placeholder>/ text</placeholder>` | `/// / text` |
| `/** <placeholder></placeholder>*/` | `/** */` |
| `///<placeholder>text</placeholder>/ more` | `///text/ more` |
| `/** a*<placeholder> </placeholder>/ b */` | `/** a* / b */` |
| `/// Reads <placeholder>text</placeholder> / writes` | `/// Reads text / writes` |

## Decisions

### The fix is withheld for every pair of `/` and `*`, not for the two reported inputs

The two reported inputs have one cause: a removed tag joins two characters that mean something else together. The same cause ends a `/** */` comment early, which breaks the build. Every harmful pair consists of a `/` or `*` in front of the tag and a `/` or `*` behind it, so RH8204-004 withholds the fix for exactly that.

### Harmless pairs are withheld, too

Telling the harmless pairs of section 4 from the harmful ones needs the kind of the comment, its opener, and the start of its lines, which repeats what the compiler decides when it reads the text. SHARED-DOC-028 decided the same question the same way for a removed element. The input is rare, so withholding a few harmless fixes costs little, and the tags are removed by hand.

### Both sides of a tag decide, unlike for a removed element

SHARED-DOC-028 withholds the RH8107 and RH8202 fixes for a `/` or `*` behind the element, whatever stands in front of it, because a removal also takes the spaces around the element. The RH8204 fix takes the tags alone, so the characters on both sides of a removed tag are exactly those that meet, and a `/` or `*` on one side alone does no harm. RH8204-004 is therefore a requirement of its own, and SHARED-DOC-028 is unchanged.

## Alternatives considered

- **Withhold the fix only for the two reported inputs** — rejected: the fix would still write code that does not compile for a `/** */` comment.
- **Withhold the fix only for the pairs that do harm** — rejected: it would keep the harmless fixes of section 4, but only with rules for the kind of the comment, its opener, and the start of its lines, which a rare input does not justify.
- **Insert a space between the characters that would meet** — rejected: the fix would change text it is required to keep as written.
- **Apply SHARED-DOC-028 to RH8204** — rejected: it does not look at the content the fix keeps, and it would withhold harmless fixes, such as the one for `Reads <placeholder>text</placeholder> / writes`.
- **Withhold the fix for a `/` or `*` on one side of a tag** — rejected: it would withhold harmless fixes, such as those of section 5.
