# The later lines of a misaligned `///` comment inside a kept part move to the first marker's column

| | |
|---|---|
| Kind | rare shape |
| Component | RH5110 code fix and the other fixes that lay out a construct around parts that keep their code (FMT-PIPE-035) |

## Input

```csharp
class E<T> where T : class
{
    /// <summary>
   /// Text
  /// </summary>
    void M()
    {
    }
}
```

## Output today

The part does not move, and the later markers of the comment do:

```csharp
class E<T>
    where T : class
{
    /// <summary>
    /// Text
    /// </summary>
    void M()
    {
    }
}
```

Observed on the branch of PR #2454 with `scripts/apply-fix.sh RH5110 <fixture-dir>`, under LF and CRLF; `main` gives the same. FMT-PIPE-035 (*The later lines of a part*) states that such a line moves by the part's shift, which is zero here.

## Question

**RH5110 · Generic type constraints should be on their own line with proper indentation — a `///` comment inside the type whose markers stand in different columns**

Input: the code above.

Before (`main`): the output above.

After, A (recommended): unchanged, and FMT-PIPE-035 states that the later markers of a `///` comment follow its first one.

After, B: the fix leaves the markers in their columns:

```csharp
class E<T>
    where T : class
{
    /// <summary>
   /// Text
  /// </summary>
    void M()
    {
    }
}
```

Why A: formatting the file gives the same comment, and the comment's text does not change. The output of B is derived from FMT-PIPE-035, not from a fix run.

## Sightings

| Date | Run | Pull request |
|---|---|---|
| 2026-12-24 | issue #2291 | #2454 |
