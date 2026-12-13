# RH5603 does not report a file that ends in a Unicode line separator, which the formatter removes

| | |
|---|---|
| Kind | rare shape |
| Component | RH5603 analyzer (RH5603-001; `IsLineBreakCharacter` against `LineEndingUtilities.IsLineTerminator`) |

## Input

A file whose last character is U+2028 (LINE SEPARATOR), shown as `⏎`:

```csharp
class C
{
    int _a;
}⏎
```

## Output today

RH5603 does not report it (`no-diagnostic`, LF and CRLF); the same file ending in `\n` is reported at (4,2)-(5,1). Whole-document formatting removes the U+2028, so the formatted file ends with `}`, and `--check` then reports nothing. A file ending in U+2029 or U+0085 is not reported either, and the formatter removes those as well. RH5603's analyzer counts only `\r` and `\n` as line breaks; the shared `IsLineTerminator` counts all five. No code is damaged.

Observed on `main` at `e2e198d0` with `scripts/apply-fix.sh --diagnostics-only RH5603 <fixture-dir>` and `scripts/format.sh --dry-run` (and the formatter writing the file, checked byte by byte). No corpus file contains U+2028, U+2029, or U+0085.

## Sightings

| Date | Run | Pull request |
|---|---|---|
| 2026-12-13 | issue migration | #<register-PR> |
