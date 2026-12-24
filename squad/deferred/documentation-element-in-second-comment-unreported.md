# RH8107 and RH8202 do not report an element in a second documentation comment of a declaration

| | |
|---|---|
| Kind | rare shape |
| Component | RH8107, RH8202 (`DirectDocumentationSyntaxChecker.GetDocumentationComment`) |

## Input

```csharp
public class C
{
    /// <returns>A</returns>

    /** <returns>B</returns> */
    public void Run()
    {
    }
}
```

## Output today

RH8107 reports `<returns>A</returns>` only, and `<returns>B</returns>` once the first is removed. RH8202 does the same with `<value>` in place of `<returns>`. RH8204 reports elements in later comments too. No code is damaged.

Produced with `scripts/apply-fix.sh --diagnostics-only RH8107` and `RH8202`. A text search found no declaration with a second documentation comment in `src/`; `thoenissen/Scruffy` was not checked.

## Question

**RH8107 · Void return value must not be documented, and RH8202 · Value tag must not be used — an element in a second documentation comment**

Input: as above.

Before (`main`): only `<returns>A</returns>` is reported.

After, A (recommended): both elements are reported.

After, B: as today.

Why A: the compiler joins both comments into one documentation, so the second element has to be removed too.

## Sightings

| Date | Run | Pull request |
|---|---|---|
| 2026-12-24 | every-returns-value-reported | #2478 |
