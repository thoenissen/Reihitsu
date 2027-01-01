# The RH5011 fix inside a block on one line ends the report of the rule on the block

| | |
|---|---|
| Kind | rare shape |
| Component | RH5011 code fix, next to RH5403 |

## Input

```csharp
class C
{
    void M(int x, bool b)
    {
        while (b) { switch (x) { case 1: break; case 2: break; } }
    }
}
```

RH5403 reports the block of the `while` as long as it stands on one line.

## Output today

`scripts/apply-fix.sh RH5011 <fixture-dir>` gives (LF and CRLF)

```csharp
class C
{
    void M(int x, bool b)
    {
        while (b) { switch (x) { case 1: break;

            case 2: break; } }
    }
}
```

The block now spans lines, so RH5403 no longer reports it. The fixes of RH5120 and RH5122 are withheld inside such a block for this reason; the RH5011 fix is not. No code is damaged, and whole-document formatting lays the block out. No file of `src/` or `thoenissen/Scruffy` holds a label behind other code on its line.

## Sightings

| Date | Run | Pull request |
|---|---|---|
| 2027-01-01 | switch-label-own-line | #2572 |
