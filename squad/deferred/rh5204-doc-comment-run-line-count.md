# RH5204 counts a run of `///` lines that documents nothing differently from `//` lines

| | |
|---|---|
| Kind | rare shape |
| Component | RH5204 (RH5204-006) |

## Input

```csharp
class C
{
    int M(int a)
    {
        a++;
        /// one
      /// two
        return a;
    }

    int N(int a)
    {
        a++;
        // one
      // two
        return a;
    }
}
```

## Output today

RH5204 reports `// two` in `N` and not `/// two` in `M`, because a `///` run is one comment with one diagnostic. Observed with `scripts/apply-fix.sh --diagnostics-only RH5204 <fixture-dir>`, under LF and CRLF.

In the documentation mode `None`, each `///` line is judged alone. There, in

```csharp
a++; /// one
     /// two
return a;
```

RH5204 reports `/// two`, although the formatter keeps the line in that column. Observed with a program that ran the analyzer in that mode. No corpus hit in `src/`; `thoenissen/Scruffy` was not searched.

## Question

**1 · RH5204 · Indentation must use 4 spaces per scope level — later lines of a `///` comment that documents nothing**

After, A (recommended): a later line of a comment that starts behind code is reported in no mode, and in a run on lines of its own each line is judged alone, as for `//`.

After, B: unchanged.

Why A: the rule then agrees with the formatter and gives one result in every build.

## Sightings

| Date | Run | Pull request |
|---|---|---|
| 2026-12-25 | undocumenting-comment-own-line | #2486 |
