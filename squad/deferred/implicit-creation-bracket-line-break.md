# The brackets of an implicitly typed array creation or `stackalloc` keep a line break between them

| | |
|---|---|
| Kind | rare shape |
| Component | `LineBreakPhase` (FMT-BREAK-102) |

## Input

```csharp
class Program
{
    static void N(int[] a, int b)
    {
        var x = new[
        ] { 1, 2 };

        System.Span<int> y = stackalloc[
        ] { 1, 2 };
    }
}
```

FMT-BREAK-102 joins the line break between the brackets of an array type, so `new int[⏎] { 1, 2 }` becomes `new int[] { 1, 2 }`. These brackets belong to no array type, and no requirement states the result here. No damage; no corpus hit in `src/`. `thoenissen/Scruffy` was not searched.

## Output today

`scripts/format.sh` on a fixture outside the repository:

```csharp
class Program
{
    static void N(int[] a, int b)
    {
        var x = new[
            ] { 1, 2 };

        System.Span<int> y = stackalloc [
            ] { 1, 2 };
    }
}
```

## Question

**1 · Formatter — a line break between the brackets of `new[]` and `stackalloc[]`**

Input:
```csharp
var x = new[
] { 1, 2 };
```

Before (`main`):
```csharp
var x = new[
    ] { 1, 2 };
```

After, A (recommended):
```csharp
var x = new[] { 1, 2 };
```

After, B: unchanged from today.

Why A: the same line break is joined when the element type is written out.

## Sightings

| Date | Run | Pull request |
|---|---|---|
| 2026-12-24 | rh5408-formatter-joined-heads | #2465 |
