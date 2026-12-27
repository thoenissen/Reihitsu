# RH8309 checks `/** */` comments, skips comments that document nothing, and moves custom elements with the element before them

| | |
|---|---|
| Status | Accepted |
| Date | 2026-12 |
| Affected requirements | RH8309-001, RH8309-004, RH8309-005, RH8309-006, RH8309-007, RH8309-008, RH8309-009 |

## What

- RH8309 reports an element out of the prescribed order in a `/** */` documentation comment, as it does in a `///` comment (RH8309-001), and the code fix sorts the elements there in the same way (RH8309-004). The fix is withheld where it is withheld for a `///` comment: for text or other nodes beside the elements (RH8309-005), for a comment that does not start its own line (RH8309-006), for a later documentation comment (RH8309-007), and for an element without an end tag of its own (SHARED-DOC-017).
- A comment that documents nothing, such as one inside a method body, on an accessor, or behind an attribute list, is not reported, in either comment form (RH8309-008). Before, it was reported in a `///` comment.
- When the code fix sorts a comment, a custom element, whose name is not in the prescribed order, moves with the element before it. Before, it kept its position, and the other elements were sorted around it (RH8309-009). The blank comment lines between the two elements move with them. A custom element that opens the comment stays there, as before.

## Why

The order of the elements is a matter of content, not of layout. A reader who looks for the summary first looks for it in a `/** */` comment too, so the formatter leaving the text of such a comment alone is no reason to skip it.

The compiler discards a comment that documents nothing. It is an ordinary comment, and an order of documentation elements does not apply to it.

A custom element that keeps its position ends up behind an element it was not written for. In the example below, it separated two `<param>` elements that the author wrote together. The element in front of it is the only hint where it belongs.

## Visible output changes

### RH8309 · XML documentation elements must follow a prescribed order — `/** */` comments

```csharp
class C
{
    /** <remarks>R</remarks>
     * <summary>E</summary> */
    int A;

    /** <remarks>R</remarks> <summary>E</summary> */
    int B;

    /**
     * <remarks>
     * R
     * </remarks>
     * <summary>
     * E
     * </summary>
     */
    int D;

    int F; /** <remarks>R</remarks> <summary>G</summary> */ int G;
}
```

Before: not reported.

After: all four `<summary>` elements are reported, and the fix gives the following. The comment behind `int F;` gets no fix, like a `///` comment behind code:

```csharp
class C
{
    /** <summary>E</summary>
     * <remarks>R</remarks> */
    int A;

    /** <summary>E</summary> <remarks>R</remarks> */
    int B;

    /**
     * <summary>
     * E
     * </summary>
     * <remarks>
     * R
     * </remarks>
     */
    int D;

    int F; /** <remarks>R</remarks> {|RH8309:<summary>G</summary>|} */ int G;
}
```

### RH8309 · XML documentation elements must follow a prescribed order — tag names in another case or namespace in a `/** */` comment

```csharp
class C
{
    /** <Remarks>R</Remarks> <summary>E</summary> */
    int A;

    /** <x:remarks xmlns:x="u">R</x:remarks> <summary>E</summary> */
    int B;
}
```

Before: not reported. The same elements in a `///` comment are reported.

After: both `<summary>` elements are reported, as in a `///` comment, and the fix gives:

```csharp
class C
{
    /** <summary>E</summary> <Remarks>R</Remarks> */
    int A;

    /** <summary>E</summary> <x:remarks xmlns:x="u">R</x:remarks> */
    int B;
}
```

### RH8309 · XML documentation elements must follow a prescribed order — a `///` comment that documents nothing

```csharp
using System;

class C
{
    int A
    {
        /// <remarks>R</remarks>
        /// <summary>E</summary>
        get
        {
            /// <remarks>R</remarks>
            /// <summary>E</summary>
            return 1;
        }
    }

    [Obsolete]
    /// <remarks>R</remarks>
    /// <summary>E</summary>
    int D;

    /// <remarks>R</remarks>
    /// <summary>E</summary>
    // An ordinary comment
    /// <summary>Documents F</summary>
    int F;
}
```

Before: every `<summary>E</summary>` is reported. No fix is offered on the accessor, in its body, and at `D`; at `F`, the fix sorts the upper comment:

```csharp
class C
{
    /// <summary>E</summary>
    /// <remarks>R</remarks>
    // An ordinary comment
    /// <summary>Documents F</summary>
    int F;
}
```

After: none of them is reported, and no fix is offered. The same holds at every other place where a comment documents nothing, such as in front of a namespace, a local function, or a top-level statement. A `/** */` comment at such a place stays unreported.

### RH8309 · XML documentation elements must follow a prescribed order — the fix for a comment with a custom element

```csharp
class C
{
    /// <summary>
    /// Adds
    /// </summary>
    /// <remarks>Remarks</remarks>
    /// <custom>Custom</custom>
    /// <param name="b">Second</param>
    /// <param name="a">First</param>
    /// <returns>Sum</returns>
    int Add(int a, int b)
    {
        return a + b;
    }

    /// <summary>S</summary>
    /// <returns>R</returns>
    /// <param name="a">A</param>
    /// <param name="b">B</param>
    /// <threadsafety static="true"/>
    int Subtract(int a, int b)
    {
        return a - b;
    }
}
```

Before, the fix gives:

```csharp
class C
{
    /// <summary>
    /// Adds
    /// </summary>
    /// <param name="b">Second</param>
    /// <custom>Custom</custom>
    /// <param name="a">First</param>
    /// <returns>Sum</returns>
    /// <remarks>Remarks</remarks>
    int Add(int a, int b)
    {
        return a + b;
    }

    /// <summary>S</summary>
    /// <param name="a">A</param>
    /// <param name="b">B</param>
    /// <returns>R</returns>
    /// <threadsafety static="true"/>
    int Subtract(int a, int b)
    {
        return a - b;
    }
}
```

After, the fix gives:

```csharp
class C
{
    /// <summary>
    /// Adds
    /// </summary>
    /// <param name="b">Second</param>
    /// <param name="a">First</param>
    /// <returns>Sum</returns>
    /// <remarks>Remarks</remarks>
    /// <custom>Custom</custom>
    int Add(int a, int b)
    {
        return a + b;
    }

    /// <summary>S</summary>
    /// <param name="a">A</param>
    /// <param name="b">B</param>
    /// <threadsafety static="true"/>
    /// <returns>R</returns>
    int Subtract(int a, int b)
    {
        return a - b;
    }
}
```

### RH8309 · XML documentation elements must follow a prescribed order — the fix for a custom element behind the reported element, and with a blank line

```csharp
class C
{
    /// <remarks>R</remarks>
    /// <summary>S</summary>
    /// <custom>X</custom>
    int A;

    /// <remarks>R</remarks>
    /// <custom>X</custom>
    ///
    /// <summary>S</summary>
    int B;

    /// <remarks>R</remarks>
    ///
    /// <custom>X</custom>
    /// <summary>S</summary>
    int D;
}
```

Before, the fix gives:

```csharp
class C
{
    /// <summary>S</summary>
    /// <remarks>R</remarks>
    /// <custom>X</custom>
    int A;

    /// <summary>S</summary>
    /// <custom>X</custom>
    ///
    /// <remarks>R</remarks>
    int B;

    /// <summary>S</summary>
    ///
    /// <custom>X</custom>
    /// <remarks>R</remarks>
    int D;
}
```

After, the fix gives:

```csharp
class C
{
    /// <summary>S</summary>
    /// <custom>X</custom>
    /// <remarks>R</remarks>
    int A;

    /// <summary>S</summary>
    ///
    /// <remarks>R</remarks>
    /// <custom>X</custom>
    int B;

    /// <summary>S</summary>
    /// <remarks>R</remarks>
    ///
    /// <custom>X</custom>
    int D;
}
```

## Decisions

The maintainer decided every visible output change above.

### The order in a `/** */` comment is reported, and the fix sorts it

The order applies to both comment forms. The fix only swaps the elements as they are written and lays nothing out, so it needs no canonical layout of a `/** */` comment and works there exactly as in a `///` comment. It is withheld in the same cases.

### Tag names are compared alike in both comment forms

A tag name in another case or in a namespace counts in a `/** */` comment exactly when it counts in a `///` comment. Which of these names count at all is a question for both forms together and is not decided here.

### A comment that documents nothing is not reported, in either form

Such a comment is an ordinary comment (SHARED-COMMENT-001). One rule for both forms is simpler than a difference between them, so the reports on `///` comments that document nothing end with this change, instead of the rule treating the two forms differently.

### A custom element moves with the element before it

The element the author wrote it behind is the only hint where a custom element belongs. Several custom elements in a row stay together. A custom element written last therefore does not stay last when the element in front of it moves up. A custom element still does not constrain the order and is never reported (RH8309-002).

### A blank line inside the block moves with it

A blank line between an element and its custom element moves with them, and every other blank line stays between the same two positions, so a blank line never ends up between a custom element and an element it was written directly behind.

### A custom element that opens the comment stays there

No element stands before it, so nothing moves it. Moving it with the element behind it would be a second rule that contradicts the first one for every custom element that stands between two elements.

### The rule page does not change

The place of a custom element and a withheld fix are corner cases, and rule pages do not list them. The page speaks of an XML documentation comment, which includes both forms.

## Alternatives considered

- **Keep skipping `/** */` comments** — rejected: the order is not layout, so the formatter's restraint does not carry over.
- **Report `/** */` comments without a fix** — rejected: the reason for it would be that no canonical `/** */` layout exists, but this fix writes no layout. Withholding it would take an extra condition and give nothing.
- **Keep reporting `///` comments that document nothing, or report `/** */` ones as well** — rejected: the compiler discards both.
- **Keep a custom element in its position** — rejected: the elements around it change, so it ends up behind an unrelated one.
- **Withhold the fix for a comment with a custom element** — rejected: it takes away a fix that is offered today, although the element before the custom element says where it belongs.
- **Keep every blank line in its position, also one between a custom element and the element it moves with** — rejected: the blank line would then separate elements that were written directly behind each other.
