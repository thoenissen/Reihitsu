Role: cleaner
Commit: a20bd09
Verdict: clean

My prompt carried no intended fix, suspected cause, or hoped-for verdict. The verdict covers both issues of the run; nothing here is specific to one of them.

## Whole run

### Formatted

_None._ `scripts/format.sh --force src tests scripts` (one call): "Formatted 0 of 2441 file(s). Skipped 7 file(s) with syntax errors." The tool does not name the skipped files.

### Warnings resolved

_None: the Release build had none._

### Unresolved

_None._

### Checks

- `scripts/build.sh`: Build succeeded, 0 Warning(s), 0 Error(s).
- `--no-build --project formatter`: 12842 passed, 0 failed.
- `--no-build --project core`: 1071 passed, 0 failed.
- `--no-build --project architecture`: 367 passed, 0 failed.
- `--no-build --project selfhosting`: 7133 passed, 1 failed: `WorkingDocumentsDirectoryContainsNoFiles` (this run's working documents).
- Not run: the cost tests, and the Analyzer, CLI, Playground, and Tooling projects. This role changed no file besides this handover.

### Follow-up candidates

_None._

### Processes

The one process my runs left behind (a VBCSCompiler server, pid 14928, environment `SQUAD_ROLE=cleaner`) is stopped. Build servers of the spec author and the test implementer are still running and were not stopped.
