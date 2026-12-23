# RH8309 checks `/** */` comments, and custom elements move with the element before them

| | |
|---|---|
| Status | Draft |
| Date | 2026-12 |
| Affected requirements | RH8309-001, RH8309-004, RH8309-008, RH8309-009, RH8309-010 |

## What

- RH8309 reports an element out of the prescribed order in a `/** */` documentation comment, as it does in a `///` comment (RH8309-001). It offers no code fix there (RH8309-008).
- A `/** */` comment that documents nothing, such as one inside a method body, stays unreported (RH8309-009).
- When the code fix sorts a `///` comment, a custom element, whose name is not in the prescribed order, moves with the element before it. Before, it kept its position, and the other elements were sorted around it (RH8309-004, RH8309-010). The blank `///` lines between the two elements move with them. A custom element that opens the comment stays there, as before.

## Why

The order of the elements is a matter of content, not of layout. A reader who looks for the summary first looks for it in a `/** */` comment too, so the formatter leaving the text of such a comment alone is no reason to skip it.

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
}
```

Before: not reported.

After: reported, and no code fix is offered:

```csharp
class C
{
    /** <remarks>R</remarks>
     * {|RH8309:<summary>E</summary>|} */
    int A;

    /** <remarks>R</remarks> {|RH8309:<summary>E</summary>|} */
    int B;
}
```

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

### The order in a `/** */` comment is reported without a fix

Reporting and fixing are decided separately. The order applies to both comment forms. A fix would have to write a layout for the `/** */` comment, and none is defined (FMT-DOC-012).

### A `/** */` comment that documents nothing stays unreported

Such a comment is an ordinary comment (SHARED-COMMENT-001). Reporting it only because the rule now reads `/** */` comments would add diagnostics on comments that are not documentation. What the rule does with a `///` comment that documents nothing does not change here.

### A custom element moves with the element before it

The element the author wrote it behind is the only hint where a custom element belongs. The elements move as one block, with the blank lines inside it, so a blank line never ends up between a custom element and an element it was written directly behind. A custom element still does not constrain the order and is never reported (RH8309-002).

### A custom element that opens the comment stays there

No element stands before it, so nothing moves it. Moving it with the element behind it would be a second rule that contradicts the first one for every custom element that stands between two elements.

### The rule page does not change

`/** */` comments without a fix and the place of a custom element are exceptions, and rule pages do not list exceptions. The page speaks of an XML documentation comment, which includes both forms.

## Alternatives considered

- **Keep skipping `/** */` comments** — rejected: the order is not layout, so the formatter's restraint does not carry over.
- **Offer a fix for `/** */` comments** — rejected: no canonical form exists that the fix could write.
- **Keep a custom element in its position** — rejected: the elements around it change, so it ends up behind an unrelated one.
- **Keep every blank line in its position, also one between a custom element and the element it moves with** — rejected: the blank line would then separate elements that were written directly behind each other.
