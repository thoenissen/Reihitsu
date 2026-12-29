# A type behind an empty top-level statement, or an empty statement behind a using directive, stays on its line

| | |
|---|---|
| Kind | rare shape |
| Component | formatter line-break phase; FMT-BREAK-007 and FMT-BLANK-021 |

## Input

```csharp
using System;

Console.WriteLine("a"); ; class C { }
```

```csharp
using System; ;

Console.WriteLine("a");
```

## Output today

`scripts/format.sh <file>` gives

```csharp
using System;

Console.WriteLine("a");; class C;
```

```csharp
using System;;

Console.WriteLine("a");
```

`extern alias X; ;` behaves like the using directive. A `;` behind a file attribute list starts its own line. FMT-BREAK-007 asks for every member of the compilation unit on a line of its own and leaves only an empty statement and the top-level statement next to it as written. No code is damaged. No file of `src/` holds the shape; `thoenissen/Scruffy` was not searched.

## Question

**Formatter · line breaks: a type behind an empty top-level statement on its line**

Input: the first one above.

Before (`main`): as under *Output today*.

After, A (recommended):

```csharp
using System;

Console.WriteLine("a");;

class C;
```

After, B: unchanged from today.

Why A: every other type starts its own line, below a blank line.

## Sightings

| Date | Run | Pull request |
|---|---|---|
| 2026-12-29 | statement-on-last-line | #2538 |
