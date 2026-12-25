# Comment lines above code in column 1 are shifted twice when a fix lays out the braces around them

| | |
|---|---|
| Kind | rare shape |
| Component | RH5404 code fix; RH3004, RH5403, and RH5417 differ in the same shape |

## Input

```csharp
class Z { // b
    // n
int _a; }
```

## Output today

```csharp
class Z
{ // b
        // n
    int _a;
}
```

Observed with `scripts/apply-fix.sh RH5404 <fixture-dir>` (`fixed`, 1 iteration, LF and CRLF). `// n` lands in column 9 instead of 5: it gets the shift of the code below it on top of its own column. Only whitespace is affected. No corpus hit in `src/`; `thoenissen/Scruffy` was not searched.


## Sightings

| Date | Run | Pull request |
|---|---|---|
| 2026-12-25 | undocumenting-comment-own-line | #2486 |
