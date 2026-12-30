# An empty statement behind a using or extern alias directive stays on the directive's line

| | |
|---|---|
| Kind | rare shape |
| Component | formatter line-break phase; FMT-BREAK-007 |

## Input

```csharp
using System; ;

Console.WriteLine("a");
```

## Output today

`scripts/format.sh <file>` gives

```csharp
using System;;

Console.WriteLine("a");
```

`extern alias X; ;` behaves like the using directive. A `;` behind a file attribute list starts its own line. No code is damaged. No file of `src/` holds the shape; `thoenissen/Scruffy` was not searched.

## Sightings

| Date | Run | Pull request |
|---|---|---|
| 2026-12-29 | statement-on-last-line | #2538 |
| 2026-12-30 | attribute-list-in-front | #2549 |
