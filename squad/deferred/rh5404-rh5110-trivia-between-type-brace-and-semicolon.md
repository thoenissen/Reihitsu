# RH5404 and RH5110: a comment between a type's closing brace and the semicolon behind it

| | |
|---|---|
| Kind | rare shape |
| Component | RH5404 code fix (RH5404-004); RH5110 code fix until RH5110-005 was retired |

## Input

```csharp
class C { int _x; } // note
;
```

```csharp
class D<T> where T : class
{
    int _x;
}
// c
;
```

## Output today

Since the RH5110 fix lays out only its constraint clauses (RH5110-003), RH5110 is offered for the second input and keeps the brace, the comment, and the semicolon:

```csharp
class D<T>
    where T : class
{
    int _x;
}
// c
;
```

The same holds where the RH5110 fix lays out the whole declaration because a line of the body would start left of it: the semicolon and the text in front of it stay (FMT-STRUCT-031, RH5110-003).

Observed on the branch of PR #2316 at `4703daf` with `scripts/apply-fix.sh RH5110 <fixture-dir>`, under LF and CRLF. The rest of this section is the earlier observation; the RH5404 part of it is unchanged by that run.

Both are reported, and neither fix is offered (`no-fix-offered`):

```text
Input.cs(1,7)-(1,8): RH5404: Element must not be on a single line
Input.cs(1,12)-(1,17): RH5110: Generic type constraints should be on their own line with proper indentation
```

Observed on `main` at `e2e198d0` with `scripts/apply-fix.sh --diagnostics-only RH5404 <fixture-dir>` and `scripts/apply-fix.sh RH5404 <fixture-dir>` (and the same for RH5110), under LF and CRLF.

Without the comment, both fixes are offered and drop the semicolon: `class C { int _x; };` becomes `class C`, `{`, `    int _x;`, `}`, and the RH5110 neighbour moves `where` to its own line and drops `;`. Formatting the inputs (`scripts/format.sh --dry-run Input.cs`) drops the semicolon and keeps the comment: `} // note` for the first, and `}`, a blank line, `// c` for the second.

## Question

**RH5404 · Element must not be on a single line, and RH5110 · Generic type constraints should be on their own line with proper indentation — a comment between the type's closing brace and its semicolon**

Input:
```csharp
class C { int _x; } // note
;
```

Before (`main`): reported; no fix offered. The same holds for the RH5110 input above.

After, A: unchanged, no fix offered; the diagnostics stay.

After, B (recommended): the fix is offered and keeps the comment, as the empty-type fixes (RH5412 to RH5416, RH5418) do for the same gap. Derived from the formatter's output on the input, not from a fix run:
```csharp
class C
{
    int _x;
} // note
```

Why B: every fix that formats a type declaration then treats this gap alike, and the comment stays as written.

## Sightings

| Date | Run | Pull request |
|---|---|---|
| 2026-12-11 | issue #2238 | #2225 |
| 2026-12-13 | fix-scope-p9 (issue #1140) | #2316 |
| 2026-12-24 | issue #2291 | #2454 |
