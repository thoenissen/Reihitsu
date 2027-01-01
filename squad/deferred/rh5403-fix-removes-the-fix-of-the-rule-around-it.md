# The RH5403 fix inside code on one line removes the report or the fix of the rule around it

| | |
|---|---|
| Kind | rare shape |
| Component | RH5403 code fix, next to RH5417 and RH5405 |

## Input

```csharp
class C
{
    void F(bool a, int c) { if (a) { c--; } }

    void G(bool a) { while (a) { } }

    void H(bool a, bool b, int c)
    {
        if (a) while (b) { c--; }
    }
}
```

RH5417 reports the bodies of `F` and `G`, and RH5405 the `while` in `H`, each with a fix, as long as the code around the block stands on one line.

## Output today

`scripts/apply-fix.sh RH5403 <directory>`, when it runs before the fixes of RH5417 and RH5405:

```csharp
class C
{
    void F(bool a, int c) { if (a)
                            {
                                c--;
                            } }

    void G(bool a) { while (a)
                     {
                     } }

    void H(bool a, bool b, int c)
    {
        if (a) while (b)
               {
                   c--;
               }
    }
}
```

On this result, RH5402, RH5403, RH5405, and RH5417 report nothing, and RH5406 reports the `while` in `H` without a fix. The fixes of RH5120 and RH5121 are withheld in such code (RH5120-008, RH5121-007); the RH5403 fix is not. No code is lost.

## Sightings

| Date | Run | Pull request |
|---|---|---|
| 2027-01-01 | embedded-statement-own-line | #2567 |
