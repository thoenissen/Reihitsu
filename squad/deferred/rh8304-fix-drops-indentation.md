# The RH8304 fix drops the indentation behind the `///` of the element it moves, which the formatter keeps

| | |
|---|---|
| Kind | rare shape |
| Component | RH8304 code fix |

## Input

```csharp
class C
{
    ///   <summary>
    ///   Value
    ///   </summary><remarks>Remarks</remarks>
    int A;
}
```

## Output today

The fix (`scripts/apply-fix.sh RH8304`, LF and CRLF) writes the element directly behind the `///`:

```csharp
class C
{
    ///   <summary>
    ///   Value
    ///   </summary>
    /// <remarks>Remarks</remarks>
    int A;
}
```

The formatter (`scripts/format.sh`) indents it like the element in front, and leaves the result of the fix as it is:

```csharp
class C
{
    ///   <summary>
    ///   Value
    ///   </summary>
    ///   <remarks>Remarks</remarks>
    int A;
}
```

## Question

**RH8304 · the fix on an element behind an indented one**

Before (`main`): the output of the fix above.

After, A (recommended): the output of the formatter above.

After, B: as before.

Why A: the fix and the formatter then write the same line.

## Sightings

| Date | Run | Pull request |
|---|---|---|
| 2026-12-25 | doc-element-end-tag | #2490 |
