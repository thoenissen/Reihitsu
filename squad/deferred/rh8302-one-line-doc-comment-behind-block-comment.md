# RH8302 reports nothing below a one-line `///` comment that stands behind a `/* */` comment on its line

| | |
|---|---|
| Kind | rare shape |
| Component | RH8302 analyzer |

## Input

```csharp
class C
{
    int _a;

    /* b */ /// c

    int _x;
}
```

`/// c` documents `_x`, so RH8302-001 requires the blank line below it to be reported. The formatter moves the comment onto a line of its own and removes the blank line.

## Output today

`scripts/apply-fix.sh --diagnostics-only RH8302 <fixture-directory>`: `no-diagnostic` under LF and CRLF. With a further `///` line below `/// c`, the blank line is reported. The same happens with the comments behind code, as in `int _a; /* b */ /// c`. No user code is damaged. No corpus file in `src/` or `thoenissen/Scruffy` holds the shape.

## Sightings

| Date | Run | Pull request |
|---|---|---|
| 2026-12-25 | rh8302-directive-below-comment | #2489 |
