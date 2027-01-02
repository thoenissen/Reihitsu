# The RH8201 code fix searches for `#if` with a call that recurses once per nesting level

| | |
|---|---|
| Kind | rare shape |
| Component | RH8201 code fix (`HasConditionalInterfaces`) |

## Input

A member whose documentation repeats that of its interface, in a file with any directive and an operator chain of thousands of operands behind it, shown here with three operands:

```csharp
interface I
{
    /// <summary>Runs</summary>
    int Run();
}

class C : I
{
    /// <summary>Runs</summary>
    public int Run()
    {
        return
#pragma warning disable CS1030
            1 + 1 + 1;
    }
}
```

## Output today

`scripts/apply-fix.sh RH8201` on 3,500 operands offers the fix and writes `/// <inheritdoc/>`; the runner works with a stack of 64 MB. `SyntaxNode.GetFirstDirective` recurses once per level: the same call overflowed a stack of 1.5 MB at 3,500 operands in another code fix. That it does so in this one was read from the code, not run. No user code is damaged, and no corpus file is known.

## Sightings

| Date | Run | Pull request |
|---|---|---|
| 2026-12-27 | rh8401-documents-nothing | #2509 |
