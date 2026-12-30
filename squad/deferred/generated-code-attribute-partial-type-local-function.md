# `[GeneratedCode]` on a type with several parts, or on a local function, does not keep a rule from reporting

| | |
|---|---|
| Kind | rare shape |
| Component | RH2009, seen there; perhaps every rule, since `DiagnosticAnalyzerBase` leaves generated code to the compiler (SHARED-DIAG-001) |

## Input

```csharp
using System.CodeDom.Compiler;

[GeneratedCode("t", "1")]
partial class C
{
    int A(int value)
    {
        if (value > 0)
        {
            if (value > 1)
            {
                return 1;
            }
        }

        return 0;
    }
}

partial class C
{
    int M(int value)
    {
        return L(value);

        [GeneratedCode("t", "1")]
        int L(int other)
        {
            if (other > 0)
            {
                if (other > 1)
                {
                    return 1;
                }
            }

            return 0;
        }
    }
}
```

## Output today

`scripts/apply-fix.sh --diagnostics-only RH2009 <dir> --config <file>`, with `maximumMethodComplexity` 1 in the file, the same under LF and CRLF:

```text
G.cs(6,9)-(6,10): RH2009: This member has a cognitive complexity of 3, which exceeds the limit of 1.
G.cs(27,13)-(27,14): RH2009: This member has a cognitive complexity of 3, which exceeds the limit of 1.
```

A marked type with one part, and a marked method, property, or field, report nothing. RH8310 reports in a marked part as well. RH8030 to RH8033, RH8101, RH8104, RH8106, RH8108, RH8111, and RH8306 do not: each asks `PartialTypeDocumentation.IsInMarkedPart`. A type nested in a marked part behaves like the part. No file under `src/` holds the shape; `thoenissen/Scruffy` was not searched.

## Sightings

| Date | Run | Pull request |
|---|---|---|
| 2026-12-24 | cognitive-complexity-visualizer | #2481 |
| 2026-12-28 | documentation-as-bound-and-rendered | #2524 |
| 2026-12-30 | rh2009-syntax-only | #2550 |
