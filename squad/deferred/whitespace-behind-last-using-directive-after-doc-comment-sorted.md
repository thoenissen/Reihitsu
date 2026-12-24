# Whitespace behind a using directive ends up behind a `///` comment in the tree when sorting swaps the two

| | |
|---|---|
| Kind | rare shape |
| Component | formatter using-directive phase (FMT-PIPE-021, FMT-USING-007) |

## Input

Two spaces stand behind `using System.IO;`:

```csharp
using System.Linq; /// linq
using System.IO;  
namespace N
{
}
```

## Output today

The output text is right, in the formatter and in the RH7201 to RH7207 fixes. The tree of the using-directive phase and of five later phases does not parse back to itself: the parser reads the two spaces as part of `/// linq`. It shows in a formatter test that runs the input through `AssertRuleResult`. With `// linq`, `main` has the same. No code is damaged; no corpus hit.

## Sightings

| Date | Run | Pull request |
|---|---|---|
| 2026-12-24 | doc-comments-behind-code | #2452 |
