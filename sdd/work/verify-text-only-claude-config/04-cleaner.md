Role: cleaner
Commit: see git log
Verdict: clean

## Formatted
_None._ I ran `scripts/format.sh scripts/proof/verify-text-only.cs`. It reported "Formatted 0 of 1 file(s). Skipped 1 file(s) with syntax errors." The formatter skipped the file because its first line is the file-based-app directive `#:package ...`, which the formatter's parser rejects as a syntax error. The file is unchanged. This corrects 03-cleaner.md, which stated that the file is outside the formatter's set without running it. The formatter was actually run, and it skipped the file.

## Warnings resolved
| Warning | Location | Form-only change |
|---|---|---|

## Unresolved
_None._

## Checks
scripts/build.sh: Build succeeded, 0 Warning(s), 0 Error(s).
Tooling tests (filter TextOnlyProof): Passed 10, Failed 0.

## Follow-up candidates
The formatter cannot format file-based scripts that begin with `#:` directives. This is out of scope for this run.
