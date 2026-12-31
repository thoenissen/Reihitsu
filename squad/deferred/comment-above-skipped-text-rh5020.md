# RH5020 reports a comment above text the parser skips, although a comment or a directive stands directly in front of it

| | |
|---|---|
| Kind | rare shape |
| Component | RH5020 (RH5020-003) |

## Input

```csharp
using System;
#pragma foo
// c
)
class C;
```

```csharp
using System;
// x
// c
#pragma foo
)
class C;
```

Both files compile; the compiler reports only the warning about the unknown `#pragma`.

## Output today

RH5020 reports `// c` in the first input, although a directive stands directly in front of it, and both `// x` and `// c` in the second, although `// x` stands directly in front of `// c`. Produced with `scripts/apply-fix.sh --diagnostics-only RH5020 <fixture-dir>`, the same under LF and CRLF. The formatter refuses both files as unsupported syntax. No code is damaged; no corpus file is known to hold the shape.

## Sightings

| Date | Run | Pull request |
|---|---|---|
| 2026-12-31 | header-blank-lines | #2562 |
