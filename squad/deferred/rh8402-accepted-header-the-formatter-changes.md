# RH8402 reports an accepted header again after every format when the formatter changes it

| | |
|---|---|
| Kind | rare shape |
| Component | RH8402 and its code fix, with RH0001-006 |

## Input

`reihitsu.json` holds a header the formatter lays out differently, here an indented line comment:

```json
{ "copyright": { "copyrightText": "  // a" } }
```

The file after `reihitsu-format`:

```csharp
// a
namespace N;
```

The same holds for `"\n// a"`, `"/* a */\n  // b\n/* c */"`, and `"/* a */\n\n\n/* c */"`.

## Output today

`scripts/apply-fix.sh RH8402` on the formatted file reports it and writes the header a second time:

```csharp
  // a
// a
namespace N;
```

The formatter then removes the indentation, and RH8402 reports the file again. No user text is lost. No corpus file holds the shape.

## Sightings

| Date | Run | Pull request |
|---|---|---|
| 2026-12-27 | copyright-header-filled-in | #2526 |
