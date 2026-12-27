# A comment that starts with three stars is an ordinary comment for every rule

| | |
|---|---|
| Status | Accepted |
| Date | 2026-12 |
| Affected requirements | SHARED-COMMENT-001, SHARED-TOUCH-001, SHARED-EMPTY-008, SHARED-EMPTY-012, RH3201-001, RH3201-002, RH3201-005, RH3201-007, RH3201-009, RH5034-001, RH5104-009, RH7501-004 |
| Depends on | [RH5104 comment kinds](rh5104-comment-kinds.md) |

## What

A comment is a `/** */` comment exactly when the compiler reads it as one while it parses documentation comments. SHARED-COMMENT-001 states this once, for every documentation mode, and gives the text that decides it where the compiler does not parse them: `/**` with neither a `*` nor a `/` behind it. A comment that starts with `/***` is therefore a `/* */` comment for every rule and every code fix.

RH7501-004, SHARED-EMPTY-008, SHARED-EMPTY-012, RH5104-009, and SHARED-TOUCH-001 refer to that statement and no longer hold a definition, or an exception from one, of their own. RH5104 and RH6025 already treated such a comment this way, so nothing changes for them, and neither does the formatter's output.

RH3201-009 withholds the RH3201 fix where removing the empty comments between a documentation comment that documents nothing and the documentation of a declaration would make the first one document that declaration as well. The diagnostic stays.

## Why

SHARED-COMMENT-001 took every comment that starts with `/**`, apart from `/**/`, for a `/** */` comment. The compiler reads a comment that starts with `/***`, such as a banner, as an ordinary comment in every documentation mode. So a rule could take a remark for the documentation of a declaration that has none, or stay silent about a remark that stands between a declaration and its documentation, and a fix could be withheld for a documentation comment that is not there. RH5104 and the space between a comment and code already followed the compiler, so the rules disagreed about the same comment.

The RH3201 fix broke SHARED-FIX-003 where an empty comment is what detaches an older documentation comment: removing it handed that comment to the declaration. The new definition makes RH3201 report such an empty comment where it did not before, so the fix would have broken more code.

## Visible output changes

Each change holds in every documentation mode. Nothing else changes on a visible surface: no rule page, message, or formatter output.

### RH5034 — a three-star comment between documentation and its declaration

Input:

```csharp
class C
{
    /// <summary>M</summary>
    /*** note ***/
    void M()
    {
    }

    /// <summary>N</summary>
    // note
    /*** note ***/
    void N()
    {
    }

    /*** Section ***/
    // note
    void O()
    {
    }

    /** <summary>P</summary> */
    // note
    void P()
    {
    }
}
```

Before: the `// note` above `O` and the one above `P` are reported:

```csharp
class C
{
    /// <summary>M</summary>
    /*** note ***/
    void M()
    {
    }

    /// <summary>N</summary>
    // note
    /*** note ***/
    void N()
    {
    }

    /*** Section ***/
    {|RH5034:// note|}
    void O()
    {
    }

    /** <summary>P</summary> */
    {|RH5034:// note|}
    void P()
    {
    }
}
```

After: the comments between the documentation of `M` and `N` and the declarations are reported, and the `// note` above `O` no longer is:

```csharp
class C
{
    /// <summary>M</summary>
    {|RH5034:/*** note ***/|}
    void M()
    {
    }

    /// <summary>N</summary>
    {|RH5034:// note|}
    {|RH5034:/*** note ***/|}
    void N()
    {
    }

    /*** Section ***/
    // note
    void O()
    {
    }

    /** <summary>P</summary> */
    {|RH5034:// note|}
    void P()
    {
    }
}
```

### RH3201 — an empty comment next to a three-star comment

Input:

```csharp
class C
{
    // First.
    //
    /*** Second. ***/
    int _a;

    /*** First. ***/
    //
    // Second.
    int _b;

    // First.
    //
    /** <summary>Second.</summary> */
    int _c;

    /// <summary>First.</summary>
    //
    // Second.
    /*** Third. ***/
    int _d;

    // First.
    //
    /// <summary>Second.</summary>
    /*** Third. ***/
    /// <summary>Fourth.</summary>
    int _e;

    /// <summary>First.</summary>
    //
    /*** Second. ***/
    /// <summary>Third.</summary>
    int _f;
}
```

Before: the empty comments above every field but `_d` are reported, and the fix removes them:

```csharp
class C
{
    // First.
    {|RH3201://|}
    /*** Second. ***/
    int _a;

    /*** First. ***/
    {|RH3201://|}
    // Second.
    int _b;

    // First.
    {|RH3201://|}
    /** <summary>Second.</summary> */
    int _c;

    /// <summary>First.</summary>
    //
    // Second.
    /*** Third. ***/
    int _d;

    // First.
    {|RH3201://|}
    /// <summary>Second.</summary>
    /*** Third. ***/
    /// <summary>Fourth.</summary>
    int _e;

    /// <summary>First.</summary>
    {|RH3201://|}
    /*** Second. ***/
    /// <summary>Third.</summary>
    int _f;
}
```

After: the ones above `_a` and `_b` are paragraph breaks between two remarks and are no longer reported. Neither are the ones above `_e` and `_f`: the three-star comment detaches the `///` comment in front of it, which therefore is a remark as well. The one above `_d` is reported, because the `///` comment in front of it documents `_d`, as it does when `/* Third. */` stands there. The fix removes the ones above `_c` and `_d`:

```csharp
class C
{
    // First.
    //
    /*** Second. ***/
    int _a;

    /*** First. ***/
    //
    // Second.
    int _b;

    // First.
    {|RH3201://|}
    /** <summary>Second.</summary> */
    int _c;

    /// <summary>First.</summary>
    {|RH3201://|}
    // Second.
    /*** Third. ***/
    int _d;

    // First.
    //
    /// <summary>Second.</summary>
    /*** Third. ***/
    /// <summary>Fourth.</summary>
    int _e;

    /// <summary>First.</summary>
    //
    /*** Second. ***/
    /// <summary>Third.</summary>
    int _f;
}
```

### RH3201 — no fix for an empty comment that detaches a documentation comment

Input:

```csharp
class C
{
    /// <summary>First.</summary>
    //
    /// <summary>Second.</summary>
    int _a;

    /// <summary>First.</summary>
    //
    /// <summary>Second.</summary>
    // Third.
    /*** Fourth. ***/
    int _b;
}
```

Before: only the empty comment above `_a` is reported, and the fix removes it, after which `First.` documents `_a` as well:

```csharp
class C
{
    /// <summary>First.</summary>
    /// <summary>Second.</summary>
    int _a;

    /// <summary>First.</summary>
    //
    /// <summary>Second.</summary>
    // Third.
    /*** Fourth. ***/
    int _b;
}
```

After: both are reported, the one above `_b` because `Second.` now counts as the documentation of `_b`; no fix is offered for either:

```csharp
class C
{
    /// <summary>First.</summary>
    {|RH3201://|}
    /// <summary>Second.</summary>
    int _a;

    /// <summary>First.</summary>
    {|RH3201://|}
    /// <summary>Second.</summary>
    // Third.
    /*** Fourth. ***/
    int _b;
}
```

### RH7501 — a three-star comment at the `break`

Input:

```csharp
class C
{
    void M(int x)
    {
        switch (x)
        {
            case 1:
                {
                    A();
                    /*** leave the section ***/
                    break;
                }

            case 2:
                {
                    A();
                    break; /*** done ***/
                }

            case 3:
                {
                    A();
                    break;
                } /*** after the block ***/

            case 4:
                {
                    A();
                    break; /** done */
                }
        }
    }

    void A()
    {
    }
}
```

Before: every `break` is reported; no fix is offered for any of them.

After: the same reports; the fix is offered for `case 1` to `case 3` and not for `case 4`:

```csharp
class C
{
    void M(int x)
    {
        switch (x)
        {
            case 1:
                {
                    A();
                }
                /*** leave the section ***/
                break;

            case 2:
                {
                    A();
                }
                break; /*** done ***/

            case 3:
                {
                    A();
                } /*** after the block ***/
                break;

            case 4:
                {
                    A();
                    break; /** done */
                }
        }
    }

    void A()
    {
    }
}
```

### RH5412 to RH5416 and RH5418 — a three-star comment next to the semicolon

The list of rules is complete; they share one fix. Input, for RH5412:

```csharp
class K
{
} /*** d ***/;

class L
{
} // note
; /*** e ***/

class M
{
} /** d */;
```

Before: every class is reported; no fix is offered for any of them.

After: the same reports; the fix is offered for `K` and `L` and not for `M`:

```csharp
class K; /*** d ***/

class L; // note
/*** e ***/

class M
{
} /** d */;
```

## Decisions

### RH5034 reports a three-star comment behind documentation

The maintainer chose that a comment that starts with `/***` between a documentation comment and its declaration is reported, and that an ordinary comment behind a three-star comment is not: a declaration with only a three-star comment has no documentation, so nothing stands between the two. An ordinary comment between the documentation and a three-star comment follows the same answer: it separates the declaration from its documentation as well.

### RH3201 does not report an empty comment next to a three-star comment

The maintainer chose that an empty comment in front of a three-star comment is not reported, as in front of a `/* */` comment: it is a paragraph break between two remarks. An empty comment behind a three-star comment follows the same answer, and so does one next to a documentation comment that a three-star comment detaches from the declaration: that comment documents nothing, so it is a remark too. An empty comment behind a comment that documents the declaration stays reported (RH3201-002). With a three-star comment further down, that `///` comment now counts as the declaration's documentation, as RH5034 reads it by the answer above, so the empty comment behind it is reported.

### The RH3201 fix does not hand a detached comment to a declaration

SHARED-FIX-003, which this change leaves as it is, forbids a fix that changes which declarations a documentation comment documents, so the fix is withheld for such an empty comment, with or without a three-star comment nearby. Such code is rare, and the author has to decide whether the older comment belongs to the declaration. The refusal is stated by its cause, the documentation the declaration would gain, and covers every empty comment between the two documentation comments, so that the result does not depend on the order in which they are fixed.

### The RH7501 fix treats a three-star comment like a `/* */` comment

The maintainer chose that a three-star comment at the `break` does not withhold the fix. The compiler places it like a `/* */` comment, which the fix already moves or leaves in place.

### The empty-type fixes treat a three-star comment like a `/* */` comment

The maintainer chose that a three-star comment next to the semicolon does not withhold the fix of RH5412 to RH5416 and RH5418. The fix is withheld so that no comment becomes the documentation of the next declaration, and a three-star comment never can.

### One definition for every rule

The four answers agree with the one recorded for RH5104, so SHARED-COMMENT-001 states the compiler's reading as the definition, and the other requirements refer to it.

## Alternatives considered

- **Keep deciding by the text `/**`** — rejected by the maintainer in each of the four cases: the rules would keep taking a remark for documentation.
- **State an exception for `/***` in each requirement** — rejected: the copies are what let the rules disagree.
- **Follow the compiler only while it parses documentation comments** — rejected: the same source would change its diagnostics with a project setting, which SHARED-COMMENT-001 forbids.
- **Leave the RH3201 fix as it is** — rejected: the new definition makes RH3201 report more empty comments whose removal changes the documentation of a declaration.
- **Remove the detached documentation comment together with the empty one** — rejected: it has text, and SHARED-FIX-003 forbids dropping it.
