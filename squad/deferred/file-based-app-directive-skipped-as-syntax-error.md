# A file-based app that begins with a `#:` directive is skipped as a syntax error

| | |
|---|---|
| Kind | rare shape |
| Component | CLI and whole-document formatting (parse before the pipeline) |

## Input

```csharp
#:package Foo@1.0.0

System.Console.WriteLine( 1 );
```

## Output today

The file is left unchanged and reported as skipped:

```text
Formatted 0 of 1 file(s).
Skipped 1 file(s) with syntax errors.
```

Produced with `scripts/format.sh /tmp/fx/App.cs` on a fixture outside the repository. The repository's own file-based apps under `scripts/` (such as `scripts/proof/verify-text-only.cs`) are skipped the same way. No user code is damaged; no corpus file (`src/`, `thoenissen/Scruffy`) holds the shape.

A file that begins with `#!/usr/bin/env dotnet` is skipped the same way, with the same message.

## Sightings

| Date | Run | Pull request |
|---|---|---|
| 2026-12-20 | verify-text-only-claude-config | #2354 |
| 2026-12-27 | rh8402-shebang | #2519 |
