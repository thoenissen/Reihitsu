# Two documentation comments separated by a blank line at the end of a file leave a tree that does not parse back to itself

| | |
|---|---|
| Kind | rare shape |
| Component | formatter blank-line phase, `BlankLinePhase` (FMT-BLANK-010, FMT-PIPE-021) |

## Input

```csharp
class C
{
    int _a;
}

/// x

/// y
```

## Output today

```csharp
class C
{
    int _a;
}

/// x
/// y
```

The text is right: the blank line behind the first comment goes (FMT-BLANK-010). The tree that `BlankLinePhase` and every later phase returns still holds two documentation comments, where the parser reads the output text as one, against FMT-PIPE-021. The CLI reaches it on such a file. No code is damaged.

The text was produced with `scripts/format.sh`; the tree difference shows in a formatter test that runs the input through `AssertRuleResult`. No file of `src/` or `thoenissen/Scruffy` ends in a `///` comment.

## Sightings

| Date | Run | Pull request |
|---|---|---|
| 2026-12-23 | directive-final-line-break | #2456 |
