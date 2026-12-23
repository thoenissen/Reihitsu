# The RH3201 fix joins a detached `///` comment to the documentation of a member

| | |
|---|---|
| Kind | rare shape |
| Component | RH3201 code fix |

## Input

```csharp
class C
{
    /// <summary>Old.</summary>
    //
    /// <summary>New.</summary>
    int _a;
}
```

The empty `//` is reported, as RH3201-001 requires, because the line below it documents a declaration. It also detaches `Old.`, which therefore documents nothing.

## Output today

`scripts/apply-fix.sh RH3201 <fixture-directory>`:

```csharp
class C
{
    /// <summary>Old.</summary>
    /// <summary>New.</summary>
    int _a;
}
```

No text is dropped and the result compiles, but `Old.` now documents `_a`. With `csc -doc` on a public field, the XML file holds only `New.` before the fix (with CS1587 on the first line) and both summaries after it. An empty `/* */` in the place of the `//` gives the same result. No corpus file in `src/` or `thoenissen/Scruffy` holds the shape.

## Question

**RH3201 · Comments must contain text — an empty comment that detaches a `///` comment**

- After, A (recommended): the `//` is reported, no fix offered.
- After, B: unchanged from today.

Why A: the author has to decide whether the older comment belongs to the member.

## Sightings

| Date | Run | Pull request |
|---|---|---|
| 2026-12-23 | rh3201-comment-kinds | #2443 |
