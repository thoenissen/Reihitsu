# A line break in front of an array's size inside a list element is decided differently by two requirements

| | |
|---|---|
| Kind | rare shape |
| Component | formatter, `LineBreakPhase` (`ListElementInteriorJoinRewriter`), FMT-BREAK-015 and FMT-BREAK-102 |

## Input

```csharp
class C
{
    void M()
    {
        N(new int[
            3], 2);
    }

    void N(object value, int count)
    {
    }
}
```

## Output today

`scripts/format.sh` joins the break, as FMT-BREAK-015 states for a line inside a list element. FMT-BREAK-102 keeps a break between brackets that hold a size, except in a `for` header and in a tuple. No user code is damaged. No corpus hit.

```csharp
class C
{
    void M()
    {
        N(new int[3], 2);
    }

    void N(object value, int count)
    {
    }
}
```

## Question

**Formatter · a line break in front of an array's size, inside a list element**

After, A (recommended): unchanged from today, `N(new int[3], 2);`.

After, B:

```csharp
class C
{
    void M()
    {
        N(new int[
          3],
          2);
    }

    void N(object value, int count)
    {
    }
}
```

In both options, the break in `var a = new int[⏎3];` outside a list element stays, and so does the one in `new[] { new int[⏎3] }` between the braces of an array initializer. Brackets without a size are joined everywhere.

Why A: inside an argument the formatter joins every other line break that structures nothing, and it already joins this one.

## Sightings

| Date | Run | Pull request |
|---|---|---|
| 2026-12-24 | issues #1097, #1098 | #2453 |
