# RH5301 and RH5303: the fix is offered behind a misplaced comment, where RH5305 and RH5306 withhold it

| | |
|---|---|
| Kind | rare shape |
| Component | RH5301 and RH5303 code fixes (SHARED-FIX-019 is named by RH5305 and RH5306 only) |

## Input

```csharp
a =
    // c
    new List<int> { 1,
                    2 };
```

```csharp
b =
    // c
    new B { X = 1,
            Y = 2 };
```

## Output today

RH5303 reports the first and RH5301 the second, and each fix is offered:

```csharp
a =
    // c
    new List<int>
    {
        1,
        2
    };
```

```csharp
b =
    // c
    new B
    {
        X = 1,
        Y = 2
    };
```

Observed with `scripts/apply-fix.sh RH5303 <fixture-dir>` and `scripts/apply-fix.sh RH5301 <fixture-dir>`.

## Question

**RH5301 · Object initializer should be formatted correctly, and RH5303 · Collection initializer should be formatted correctly: a misplaced comment in front of the creation**

Input: as above. Before (`main`): reported, and the fix is offered with the output above.

After, A (recommended): reported, and no fix is offered until the comment is moved, as for a collection expression behind the same comment.

After, B: unchanged.

Why A: one comment in one place gets one answer from all fixes that lay out a list.

## Sightings

| Date | Run | Pull request |
|---|---|---|
| 2026-12-30 | issue #1272 | #2540 |
