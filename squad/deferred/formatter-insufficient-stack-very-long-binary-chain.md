# The formatter stops with "Insufficient stack" on a `+` chain of a few thousand operands and leaves the file unchanged

| | |
|---|---|
| Kind | rare shape |
| Component | formatter, whole-document formatting (the phase that runs out of stack was not traced); the CLI reports the error |

## Input

A generated file with one `return` statement whose expression is a `+` chain of N operands, written one operand per line:

```csharp
class C
{
    int M(int a)
    {
        return a +
            a +
            /* … one line "a +" per operand, N - 1 such lines in all … */
            a;
    }
}
```

The same chain written on one line (`return a + a + … + a;`) gives the same result at N = 3000. Roslyn parses the file without errors (`scripts/apply-fix.sh --diagnostics-only RH5302 <fixture-dir>` reports no `parse-error`).

## Output today

Up to N = 2700 the file is formatted. From N = 2800 on (2800, 2900, 3000, 3500, and 5000 tried) the CLI prints on standard error

```text
Error processing <path>\Input.cs: Insufficient stack to continue executing the program safely. This can happen from having too many functions on the call stack or function on the stack using too much stack space.
```

and on standard output

```text
0 of 1 file(s) would be formatted.
1 file(s) encountered errors.
```

exit code 2. Without `--dry-run` the summary reads `Formatted 0 of 1 file(s).` and the file is byte-for-byte unchanged; `--check` reports the same error, `0 of 1 file(s) need formatting.`, exit code 2. The result is the same on every repeated run. No corpus file comes near the size: the longest binary chain in the corpus has 17 operators.

On a stack of 1.5 MB (`ulimit -s 1536`), the formatter tests threw the same exception for other deep shapes too: a chain of 1000 calls, a chain of 800 conditionals, and 200 nested queries with an `orderby` clause. There it came from Roslyn's `CSharpSyntaxRewriter.Visit` under the formatter's rewriters. The size that fits varies between runs. The corpus was not searched for these shapes.

Observed on `main` at `e2e198d0` with `scripts/format.sh --dry-run Input.cs`, `scripts/format.sh Input.cs`, and `scripts/format.sh --check Input.cs`.

## Sightings

| Date | Run | Pull request |
|---|---|---|
| 2026-12-13 | issue migration | #2314 |
| 2026-12-27 | cost-tests-small-stack | #2518 |
