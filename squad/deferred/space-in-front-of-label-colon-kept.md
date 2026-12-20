# The space in front of a label's colon is kept as written

| | |
|---|---|
| Kind | rare shape |
| Component | formatter horizontal-spacing phase (no rule decides the gap in front of a label's colon) |

## Input

```csharp
class C
{
    void M(int x)
    {
        goto K;
        K :M(x);
        switch (x) { case 3 : ; break; }
    }
}
```

## Output today

```csharp
class C
{
    void M(int x)
    {
        goto K;
        K : M(x);

        switch (x)
        {
            case 3 : ; break;
        }
    }
}
```

Produced with `scripts/format.sh` on the branch of the run that added FMT-SPACE-042 (the gap behind the colon is decided; the gap in front of it is kept). No corpus hit.

## Question

**Formatter — the space in front of a label's colon**

Input:
```csharp
K :M(x);
case 3 : ;
```

Before: the space in front of the colon is kept (`K : M(x);`, `case 3 : ;`).

After, A (recommended): no space in front of a label's colon (`K: M(x);`, `case 3: ;`).

After, B: unchanged.

Why A: the formatter then decides both gaps around a label's colon, as it already decides the gap behind it.

## Sightings

| Date | Run | Pull request |
|---|---|---|
| 2026-12-20 | issues #1559, #1550 | #2375 |
