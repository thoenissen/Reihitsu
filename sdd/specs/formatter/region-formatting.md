# Formatter — Region formatting

| | |
|---|---|
| ID prefix | FMT-REGION |
| Status | Active |
| Code owners | `RegionFormattingPhase`, `RegionNamingRewriter`, `RegionDirectiveUtilities` |
| Uses | FMT-PIPE-002, FMT-PIPE-005, FMT-PIPE-044, FMT-TAB-002, FMT-UNSUP-023, SHARED-FIX-009 |

This spec covers the region phase: the `#region` descriptions, which are kept as written apart from their tabs (FMT-TAB-002), the form of a `#region` line with a description, the `// Description` comment on the matching `#endregion`, the space in front of the text of an `#endregion` whose `#region` has no description, the start of every region directive line, where `#` and the keyword stand together, and the end of every region directive line, which ends at its text. The phase changes only the text of region directives; it never adds, removes, or moves one. Its requirements apply when a whole document or syntax tree is formatted, to every region directive but one that FMT-PIPE-044 keeps as written: one in a branch the build does not compile, in a file whose disabled text holds the opening of a string that can span lines.

## Non-goals

- Indentation of region directives — FMT-INDENT.
- Blank lines around region directives — FMT-BLANK.
- Whether a region is placed sensibly, for example straddling a type body; an active region directive inside a member is refused as unsupported (FMT-UNSUP-023), while an inactive one is not refused and is written under FMT-REGION-006 and FMT-REGION-007. The formatter keeps a misplaced region; removing it is an explicit analyzer code-fix action.
- Unbalanced regions. A `#region` without `#endregion` (or the reverse) is a syntax error, so the whole file is left unchanged under FMT-PIPE-005.
- Any directive other than `#region` and `#endregion`.
- Whether a description should start with an upper-case letter — RH7302.
- Region directives in the code a node-level entry point formats: no requirement of this spec applies there; what node-level formatting still does to them is stated in FMT-PIPE-028.

## Requirements

### FMT-REGION-001 — Region descriptions start with an upper-case letter

Status: Retired — the maintainer decided that the formatter no longer changes the casing of region names: the name a region has to carry can start with a lower-case letter, and capitalizing it broke the grouping rules. FMT-REGION-008 states that the description is kept, FMT-REGION-007 that it is trimmed, and RH7302 reports and fixes a description that should start with an upper-case letter.

### FMT-REGION-002 — `#endregion` repeats the region description

The formatter MUST write every `#endregion` whose `#region` has a description as `#endregion // <description>`, using the description of the matching `#region` as FMT-REGION-008 keeps it; whitespace between `#` and the `endregion` keyword is removed, as FMT-REGION-007 states for the `#region` line. Whatever followed the `#endregion` keyword before — nothing, a different name, a different casing, `//` without a space, a block comment, or a bare word — MUST be replaced. This replacement is the normalization FMT-PIPE-002 allows for region names.

Why: A closing directive that names its region lets a reader see which block ends without scrolling up. The text after `#endregion` has no meaning to the compiler, whether it starts with `//` or not; it carries no information beyond the region name, so the formatter derives it from the `#region` instead of trusting a stale copy.

Example:

```csharp
class C
{
    #region fields

    int _value;

    #endregion
}
```

```csharp
class C
{
    #region fields

    int _value;

    #endregion // fields
}
```

and a mismatched name is corrected:

```csharp
class C
{
    #region Fields

    int _value;

    #endregion /* Fields */
}
```

```csharp
class C
{
    #region Fields

    int _value;

    #endregion // Fields
}
```

### FMT-REGION-003 — Nested regions pair innermost first

The formatter MUST pair each `#endregion` with the nearest preceding unclosed `#region` in source order, so nested regions each receive their own description.

Why: This is how the compiler matches region directives. Pairing any other way would write the outer region's name onto the inner `#endregion`.

Example:

```csharp
class C
{
    #region outer

    #region inner

    int _value;

    #endregion

    #endregion
}
```

```csharp
class C
{
    #region outer

    #region inner

    int _value;

    #endregion // inner

    #endregion // outer
}
```

### FMT-REGION-004 — Regions without a description keep their text

The formatter MUST NOT add text to a `#region` without a description, and MUST NOT change the text after its matching `#endregion`, apart from its tabs, each of which the preparation phase has replaced with four spaces (FMT-TAB-002). When that `#endregion` has text after it, the formatter MUST write exactly one space between the `endregion` keyword and the first character of that text, whatever whitespace stood there before, also when none stood there, and MUST remove whitespace behind that text. A `#region` without a description and an `#endregion` without text after it MUST be written as the bare keyword: whitespace behind `region` or `endregion` is removed, and a line that has none is left unchanged. On each of these lines, whitespace between `#` and the keyword MUST be removed, as FMT-REGION-007 states for a `#region` with a description. This holds also for region directives inside a conditional-compilation branch the current build does not compile, and, as for FMT-REGION-007, for the directives the phase pairs (FMT-REGION-003).

Why: There is no name to repeat. Removing or rewriting the text after the `#endregion` would change the only label the author wrote for the block. The whitespace in front of that label and behind it is layout, not part of it: the label gets the one space a `#region` line gets in front of its description, and every region line ends at its last character of text as a `#region` line ends at its description (FMT-REGION-007) — at the keyword when there is no text. The line reads the same whether or not its branch is compiled.

Example:

```csharp
class C
{
    #region

    int _value;

    #endregion // Stale
}
```

is left unchanged, and the whitespace around the label is normalized — `···` stands for three spaces at the end of a line, in every example of this requirement:

```csharp
class C
{
    #region

    int _value;

    #endregion    // Stale···
}
```

```csharp
class C
{
    #region

    int _value;

    #endregion // Stale
}
```

`#endregion//Stale` becomes `#endregion //Stale`: the text after the keyword is kept as written.

Whitespace between `#` and the keyword is removed on both lines, and the label keeps its one space:

```csharp
class C
{
    # region

    int _value;

    #  endregion  note
}
```

```csharp
class C
{
    #region

    int _value;

    #endregion note
}
```

A `#region` and an `#endregion` that are followed only by whitespace lose it:

```csharp
class C
{
    #region···

    int _value;

    #endregion···
}
```

```csharp
class C
{
    #region

    int _value;

    #endregion
}
```

The same holds in a branch the build does not compile:

```csharp
class C
{
#if false
    #region···
    int a;
    #endregion    // Stale···
#endif
}
```

```csharp
class C
{
#if false
    #region
    int a;
    #endregion // Stale
#endif
}
```

### FMT-REGION-005 — Region directives are never added, removed, or moved

The formatter MUST keep every `#region` and `#endregion` directive at its position in the token stream, including a region whose directives sit in different type bodies, and MUST still write the `#endregion` of such a pair under FMT-REGION-002. An active region directive inside a member reaches no phase: the formatter refuses the input (FMT-UNSUP-023). An inactive one is not refused and stays at its position as every other region directive.

Why: Removing or relocating a region changes the structure the author chose and, for a region that straddles a type body, can orphan one of its directives. Correcting a misplaced region is a decision for the user, offered by the analyzer's code fix, not a layout normalization.

Example:

```csharp
class C
{
    #region members

    class D
    {
        int _x;

        #endregion
    }
}
```

```csharp
class C
{
    #region members

    class D
    {
        int _x;

        #endregion // members
    }
}
```

### FMT-REGION-006 — Regions in disabled code are named too

The formatter MUST apply FMT-REGION-002 to region directives inside a conditional-compilation branch the current build does not compile, and this phase MUST NOT change the disabled text around them. The directives that FMT-PIPE-044 keeps as written are excepted: no requirement of this spec applies to them.

Why: RH7301 reports an `#endregion` that does not repeat its region's description in inactive branches as well. If the formatter skipped them, it would leave a diagnostic behind that it could fix with the same text-only rewrite it applies to active code. Where the line can be text of a string in another build, that rewrite is not text-only but changes the string's value, so the formatter leaves the line, and RH7301 reports it without a fix (SHARED-FIX-009).

Example:

```csharp
class C
{
#if false
    #region test

    void M()
    {
    }

    #endregion
#endif
}
```

```csharp
class C
{
#if false
    #region test

    void M()
    {
    }

    #endregion // test
#endif
}
```

Example — the other side: the `@"` in the disabled text keeps the region as written (FMT-PIPE-044):

```csharp
class C
{
#if false
    #region test

    string _s = @"C:\temp";

    #endregion
#endif
}
```

is left unchanged.

### FMT-REGION-007 — A `#region` line is `#region`, one space, and the description

The formatter MUST write every `#region` that has a description as `#region`, exactly one space, and the trimmed description: whatever whitespace stood between `#` and the `region` keyword — spaces, or the four spaces a tab became under FMT-TAB-002 — is removed, whatever whitespace stood between the `region` keyword and the description — several spaces, or the four spaces a tab became under FMT-TAB-002 — becomes one space, and whitespace behind the description is removed. This holds also for a `#region` inside a conditional-compilation branch the current build does not compile. It applies to the `#region` directives the phase pairs with an `#endregion` (FMT-REGION-003); a file with a region directive that has no partner is left unchanged as a whole (FMT-PIPE-005). A `#region` without a description is left as FMT-REGION-004 states.

Why: The gap after `#`, the separator, and the whitespace behind the description are layout, not part of the name: the description that FMT-REGION-002 repeats and FMT-REGION-008 keeps is trimmed. One form for every `#region` line with a description matches the one form FMT-REGION-002 gives every `#endregion` behind it, and the line reads the same whether or not its branch is compiled. A gap after `#` would give a described region line two forms, `#region Fields` and `# region Fields`.

Example — `···` stands for three spaces at the end of the line:

```csharp
class C
{
    #region    Bar
    int a;
    #endregion    Bar

    #region Baz···
    int b;
    #endregion // Baz
}
```

```csharp
class C
{
    #region Bar

    int a;

    #endregion // Bar

    #region Baz

    int b;

    #endregion // Baz
}
```

and a `#region` line that already has this form is left unchanged:

```csharp
class C
{
    #region Bar

    int a;

    #endregion // Bar
}
```

A region in a branch the build does not compile is written the same way:

```csharp
class C
{
#if false
    #region    Bar
    int a;
    #endregion // Bar
#endif
}
```

```csharp
class C
{
#if false
    #region Bar
    int a;
    #endregion // Bar
#endif
}
```

Whitespace between `#` and the keyword is removed on the `#region` line and on its `#endregion`:

```csharp
class C
{
    # region fields

    int _a;

    #  endregion
}
```

```csharp
class C
{
    #region fields

    int _a;

    #endregion // fields
}
```

A tab between `#` and `region` is four spaces after FMT-TAB-002 and is removed the same way; `→` stands for a tab:

```csharp
class C
{
    #→region Fields

    int _a;

    #endregion // Fields
}
```

```csharp
class C
{
    #region Fields

    int _a;

    #endregion // Fields
}
```

The same holds in a branch the build does not compile:

```csharp
class C
{
#if false
    # region fields
    int a;
    #  endregion
#endif
}
```

```csharp
class C
{
#if false
    #region fields
    int a;
    #endregion // fields
#endif
}
```

### FMT-REGION-008 — A region description is kept as written

The formatter MUST NOT change any character of a `#region` description, its casing included, apart from its tabs, each of which the preparation phase has replaced with four spaces (FMT-TAB-002). The description is the text behind the `region` keyword without the whitespace in front of it and behind it, which FMT-REGION-007 decides.

Why: The description is the author's wording, and other names in the code can dictate it: a region that groups the overrides of a base type carries that type's exact name, also when the name starts with a lower-case letter. The formatter sees only the text and cannot tell such a name from a heading. Whether a description should start with an upper-case letter is RH7302's to report and its code fix's to correct. A tab is no part of such a wording: its width depends on the reader's editor, and FMT-TAB-002 states why it is replaced.

Example:

```csharp
class C
{
    #region   äpfel und birnen

    int _value;

    #endregion // Äpfel und birnen
}
```

```csharp
class C
{
    #region äpfel und birnen

    int _value;

    #endregion // äpfel und birnen
}
```

A region named after a base type or an interface keeps that name:

```csharp
class myBase
{
    public virtual void M()
    {
    }
}

class C : myBase
{
    #region myBase

    public override void M()
    {
    }

    #endregion
}
```

```csharp
class myBase
{
    public virtual void M()
    {
    }
}

class C : myBase
{
    #region myBase

    public override void M()
    {
    }

    #endregion // myBase
}
```

A description that starts with an upper-case letter or a digit is kept as well:

```csharp
class C
{
    #region Fields

    int _a;

    #endregion // Fields

    #region 1st values

    int _b;

    #endregion // 1st values
}
```

is left unchanged.
