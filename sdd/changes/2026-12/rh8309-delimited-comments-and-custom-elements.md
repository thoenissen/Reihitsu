# RH8309 checks `/** */` comments, and custom elements move with the element before them

| | |
|---|---|
| Status | Draft |
| Date | 2026-12 |
| Affected requirements | RH8309-001, RH8309-004, RH8309-008, RH8309-009 |

## What

- RH8309 reports an element out of the prescribed order in a `/** */` documentation comment, as it does in a `///` comment (RH8309-001). It offers no code fix there (RH8309-008).
- A `/** */` comment that documents nothing, such as one inside a method body, stays unreported (RH8309-009).
- When the code fix sorts a `///` comment, a custom element, whose name is not in the prescribed order, moves with the element before it. Before, it kept its position, and the other elements were sorted around it (RH8309-004).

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

## Decisions

### The order in a `/** */` comment is reported without a fix

Reporting and fixing are decided separately. The order applies to both comment forms. A fix would have to write a layout for the `/** */` comment, and none is defined (FMT-DOC-012). The choice is recorded in thoenissen/Reihitsu#1314 (question 2).

### A custom element moves with the element before it

The choice is recorded in thoenissen/Reihitsu#1314 (question 7). A custom element still does not constrain the order and is never reported (RH8309-002).

### A `/** */` comment that documents nothing stays unreported

Such a comment is an ordinary comment (SHARED-COMMENT-001). Reporting it only because the rule now reads `/** */` comments would add diagnostics on comments that are not documentation. What the rule does with a `///` comment that documents nothing does not change here.

## Alternatives considered

- **Keep skipping `/** */` comments** — rejected: the order is not layout, so the formatter's restraint does not carry over.
- **Offer a fix for `/** */` comments** — rejected: no canonical form exists that the fix could write.
- **Keep a custom element in its position** — rejected: the elements around it change, so it ends up behind an unrelated one.
