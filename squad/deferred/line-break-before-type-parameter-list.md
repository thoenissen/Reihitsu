# A line break between a method's name and its type parameter list is kept

| | |
|---|---|
| Kind | rare shape |
| Component | formatter line-break phase |

## Input

```csharp
class C
{
    T N
        <T>(T a) => a;
}
```

## Output today

```csharp
class C
{
    T N
        <T>(T a)
    {
        return a;
    }
}
```

The expression body is converted; the break in front of `<T>` is kept. A break in front of the `(` of a parameter list is joined (`T N<T>⏎(T a)` and `void M⏎(int a)` give `T N<T>(T a)` and `void M(int a)`).

A type and a delegate are alike: `class G⏎<T>` and `delegate void D⏎<T>();` keep the line break.

Observed on `main` at `e2e198d0` with `scripts/format.sh --dry-run Input.cs`.

## Sightings

| Date | Run | Pull request |
|---|---|---|
| 2026-12-12 | issue #2302 | #2278 |
| 2026-12-22 | issues #2105, #2106 | #2402 |
