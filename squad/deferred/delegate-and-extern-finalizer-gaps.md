# The gap behind `delegate` in front of a tuple return type, and behind `extern` in front of `~`, is kept as written

| | |
|---|---|
| Kind | rare shape |
| Component | formatter horizontal spacing (FMT-SPACE-038, FMT-SPACE-024) |

## Input

```csharp
public delegate(int, int) D();

class C
{
    extern~C();
}
```

FMT-SPACE-038 puts one space behind a member's or local function's modifier in front of a tuple type; a delegate declaration's `delegate` keyword in front of a tuple return type, and a modifier in front of a finalizer's `~`, have no requirement. No damage; no corpus hit in `src/` (`thoenissen/Scruffy` not checked).

## Output today

Unchanged (`scripts/format.sh` on a fixture outside the repository):

```csharp
public delegate(int, int) D();

class C
{
    extern~C();
}
```

## Sightings

| Date | Run | Pull request |
|---|---|---|
| 2026-12-20 | spacing-pairs | #2307 |
