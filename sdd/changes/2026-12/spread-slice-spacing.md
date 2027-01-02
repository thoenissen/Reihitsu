# One space behind the `..` of a spread element or a slice pattern

| | |
|---|---|
| Status | Accepted |
| Date | 2026-12 |
| Affected requirements | FMT-BREAK-072, FMT-SPACE-002, FMT-SPACE-040, FMT-SPACE-044, FMT-UNSUP-017 |

## What

The formatter puts exactly one space behind the `..` of a spread element in a collection expression and of a slice pattern that has a pattern (FMT-SPACE-044). Until now, no rule decided this gap, so it kept what the author wrote, with several spaces collapsed to one.

The space is also written where the line-break phase joins a line break behind the `..`. The join itself does not change (FMT-BREAK-072); its description and examples now show the final output with the space. FMT-SPACE-002 names the new rule in its order. FMT-SPACE-040 still decides the `..` of a range alone and points to FMT-SPACE-044 for the `..` of a spread and a slice.

## Why

The formatter kept the space of `[.. items]`, but it left `[..items]` tight, so the output depended on how the author typed the code. The `..` of a spread or a slice stands in front of a whole element, while the `..` of a range joins two bounds; the space tells the two apart.

## Visible output changes

### Formatter — spread elements and slice patterns (FMT-SPACE-044)

```csharp
class C
{
    void M(int[] items, int[] arr)
    {
        int[] a = [.. items, ..arr, ..   arr, ..(items), ..new[] { 1 }];
        var b = arr is [1, ..var rest];
        var c = arr is [1, ..[2, ..]];
        var d = arr is [1, ..not null];
        var e = arr is [.., var last];
        var f = arr[..1];
    }
}
```

Before: each gap behind a spread's or a slice's `..` is kept as written, except that `..   arr` becomes `.. arr`.

After:

```csharp
class C
{
    void M(int[] items, int[] arr)
    {
        int[] a = [.. items, .. arr, .. arr, .. (items), .. new[] { 1 }];
        var b = arr is [1, .. var rest];
        var c = arr is [1, .. [2, ..]];
        var d = arr is [1, .. not null];
        var e = arr is [.., var last];
        var f = arr[..1];
    }
}
```

### Formatter — the spread of a range (FMT-SPACE-044)

```csharp
using System;
using System.Collections.Generic;

static class RangeEnumeration
{
    public static IEnumerator<int> GetEnumerator(this Range range)
    {
        for (var i = range.Start.Value; i < range.End.Value; i++)
        {
            yield return i;
        }
    }
}

class C
{
    void M(int n)
    {
        List<int> a = [..1..n];
        List<int> b = [..^3..^1];
        List<int> c = [.. ..5];
    }
}
```

Before: unchanged.

After:

```csharp
using System;
using System.Collections.Generic;

static class RangeEnumeration
{
    public static IEnumerator<int> GetEnumerator(this Range range)
    {
        for (var i = range.Start.Value; i < range.End.Value; i++)
        {
            yield return i;
        }
    }
}

class C
{
    void M(int n)
    {
        List<int> a = [.. 1..n];
        List<int> b = [.. ^3..^1];
        List<int> c = [.. ..5];
    }
}
```

### Formatter — a joined line break (FMT-BREAK-072, FMT-SPACE-044)

```csharp
class C
{
    void M(int[] xs)
    {
        int[] g = [1, ..
            xs];
        var h = xs is [1, ..
            var rest];
    }
}
```

Before:

```csharp
class C
{
    void M(int[] xs)
    {
        int[] g = [
                      1,
                      ..xs
                  ];
        var h = xs is [
                          1,
                          ..var rest
                      ];
    }
}
```

After:

```csharp
class C
{
    void M(int[] xs)
    {
        int[] g = [
                      1,
                      .. xs
                  ];
        var h = xs is [
                          1,
                          .. var rest
                      ];
    }
}
```

A delimiter that opens the element moves one column to the right with the space, and its content with it, as in FMT-BREAK-072's example `.. (`.

### Code fixes

A code fix writes the space only in the code it lays out as the formatter does (SHARED-FIX-007). The RH5305 fix lays out the collection expression it reports. On the input above, it writes `..xs` today and `.. xs` with this change:

```csharp
        int[] g = [
                      1,
                      .. xs
                  ];
```

A block body that RH3202 writes changes the same way: `int[] N(int[] xs) => Get(() => { int[] g = [..xs]; });` gets a body that holds `[..xs]` today and `[.. xs]` with this change.

No rule page changes: no analyzer rule reports this gap, and the formatter is not described on rule pages.

## Decisions

### One space behind a spread's and a slice's `..`

The maintainer chose one space for a spread element and for a slice pattern with a pattern behind it, as a complete list (thoenissen/Reihitsu#2358, answer 2A). A slice pattern without a pattern (`[.., var last]`) and a range operator (`arr[..1]`) stay tight.

### The spread of a range gets the space too

The maintainer chose one space also in front of a range that starts with a value: `[.. 1..n]`, `[.. ^3..^1]` (answer 3A of the run's question round). `[.. ..5]` keeps the space it has. So every spread element is written alike.

### A requirement of its own

The gap is decided by the `..` in front of it, whatever token follows. It is a requirement apart from FMT-SPACE-040, because the two have different reasons: a range operator joins two bounds, a spread and a slice introduce an element.

## Alternatives considered

- **Keep each gap as the author wrote it** — rejected by the maintainer.
- **Keep the gap in front of a range that starts with a value (`[..1..n]`)** — rejected by the maintainer.
