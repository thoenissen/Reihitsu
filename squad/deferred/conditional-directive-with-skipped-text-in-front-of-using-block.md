# A conditional directive with text the parser skips in front of a using block does not keep the using fixes from reordering the block

| | |
|---|---|
| Kind | rare shape |
| Component | code fixes of RH7201 to RH7207 (SHARED-USING-009, `UsingDirectiveOrderingSafety`) |

## Input

```csharp
namespace N;

#if !NEVER
#pragma foo
)
using System.Text;
using System;
#endif

class C;
```

## Output today

The parser keeps the `#if` with the skipped text in the trailing trivia of the token in front of the block, which is no token of the block. The RH7203 fix therefore reorders the block, while the same block without `#pragma foo` and `)` gets no fix:

```csharp
namespace N;

#if !NEVER
#pragma foo
)
using System;
using System.Text;
#endif

class C;
```

Produced with `scripts/apply-fix.sh RH7203 <fixture-dir>`, the same under LF and CRLF. No using directive crosses the `#if`, so no code is damaged; no corpus file is known to hold the shape. The formatter refuses the file as unsupported syntax.

## Sightings

| Date | Run | Pull request |
|---|---|---|
| 2026-12-31 | header-blank-lines | #2562 |
